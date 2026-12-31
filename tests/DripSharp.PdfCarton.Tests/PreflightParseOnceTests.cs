using System.Text;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.Preflight;
using DripSharp.PdfCarton.Preflight.Font.Util;
using DripSharp.PdfCarton.Preflight.Parser;
using Xunit;

namespace DripSharp.PdfCarton.Tests;

/// <summary>
/// Preflight ran a glyph procedure for each character code, and read an ICC profile for each operator
/// that names it, so a small file could take minutes. Each is now read once, and each use still has
/// its errors.
/// </summary>
public sealed class PreflightParseOnceTests {
    const string NoProfile = "DestOutputProfile is missing";
    const string NoRgb = "can't be used without RGB Color Profile";
    const string BadProfile = "Invalid ICC Profile Data";
    const string Calibrated = "[/CalRGB<</WhitePoint[1 1 1]>>]";
    const string Tint = "<</FunctionType 2/N 1/Domain[0 1]/C0[0 0 0]/C1[1 1 1]>>";

    [Fact]
    public void TheGlyphProcedureOfManyCodesIsValidatedOnce() {
        const int codes = 3000;
        var widths = string.Concat(Enumerable.Range(0, codes).Select(i => i == 7 ? "5 " : "0 "));
        var file =
            Preflight([$"/Font<</F {Type3(codes, widths, "")}>>"], Stream("", "0 0 d0 1 0 0 rg"));

        Assert.Equal(1, file.Memory.GlyphsValidated);
        Assert.Equal(Enumerable.Repeat<int?>(0, codes), file.PagesOf(NoRgb));
        // The width still belongs to the code.
        file.Font!.CheckGlyphWidth(6);
        var error = Assert.Throws<GlyphException>(() => file.Font!.CheckGlyphWidth(7));
        Assert.Equal(PreflightConstants.ErrorFontsMetrics, error.ErrorCode);
        file.Font!.CheckGlyphWidth(8);
    }

    [Fact]
    public void AGlyphProcedureIsValidatedForTheResourcesOfEachFont() {
        var glyph = Stream("", "0 0 d0 /C cs");
        string Font(string colorSpace) => Type3(2, "0 0", $"/ColorSpace<</C {colorSpace}>>");
        var file = Preflight(
            [$"/Font<</A {Font(Calibrated)}/B {Font("/DeviceRGB")}/C {Font(Calibrated)}>>"],
            glyph
        );

        // The dictionaries are three, though two have the same entries.
        Assert.Equal(3, file.Memory.GlyphsValidated);
        Assert.Equal([0, 0], file.PagesOf(NoProfile));
    }

    [Fact]
    public void FontsThatShareTheirResourcesShareTheirGlyphs() {
        var font = Type3(2, "0 0", "").Replace("/Resources<<>>", "/Resources 6 0 R");
        var fonts = string.Concat(Enumerable.Range(0, 50).Select(i => $"/F{i} {font}"));
        var file = Preflight(
            [$"/Font<<{fonts}>>"],
            Stream("", "0 0 d0 /C cs"),
            "<</ColorSpace<</C/DeviceRGB>>>>"
        );

        Assert.Equal(1, file.Memory.GlyphsValidated);
        Assert.Equal(Enumerable.Repeat<int?>(0, 100), file.PagesOf(NoProfile));
    }

    [Fact]
    public void AGlyphProcedureIsValidatedOnEachPage() {
        var file = Preflight(
            [$"/Font<</F {Type3(2, "0 0", "")}>>", $"/Font<</F {Type3(1, "0", "")}>>"],
            Stream("", "0 0 d0 1 0 0 rg")
        );

        Assert.Equal(2, file.Memory.GlyphsValidated);
        Assert.Equal([0, 0, 1], file.PagesOf(NoRgb));
    }

