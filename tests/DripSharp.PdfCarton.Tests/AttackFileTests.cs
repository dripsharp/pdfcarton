// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

using System.Buffers.Binary;
using System.IO.Compression;
using System.Text;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.Filters;
using DripSharp.PdfCarton.Fonts.Type1;
using DripSharp.PdfCarton.Imaging;
using DripSharp.PdfCarton.PdModel;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.PdfCarton.PdModel.Common.Function;
using DripSharp.PdfCarton.PdModel.Encryption;
using DripSharp.PdfCarton.PdModel.Font;
using DripSharp.PdfCarton.PdModel.Graphics.Image;
using DripSharp.PdfCarton.PdModel.Graphics.State;
using DripSharp.PdfCarton.Printing;
using DripSharp.PdfCarton.Rendering;
using DripSharp.PdfCarton.Text;
using SkiaSharp;
using Xunit;

namespace DripSharp.PdfCarton.Tests;

/// <summary>
/// Small PDFs that ask for gigabytes, rendered with the default settings.
/// SettingsTests covers the details of each limit.
/// </summary>
public sealed class AttackFileTests {
    const long Megabyte = 1 << 20;

    [Theory]
    [InlineData("image of 40000x40000 pixels")]
    [InlineData("image with 3 GB of data")]
    [InlineData("inline image with 3 GB of data")]
    [InlineData("inline image of 40000x40000 pixels")]
    [InlineData("contents of 3 GB")]
    [InlineData("contents that name one stream 500 times")]
    [InlineData("contents with 400 million q operators")]
    [InlineData("predictor with rows of 250 MB")]
    public void RenderingStaysWithinMemory(string attack) {
        var pdf = Build(attack);
        Assert.InRange(pdf.Length, 1, 5 * Megabyte);

        SKColor center = default;
        var peak = PeakMemory(() => center = Render(pdf));

        Assert.InRange(peak, 0, 1000 * Megabyte);
        // The image is left out and the rest of the page is drawn.
        if (attack.Contains("image")) {
            Assert.Equal(SKColors.Red, center);
        }
    }

    // With a copy of the clipping paths for each state, 20,000 states need more than 3 GB.
    [Theory]
    [InlineData("0 0 60 60 re W n q ")]
    [InlineData("q 0 0 60 60 re W n Q 0 0 60 60 re W n q ")]
    public void ClippingPathsOfNestedStatesStayWithinMemory(string level) {
        var contents =
            string.Concat(Enumerable.Repeat(level, 20_000)) + "1 0 0 rg 0 0 100 100 re f";
        var pdf = Pdf(
            "/MediaBox[0 0 100 100]",
            "4 0 R",
            Stream("/Filter/FlateDecode", Compressed(Bytes(contents)))
        );

        SKColor center = default;
        var peak = PeakMemory(() => center = Render(pdf));

        Assert.InRange(peak, 0, 200 * Megabyte);
        Assert.Equal(SKColors.Red, center);
    }

    [Fact]
    public void SavedStatesKeepTheirOwnClippingPaths() {
        var parent = new PDGraphicsState(new PDRectangle(0, 0, 100, 100));
        parent.IntersectClippingPath(new PDRectangle(0, 0, 80, 80).ToGeneralPath());
        var first = parent.Clone();
        first.IntersectClippingPath(new PDRectangle(0, 0, 50, 50).ToGeneralPath());
        var second = parent.Clone();
        second.IntersectClippingPath(new PDRectangle(20, 20, 80, 80).ToGeneralPath());

        Assert.Equal([100, 80, 50], first.CurrentClippingPaths.Select(path => path.Bounds.Right));
        Assert.Equal(new SKRect(0, 0, 50, 50), first.GetCurrentClippingPath().Bounds);
        Assert.Single(first.CurrentClippingPaths);
        Assert.Equal(new SKRect(20, 20, 80, 80), second.GetCurrentClippingPath().Bounds);
        Assert.Equal(2, parent.CurrentClippingPaths.Count);
        Assert.Equal(new SKRect(0, 0, 80, 80), parent.GetCurrentClippingPath().Bounds);
    }

    [Theory]
    // An edge below a pixel takes a whole one, so the cell is 200 million pixels wide.
    [InlineData("thin", 200_000_000, 0.000001)]
    [InlineData("thin", 0.000001, 200_000_000)]
    [InlineData("itself", 1_000_000, 1)]
    [InlineData("itself", 9_000_000, 1)]
    [InlineData("a chain", 9_000_000, 1)]
    public void TilingPatternCellsStayWithinMemory(string attack, double xStep, double yStep) {
        // The last pattern of the chain names one that is not there.
        var count = attack == "a chain" ? 100 : 1;
        var patterns = Enumerable
            .Range(0, count)
            .Select(i => TilingPattern(
                xStep,
                yStep,
                attack switch {
                    "thin" => "",
                    "itself" => "/Pattern<</P 5 0 R>>",
                    _ => i + 1 < count ? $"/Pattern<</P {i + 6} 0 R>>" : "",
                },
                attack == "thin" ? "0 0 1 1 re f" : "/Pattern cs /P scn 0 0 1 1 re f"
            ));
        var pdf = TiledPage([.. patterns]);
        Assert.InRange(pdf.Length, 1, 50_000);

        SKBitmap? rendered = null;
        var peak = PeakMemory(() => rendered = RenderPage(pdf));

        using var page = rendered!;
        Assert.InRange(peak, 0, 500 * Megabyte);
        // The rest of the page is drawn, and nothing where only the pattern was.
        Assert.Equal(SKColors.Red, page.GetPixel(50, 50));
        Assert.Equal(SKColors.White, page.GetPixel(10, 10));
    }

    // P is a pattern whose cell is too large. Each page must look like the one without it.
    [Theory]
    [InlineData("/P scn 0 0 100 100 re f", "")]
    [InlineData("/P SCN 10 w 5 5 90 90 re S", "")]
    [InlineData("/P scn 0 1 0 RG 10 w 5 5 90 90 re B", "0 1 0 RG 10 w 5 5 90 90 re S")]
    [InlineData("/P SCN 0 1 0 rg 10 w 5 5 90 90 re B", "0 1 0 rg 5 5 90 90 re f")]
    // Text moves on by the width of what is left out.
    [InlineData(
        "BT /F 40 Tf 0 50 Td /P scn (AB) Tj 0 1 0 rg (C) Tj ET",
        "BT /F 40 Tf 0 50 Td 3 Tr (AB) Tj 0 Tr 0 1 0 rg (C) Tj ET"
    )]
    [InlineData(
        "BT /F 40 Tf 0 50 Td /P scn 0 1 0 RG 2 Tr (AB) Tj ET",
        "BT /F 40 Tf 0 50 Td 0 1 0 RG 1 Tr (AB) Tj ET"
    )]
    [InlineData(
        "BT /F 90 Tf 0 10 Td /P scn 4 Tr (AB) Tj ET",
        "BT /F 90 Tf 0 10 Td 7 Tr (AB) Tj ET"
    )]
    [InlineData("/P scn q 90 0 0 90 0 0 cm BI /W 1 /H 1 /BPC 1 /IM true ID \0 EI Q", "")]
    public void OnlyATilingPatternThatIsTooLargeIsLeftOut(string contents, string without) {
        using var page = RenderPage(Page(contents));
        using var expected = RenderPage(Page(without));

        Assert.Equal(expected.Pixels, page.Pixels);

        static byte[] Page(string contents) => Pdf(
            "/MediaBox[0 0 100 100]/Resources<</Pattern<</P 5 0 R>>/Font<</F<</Type/Font/Subtype/Type1/BaseFont/Courier>>>>>>",
            "4 0 R",
            Stream(
                "",
                Bytes($"/Pattern cs /Pattern CS {contents} 1 0 0 rg 1 0 0 RG 40 0 60 60 re f")
            ),
            TilingPattern(200_000_000, 0.000001, "", "0 0 1 1 re f")
        );
    }

    // The contents of the soft mask are over the decode limit, which shows once the path is there.
    [Theory]
    [InlineData("0 0 100 100 re f")]
    [InlineData("10 w 5 5 90 90 re S")]
    public void APathWhosePaintIsRefusedIsNotPaintedLater(string paint) {
        var pdf = Pdf(
            "/MediaBox[0 0 100 100]/Resources<</ExtGState<</G<</SMask<</S/Alpha/G 5 0 R>>>>>>>>",
            "4 0 R",
            Stream("", Bytes($"q /G gs {paint} Q 1 0 0 rg 40 0 60 60 re f")),
            Stream(
                "/Type/XObject/Subtype/Form/BBox[0 0 100 100]/Group<</S/Transparency/CS/DeviceRGB>>/Filter/FlateDecode",
                Deflated(" ", 3000)
            )
        );

        using var page = RenderPage(pdf);

        Assert.Equal(SKColors.Red, page.GetPixel(50, 50));
        Assert.Equal(SKColors.White, page.GetPixel(10, 10));
        Assert.Equal(SKColors.White, page.GetPixel(5, 50));
    }

    // As in Java: only the area of a cell is limited, so one edge may be long.
    [Fact]
    public void ALongTilingPatternCellIsDrawn() {
        var pattern = TilingPattern(100_000, 10, "", "0 0 1 rg 0 0 100000 10 re f");

        Assert.Equal(SKColors.Blue, Render(TiledPage(pattern), 10, 10));
    }

    [Fact]
    public void TilingPatternsInsideEachOtherAreDrawn() {
        var pdf = TiledPage(
            TilingPattern(10, 10, "/Pattern<</P 6 0 R>>", "/Pattern cs /P scn 0 0 10 10 re f"),
            TilingPattern(10, 10, "/Pattern<</P 7 0 R>>", "/Pattern cs /P scn 0 0 10 10 re f"),
            TilingPattern(10, 10, "", "0 0 1 rg 0 0 10 10 re f")
        );

        Assert.Equal(SKColors.Blue, Render(pdf, 10, 10));
    }

    /// <summary>A page filled with the first pattern, and then a red square over its center.</summary>
    static byte[] TiledPage(params byte[][] patterns) => Pdf(
        "/MediaBox[0 0 100 100]/Resources<</Pattern<</P 5 0 R>>>>",
        "4 0 R",
        [
            Stream("", Bytes("/Pattern cs /P scn 0 0 100 100 re f 1 0 0 rg 40 0 60 60 re f")),
            .. patterns,
        ]
    );

    static byte[] TilingPattern(double xStep, double yStep, string resources, string contents) =>
        Stream(
            FormattableString.Invariant(
                $"/PatternType 1/PaintType 1/TilingType 1/BBox[0 0 {Math.Max(10, xStep):F0} {Math.Max(10, yStep):F0}]/XStep {xStep:F6}/YStep {yStep:F6}/Resources<<{resources}>>"
            ),
            Bytes(contents)
        );

