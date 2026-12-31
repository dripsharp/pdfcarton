using System.Text;
using DripSharp.PdfCarton.Preflight;
using DripSharp.PdfCarton.Preflight.Parser;
using Xunit;

namespace DripSharp.PdfCarton.Tests;

/// <summary>
/// The contents of a tiling pattern in the appearance of a form field are validated. The field has no
/// page, which ended the validation with "Page cannot be null".
/// </summary>
public sealed class PreflightPatternAppearanceTests : IDisposable {
    const string Pattern = "/PatternType 1/PaintType 1/TilingType 1/BBox[0 0 9 9]/XStep 9/YStep 9";
    const string Form = "/Type/XObject/Subtype/Form/BBox[0 0 9 9]";

    readonly DirectoryInfo folder = Directory.CreateTempSubdirectory("preflight-pattern-");

    public void Dispose() => folder.Delete(true);

    /// <summary>Where the pattern, object 8, is: the resources of the appearance, and object 9.</summary>
    public static TheoryData<string, string> Places => new() {
        { "/Pattern<</P 8 0 R>>", "null" },
        { "/XObject<</F 9 0 R>>", Stream($"{Form}/Resources<</Pattern<</P 8 0 R>>>>", "") },
        { "/Pattern<</Q 9 0 R>>", Stream($"{Pattern}/Resources<</Pattern<</P 8 0 R>>>>", "") },
    };

    [Theory]
    [MemberData(nameof(Places))]
    public void AFileWithAValidPatternIsValid(string resources, string other) {
        foreach (var isOnPage in new[] { false, true }) {
            var result = Validate(Conformant(resources, "1 0 0 rg 0 0 5 5 re f", other, isOnPage));

            Assert.Empty(Described(result));
            Assert.True(result.IsValid);
        }
    }

    [Theory]
    [MemberData(nameof(Places))]
    public void AnInvalidPatternIsReportedOnce(string resources, string other) {
        foreach (var isOnPage in new[] { false, true }) {
            var result = Validate(Conformant(resources, "0 0 0 1 k 0 0 5 5 re f", other, isOnPage));

            var error = Assert.Single(result.ErrorsList);
            Assert.Equal(PreflightConstants.ErrorGraphicInvalidColorSpaceCmyk, error.ErrorCode);
            Assert.Null(error.PageNumber);
            Assert.False(result.IsValid);
        }
    }

    [Theory]
    [InlineData(
        "0 0 0 1 k",
        PreflightConstants.ErrorGraphicInvalidColorSpaceCmyk,
        "The operator \"k\" can't be used without CMYK Color Profile"
    )]
    [InlineData(
        "wrong",
        PreflightConstants.ErrorSyntaxContentStreamUnsupportedOp,
        "The operator \"wrong\" isn't supported."
    )]
    [InlineData(
        "/Wrong ri",
        PreflightConstants.ErrorGraphicUnexpectedValueForKey,
        "for ri operand"
    )]
    [InlineData(
        "BT (a) Tj ET",
        PreflightConstants.ErrorFontsUnknownFontRef,
        "Text operator can't be processed without a Font"
    )]
    // This cannot be read at all, which the resources with the pattern report.
    [InlineData(
        "<00",
        PreflightConstants.ErrorGraphicInvalidPatternDefinition,
        "Unable to check the Pattern ContentStream"
    )]
    public void TheErrorIsThatOfAPatternOfThePage(string contents, string code, string message) {
        const string resources = "/Pattern<</P 8 0 R>>";

        var ofField = Assert.Single(Validate(Conformant(resources, contents)).ErrorsList);
        var ofPage =
            Assert.Single(Validate(Conformant("", contents, pageResources: resources)).ErrorsList);

        Assert.Equal(code, ofField.ErrorCode);
        Assert.Contains(message, ofField.Details);
        Assert.Equal(code, ofPage.ErrorCode);
        Assert.Equal(ofPage.Details, ofField.Details);
    }