    /// <summary>Object 6 is an ICC profile that is damaged.</summary>
    [Theory]
    [InlineData("[/ICCBased 6 0 R]")]
    [InlineData("[/Indexed[/ICCBased 6 0 R]1<000000ffffff>]")]
    [InlineData($"[/Separation/A[/ICCBased 6 0 R]{Tint}]")]
    public void TheColorSpaceOfManyOperatorsIsReadOnce(string colorSpace) {
        const int uses = 500;
        var operators = string.Concat(Enumerable.Repeat("/C cs /C CS ", uses / 2));
        var file = Preflight(
            ["/XObject<</F 5 0 R>>"],
            Form($"/ColorSpace<</C {colorSpace}>>", operators),
            Stream("/N 3", new string('\0', 200))
        );

        Assert.Equal(1, file.Memory.ProfilesRead);
        // The alternate of a Separation is a color space of its own.
        Assert.InRange(file.Memory.ColorSpacesRead, 1, 2);
        Assert.Equal(1, file.Memory.ColorSpacesValidated);
        Assert.Equal(Enumerable.Repeat<int?>(0, uses), file.PagesOf(BadProfile));
    }

    [Fact]
    public void TheProfileOfManyImagesAndPagesIsReadOnce() {
        const int images = 40;
        var names = string.Concat(Enumerable.Range(0, images).Select(i => $"/I{i} {i + 6} 0 R"));
        var file = Preflight(
            [$"/XObject<<{names}>>", "/ColorSpace<</C[/ICCBased 5 0 R]>>"],
            [
                Stream("/N 3", new string('\0', 200)),
                .. Enumerable.Repeat(Image("[/ICCBased 5 0 R]"), images),
            ]
        );

        Assert.Equal(1, file.Memory.ProfilesRead);
        Assert.Equal(1, file.Memory.ColorSpacesRead);
        // Once for each page.
        Assert.Equal(2, file.Memory.ColorSpacesValidated);
        Assert.Equal([.. Enumerable.Repeat<int?>(0, images), 1], file.PagesOf(BadProfile));
    }

    /// <summary>DeviceRGB is valid in the form with a default color space for it, and only there.</summary>
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void AColorSpaceIsValidatedForTheDefaultColorSpacesOfEachUse(bool validFirst) {
        const string defaults = $"/ColorSpace<</DefaultRGB{Calibrated}>>";
        var file = Preflight(
            ["/XObject<</A 5 0 R/B 6 0 R>>"],
            Form("/XObject<</I 7 0 R/J 8 0 R>>" + (validFirst ? defaults : ""), ""),
            Form("/XObject<</I 9 0 R/J 10 0 R>>" + (validFirst ? "" : defaults), ""),
            Image("11 0 R"),
            Image("11 0 R"),
            Image("11 0 R"),
            Image("11 0 R"),
            $"[/Separation/A/DeviceRGB{Tint}]"
        );

        Assert.Equal(2, file.Memory.ColorSpacesValidated);
        Assert.Equal([0, 0], file.PagesOf(NoProfile));
    }

    [Fact]
    public void TheSameNameCanBeAnotherColorSpaceInOtherResources() {
        var file = Preflight(
            ["/XObject<</A 5 0 R/B 6 0 R>>"],
            Form($"/ColorSpace<</C {Calibrated}>>", "/C cs /C cs"),
            Form("/ColorSpace<</C/DeviceRGB>>", "/C cs /C cs")
        );

        Assert.Equal([0, 0], file.PagesOf(NoProfile));
    }

    /// <summary>A pattern color space is allowed for the operator, but not for the inline image.</summary>
    [Fact]
    public void AColorSpaceIsValidatedForEachKindOfUse() {
        var form = Form("", "/C cs BI /W 1 /H 1 /BPC 8 /CS /C ID a EI ")
            .Replace("/Resources<<>>", "/Resources 7 0 R");
        var file = Preflight(
            ["/XObject<</A 5 0 R/B 6 0 R>>"],
            form,
            form,
            "<</ColorSpace<</C[/Pattern]>>>>"
        );

        Assert.Equal(1, file.Memory.ColorSpacesRead);
        Assert.Equal(2, file.Memory.ColorSpacesValidated);
        Assert.Equal([0, 0], file.PagesOf(NoProfile));
        Assert.Equal([0, 0], file.PagesOf("Pattern ColorSpace is forbidden"));
    }