    // The operand stack of a calculator function holds 100 values, as the PDF specification says.
    [Theory]
    [InlineData("copy", "holds more than 100 values")]
    [InlineData("dup", "holds more than 100 values")]
    [InlineData("push", "holds more than 100 values")]
    [InlineData("2147483647 copy", "needs 2147483647 values")]
    [InlineData("2147483647 index", "needs 2147483648 values")]
    [InlineData("-2147483648 index", "rangecheck")]
    [InlineData("2147483647 1 roll", "needs 2147483647 values")]
    [InlineData("1 -2147483648 roll", "needs 2147483648 values")]
    [InlineData("-2147483648 1 roll", "rangecheck")]
    [InlineData("pop pop pop", "needs 1 values")]
    [InlineData("pop", "returned 0 values")]
    public void OnlyThePaintOfAFunctionThatMisusesItsStackIsLeftOut(string attack, string error) {
        var program = attack switch {
            "copy" => "1 " + string.Concat(Enumerable.Range(0, 30).Select(k => $"{1 << k} copy ")),
            "dup" => string.Concat(Enumerable.Repeat("dup ", 100_000)),
            "push" => string.Concat(Enumerable.Repeat("1 ", 100_000)),
            _ => attack,
        };
        var pdf = TintedPage(program, "/C cs 0.5 scn 0 0 100 100 re f");
        Assert.InRange(pdf.Length, 1, Megabyte);
        var messages = new SettingsTests.Messages();
        PdfCartonSettings.LoggerFactory = messages;
        try {
            SKBitmap? rendered = null;
            var peak = PeakMemory(() => rendered = RenderPage(pdf));

            using var page = rendered!;
            Assert.InRange(peak, 0, 100 * Megabyte);
            Assert.Equal(SKColors.Red, page.GetPixel(50, 50));
            Assert.Equal(SKColors.White, page.GetPixel(10, 10));
            Assert.Contains(messages.All, message => message.Contains(error));
        } finally {
            PdfCartonSettings.LoggerFactory = null;
        }
        Assert.Contains(error, Assert.ThrowsAny<IOException>(() => Evaluate(program)).Message);
    }

    [Theory]
    [InlineData(99, "dup")]
    [InlineData(50, "50 copy")]
    [InlineData(99, "98 index")]
    [InlineData(99, "pop 98 1 roll 1")]
    public void ACalculatorFunctionCanFillItsStack(int values, string last) {
        // The input is the first value.
        var program = string.Concat(Enumerable.Repeat("1 ", values - 1)) + last;

        Assert.Equal([1], Evaluate(program));
        Assert.ThrowsAny<IOException>(() => Evaluate(program + " 1 1"));
    }

    // C is a color whose function fails. Each page must look like the one without it.
    [Theory]
    [InlineData("/C CS 0.5 SCN 10 w 5 5 90 90 re S", "")]
    [InlineData("/C cs 0.5 scn 0 1 0 RG 10 w 5 5 90 90 re B", "0 1 0 RG 10 w 5 5 90 90 re S")]
    [InlineData("/C CS 0.5 SCN 0 1 0 rg 10 w 5 5 90 90 re B", "0 1 0 rg 5 5 90 90 re f")]
    // Text moves on by the width of what is left out.
    [InlineData(
        "BT /F 40 Tf 0 50 Td /C cs 0.5 scn (AB) Tj 0 1 0 rg (C) Tj ET",
        "BT /F 40 Tf 0 50 Td 3 Tr (AB) Tj 0 Tr 0 1 0 rg (C) Tj ET"
    )]
    [InlineData("/C cs 0.5 scn q 90 0 0 90 0 0 cm BI /W 1 /H 1 /BPC 1 /IM true ID \0 EI Q", "")]
    [InlineData("/S sh", "")]
    [InlineData("/Pattern cs /P scn 0 0 100 100 re f", "")]
    // The background of a soft mask: it is black, and so nothing shows through the mask.
    [InlineData("q /B gs 0 0 100 100 re f Q /X Do", "/X Do")]
    // The image is left out, and the next one is still drawn smoothly.
    [InlineData(
        "q /T gs 90 0 0 90 0 0 cm /I Do Q /X Do 30 0 0 30 0 0 cm /J Do",
        "/X Do 30 0 0 30 0 0 cm /J Do"
    )]
    public void AFunctionThatFailsLeavesTheRestOfThePageAlone(string contents, string without) {
        foreach (var program in (string[])
            ["1 1 copy 2 copy 4 copy 8 copy 16 copy 32 copy 64 copy", "pop pop"]
        ) {
            using var page = RenderPage(TintedPage(program, contents));
            using var expected = RenderPage(TintedPage(program, without));

            Assert.Equal(expected.Pixels, page.Pixels);
        }
    }

    /// <summary>The color space C has the function as its tint transform. A red square comes last.</summary>
    static byte[] TintedPage(string program, string contents) => Pdf(
        "/MediaBox[0 0 100 100]/Resources<</ColorSpace<</C[/Separation/X/DeviceGray 5 0 R]>>"
            + "/Font<</F<</Type/Font/Subtype/Type1/BaseFont/Courier>>>>"
            + "/Shading<</S 6 0 R>>/Pattern<</P<</PatternType 2/Shading 6 0 R>>>>"
            + "/ExtGState<</T<</TR 5 0 R>>/B<</SMask<</S/Luminosity/G 7 0 R/BC[0.5]>>>>>>"
            + "/XObject<</X 8 0 R/I 9 0 R/J 10 0 R>>>>",
        "4 0 R",
        Stream("", Bytes($"{contents} 1 0 0 rg 40 0 60 60 re f")),
        CalculatorFunction(program),
        Bytes("<</ShadingType 2/ColorSpace/DeviceGray/Coords[0 0 100 0]/Extend[true true]/Function 5 0 R>>"),
        Stream(
            "/Type/XObject/Subtype/Form/BBox[0 0 100 100]/Group<</S/Transparency/CS[/Separation/X/DeviceGray 5 0 R]>>",
            []
        ),
        Stream(
            "/Type/XObject/Subtype/Form/BBox[5 5 35 35]/Group<</S/Transparency/CS/DeviceRGB>>",
            Bytes("0 0 1 rg 0 0 50 50 re f")
        ),
        Stream(
            "/Type/XObject/Subtype/Image/Width 1/Height 1/ColorSpace/DeviceGray/BitsPerComponent 8",
            [128]
        ),
        // Not scaled up, so it does not choose how it is drawn itself.
        Stream(
            "/Type/XObject/Subtype/Image/Width 40/Height 40/ColorSpace/DeviceGray/BitsPerComponent 8",
            [.. Enumerable.Range(0, 1600).Select(i => (byte)(i * 37))]
        )
    );

    static byte[] CalculatorFunction(string program) =>
        Stream("/FunctionType 4/Domain[0 1]/Range[0 1]", Bytes($"{{ {program} }}"));

    static float[] Evaluate(string program) {
        using var document = Loader.LoadPDF(Pdf("", "null", CalculatorFunction(program)));
        var function = document.Document.GetObjectFromPool(new COSObjectKey(4, 0));
        return PDFunction.Create(function).Eval([1]);
    }