    // The smallest file with it, which is not PDF/A for other reasons.
    [Theory]
    [InlineData("0 0 5 5 re n", false)]
    [InlineData("0 0 0 1 k", true)]
    public void AMinimalFileGivesAResult(string contents, bool isInvalid) {
        var pdf = HostileFileTests.Numbered([
            Bytes("<</Type/Catalog/Pages 2 0 R/AcroForm<</Fields[4 0 R]>>>>"),
            Bytes("<</Type/Pages/Kids[3 0 R]/Count 1>>"),
            Bytes("<</Type/Page/Parent 2 0 R/MediaBox[0 0 9 9]>>"),
            Bytes("<</Type/Annot/Subtype/Widget/FT/Tx/T(a)/Rect[0 0 9 9]/F 4/AP<</N 5 0 R>>>>"),
            Bytes(Stream($"{Form}/Resources<</Pattern<</P 6 0 R>>>>", "")),
            Bytes(Stream($"{Pattern}/Resources<<>>", contents)),
        ]);

        var errors = Validate(pdf).ErrorsList;

        Assert.DoesNotContain(
            errors,
            error => error.ErrorCode == PreflightConstants.ErrorUnknownError
        );
        Assert.Equal(
            isInvalid ? 1 : 0,
            errors.Count(error => error.ErrorCode == PreflightConstants.ErrorGraphicInvalidColorSpaceCmyk)
        );
    }

    static IEnumerable<string> Described(ValidationResult result) =>
        result.ErrorsList.Select(error => $"{error.ErrorCode} {error.Details}");

    ValidationResult Validate(byte[] pdf) {
        var file = new FileInfo(Path.Combine(folder.FullName, $"{Guid.NewGuid()}.pdf"));
        File.WriteAllBytes(file.FullName, pdf);
        return PreflightParser.Validate(file);
    }

    /// <summary>
    /// A PDF/A-1b file with an RGB profile and a text field, except for what is wrong in the contents
    /// of the pattern. The widget can also be an annotation of the page.
    /// </summary>
    static byte[] Conformant(
        string resources,
        string contents,
        string other = "null",
        bool isOnPage = false,
        string pageResources = ""
    ) {
        var profile = IccRenderFixtures.Signed(IccRenderFixtures.RgbGammaProfile());
        const string xmp = "<?xpacket begin=\"\" id=\"W5M0MpCehiHzreSzNTczkc9d\"?>"
            + "<x:xmpmeta xmlns:x=\"adobe:ns:meta/\">"
            + "<rdf:RDF xmlns:rdf=\"http://www.w3.org/1999/02/22-rdf-syntax-ns#\">"
            + "<rdf:Description rdf:about=\"\" xmlns:pdfaid=\"http://www.aiim.org/pdfa/ns/id/\">"
            + "<pdfaid:part>1</pdfaid:part><pdfaid:conformance>B</pdfaid:conformance>"
            + "</rdf:Description></rdf:RDF></x:xmpmeta><?xpacket end=\"w\"?>";
        string[] objects = [
            "<</Type/Catalog/Pages 2 0 R/Metadata 4 0 R/AcroForm<</Fields[6 0 R]>>"
                + "/OutputIntents[<</Type/OutputIntent/S/GTS_PDFA1/OutputConditionIdentifier(a)"
                + "/Info(a)/DestOutputProfile 5 0 R>>]>>",
            "<</Type/Pages/Kids[3 0 R]/Count 1>>",
            $"<</Type/Page/Parent 2 0 R/MediaBox[0 0 9 9]/Resources<<{pageResources}>>"
                + $"{(isOnPage ? "/Annots[6 0 R]" : "")}>>",
            Stream("/Type/Metadata/Subtype/XML", xmp),
            Stream("/N 3", Encoding.Latin1.GetString(profile)),
            "<</Type/Annot/Subtype/Widget/FT/Tx/T(a)/Rect[0 0 9 9]/F 4/AP<</N 7 0 R>>>>",
            Stream($"{Form}/Resources<<{resources}>>", ""),
            Stream($"{Pattern}/Resources<<>>", contents),
            other,
        ];
        var pdf = new StringBuilder("%PDF-1.4\n%\u00e2\u00e3\u00cf\u00d3\n");
        var table = new StringBuilder($"xref\n0 {objects.Length + 1}\n0000000000 65535 f \n");
        for (var i = 0; i < objects.Length; i++) {
            table.Append($"{pdf.Length:D10} 00000 n \n");
            pdf.Append($"{i + 1} 0 obj\n{objects[i]}\nendobj\n");
        }
        var start = pdf.Length;
        return Bytes(
            $"{pdf}{table}trailer\n<</Size {objects.Length + 1}/Root 1 0 R/ID[<01><01>]>>\n"
                + $"startxref\n{start}\n%%EOF\n"
        );
    }

    static string Stream(string entries, string data) =>
        $"<<{entries}/Length {data.Length}>>\nstream\n{data}\nendstream";

    static byte[] Bytes(string text) => Encoding.Latin1.GetBytes(text);
}