    [Theory]
    [InlineData(20)]
    [InlineData(21)]
    [InlineData(22)]
    public void TheErrorsOfEachUseCountForTheLimit(int uses) {
        const int limit = 20;
        var file = Preflight(
            ["/XObject<</F 5 0 R>>"],
            limit,
            Form("/ColorSpace<</C/DeviceRGB>>", string.Concat(Enumerable.Repeat("/C cs ", uses)))
        );

        Assert.Equal(limit, file.Errors.Count);
        Assert.Contains(file.Errors, error => error.Details.Contains($"Over {limit} errors"));
    }

    [Fact]
    public void AnErrorIsNotTheSameObjectForEachUse() {
        var file =
            Preflight(["/XObject<</F 5 0 R>>"], Form("/ColorSpace<</C/DeviceRGB>>", "/C cs /C cs"));

        var errors = file.Errors.Where(error => error.Details.Contains(NoProfile)).ToList();
        Assert.Equal(2, errors.Count);
        Assert.Equal(errors[0], errors[1]);
        Assert.NotSame(errors[0], errors[1]);
    }

    sealed record Result(
        IList<ValidationResult.ValidationError> Errors,
        ValidationMemory Memory,
        DripSharp.PdfCarton.Preflight.Font.Container.IFontContainer? Font
    ) {
        internal IEnumerable<int?> PagesOf(string message) => Errors
            .Where(error => error.Details.Contains(message))
            .Select(error => error.PageNumber);
    }

    static Result Preflight(string[] resources, params string[] objects) =>
        Preflight(resources, 10_000, objects);

    /// <summary>One or two pages with these resources. The other objects are numbered from 5.</summary>
    static Result Preflight(string[] resources, int limit, params string[] objects) {
        string Page(int page) =>
            $"<</Type/Page/Parent 2 0 R/MediaBox[0 0 9 9]/Resources<<{resources[page]}>>>>";
        var pdf = HostileFileTests.Numbered([
            Bytes("<</Type/Catalog/Pages 2 0 R>>"),
            Bytes($"<</Type/Pages/Kids[3 0 R{(resources.Length > 1 ? " 4 0 R" : "")}]/Count {resources.Length}>>"),
            Bytes(Page(0)),
            Bytes(resources.Length > 1 ? Page(1) : "null"),
            .. objects.Select(Bytes),
        ]);
        var configuration = PreflightConfiguration.CreatePdfA1BConfiguration();
        configuration.MaxErrors = limit;
        using var input = new RandomAccessReadBuffer(pdf);
        using var document =
            (PreflightDocument)new PreflightParser(input).Parse(Format.PdfA1b, configuration);
        var errors = document.Validate().ErrorsList;
        var fonts = document.GetPage(0).Resources.COSObject.GetCOSDictionary(COSName.Font);
        var font = fonts?.GetCOSDictionary(COSName.F);
        return new Result(
            errors,
            document.Context.Memory,
            font == null ? null : document.Context.GetFontContainer(font)
        );
    }

    /// <summary>A font with object 5 as the glyph of all its codes.</summary>
    static string Type3(int codes, string widths, string resources) =>
        "<</Type/Font/Subtype/Type3/FontBBox[0 0 1 1]/FontMatrix[1 0 0 1 0 0]"
            + "/CharProcs<</.notdef 5 0 R>>/Encoding<</Type/Encoding/Differences[0/.notdef]>>"
            + $"/FirstChar 0/LastChar {codes - 1}/Widths[{widths}]/Resources<<{resources}>>>>";

    static string Form(string resources, string content) =>
        Stream($"/Type/XObject/Subtype/Form/BBox[0 0 9 9]/Resources<<{resources}>>", content);

    static string Image(string colorSpace) => Stream(
        $"/Type/XObject/Subtype/Image/Width 1/Height 1/BitsPerComponent 8/ColorSpace {colorSpace}",
        "abc"
    );

    static string Stream(string entries, string data) =>
        $"<<{entries}/Length {data.Length}>>\nstream\n{data}\nendstream";

    static byte[] Bytes(string text) => Encoding.Latin1.GetBytes(text);
}