    // A seac adds two other glyphs of the font to a glyph.
    [Theory]
    [InlineData("itself 22 times", false)]
    [InlineData("itself 22 times", true)]
    [InlineData("the next glyph twice", false)]
    [InlineData("the next glyph twice", true)]
    [InlineData("a glyph that adds the first", false)]
    [InlineData("a glyph that adds the first", true)]
    public void GlyphsMadeOfOthersStayWithinMemory(string adds, bool cff) {
        var pdf = SeacPdf(
            cff,
            adds switch {
                "itself 22 times" => [string.Concat(Enumerable.Repeat("AA", 22))],
                "the next glyph twice" => [
                    .. Enumerable.Range('B', 22).Select(next => new string((char)next, 2)),
                    "",
                ],
                _ => ["BB", "AA"],
            }
        );
        var messages = new SettingsTests.Messages();
        PdfCartonSettings.LoggerFactory = messages;
        try {
            SKColor center = default;
            var peak = PeakMemory(() => {
                center = Render(pdf);
                using var document = Loader.LoadPDF(pdf);
                Assert.Equal("A", new PDFTextStripper().GetText(document).Trim());
            });

            Assert.InRange(peak, 0, 100 * Megabyte);
            // The glyph keeps its own outline.
            Assert.Equal(SKColors.Black, center);
            Assert.Contains(messages.All, message => message.Contains("Damaged glyph"));
        } finally {
            PdfCartonSettings.LoggerFactory = null;
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void GlyphsMadeOfTwoOthersAreDrawn(bool cff) {
        var messages = new SettingsTests.Messages();
        PdfCartonSettings.LoggerFactory = messages;
        try {
            using var document = Loader.LoadPDF(SeacPdf(cff, "BC", "", ""));
            var resources = document.GetPage(0).Resources;
            var font = (PDSimpleFont)resources.GetFont(COSName.GetPDFName("F"));
            Assert.Equal(3 * font.GetPath("B").SegmentCount, font.GetPath("A").SegmentCount);
            Assert.DoesNotContain(messages.All, message => message.Contains("glyph"));
        } finally {
            PdfCartonSettings.LoggerFactory = null;
        }
    }

    // Each stream holds all of the later ones, or ends where all the others end. They
    // decrypt to more than 600 MB together, all of which was kept.
    [Theory]
    [InlineData(128, false, "table", 60)]
    [InlineData(128, false, "no table", 60)]
    [InlineData(128, false, "shared end", 60)]
    [InlineData(256, true, "table", 60)]
    // Reading them all is cut off at MaxDecodedStreamBytes.
    [InlineData(128, false, "contents", 250)]
    public void EncryptedStreamsInsideEachOtherStayWithinMemory(
        int bits,
        bool aes,
        string layout,
        int megabytes
    ) {
        var pdf = EncryptedStreamsInsideEachOther(4000, bits, aes, layout);
        Assert.InRange(pdf.Length, 1, Megabyte);

        var pages = 0;
        var peak = PeakMemory(() => {
            using var document = Loader.LoadPDF(pdf);
            Assert.True(document.IsEncrypted);
            foreach (var page in document.Pages) {
                pages++;
            }
            new PDFTextStripper().GetText(document);
        });

        Assert.Equal(layout == "contents" ? 1 : 4000, pages);
        Assert.InRange(peak, 0, megabytes * Megabyte);
    }

    static byte[] EncryptedStreamsInsideEachOther(int count, int bits, bool aes, string layout) {
        var (encrypt, id) = Encryption(bits, aes);
        var pdf = new StringBuilder("%PDF-1.7\n");
        var offsets = new List<int>();
        void Add(string body) {
            offsets.Add(pdf.Length);
            pdf.Append($"{offsets.Count} 0 obj\n{body}\nendobj\n");
        }

        const int first = 6;
        var all = string.Concat(Enumerable.Range(first, count).Select(number => $"{number} 0 R "));
        Add("<</Type/Catalog/Pages 2 0 R>>");
        Add(
            layout == "contents"
                ? "<</Type/Pages/Count 1/Kids[4 0 R]>>"
                : $"<</Type/Pages/Count {count}/Kids[{all}]>>"
        );
        Add(encrypt);
        Add($"<</Type/Page/Parent 2 0 R/MediaBox[0 0 100 100]/Contents[{all}]>>");
        // Without a table, only a trailer with this is used, and so its /Encrypt.
        Add("<</Producer(x)/Creator(y)/Title(t)/CreationDate(D:20200101000000Z)>>");

        const string tail = "\nendstream\nendobj\n";
        string Header(int index, int length) =>
            $"{first + index} 0 obj\n<</Type/Page/Parent 2 0 R/Length {length:D10}>>stream\n";
        var end = pdf.Length + Enumerable.Range(0, count).Sum(index => Header(index, 0).Length) + 1;
        for (int i = 0; i < count; i++) {
            offsets.Add(pdf.Length);
            var start = pdf.Length + Header(i, 0).Length;
            var tails = layout == "shared end" ? 0 : count - 1 - i;
            pdf.Append(Header(i, end + tails * tail.Length - start));
        }
        pdf.Append('x');
        for (int i = 0; i < (layout == "shared end" ? 1 : count); i++) {
            pdf.Append(tail);
        }

        var table = pdf.Length;
        if (layout == "no table") {
            table = 0;
        } else {
            pdf.Append($"xref\n0 {offsets.Count + 1}\n0000000000 65535 f \n");
            offsets.ForEach(offset => pdf.Append($"{offset:D10} 00000 n \n"));
        }
        pdf.Append($"trailer\n<</Size {offsets.Count + 1}/Root 1 0 R/Info 5 0 R/Encrypt 3 0 R/ID[{id}{id}]>>\n");
        pdf.Append($"startxref\n{table}\n%%EOF");
        return Bytes(pdf.ToString());
    }

    /// <summary>An encryption dictionary without a user password, and the ID it is for.</summary>
    static (string Dictionary, string Id) Encryption(int bits, bool aes) {
        using var document = new PDDocument();
        document.AddPage(new PDPage());
        // The same RC4 key each time. Streams that decrypt to other bytes can hold operators.
        var fixedId = new COSArray();
        fixedId.Add(new COSString(new byte[16]));
        fixedId.Add(new COSString(new byte[16]));
        document.Document.DocumentID = fixedId;
        document.Protect(new StandardProtectionPolicy("owner", "", new AccessPermission()) {
            EncryptionKeyLength = bits,
            IsPreferAES = aes,
        });
        using var saved = new MemoryStream();
        document.Save(saved);
        using var encrypted = Loader.LoadPDF(saved.ToArray());
        var dictionary = encrypted.Encryption.COSObject;
        string Hex(string key) =>
            dictionary.GetDictionaryObject(COSName.GetPDFName(key)) is COSString value
                ? $"/{key}<{Convert.ToHexString(value.GetBytes())}>"
                : "";
        string Number(string key) => $"/{key} {dictionary.GetInt(COSName.GetPDFName(key))}";
        var id = (COSString)encrypted.Document.DocumentID.GetObject(0);
        return (
            "<</Filter/Standard"
                + string.Concat(new[] { "V", "R", "P", "Length" }.Select(Number))
                + string.Concat(new[] { "O", "U", "OE", "UE", "Perms" }.Select(Hex))
                + (aes
                        ? $"/StmF/StdCF/StrF/StdCF/CF<</StdCF<</AuthEvent/DocOpen/CFM/AESV3/Length 32>>>>"
                        : ""
                )
                + ">>",
            $"<{Convert.ToHexString(id.GetBytes())}>"
        );
    }

    [Fact]
    public void AHugePageIsRefusedBeforeItIsAllocated() {
        var pdf = Pdf("/MediaBox[0 0 20000 20000]", "4 0 R", Stream("", []));

        var peak = PeakMemory(() => Assert.ThrowsAny<IOException>(() => Render(pdf)));

        Assert.InRange(peak, 0, 500 * Megabyte);
    }

    // At 72 dpi the page takes about 1 GB, and at 300 dpi more than an array can hold.
    [Theory]
    [InlineData(72)]
    [InlineData(300)]
    [InlineData(PDFPrintable.RasterizeDpiAuto)]
    public void PrintingAHugePageIsRefusedBeforeItIsAllocated(float dpi) {
        using var document =
            Loader.LoadPDF(Pdf("/MediaBox[0 0 14400 14400]", "4 0 R", Stream("", [])));
        var paper = DrawingHelpers.CreateBitmap(100, 100, DrawingHelpers.TYPE_INT_ARGB);
        using var graphics = DrawingHelpers.CreateGraphics(paper);
        var pages = new PDFPageable(document, Orientation.Auto, false, dpi);

        foreach (var (printable, format) in new (IPrintable, PageFormat)[] {
            (new PDFPrintable(document, Scaling.ShrinkToFit, false, dpi), new PageFormat()),
            (pages.GetPrintable(0), pages.GetPageFormat(0)),
        }) {
            IOException? error = null;
            var peak = PeakMemory(() =>
                error = Assert.ThrowsAny<IOException>(() => printable.Print(graphics, format, 0))
            );

            Assert.Contains("PdfCartonSettings.MaxPagePixels", error!.Message);
            Assert.InRange(peak, 0, 100 * Megabyte);
        }
    }

    // Every object in the table took about 300 bytes. The page is still found without the table.
    [Theory]
    [InlineData("1 0 0", 1)]
    [InlineData("1 1 0", 1)]
    [InlineData("0 1 0", 1)]
    [InlineData("1 1 0", 20)]
    public void ACrossReferenceStreamListsNoMoreObjectsThanTheFileCanHold(
        string widths,
        int streams
    ) {
        const int count = 1_000_000;
        // Room for 200,000 objects: enough for each of the 20 streams, but not for all of them.
        var padding = streams == 1 ? 0 : 400_000;
        var entries = widths.Split(' ').Sum(int.Parse) * count / streams;
        byte[] rows;
        using (var data = new MemoryStream()) {
            using (var zlib = new ZLibStream(data, CompressionLevel.SmallestSize, leaveOpen: true))
                zlib.Write(Enumerable.Repeat((byte)1, entries).ToArray());
            rows = data.ToArray();
        }
        using var pdf = new MemoryStream();
        pdf.Write(Pdf("/MediaBox[0 0 9 9]", "4 0 R", Stream("", new byte[padding])));
        long previous = 0;
        for (var i = 0; i < streams; i++) {
            var start = pdf.Position + 1;
            pdf.Write([
                .. Bytes($"\n{5 + i} 0 obj\n"),
                .. Stream(
                    $"/Type/XRef/Size {count + 10}/Index[10 {count / streams}]/W[{widths}]/Root 1 0 R"
                        + (previous == 0 ? "" : $"/Prev {previous}")
                        + "/Filter/FlateDecode",
                    rows
                ),
                .. Bytes("\nendobj\n"),
            ]);
            previous = start;
        }
        pdf.Write(Bytes($"startxref\n{previous}\n%%EOF"));
        Assert.InRange(pdf.Length, 1, padding + 20_000);

        var pages = 0;
        var peak = PeakMemory(() => {
            using var document = Loader.LoadPDF(pdf.ToArray());
            pages = document.NumberOfPages;
        });

        Assert.Equal(1, pages);
        Assert.InRange(peak, 0, 100 * Megabyte);
    }

    // The decoder keeps specifications for each tile and component that the header names,
    // which took 1.1 GB for the first of these.
    [Theory]
    [InlineData(255, 257, 0, 1024, "component count 1024")]
    [InlineData(255, 257, 0, 16384, "component count 16384")]
    [InlineData(255, 257, 0, 17, "component count 17")]
    [InlineData(255, 257, 0, 16, "65535 tiles")]
    [InlineData(255, 257, 0, 1, "65535 tiles")]
    [InlineData(4097, 1, 0, 1, "4097 tiles")]
    [InlineData(40000, 40000, 0, 1, "40000x40000 pixels")]
    // The number of tiles does not fit in 32 bits: it was read as 0.
    [InlineData(65536, 65536, 65535, 1, "4294967296 tiles")]
    // The tiles start outside the image. Their number is negative, and was read as 65535.
    [InlineData(1, 193, 0, 16, "tiles start at 22253378,0", 22253378)]
    [InlineData(193, 1, 0, 16, "tiles start at 0,22253378", 0, 22253378)]
    [InlineData(1, 1, 0, 1, "tiles start at 1,0", 1)]
    [InlineData(1, 1, 0, 1, "tiles start at 3,3", 3, 3)]
    public void Jpeg2000HeadersAreRefusedBeforeTheirTilesAreAllocated(
        int width,
        int height,
        int offset,
        int components,
        string message,
        int tileX = 0,
        int tileY = 0
    ) {
        var data = Jpeg2000Header(width, height, offset, components, tileX, tileY);
        var pdf = Pdf(
            "/MediaBox[0 0 100 100]/Resources<</XObject<</I 5 0 R>>>>",
            "4 0 R",
            Stream("", Bytes("q 100 0 0 100 0 0 cm /I Do Q 1 0 0 rg 0 0 100 100 re f")),
            Stream("/Subtype/Image/Width 255/Height 257/Filter/JPXDecode", data)
        );

        var allocated = Allocated(() => {
            foreach (var read in (Action[])
                [() => ImageCodecs.Decode("JPX", data), () => ImageCodecs.ReadSize("JPX", data)]
            ) {
                Assert.Contains(message, Assert.ThrowsAny<IOException>(read).Message);
            }
            using var document = Loader.LoadPDF(pdf);
            var image = document.GetPage(0).Resources.GetXObject(COSName.GetPDFName("I"));
            Assert.ThrowsAny<IOException>(() => image.COSObject.CreateInputStream());
        });

        Assert.InRange(allocated, 0, 4 * Megabyte);
        // The image is left out and the rest of the page is drawn.
        Assert.Equal(SKColors.Red, Render(pdf));
    }

    // Many tiles are fine in a file that has them, and some may be missing from any file.
    [Fact]
    public void Jpeg2000ImagesWithManyTilesAreRead() {
        var data = Jpeg2000(65, 64, tileSize: 1);
        Assert.Equal(65, ImageCodecs.Decode("JPX", data).Width);

        data = Jpeg2000(64, 64, tileSize: 1);
        Assert.Equal(64, ImageCodecs.Decode("JPX", data[..(data.Length / 2)]).Width);
    }

    // Skia decodes all of these, and finds the format from the data.
    [Theory]
    [InlineData("PNG")]
    [InlineData("WebP")]
    [InlineData("GIF")]
    [InlineData("BMP")]
    [InlineData("ICO")]
    public void DctDecodeReadsOnlyJpegs(string format) {
        // The pixels are the bytes of a content stream that paints the page blue.
        var pixels = Bytes("0 0 1 rg 0 0 100 100 re f  ");
        var data = NotAJpeg(format, pixels);
        using (var codec = SKCodec.Create(new MemoryStream(data))) {
            Assert.Equal(format, codec.EncodedFormat.ToString(), ignoreCase: true);
        }
        const string red = "1 0 0 rg 0 0 100 100 re f ";
        const string message = "does not start as a JPEG";

        // As an image, it is left out and the rest of the page is drawn.
        var image = Pdf(
            "/MediaBox[0 0 100 100]/Resources<</XObject<</I 5 0 R>>>>",
            "4 0 R",
            Stream("", Bytes(red + "q 100 0 0 100 0 0 cm /I Do Q 0 1 0 rg 0 0 10 10 re f")),
            Stream(
                "/Subtype/Image/Width 9/Height 1/ColorSpace/DeviceRGB/BitsPerComponent 8"
                    + "/Filter/DCTDecode",
                data
            )
        );
        using (var document = Loader.LoadPDF(image)) {
            var stream =
                document.GetPage(0).Resources.GetXObject(COSName.GetPDFName("I")).COSObject;
            var error = Assert.ThrowsAny<IOException>(() => stream.CreateInputStream());
            Assert.Contains(message, error.Message);
        }
        Assert.Equal(SKColors.Red, Render(image));
        Assert.Equal(new SKColor(0, 255, 0), Render(image, 5, 95));

        // As a content stream, it is skipped.
        var contents = Pdf(
            "/MediaBox[0 0 100 100]",
            "[4 0 R 5 0 R]",
            Stream("", Bytes(red)),
            Stream("/Filter/DCTDecode", data)
        );
        Assert.Equal(SKColors.Red, Render(contents));

        // As an inline image, it ends the page, as other damaged inline images do.
        var inline = Pdf(
            "/MediaBox[0 0 100 100]",
            "4 0 R",
            Stream("", [.. Bytes("BI/W 9/H 1/CS/RGB/BPC 8/F/DCT ID "), .. data, .. Bytes("\nEI\n")])
        );
        Assert.Contains(message, Assert.ThrowsAny<IOException>(() => Render(inline)).Message);

        using var target = new PDDocument();
        Assert.ThrowsAny<IOException>(() => JPEGFactory.CreateFromByteArray(target, data));
    }

    /// <summary>An image with one row of these RGB pixels, at most 14 of them.</summary>
    static byte[] NotAJpeg(string format, byte[] pixels) {
        var width = pixels.Length / 3;
        switch (format) {
            case "PNG" or "WebP": {
                using var bitmap = new SKBitmap(
                    new SKImageInfo(width, 1, SKColorType.Bgra8888, SKAlphaType.Opaque)
                );
                for (var x = 0; x < width; x++) {
                    var color = new SKColor(pixels[3 * x], pixels[3 * x + 1], pixels[3 * x + 2]);
                    bitmap.SetPixel(x, 0, color);
                }
                using var pixmap = bitmap.PeekPixels();
                using var encoded = format == "PNG"
                    ? pixmap.Encode(SKPngEncoderOptions.Default)
                    : pixmap.Encode(
                        new SKWebpEncoderOptions(SKWebpEncoderCompression.Lossless, 100)
                    );
                return encoded!.ToArray();
            }
            case "GIF": {
                // A palette of 16 colors, and a color of its own for each pixel.
                var codes = new[] { 16 }.Concat(Enumerable.Range(0, width)).Append(17);
                var packed = new byte[(5 * (width + 2) + 7) / 8];
                var bit = 0;
                foreach (var code in codes) {
                    for (var i = 0; i < 5; i++, bit++) {
                        packed[bit / 8] |= (byte)((code >> i & 1) << bit % 8);
                    }
                }
                return [
                    .. Bytes("GIF89a"),
                    .. Convert.FromHexString($"{width:x2}000100b30000"),
                    .. pixels,
                    .. new byte[48 - pixels.Length],
                    .. Convert.FromHexString($"2c00000000{width:x2}0001000004{packed.Length:x2}"),
                    .. packed,
                    0,
                    (byte)';',
                ];
            }
            case "BMP": {
                var row = new byte[(pixels.Length + 3) / 4 * 4];
                for (var i = 0; i < pixels.Length; i++) {
                    row[i] = pixels[i / 3 * 3 + 2 - i % 3];
                }
                return [
                    .. Bytes("BM"),
                    .. LittleEndian32(54 + row.Length, 0, 54),
                    .. LittleEndian32(40, width, 1, 24 << 16 | 1, 0, row.Length, 0, 0, 0, 0),
                    .. row,
                ];
            }
            default: {
                var png = NotAJpeg("PNG", pixels);
                return [
                    .. Convert.FromHexString($"000001000100{width:x2}01000001002000"),
                    .. LittleEndian32(png.Length, 22),
                    .. png,
                ];
            }
        }
    }

    static byte[] LittleEndian32(params int[] values) => [
        .. values.SelectMany(value => BigEndian32(value).Reverse()),
    ];

    static byte[] Jpeg2000(int width, int height, int tileSize) {
        var parameters = new CoreJ2K.j2k.util.ParameterList(
            CoreJ2K.J2kImage.GetDefaultEncoderParameterList()
        ) {
            ["tiles"] = $"{tileSize} {tileSize}",
            ["file_format"] = "off",
        };
        var source = new CoreJ2K.Util.InterleavedImageSource(
            width,
            height,
            1,
            8,
            [false],
            [new int[width * height]]
        );
        return CoreJ2K.J2kImage.ToBytes(source, null, parameters);
    }

    /// <summary>A codestream that ends after its header, for an image in tiles of one pixel.</summary>
    static byte[] Jpeg2000Header(
        int width,
        int height,
        int offset,
        int components,
        int tileX,
        int tileY
    ) {
        using var data = new MemoryStream();
        Write16(0xff4f); // SOC
        Write16(0xff51); // SIZ
        Write16(38 + 3 * components);
        Write16(0);
        foreach (var number in (int[])[width, height, offset, offset, 1, 1, tileX, tileY]) {
            Write16(number >> 16);
            Write16(number);
        }
        Write16(components);
        for (var i = 0; i < components; i++) {
            data.Write([7, 1, 1]);
        }
        foreach (var number in (int[])[0xff90, 10, 0, 0, 0, 1]) { // SOT
            Write16(number);
        }
        return data.ToArray();

        void Write16(int value) {
            Span<byte> bytes = stackalloc byte[2];
            BinaryPrimitives.WriteUInt16BigEndian(bytes, (ushort)value);
            data.Write(bytes);
        }
    }

    // The numbers are low enough that a failure does not use up the memory of the computer.
    [Theory]
    [InlineData("/Subrs 20000000 array\n", 1, true)]
    [InlineData("/Subrs 20000000 array\nND\n", 1, false)]
    [InlineData("/Subrs 40000 array\nND\n", 2000, false)]
    public void Type1SubroutinesAreNotAllocatedBeforeTheyAreRead(
        string subroutines,
        int times,
        bool damaged
    ) {
        var (clear, encrypted) = Type1(Bytes(string.Concat(Enumerable.Repeat(subroutines, times))));
        var pdf = Type1Page(clear, encrypted);

        var allocated = Allocated(() => {
            if (damaged) {
                Assert.ThrowsAny<IOException>(() => Type1Font.CreateWithSegments(clear, encrypted));
            } else {
                var font = Type1Font.CreateWithSegments(clear, encrypted);
                Assert.InRange(font.SubrsArray.Count, 0, 65536);
                Assert.False(font.GetPath("A").IsEmpty);
            }
        });
        Assert.InRange(allocated, 0, 8 * Megabyte);

        // The first time also looks for the fonts of the computer.
        Assert.Equal("A", Text(pdf));
        Assert.InRange(Allocated(() => Text(pdf)), 0, 16 * Megabyte);
        Render(pdf);
    }

    // /lenIV is the number of random bytes before each charstring, and -1 is for charstrings that are not encrypted.
    // -20000000 is low enough that a failure does not use up the memory of the computer.
    [Theory]
    [InlineData(int.MinValue)]
    [InlineData(-20000000)]
    [InlineData(-2)]
    [InlineData(2000000000)]
    public void AType1FontWithAnImpossibleLenIVIsDamaged(int lenIV) {
        var entries = $"/lenIV {lenIV} def\n/Subrs 1 array\ndup 0 5 RD 12345 NP\nND\n";
        var (clear, encrypted) = Type1(Bytes(entries));
        var pdf = Type1Page(clear, encrypted);

        var allocated = Allocated(() => {
            Assert.Throws<DamagedFontException>(() =>
                Type1Font.CreateWithSegments(clear, encrypted)
            );
        });
        Assert.InRange(allocated, 0, Megabyte);

        // The page is read and drawn with another font.
        var messages = new SettingsTests.Messages();
        PdfCartonSettings.LoggerFactory = messages;
        try {
            Assert.Equal("A", Text(pdf));
            Assert.Contains(
                messages.All,
                message => message.Contains("Can't read damaged embedded Type1 font X")
            );
            Render(pdf);
        } finally {
            PdfCartonSettings.LoggerFactory = null;
        }
    }

    // A file of a few kilobytes can hold a segment this large, so the size of the segment is no limit.
    [Fact]
    public void Type1SubroutinesAreNotAllocatedForALargeSegment() {
        var (clear, encrypted) = Type1(Bytes("/Subrs 2000000000 array\nND\n"));
        Array.Resize(ref encrypted, 32 * (int)Megabyte);
        var pdf = Type1Page(clear, encrypted, compressed: true);
        Assert.InRange(pdf.Length, 1, Megabyte / 8);

        var allocated = Allocated(() => {
            var font = Type1Font.CreateWithSegments(clear, encrypted);
            Assert.InRange(font.SubrsArray.Count, 0, 65536);
            Assert.False(font.GetPath("A").IsEmpty);
        });
        // The decrypted segment, and a little for the rest.
        Assert.InRange(allocated, 0, encrypted.Length + 8 * Megabyte);
        Assert.Equal("A", Text(pdf));
    }

    // Fonts with few of their glyphs may leave out subroutines and keep the numbers of the others.
    [Fact]
    public void Type1SubroutinesThatAreLeftOutStayEmpty() {
        byte[] subroutine = [11];
        var (clear, encrypted) = Type1([
            .. Bytes("/Subrs 100 array\ndup 90 5 RD "),
            .. Type1Encrypted(subroutine, 4330),
            .. Bytes(" NP\nND\n"),
        ]);

        var subroutines = Type1Font.CreateWithSegments(clear, encrypted).SubrsArray;

        Assert.Equal(100, subroutines.Count);
        Assert.Equal(subroutine, subroutines[90]);
        Assert.Equal(99, subroutines.Count(entry => entry == null));
    }

    // PostScript has no longer arrays, but a font with the data for more subroutines keeps them all.
    [Fact]
    public void Type1SubroutinesBeyondThePaddingAreKeptWhileTheyArrive() {
        const int count = 70000;
        byte[] subroutine = Type1Encrypted([11], 4330);
        using var entries = new MemoryStream();
        entries.Write(Bytes($"/Subrs {count} array\n"));
        for (var i = 0; i < count; i++) {
            entries.Write([.. Bytes($"dup {i} 5 RD "), .. subroutine, .. Bytes(" NP\n")]);
        }
        entries.Write(Bytes("ND\n"));
        var (clear, encrypted) = Type1(entries.ToArray());

        var subroutines = Type1Font.CreateWithSegments(clear, encrypted).SubrsArray;

        Assert.Equal(count, subroutines.Count);
        Assert.DoesNotContain(null, subroutines);
    }

    // Twelve bytes of a cmap can map all of Unicode, and many records can name the same subtable.
    // The numbers are low enough that a failure does not use up the memory of the computer.
    [Theory]
    [InlineData(4, true)]
    [InlineData(12, true)]
    [InlineData(13, true)]
    [InlineData(12, false)]
    [InlineData(13, false)]
    public void CmapRecordsStayWithinMemory(int format, bool shared) {
        var subtable = format switch {
            // The codes 0 to 65534. The second segment is the one that ends the table.
            4 => BigEndian16(4, 32, 0, 4, 0, 0, 0, 65534, 65535, 0, 0, 65535, 0, 1, 0, 0),
            12 => CmapGroups(12, (0, 0xD7FF, 0), (0xE000, 0x10FFFF, 0)),
            _ => CmapGroups(13, (0, 0x10FFFF, 'A'), ('A', 'A', 'A')),
        };
        var single = TrueTypePage(TrueTypeFont(65535, Cmap(1, true, subtable)), 'A');
        var many = TrueTypePage(TrueTypeFont(65535, Cmap(12, shared, subtable)), 'A');
        Assert.Equal("A", Text(single));

        var normal = Allocated(() => Assert.Equal("A", Text(single)));
        var allocated = Allocated(() => Assert.Equal("A", Text(many)));

        Assert.InRange(allocated, 0, normal + Megabyte);
        if (format != 4) {
            Assert.InRange(normal, 0, 16 * Megabyte);
        }
        Render(many);
    }

    /// <summary>A cmap table whose records name one subtable, or each a copy of their own.</summary>
    internal static byte[] Cmap(int records, bool shared, byte[] subtable) => [
        .. BigEndian16(0, records),
        .. Enumerable
            .Range(0, records)
            .SelectMany(i =>
                BigEndian32((3 << 16) + 10, 4 + 8 * records + (shared ? 0 : i * subtable.Length))
            ),
        .. Enumerable.Repeat(subtable, shared ? 1 : records).SelectMany(copy => copy),
    ];

    /// <summary>A cmap subtable of format 12 or 13.</summary>
    internal static byte[] CmapGroups(
        int format,
        params (int First, int Last, int Glyph)[] groups
    ) => [
        .. BigEndian16(format, 0),
        .. BigEndian32(16 + 12 * groups.Length, 0, groups.Length),
        .. groups.SelectMany(group => BigEndian32(group.First, group.Last, group.Glyph)),
    ];

    /// <summary>A cmap subtable of format 4 whose segments all map the codes 0 to 65534 to themselves.</summary>
    internal static byte[] CmapSegments(int count) => [
        .. BigEndian16(4, 0, 0, 2 * count, 0, 0, 0),
        .. Enumerable.Repeat(BigEndian16(65534), count).SelectMany(end => end),
        .. new byte[2 + 6 * count],
    ];

    /// <summary>A TrueType font whose glyphs are all empty.</summary>
    internal static byte[] TrueTypeFont(int glyphs, byte[] cmap) {
        (string Tag, byte[] Data)[] tables = [
            ("cmap", cmap),
            ("glyf", new byte[4]),
            ("head", BigEndian16([1, 0, 0, 0, 0, 0, 0x5F0F, 0x3CF5, 0, 1000, .. new int[17]])),
            ("hhea", BigEndian16([1, 0, 800, 0, 0, 1000, .. new int[11], 1])),
            ("hmtx", new byte[2 + 2 * glyphs]),
            ("loca", new byte[2 * (glyphs + 1)]),
            ("maxp", BigEndian16([1, 0, glyphs, .. new int[13]])),
        ];
        var offset = 12 + 16 * tables.Length;
        using var font = new MemoryStream();
        font.Write(BigEndian16(1, 0, tables.Length, 0, 0, 0));
        foreach (var (tag, data) in tables) {
            font.Write([.. Bytes(tag), .. BigEndian32(0, offset, data.Length)]);
            offset += data.Length;
        }
        foreach (var (_, data) in tables) {
            font.Write(data);
        }
        return font.ToArray();
    }

    /// <summary>Shows one glyph of the font. Its text comes from the cmap of the font.</summary>
    static byte[] TrueTypePage(byte[] font, int glyph) => Pdf(
        "/MediaBox[0 0 100 100]/Resources<</Font<</F 5 0 R>>>>",
        "4 0 R",
        Stream("", Bytes($"BT /F 50 Tf 10 10 Td <{glyph:X4}> Tj ET")),
        Bytes(
            "<</Type/Font/Subtype/Type0/BaseFont/X/Encoding/Identity-H/DescendantFonts["
                + "<</Type/Font/Subtype/CIDFontType2/BaseFont/X/CIDToGIDMap/Identity/DW 1000"
                + "/CIDSystemInfo<</Registry(Adobe)/Ordering(Identity)/Supplement 0>>"
                + "/FontDescriptor<</Type/FontDescriptor/FontName/X/Flags 4/FontFile2 6 0 R>>>>]>>"
        ),
        Stream($"/Length1 {font.Length}/Filter/FlateDecode", Compressed(font))
    );

    static byte[] BigEndian16(params int[] values) => [
        .. values.SelectMany(value => (byte[])[(byte)(value >> 8), (byte)value]),
    ];

    internal static byte[] BigEndian32(params int[] values) => [
        .. values.SelectMany(value => BigEndian16(value >> 16, value)),
    ];

    /// <summary>The two segments of a font with the glyph A and the given entries in its private dictionary.</summary>
    internal static (byte[] Clear, byte[] Encrypted) Type1(byte[] entries) {
        // 0 500 hsbw, 10 10 rmoveto, 10 10 rlineto, 10 hlineto, closepath, endchar
        byte[] glyph = [139, 248, 136, 13, 149, 149, 21, 149, 149, 5, 149, 6, 9, 14];
        var charstring = Type1Encrypted(glyph, 4330);
        var clear = Bytes(
            "%!PS-AdobeFont-1.0: X\n10 dict begin\n/FontName /X def\n/FontType 1 def\n"
                + "/FontMatrix [0.001 0 0 0.001 0 0] readonly def\n/Encoding StandardEncoding def\n"
                + "/FontBBox {0 0 1000 1000} readonly def\ncurrentdict end\ncurrentfile eexec\n"
        );
        byte[] secret = [
            .. Bytes("dup /Private 5000 dict dup begin\n"),
            .. entries,
            .. Bytes($"2 index /CharStrings 1 dict dup begin\n/A {charstring.Length} RD "),
            .. charstring,
            .. Bytes(" ND\nend\nend\n"),
        ];
        return (clear, Type1Encrypted(secret, 55665));
    }

    static byte[] Type1Encrypted(byte[] data, int key) {
        byte[] encrypted = [0, 0, 0, 0, .. data];
        for (var i = 0; i < encrypted.Length; i++) {
            encrypted[i] ^= (byte)(key >> 8);
            key = ((encrypted[i] + key) * 52845 + 22719) & 0xffff;
        }
        return encrypted;
    }

    internal static byte[] Type1Page(byte[] clear, byte[] encrypted, bool compressed = false) =>
        Pdf(
            "/MediaBox[0 0 100 100]/Resources<</Font<</F 5 0 R>>>>",
            "4 0 R",
            Stream("", Bytes("BT /F 50 Tf 10 10 Td (A) Tj ET")),
            Bytes(
                "<</Type/Font/Subtype/Type1/BaseFont/X/FirstChar 65/LastChar 65/Widths[500]"
                    + "/FontDescriptor<</Type/FontDescriptor/FontName/X/Flags 32/FontFile 6 0 R>>>>"
            ),
            Stream(
                $"/Length1 {clear.Length}/Length2 {encrypted.Length}/Length3 0"
                    + (compressed ? "/Filter/FlateDecode" : ""),
                compressed ? Compressed([.. clear, .. encrypted]) : [.. clear, .. encrypted]
            )
        );

    static byte[] Compressed(byte[] data) {
        using var compressed = new MemoryStream();
        using (var zlib = new ZLibStream(compressed, CompressionLevel.SmallestSize)) {
            zlib.Write(data);
        }
        return compressed.ToArray();
    }

    static string Text(byte[] pdf) {
        using var document = Loader.LoadPDF(pdf);
        return new PDFTextStripper().GetText(document).Trim();
    }

    internal static long Allocated(Action action) {
        var start = GC.GetAllocatedBytesForCurrentThread();
        action();
        return GC.GetAllocatedBytesForCurrentThread() - start;
    }

    /// <summary>
    /// A PDF that shows the glyph A of a font without widths. Every glyph is a square of 100 units.
    /// The glyphs are named A, B and so on, and end with a seac for each two letters given.
    /// </summary>
    static byte[] SeacPdf(bool cff, params string[] glyphs) {
        var programs = glyphs
            .Select(components => Glyph([
                // rmoveto, then rlineto three times
                .. Numbers(0, 0),
                21,
                .. Numbers(100, 0),
                5,
                .. Numbers(0, 100),
                5,
                .. Numbers(-100, 0),
                5,
                .. components
                    .Chunk(2)
                    .SelectMany(pair => cff
                        ? [.. Numbers(0, 0, pair[0], pair[1]), 14]
                        : (byte[])[.. Numbers(0, 0, 0, pair[0], pair[1]), 12, 6]
                    ),
            ]))
            .Prepend(Glyph([]))
            .ToArray();
        return Pdf(
            "/MediaBox[0 0 100 100]/Resources<</Font<</F 5 0 R>>>>",
            "4 0 R",
            Stream("", Bytes("BT /F 1000 Tf (A) Tj ET")),
            Bytes("<</Type/Font/Subtype/Type1/BaseFont/X/FontDescriptor 6 0 R>>"),
            Bytes(
                "<</Type/FontDescriptor/FontName/X/Flags 4/FontBBox[0 0 100 100]"
                    + $"/{(cff ? "FontFile3" : "FontFile")} 7 0 R>>"
            ),
            cff ? Stream("/Subtype/Type1C", CffFont(programs)) : Type1FontFile(programs)
        );

        // A Type 1 glyph starts with its bearing and width (hsbw).
        byte[] Glyph(byte[] program) =>
            cff ? [.. program, 14] : [.. Numbers(0, 100), 13, .. program, 14];

        static byte[] Numbers(params int[] values) =>
            values.Select(value => (byte)(value + 139)).ToArray();
    }

    internal static byte[] CffFont(byte[][] programs) {
        const int topDictLength = 6 + 6 + 3;
        byte[] start = [1, 0, 4, 4, .. Index("X"u8.ToArray())];
        var charset = start.Length + Index(new byte[topDictLength]).Length + 4;
        var charStrings = charset + 1 + 2 * (programs.Length - 1);
        return [
            .. start,
            // The places of the charset and the glyphs, and an empty private dictionary.
            .. Index([
                29,
                .. BigEndian(charset),
                15,
                29,
                .. BigEndian(charStrings),
                17,
                139,
                139,
                18,
            ]),
            0,
            0, // no strings
            0,
            0, // no global subroutines
            0,
            .. Enumerable.Range(34, programs.Length - 1).SelectMany(sid => (byte[])[0, (byte)sid]),
            .. Index(programs),
        ];

        static byte[] BigEndian(int value) {
            var bytes = new byte[4];
            BinaryPrimitives.WriteInt32BigEndian(bytes, value);
            return bytes;
        }

        static byte[] Index(params byte[][] items) {
            var offset = 1;
            return [
                0,
                (byte)items.Length,
                4,
                .. BigEndian(offset),
                .. items.SelectMany(item => BigEndian(offset += item.Length)),
                .. items.SelectMany(item => item),
            ];
        }
    }

    static byte[] Type1FontFile(byte[][] programs) {
        var clear = Bytes(
            "%!PS-AdobeFont-1.0: X\n4 dict begin\n/FontName /X def\n/FontMatrix [0.001 0 0 0.001 0 0] def\n"
                + "/Encoding StandardEncoding def\n/FontBBox {0 0 100 100} def\ncurrentdict end\n"
                + "currentfile eexec\n"
        );
        var binary = Encrypted(
            [
                .. Bytes(
                    "dup /Private 3 dict dup begin\n/RD {string currentfile exch readstring pop} def\n"
                        + "/ND {def} def\n/NP {put} def\n"
                        + $"2 index /CharStrings {programs.Length} dict dup begin\n"
                ),
                .. programs.SelectMany((program, i) => {
                    var name = i == 0 ? ".notdef" : ((char)('A' + i - 1)).ToString();
                    var data = Encrypted(program, 4330);
                    return (byte[])
                        [.. Bytes($"/{name} {data.Length} RD "), .. data, .. Bytes(" ND\n")];
                }),
                .. Bytes("end\nend\nput\nput\nmark currentfile closefile\n"),
            ],
            55665
        );
        return Stream(
            $"/Length1 {clear.Length}/Length2 {binary.Length}/Length3 0",
            [.. clear, .. binary]
        );

        // As in Adobe Type 1 Font Format, chapter 7.
        static byte[] Encrypted(byte[] data, int key) => [
            .. new byte[4]
                .Concat(data)
                .Select(plain => {
                    var cipher = (byte)(plain ^ (key >> 8));
                    key = ((cipher + key) * 52845 + 22719) & 0xffff;
                    return cipher;
                }),
        ];
    }

    static byte[] Build(string attack) {
        const string page = "/MediaBox[0 0 100 100]/Resources<</XObject<</I 5 0 R>>>>";
        const string red = " 1 0 0 rg 0 0 100 100 re f";
        const string flate = "/Filter/FlateDecode";
        const string image = "/Subtype/Image/ColorSpace/DeviceRGB/BitsPerComponent 8";
        var draw = Stream("", Bytes("q 100 0 0 100 0 0 cm /I Do Q" + red));
        return attack switch {
            "image of 40000x40000 pixels" => Pdf(
                page,
                "4 0 R",
                draw,
                Stream(image + "/Width 40000/Height 40000", new byte[10])
            ),
            "image with 3 GB of data" => Pdf(
                page,
                "4 0 R",
                draw,
                Stream(image + flate + "/Width 10/Height 10", Deflated("\0", 3000))
            ),
            "inline image with 3 GB of data" => Pdf(
                page,
                "4 0 R",
                Stream(
                    "",
                    [
                        .. Bytes("BI /W 10 /H 10 /BPC 8 /CS /RGB /F /Fl ID "),
                        .. Deflated("\0", 3000),
                        .. Bytes("\nEI\n" + red),
                    ]
                )
            ),
            "inline image of 40000x40000 pixels" => Pdf(
                page,
                "4 0 R",
                Stream("", Bytes("BI /W 40000 /H 40000 /BPC 8 /CS /RGB ID abc\nEI\n" + red))
            ),
            "contents of 3 GB" => Pdf(page, "4 0 R", Stream(flate, Deflated(" ", 3000))),
            "contents that name one stream 500 times" => Pdf(
                page,
                "[" + string.Concat(Enumerable.Repeat("4 0 R ", 500)) + "]",
                Stream(flate, Deflated(" ", 90))
            ),
            "contents with 400 million q operators" => Pdf(
                page,
                "4 0 R",
                Stream(flate, Deflated("q ", 800))
            ),
            "predictor with rows of 250 MB" => Pdf(
                page,
                "[4 0 R]",
                Stream(flate + "/DecodeParms<</Predictor 12/Columns 250000000>>", Deflated(" ", 1))
            ),
            _ => throw new ArgumentOutOfRangeException(nameof(attack)),
        };
    }

    // Each file is a few kilobytes. Without a limit for all of a JBIG2 image together, they take
    // 480 MB to 1 GB, and would take any amount with larger numbers.
    [Theory]
    [InlineData("many regions")]
    [InlineData("many regions for one segment")]
    [InlineData("many patterns")]
    [InlineData("many symbols")]
    [InlineData("one dictionary referred to many times")]
    [InlineData("many dictionaries")]
    [InlineData("symbols that other dictionaries export")]
    [InlineData("a long Huffman table")]
    [InlineData("a wide fax region")]
    [InlineData("a wide fax region without rows")]
    [InlineData("a very wide fax region without rows")]
    public void Jbig2ImagesStayWithinMemory(string attack) {
        var data = Jbig2(attack);
        var pdf = Jbig2Page(data);
        Assert.InRange(pdf.Length, 1, 50_000);

        SKColor center = default;
        var peak = PeakMemory(() => center = Render(pdf));

        Assert.InRange(peak, 0, 250 * Megabyte);
        // The image is left out, and what was drawn before it stays.
        Assert.Equal(SKColors.Red, center);
        var error = Assert.ThrowsAny<IOException>(() => DecodeJbig2(data));
        Assert.StartsWith(
            "JBIG2 image needs more than 90000000 bytes of memory to decode",
            Assert.IsType<LimitExceededException>(error.InnerException).Message
        );
    }

    const string WideFaxRow = "/K -1/Columns 180000000/Rows 1";
    const string SquareFax = "/K -1/Columns 13416/Rows 13416";
    const int WideFaxBytes = 180_000_000 / 8;

    // The rows of changes took 1.4 GB for the wide row, and one byte of data had its
    // 22 MB kept in chunks of four bytes.
    [Theory]
    [InlineData(WideFaxRow, 4, WideFaxBytes)]
    [InlineData(SquareFax, 1, 1677 * 13416)]
    public void AFaxStreamThatIsNoImageStaysWithinMemory(string parameters, int length, int size) {
        using var document = Loader.LoadPDF(FaxPage(parameters, new byte[length]));

        long decoded = 0;
        var peak = PeakMemory(() => decoded = DecodeContents(document));

        Assert.Equal(size, decoded);
        Assert.InRange(peak, 0, 150 * Megabyte);
    }

    [Fact]
    public void AWideFaxImageStaysWithinMemory() {
        var pdf = Pdf(
            "/MediaBox[0 0 100 100]/Resources<</XObject<</I 5 0 R>>>>",
            "4 0 R",
            Stream("", Bytes("1 0 0 rg 0 0 100 100 re f q 10 0 0 10 0 0 cm /I Do Q")),
            Stream(
                "/Subtype/Image/Width 180000000/Height 1/ColorSpace/DeviceGray/BitsPerComponent 1"
                    + $"/Filter/CCITTFaxDecode/DecodeParms<<{WideFaxRow}>>",
                new byte[4]
            )
        );

        SKColor center = default;
        var peak = PeakMemory(() => center = Render(pdf));

        Assert.InRange(peak, 0, 500 * Megabyte);
        Assert.Equal(SKColors.Red, center);
    }

    // The codes all set the same change again, so a row of them does not end.
    [Fact]
    public void AFaxRowWithMillionsOfChangesIsRefused() {
        var pdf = FaxPage(WideFaxRow, Deflated("I$\u0092", 5), "/FlateDecode");
        Assert.InRange(pdf.Length, 1, 50_000);
        using var document = Loader.LoadPDF(pdf);

        var peak =
            PeakMemory(() => Assert.Throws<LimitExceededException>(() => DecodeContents(document)));

        Assert.InRange(peak, 0, 200 * Megabyte);
    }

    [Fact]
    public void AFaxStreamOverTheLimitIsRefusedBeforeItIsDecoded() {
        using var document = Loader.LoadPDF(FaxPage(WideFaxRow, new byte[4]));
        PdfCartonSettings.MaxDecodedStreamBytes = WideFaxBytes - 1;
        try {
            var peak = PeakMemory(() =>
                Assert.Throws<LimitExceededException>(() => DecodeContents(document))
            );

            Assert.InRange(peak, 0, 10 * Megabyte);
        } finally {
            PdfCartonSettings.MaxDecodedStreamBytes = PdfCartonSettings.DefaultMaxDecodedStreamBytes;
        }
    }

    // The width with a few more columns, or rounded up to whole bytes, does not fit in an int.
    [Fact]
    public void TheWidestFaxRowsDoNotOverflow() {
        using var fax = new CCITTFaxDecoderStream(
            new MemoryStream([0x80]),
            int.MaxValue,
            TIFFExtension.CompressionCcittT6,
            0,
            false
        );
        Assert.Equal(1000, fax.ReadBytes(new byte[1000], 0, 1000));

        PdfCartonSettings.MaxImagePixels = null;
        try {
            byte[] data = [.. Jbig2Start(), .. WideFax(int.MaxValue, 0)];
            var error = Assert.ThrowsAny<IOException>(() => DecodeJbig2(data));
            Assert.StartsWith("JBIG2 fax image is too wide", error.InnerException!.Message);
        } finally {
            PdfCartonSettings.MaxImagePixels = PdfCartonSettings.DefaultMaxImagePixels;
        }
    }

    // Rows with far more changes than there is room for at first, some of them with none.
    [Theory]
    [InlineData(1)]
    [InlineData(255)]
    [InlineData(5000)]
    public void FaxRowsWithManyChangesAreDecoded(int columns) {
        const int rows = 6;
        var stride = (columns + 7) / 8;
        var pixels = new byte[stride * rows];
        for (var i = 0; i < pixels.Length; i++) {
            pixels[i] = (i / stride) switch {
                0 => 0x55,
                1 or 2 => 0xAA,
                3 => 0,
                4 => (byte)(i * 37),
                _ => 0x5A,
            };
            // Bits after the last column are zero.
            if (i % stride == stride - 1) {
                pixels[i] &= (byte)(0xFF << (stride * 8 - columns));
            }
        }
        var parameters = new COSDictionary();
        parameters.SetInt(COSName.K, -1);
        parameters.SetInt(COSName.Columns, columns);
        parameters.SetInt(COSName.Rows, rows);
        parameters.SetBoolean(COSName.BlackIs1, true);
        var stream = new COSDictionary();
        stream.SetItem(COSName.Filter, COSName.CcittfaxDecode);
        stream.SetItem(COSName.DecodeParms, parameters);
        var filter = FilterFactory.Instance.GetFilter(COSName.CcittfaxDecode);
        using var encoded = new MemoryStream();
        filter.Encode(new MemoryStream(pixels), encoded, parameters);
        using var decoded = new MemoryStream();

        filter.Decode(new MemoryStream(encoded.ToArray()), decoded, stream, 0);

        Assert.Equal(pixels, decoded.ToArray());
    }

    static byte[] FaxPage(string parameters, byte[] data, string first = "") => Pdf(
        "/MediaBox[0 0 100 100]",
        "4 0 R",
        Stream(
            $"/Filter[{first}/CCITTFaxDecode]/DecodeParms[{(first == "" ? "" : "null")}<<{parameters}>>]",
            data
        )
    );

    static long DecodeContents(PDDocument document) {
        using var contents =
            document.GetPage(0).COSObject.GetCOSStream(COSName.Contents).CreateInputStream();
        var buffer = new byte[1 << 16];
        long length = 0;
        int read;
        while ((read = contents.Read(buffer, 0, buffer.Length)) > 0) {
            length += read;
        }
        return length;
    }

    // Together they are far over the limit, but each is needed only by the segment after it.
    [Fact]
    public void Jbig2RegionsThatAreUsedUpDoNotCount() {
        byte[] refinement = [.. Jbig2Region(1, 1), 1];
        byte[] data = [
            .. Jbig2Start(),
            .. Enumerable
                .Range(1, 40)
                .SelectMany(i => (byte[])
                        [
                            .. Jbig2Segment(2 * i, 20, [1], LargeJbig2Halftone()),
                            .. Jbig2Segment(2 * i + 1, 42, [2 * i], refinement),
                        ]
                ),
        ];

        byte[] decoded = [];
        var peak = PeakLiveMemory(() => decoded = DecodeJbig2(data));

        // One region takes 21 MB, and all of them 845 MB.
        Assert.InRange(peak, 0, 100 * Megabyte);
        Assert.Single(decoded);
    }

    static byte[] Jbig2(string attack) {
        // Symbols of no width: a bit for each in the data, and a whole bitmap in memory.
        static byte[] EmptySymbols(int count) => [
            .. (byte[])[0, 1],
            .. BigEndian32(count, count),
            .. Bits($"0{new string('0', count)}111111 00000"),
            .. Bits($"00000 111{Binary(count - 65808, 32)}"),
        ];
        const int side = 13_000;
        // Fax codes for white rows, one bit each.
        var white = Bits(new string('1', side));
        byte[] largeSymbol = [
            .. (byte[])[0, 1],
            .. BigEndian32(1, 1),
            .. Bits($"11111{Binary(side - 76, 32)} 111110{Binary(side - 75, 32)} 111111 110{Binary(white.Length - 272, 16)}"),
            .. white,
            .. Bits("00000 00001"),
        ];
        byte[] exportsAnother = [0, 1, .. BigEndian32(1, 0), .. Bits("00000 00001")];
        // Arithmetic-coded, with no symbols of its own.
        byte[] emptyDictionary = [0, 0, 3, 0xff, 0xfd, 0xff, 2, 0xfe, 0xfe, 0xfe, .. new byte[8]];
        byte[] emptyText = [.. Jbig2Region(1, 1), 0, 0, .. BigEndian32(0)];
        var regions =
            Enumerable.Range(2, 40).SelectMany(i => Jbig2Segment(i, 20, [1], LargeJbig2Halftone()));
        return [
            .. Jbig2Start(),
            .. attack switch {
                "many regions" => regions,
                "many regions for one segment" => [
                    .. regions,
                    .. Jbig2Segment(
                        42,
                        42,
                        [.. Enumerable.Range(2, 40)],
                        [.. Jbig2Region(1, 1), 1]
                    ),
                ],
                "many patterns" => Jbig2Segment(
                    2,
                    16,
                    [],
                    [6, 1, 1, .. BigEndian32(10_000_000 - 1)]
                ),
                "many symbols" => Jbig2Segment(2, 0, [], EmptySymbols(10_000_000)),
                "one dictionary referred to many times" => [
                    .. Jbig2Segment(2, 0, [], EmptySymbols(70_000)),
                    .. Jbig2Segment(3, 6, [.. Enumerable.Repeat(2, 1000)], emptyText),
                ],
                "many dictionaries" => Enumerable
                    .Range(2, 12_000)
                    .SelectMany(i => Jbig2Segment(i, 0, [], emptyDictionary)),
                "symbols that other dictionaries export" => [
                    .. Enumerable
                        .Range(1, 40)
                        .SelectMany(i => (byte[])
                                [
                                    .. Jbig2Segment(2 * i, 0, [], largeSymbol),
                                    .. Jbig2Segment(2 * i + 1, 0, [2 * i], exportsAnother),
                                ]
                        ),
                    .. Jbig2Segment(
                        82,
                        6,
                        [.. Enumerable.Range(1, 40).Select(i => 2 * i + 1)],
                        emptyText
                    ),
                ],
                "a long Huffman table" => Jbig2Segment(
                    2,
                    53,
                    [],
                    [0, .. BigEndian32(0, int.MaxValue), .. new byte[10_000_000]]
                ),
                "a wide fax region" => WideFax(180_000_000, 1),
                "a wide fax region without rows" => WideFax(180_000_000, 0),
                "a very wide fax region without rows" => WideFax(2_000_000_000, 0),
                _ => throw new ArgumentOutOfRangeException(nameof(attack)),
            },
        ];
    }

    // One code, for a white row.
    static byte[] WideFax(int width, int height) =>
        Jbig2Segment(2, 38, [], [.. Jbig2Region(width, height), 1, 0x80]);

    internal static string Binary(int value, int length) =>
        Convert.ToString(value, 2).PadLeft(length, '0');

    // The bits without the spaces, filled up with zeros to whole bytes.
    internal static byte[] Bits(string bits) {
        bits = bits.Replace(" ", "");
        var bytes = new byte[(bits.Length + 7) / 8];
        for (var i = 0; i < bits.Length; i++) {
            bytes[i / 8] |= (byte)((bits[i] - '0') << (7 - i % 8));
        }
        return bytes;
    }

    // A page of one pixel, and a dictionary with one pattern of one pixel as segment 1.
    internal static byte[] Jbig2Start() => [
        .. Jbig2Segment(0, 48, [], [.. BigEndian32(1, 1, 0, 0), 0, 0, 0]),
        .. Jbig2Segment(1, 16, [], [1, 1, 1, .. BigEndian32(0), 0x80]),
    ];

    internal static byte[] Jbig2Segment(int number, int type, int[] referred, byte[] data) => [
        .. BigEndian32(number),
        (byte)type,
        .. referred.Length < 5
            ? [(byte)(referred.Length << 5)]
            : (byte[])
                [.. BigEndian32(7 << 29 | referred.Length), .. new byte[(referred.Length + 8) / 8]],
        .. referred.SelectMany(other => number <= 256 ? [(byte)other] : BigEndian16(other)),
        1,
        .. BigEndian32(data.Length),
        .. data,
    ];

    internal static byte[] Jbig2Region(int width, int height) => [
        .. BigEndian32(width, height, 0, 0),
        0,
    ];

    // 21 MB of black without any pattern on it.
    static byte[] LargeJbig2Halftone() => [
        .. Jbig2Region(13_000, 13_000),
        0x81,
        .. BigEndian32(0, 0, 0, 0),
        .. BigEndian16(0, 0),
    ];

    internal static byte[] Jbig2Page(byte[] data) => Pdf(
        "/MediaBox[0 0 100 100]/Resources<</XObject<</I 5 0 R>>>>",
        "4 0 R",
        Stream("", Bytes("1 0 0 rg 0 0 100 100 re f q 100 0 0 100 0 0 cm /I Do Q")),
        Stream(
            "/Subtype/Image/Width 1/Height 1/ColorSpace/DeviceGray/BitsPerComponent 1"
                + "/Filter[/FlateDecode/JBIG2Decode]",
            Compressed(data)
        )
    );

    internal static byte[] DecodeJbig2(byte[] data) {
        using var decoded = new MemoryStream();
        FilterFactory.Instance
            .GetFilter(COSName.Jbig2Decode)
            .Decode(new MemoryStream(data), decoded, new COSDictionary(), 0);
        return decoded.ToArray();
    }

    // Each patch has 512 triangles, so to keep those of all the patches takes more than 700 MB.
    [Theory]
    [InlineData(6)]
    [InlineData(7)]
    public void PatchMeshesStayWithinMemory(int type) {
        byte[] outline = [
            .. (byte[])[0, 0, 60, 85, 60, 170, 0, 255, 85, 195, 170, 195],
            .. (byte[])[255, 255, 195, 170, 195, 85, 255, 0, 170, 60, 85, 60],
        ];
        byte[] inside = type == 7 ? [85, 85, 85, 170, 170, 170, 170, 85] : [];
        byte[] Patch(params byte[] color) => [
            0,
            .. outline,
            .. inside,
            .. color,
            .. color,
            .. color,
            .. color,
        ];
        byte[] patches = [
            .. Enumerable.Repeat(Patch(255, 0, 0), 5000).SelectMany(patch => patch),
            .. Patch(0, 0, 255),
        ];
        var pdf = Pdf(
            "/MediaBox[0 0 100 100]/Resources<</Shading<</S 5 0 R>>>>",
            "4 0 R",
            Stream("", Bytes("0 1 0 rg 0 0 100 100 re f /S sh")),
            Stream(
                $"/ShadingType {type}/ColorSpace/DeviceRGB/BitsPerCoordinate 8/BitsPerComponent 8"
                    + "/BitsPerFlag 8/Decode[40 60 40 60 0 1 0 1 0 1]/Filter/FlateDecode",
                Compressed(patches)
            )
        );
        Assert.InRange(pdf.Length, 1, 3000);

        using var page = new SKBitmap(100, 100);
        var peak = PeakMemory(() => {
            using var rendered = RenderPage(pdf);
            rendered.CopyTo(page);
        });

        Assert.InRange(peak, 0, 300 * Megabyte);
        // The last patch is on top, and the page around the mesh is drawn.
        Assert.Equal(SKColors.Blue, page.GetPixel(50, 50));
        Assert.Equal(SKColors.Lime, page.GetPixel(20, 20));
    }

    // The outline of each glyph is kept until the text ends, and copied then. At 1,000,000
    // glyphs, the copies did not fit in 3 GB.
    [Theory]
    [InlineData(4, "")]
    [InlineData(5, "")]
    [InlineData(6, "")]
    [InlineData(7, "")]
    [InlineData(7, " ET")]
    public void TextThatIsClippedToStaysWithinMemory(int mode, string end) {
        var pdf = TextPage(
            $"BT {mode} Tr /F 1 Tf ({string.Concat(Enumerable.Repeat("a", 1_000_000))}) Tj{end}"
        );
        Assert.InRange(pdf.Length, 1, 5000);

        IOException? error = null;
        var peak = PeakMemory(() => error = Assert.ThrowsAny<IOException>(() => Render(pdf)));

        Assert.Contains("PdfCartonSettings.MaxPageCharacters", error!.Message);
        Assert.InRange(peak, 0, 300 * Megabyte);
    }

    // The clips of saved states are kept too, so the characters of all text objects count.
    [Theory]
    [InlineData(0, false)]
    [InlineData(3, false)]
    [InlineData(4, true)]
    [InlineData(5, true)]
    [InlineData(6, true)]
    [InlineData(7, true)]
    public void TheCharactersAPageClipsToAreLimited(int mode, bool clips) {
        var pdf = TextPage(
            $"q BT {mode} Tr /F 9 Tf (abc de) Tj ET Q q BT {mode} Tr /F 9 Tf (fghi) Tj ET Q "
                + "1 0 0 rg 0 0 100 100 re f"
        );
        try {
            PdfCartonSettings.MaxPageCharacters = 10;
            Assert.Equal(SKColors.Red, Render(pdf));
            PdfCartonSettings.MaxPageCharacters = 9;
            if (clips) {
                var error = Assert.ThrowsAny<IOException>(() => Render(pdf));
                Assert.StartsWith("Page has more than 9 characters", error.Message);
            } else {
                Assert.Equal(SKColors.Red, Render(pdf));
            }
            PdfCartonSettings.MaxPageCharacters = null;
            Assert.Equal(SKColors.Red, Render(pdf));
        } finally {
            PdfCartonSettings.MaxPageCharacters = PdfCartonSettings.DefaultMaxPageCharacters;
        }
    }

    static byte[] TextPage(string contents) => Pdf(
        "/MediaBox[0 0 100 100]/Resources<</Font<</F<</Type/Font/Subtype/Type1/BaseFont/Helvetica>>>>>>",
        "4 0 R",
        Stream("/Filter/FlateDecode", Compressed(Bytes(contents)))
    );

    // Text extraction kept two lists for each entry of /B, whatever it was: 2 GB for a file of
    // 175 KB with 20 million of them.
    [Theory]
    [InlineData("0 ", 2_000_000)]
    [InlineData("6 0 R ", 500_000)]
    public void ArticleBeadsStayWithinMemory(string bead, int count) {
        var pdf = BeadPage(string.Concat(Enumerable.Repeat(bead, count)));

        var text = "";
        var peak = PeakMemory(() => text = Text(pdf));

        Assert.Equal("lowhigh", string.Concat(text.Split('\r', '\n')));
        Assert.InRange(peak, 0, 100 * Megabyte);
    }

    // The beads put the upper text first. Without the bead of the lower text, it is
    // part of what comes before the first bead.
    [Theory]
    [InlineData("", 0, "highlow")]
    [InlineData("0 null [0 0 9 9] 99 0 R <<>> <</R 0>> ", 1, "highlow")]
    [InlineData("6 0 R ", 998, "highlow")]
    [InlineData("6 0 R ", 999, "lowhigh")]
    [InlineData("0 ", 5000, "highlow")]
    public void OnlyTheFirstUsableBeadsSeparateText(string bead, int count, string expected) {
        var pdf = BeadPage(
            string.Concat(Enumerable.Repeat(bead, count))
                + "<</R[0 50 100 100]>> <</R[0 0 100 40]>>"
        );

        Assert.Equal(expected, string.Concat(Text(pdf).Split('\r', '\n')));
    }

    /// <summary>A page with text at the bottom, then at the top. Object 6 is an empty bead.</summary>
    static byte[] BeadPage(string beads) => Pdf(
        "/MediaBox[0 0 100 100]/B 5 0 R"
            + "/Resources<</Font<</F<</Type/Font/Subtype/Type1/BaseFont/Helvetica>>>>>>",
        "4 0 R",
        Stream("", Bytes("BT /F 9 Tf 10 10 Td (low) Tj 0 60 Td (high) Tj ET")),
        Bytes($"[{beads}]"),
        Bytes("<</R[0 0 0 0]>>")
    );

    // One curl for less than each unit of the border: up to 3 GB from about 400 bytes.
    // A border without its cloud still paints the inside, as Java does for a cloud of intensity 0.
    [Theory]
    [InlineData("/Subtype/Square/Rect[0 0 100000000 100000000]", 0.01)]
    [InlineData("/Subtype/Square/Rect[10 0 10.5 100000000]", 0.01)]
    [InlineData("/Subtype/Circle/Rect[-1e9 -1e9 1e9 1e9]", 1)]
    [InlineData("/Subtype/Polygon/Rect[0 0 9 9]/Vertices[0 0 1e8 0 1e8 1e8 0 1e8]", 0.01)]
    [InlineData("/Subtype/Polygon/Rect[0 0 9 9]/Vertices[corners]", 0.01)]
    [InlineData("/Subtype/FreeText/Rect[0 0 1e8 1e8]/Contents(A)", 0.01)]
    public void CloudyBordersStayWithinMemory(string annotation, double intensity) {
        var cornersOnly = annotation.Contains("corners");
        annotation = annotation.Replace(
            "corners",
            string.Concat(Enumerable.Repeat("0 0 90 0 90 90 0 90 ", 20_000))
        );
        var pdf = AnnotatedPage(Cloudy(annotation, intensity), RedSquare);

        SKBitmap? rendered = null;
        var messages = new SettingsTests.Messages();
        PdfCartonSettings.LoggerFactory = messages;
        try {
            var peak = PeakMemory(() => rendered = RenderPage(pdf));

            Assert.InRange(peak, 0, (cornersOnly ? 200 : 50) * Megabyte);
            Assert.Single(messages.All, message => message.Contains("Cloudy border needs more"));
        } finally {
            PdfCartonSettings.LoggerFactory = null;
        }
        using var page = rendered!;
        // The annotation after it is drawn.
        Assert.Equal(SKColors.Red, page.GetPixel(50, 50));
    }

    [Theory]
    [InlineData("/Subtype/Square/Rect[0 0 100000000 100000000]/IC[0 0 1]")]
    [InlineData("/Subtype/Polygon/Rect[0 0 9 9]/Vertices[0 0 1e8 0 1e8 1e8 0 1e8]/IC[0 0 1]")]
    public void ACloudyBorderWithoutItsCloudIsDrawn(string annotation) {
        Assert.Equal(SKColors.Blue, Render(AnnotatedPage(Cloudy(annotation, 0.01))));
    }

    // Around the largest page of PDF 1.7, and with the smallest curls around A0.
    [Theory]
    [InlineData(14400, 14400, 1)]
    [InlineData(2384, 3370, 0.01)]
    public void ACloudyBorderAroundALargePageKeepsItsCloud(
        int width,
        int height,
        double intensity
    ) {
        var pdf = AnnotatedPage(Cloudy($"/Subtype/Square/Rect[0 0 {width} {height}]", intensity));
        using var document = Loader.LoadPDF(pdf);
        var annotation = Assert.Single(document.GetPage(0).GetAnnotations(_ => true));

        annotation.ConstructAppearances(document);

        using var contents = annotation.GetNormalAppearanceStream().COSObject.CreateInputStream();
        using var reader = new StreamReader(contents);
        Assert.Contains(" c\n", reader.ReadToEnd());
    }

    // Each cloudy one takes about 3 MB, which the document keeps.
    [Fact]
    public void AppearancesMadeForAPageStayWithinMemory() {
        PdfCartonSettings.MaxDecodedStreamBytes = 10_000_000;
        try {
            var cloudy = Cloudy("/Subtype/Square/Rect[0 0 4000 4000]", 0.01);
            using var document =
                Loader.LoadPDF(AnnotatedPage([RedSquare, .. Enumerable.Repeat(cloudy, 10)]));

            using var page = new PDFRenderer(document).RenderImageWithDPI(0, 72).ToSKBitmap();

            Assert.Equal(SKColors.Red, page.GetPixel(50, 50));
            var made = document
                .GetPage(0)
                .GetAnnotations(_ => true)
                .Count(annotation => annotation.GetNormalAppearanceStream() != null);
            // The red one, and the cloudy ones up to the one that goes over the limit.
            Assert.Equal(5, made);
        } finally {
            PdfCartonSettings.MaxDecodedStreamBytes = PdfCartonSettings.DefaultMaxDecodedStreamBytes;
        }
    }

    // The box is so thin that it has no width left once it is moved to its place.
    [Fact]
    public void AnAppearanceWithoutAWidthIsLeftOut() {
        var pdf =
            AnnotatedPage(Cloudy("/Subtype/Circle/Rect[0 0 500 500]/BS<</W 1e30>>", 2), RedSquare);

        Assert.Equal(SKColors.Red, Render(pdf));
    }

    const string RedSquare = "/Subtype/Square/Rect[40 40 60 60]/IC[1 0 0]";

    static string Cloudy(string annotation, double intensity) =>
        FormattableString.Invariant($"{annotation}/BE<</S/C/I {intensity}>>");

    static byte[] AnnotatedPage(params string[] annotations) => Pdf(
        $"/MediaBox[0 0 100 100]/Annots[{string.Concat(annotations.Select(entries => $"<</Type/Annot{entries}/C[1 0 0]>>"))}]",
        "4 0 R",
        Stream("", [])
    );

    static SKColor Render(byte[] pdf, int x = 50, int y = 50) {
        using var page = RenderPage(pdf);
        return page.GetPixel(x, y);
    }

    internal static SKBitmap RenderPage(byte[] pdf) {
        using var document = Loader.LoadPDF(pdf);
        return new PDFRenderer(document).RenderImageWithDPI(0, 72).ToSKBitmap();
    }

    /// <summary>How far the managed heap, which also holds bitmaps, grew at most.</summary>
    static long PeakMemory(Action action) {
        GC.GetTotalMemory(forceFullCollection: true);
        return Peak(() => GC.GetTotalMemory(forceFullCollection: false), action);
    }

    /// <summary>
    /// Like <see cref="PeakMemory" />, but without what is no longer used. How much of that the
    /// heap holds depends on earlier tests: the larger they made it, the later it is collected.
    /// </summary>
    internal static long PeakLiveMemory(Action action) => Peak(
        () => {
            GC.Collect();
            // As of the collection, so without what became garbage after it.
            var heap = GC.GetGCMemoryInfo(GCKind.FullBlocking);
            return heap.HeapSizeBytes - heap.FragmentedBytes;
        },
        action
    );

    static long Peak(Func<long> measure, Action action) {
        var start = measure();
        var peak = start;
        using var done = new ManualResetEventSlim();
        var watcher = new Thread(() => {
            do peak = Math.Max(peak, measure());
            while (!done.Wait(2));
        });
        watcher.Start();
        try {
            action();
        } finally {
            done.Set();
            watcher.Join();
        }
        return peak - start;
    }

    /// <summary>
    /// The text over and over, for so many megabytes. One megabyte is compressed
    /// and repeated: after a flush, a deflate block does not depend on its place.
    /// </summary>
    static byte[] Deflated(string text, int megabytes) {
        using var block = new MemoryStream();
        using var deflate = new DeflateStream(block, CompressionLevel.SmallestSize);
        deflate.Write(Bytes(string.Concat(Enumerable.Repeat(text, (int)Megabyte / text.Length))));
        deflate.Flush();
        var once = block.ToArray();
        using var data = new MemoryStream();
        data.Write([0x78, 0xda]);
        for (var i = 0; i < megabytes; i++) {
            data.Write(once);
        }
        data.Write([0x03, 0x00]); // an empty last block
        return data.ToArray();
    }

    internal static byte[] Bytes(string text) => Encoding.Latin1.GetBytes(text);

    internal static byte[] Stream(string entries, byte[] data) => [
        .. Bytes($"<<{entries}/Length {data.Length}>>\nstream\n"),
        .. data,
        .. Bytes("\nendstream"),
    ];

    /// <summary>A PDF with one page. The given objects are numbered from 4.</summary>
    internal static byte[] Pdf(string page, string contents, params byte[][] objects) {
        using var pdf = new MemoryStream();
        var offsets = new List<long>();
        pdf.Write(Bytes("%PDF-1.7\n"));
        foreach (var body in (byte[][])
            [
                Bytes("<</Type/Catalog/Pages 2 0 R>>"),
                Bytes("<</Type/Pages/Kids[3 0 R]/Count 1>>"),
                Bytes($"<</Type/Page/Parent 2 0 R{page}/Contents {contents}>>"),
                .. objects,
            ]
        ) {
            offsets.Add(pdf.Position);
            pdf.Write([.. Bytes($"{offsets.Count} 0 obj\n"), .. body, .. Bytes("\nendobj\n")]);
        }
        var table = pdf.Position;
        pdf.Write(
            Bytes(
                $"xref\n0 {offsets.Count + 1}\n0000000000 65535 f \n"
                    + string.Concat(offsets.Select(offset => $"{offset:D10} 00000 n \n"))
                    + $"trailer\n<</Size {offsets.Count + 1}/Root 1 0 R>>\nstartxref\n{table}\n%%EOF"
            )
        );
        return pdf.ToArray();
    }
}
