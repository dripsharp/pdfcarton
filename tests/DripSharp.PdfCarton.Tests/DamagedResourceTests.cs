// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

using System.Text;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Filters;
using DripSharp.PdfCarton.Fonts.Cff;
using DripSharp.PdfCarton.Fonts.Cmap;
using DripSharp.PdfCarton.Fonts.Ttf;
using DripSharp.PdfCarton.Fonts.Type1;
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.PdModel;
using DripSharp.PdfCarton.PdModel.Font;
using DripSharp.PdfCarton.PdModel.Graphics.Color;
using DripSharp.PdfCarton.Text;
using DripSharp.PdfCarton.Util;
using SkiaSharp;
using Xunit;
using static DripSharp.PdfCarton.Tests.AttackFileTests;

namespace DripSharp.PdfCarton.Tests;

/// <summary>
/// Damaged fonts, colour spaces, images and matrices end with an IOException, or are left out with
/// a warning, and the rest of the page is still read.
/// </summary>
public sealed class DamagedResourceTests : IDisposable {
    readonly SettingsTests.Messages messages = new();

    public DamagedResourceTests() => PdfCartonSettings.LoggerFactory = messages;

    public void Dispose() => PdfCartonSettings.LoggerFactory = null;

    // ---------- Fonts ----------

    [Theory]
    [InlineData("", "10")] // callsubr without a number
    [InlineData("", "255 0 1 0 0 10")] // with a number that is not whole
    [InlineData("", "1 10")] // with the result of an operator
    [InlineData("", "139 10")] // a subroutine that is not there
    [InlineData("", "32 10")] // a missing entry
    [InlineData("", "32 29")] // the same for callgsubr
    [InlineData("", "28 128 0 10")] // below the first one
    [InlineData("11", "32 10 10")] // after a subroutine that leaves nothing
    public void AType2SubroutineThatIsNotThereIsAnIOException(string subroutine, string program) {
        byte[][] subroutines = [subroutine == "" ? null! : Numbers(subroutine)];

        Assert.ThrowsAny<IOException>(() =>
            new Type2CharStringParser("X").Parse(Numbers(program), subroutines, subroutines, "A")
        );
    }

    [Theory]
    [InlineData("139 10")] // a missing entry
    [InlineData("10")] // callsubr without a number
    [InlineData("12 16")] // callothersubr without numbers
    [InlineData("9 9 9 12 16")] // with operators in their place
    [InlineData("9 9 12 12 140 142 12 16")] // div of operators
    public void ADamagedType1CharstringIsAnIOException(string program) =>
        Assert.ThrowsAny<IOException>(() =>
            new Type1CharStringParser("X").Parse(Numbers(program), [null!], "A")
        );

    // The last one has a string of a negative length.
    [Theory]
    [InlineData("/Subrs 1 array dup -1 5 RD abcde NP ND\n")]
    [InlineData("/BlueFuzz /X def\n")]
    [InlineData("/Subrs 1 array dup 0 -5 RD abcde NP ND\n")]
    public void ADamagedType1FontIsReplaced(string entries) {
        var (clear, encrypted) = Type1(Bytes(entries));
        Assert.ThrowsAny<IOException>(() => Type1Font.CreateWithSegments(clear, encrypted));
        var pdf = Type1Page(clear, encrypted);

        Assert.Equal("A", TextOf(pdf));
        RenderPage(pdf).Dispose();
        Assert.Contains(
            messages.All,
            message => message.Contains("Can't read the embedded Type1 font")
        );
    }

    [Fact]
    public void AType1FontWithoutTokensIsAnIOException() {
        var (_, encrypted) = Type1([]);

        Assert.ThrowsAny<IOException>(() => Type1Font.CreateWithSegments(Bytes("%!"), encrypted));
    }

    // One with a command that no glyph can have there. The parser cannot tell.
    [Fact]
    public void AGlyphEndsAtACommandThatCannotBeDrawn() {
        List<object> sequence = [
            0,
            500,
            CharStringCommand.GetInstance(13),
            .. Enum
                .GetValues<Type1KeyWord>()
                .Select(keyWord =>
                    CharStringCommand.GetInstance((int)keyWord >> 8, (int)keyWord & 255)
                ),
        ];

        var glyph = new Type1CharString(null!, "X", "A", sequence);

        Assert.Equal(500, glyph.Width);
        Assert.Equal(500, glyph.Width);
    }

    [Fact]
    public void ADamagedGlyphOfACffFontIsLeftOut() {
        // The .notdef glyph, and an A that divides operators.
        var font = CffFont([
            [14],
            [21, 21, 139, 12, 12, 14],
        ]);
        var pdf = FontPage(
            "<</Type/Font/Subtype/Type1/BaseFont/X/FirstChar 65/LastChar 65/Widths[500]"
                + "/FontDescriptor<</Type/FontDescriptor/FontName/X/Flags 32/FontFile3 6 0 R>>>>",
            Stream("/Subtype/Type1C", font)
        );

        Assert.Equal("A", TextOf(pdf));
        AssertRedSquare(pdf);
    }

    [Theory]
    [InlineData("1 beginbfrange <00> <01> [1 2] endbfrange")]
    [InlineData("1 beginbfrange <00> <01> [/A /B] endbfrange")]
    [InlineData("1 begincodespacerange <0000> <ff> endcodespacerange")]
    public void ADamagedCMapIsAnIOException(string cmap) => Assert.ThrowsAny<IOException>(() =>
        new CMapParser().Parse(new RandomAccessReadBuffer(Bytes(cmap)))
    );

    [Theory]
    [InlineData("")]
    [InlineData("1 begincodespacerange <> <> endcodespacerange")]
    public void ACMapWithoutCodesIsAnIOExceptionWhenItReadsOne(string cmap) {
        var parsed = new CMapParser().Parse(new RandomAccessReadBuffer(Bytes(cmap)));

        Assert.ThrowsAny<IOException>(() => parsed.ReadCode(new MemoryStream([1, 2, 3, 4])));
    }

    [Fact]
    public void ATrueTypeFontWithoutACmapHasNoGlyphForAUnicodeName() {
        var data = TrueTypeFont(3, BigEndian32(0));
        data.AsSpan(data.AsSpan().IndexOf("cmap"u8), 4).Fill((byte)'x');

        using var font = new TTFParser(true).Parse(new RandomAccessReadBuffer(data));

        Assert.Equal(0, font.NameToGID("uni0041"));
        Assert.Equal(2, font.NameToGID("g2"));
        Assert.Equal(0, font.NameToGID("g99999999999"));
    }

    // The guard of format 13, where the number of glyphs is one more than the last glyph.
    [Fact]
    public void AGlyphAfterTheLastOneIsNotInTheCmap() {
        byte[] cmap = [
            .. new byte[] { 0, 0, 0, 1, 0, 3, 0, 10 },
            .. BigEndian32(12),
            .. new byte[] { 0, 13, 0, 0 },
            .. BigEndian32(28, 0, 1, 65, 66, 3),
        ];

        using var font =
            new TTFParser(true).Parse(new RandomAccessReadBuffer(TrueTypeFont(3, cmap)));

        Assert.Equal(0, font.GetUnicodeCmapLookup(false).GetGlyphId(65));
        Assert.Null(font.GetUnicodeCmapLookup(false).GetCharCodes(3));
    }

    [Theory]
    [InlineData("/DW2[]")]
    [InlineData("/DW2[1]")]
    [InlineData("/W2[/X]")]
    [InlineData("/W2[1]")]
    [InlineData("/W2[1 /X 3 4 5]")]
    [InlineData("/W2[1 2 3]")]
    [InlineData("/W2[1 2 3 /X 5]")]
    [InlineData("/W2[1[/X 2 3]]")]
    [InlineData("/W2[1[1 2]]")]
    public void DamagedVerticalMetricsAreLeftOut(string metrics) =>
        AssertRedSquare(VerticalFontPage(metrics));

    [Fact]
    public void WholeVerticalMetricsAreKeptNextToDamagedOnes() {
        using var document =
            Loader.LoadPDF(VerticalFontPage("/W2[/X 1[-1 2 3 -4 5 6 7]8 9 -10 11 12 13]"));
        var font = Assert
            .IsType<PDType0Font>(document.GetPage(0).Resources.GetFont(COSName.GetPDFName("F")))
            .DescendantFont;

        Assert.Equal(-1, font.GetVerticalDisplacementVectorY(1));
        Assert.Equal(-4, font.GetVerticalDisplacementVectorY(2));
        Assert.Equal(-1000, font.GetVerticalDisplacementVectorY(3));
        Assert.Equal(-10, font.GetVerticalDisplacementVectorY(8));
        Assert.Equal(-10, font.GetVerticalDisplacementVectorY(9));
        Assert.Equal(11, font.GetPositionVector(9).X);
        Assert.Equal(12, font.GetPositionVector(9).Y);
    }

    /// <summary>Changes a few bytes of a font many times. The seeds are fixed, so a failure repeats.</summary>
    [Theory]
    [InlineData("cff", "modules/fontbox/fonts/SourceSansProBold.otf")]
    [InlineData("otf", "modules/fontbox/fonts/SourceSansProBold.otf")]
    [InlineData("type1", "modules/pdfbox/fonts/n019003l.pfb")]
    [InlineData("cmap", "cmap/CMapTest")]
    [InlineData("ttf", "modules/pdfbox/fonts/PDFBOX-5484.ttf")]
    public void OnlyIOExceptionsLeaveTheFontParsers(string kind, string fixture) {
        PdfCartonSettings.LoggerFactory = null;
        var file = File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory, "Fixtures", fixture));
        var pfb = kind == "type1" ? new Fonts.Pfb.PfbParser(file) : null;
        var data = kind switch {
            "cff" => CffTable(file),
            "type1" => Decrypted(pfb!.Segment2),
            _ => file,
        };
        var refused = 0;
        for (var seed = 0; seed < 300; seed++) {
            var changed = Mutated(data, seed, kind);
            try {
                switch (kind) {
                    case "cff":
                        UseCff(new CFFParser().Parse(changed, new FontBytes(changed)));
                        break;
                    case "otf":
                        Use(new OTFParser(true).Parse(new RandomAccessReadBuffer(changed)));
                        break;
                    case "ttf":
                        Use(new TTFParser(true).Parse(new RandomAccessReadBuffer(changed)));
                        break;
                    case "type1":
                        Use(Type1Font.CreateWithSegments(pfb!.Segment1, Encrypted(changed)));
                        break;
                    default:
                        Use(new CMapParser().Parse(new RandomAccessReadBuffer(changed)));
                        break;
                }
            } catch (IOException) {
                refused++;
            } catch (Exception error) {
                Assert.Fail($"{kind} with seed {seed}: {error}");
            }
        }
        // Some changes are found, and others do no harm.
        Assert.InRange(refused, 1, 299);
    }

    // What is not about the font passes: the memory, the stack and the time of the page.
    [Theory]
    [InlineData(typeof(OutOfMemoryException))]
    [InlineData(typeof(InsufficientExecutionStackException))]
    [InlineData(typeof(PageLimitException))]
    [InlineData(typeof(TypeInitializationException))]
    public void OtherErrorsPassThroughTheFontParsers(Type type) {
        Exception error = type == typeof(PageLimitException)
            ? new PageLimitException("time")
            : type == typeof(TypeInitializationException)
                ? new TypeInitializationException("X", null)
                : (Exception)Activator.CreateInstance(type)!;

        Assert.Same(
            error,
            Assert.Throws(type, () => new CMapParser().Parse(new FailingInput(error)))
        );
        Assert.Same(
            error,
            Assert.Throws(type, () => new CFFParser().Parse(new FailingInput(error)))
        );
    }

    // ---------- Colour spaces and images ----------

    public static TheoryData<string> DamagedColorSpaces => [
        "/Pattern",
        "[/Pattern]",
        "[/Pattern /DeviceRGB]",
        "[/Indexed /Pattern 1 <000000FFFFFF>]",
        "[/Separation /X /Pattern 6 0 R]",
        "[/Separation /X /Pattern 7 0 R]",
        "[/DeviceN [/A] /Pattern 6 0 R]",
        "[/DeviceN [/A /B] /DeviceRGB]",
        "[/Separation /X]",
        "[/Indexed]",
        "[/CalRGB <</WhitePoint[1 1 1]/Gamma[1]>>]",
        "[/CalRGB <</WhitePoint[1 1 1]/Gamma[1 /X 1]>>]",
        "[/CalRGB <</WhitePoint[1 1 1]/Matrix[1 0 0]>>]",
        "[/CalRGB <</WhitePoint[1]>>]",
        "[/CalRGB]",
        "[/CalRGB 1]",
    ];

    [Theory]
    [MemberData(nameof(DamagedColorSpaces))]
    public void AnImageInADamagedColorSpaceIsLeftOut(string colorSpace) {
        // Black over red, with samples for up to three components.
        var pdf =
            ColorSpacePage(colorSpace, "1 0 0 rg 0 0 100 100 re f q 100 0 0 100 0 0 cm /I Do Q ");

        using (var page = RenderPage(pdf)) {
            Assert.Equal(SKColors.Red, page.GetPixel(80, 20));
            Assert.Equal(SKColors.Blue, page.GetPixel(20, 80));
        }
        Assert.NotEmpty(messages.All);

        using var document = Loader.LoadPDF(pdf);
        var image = Assert.IsType<PdModel.Graphics.Image.PDImageXObject>(
            document.GetPage(0).Resources.GetXObject(COSName.GetPDFName("I"))
        );
        Assert.ThrowsAny<IOException>(() => image.Image);
        // These need no conversion, so some spaces can still give them.
        Assert.True(Record.Exception(() => image.RawRaster) is null or IOException);
        Assert.True(Record.Exception(() => image.RawImage) is null or IOException);
    }

    [Theory]
    [MemberData(nameof(DamagedColorSpaces))]
    public void PaintingInADamagedColorSpaceIsLeftOutOrAnIOException(string colorSpace) {
        var error = Record.Exception(() => {
            using var page =
                RenderPage(ColorSpacePage(colorSpace, "/C cs 0.5 0.5 0.5 sc 50 50 50 50 re f "));
            Assert.Equal(SKColors.White, page.GetPixel(80, 20));
            Assert.Equal(SKColors.Blue, page.GetPixel(20, 80));
        });

        Assert.True(error is null or IOException, $"{error}");
    }

    [Fact]
    public void APaintInACalRgbSpaceWithShortArraysIsLeftOut() {
        using var page = RenderPage(
            ColorSpacePage(
                "[/CalRGB <</WhitePoint[1 1 1]/Matrix[1 0 0]>>]",
                "/C cs 0 0 0 sc 50 50 50 50 re f "
            )
        );

        Assert.Equal(SKColors.White, page.GetPixel(80, 20));
        Assert.Equal(SKColors.Blue, page.GetPixel(20, 80));
        Assert.Contains(messages.All, message => message.Contains("Color is left out"));
    }

    [Fact]
    public void AColorSpaceThatRefersToItselfKeepsItsOwnException() {
        var array = new COSArray();
        array.Add(COSName.Indexed);
        array.Add(array);
        array.Add(COSInteger.Get(1));
        array.Add(new COSString("abc"));

        Assert.Throws<InsufficientExecutionStackException>(() => PDColorSpace.Create(array));
    }

    [Theory]
    [InlineData("intent")]
    [InlineData("tags")]
    [InlineData("curve")]
    public void AnIccProfileWithNumbersThatAreTooLargeIsReplaced(string number) {
        var profile = IccRenderFixtures.RgbGammaProfile();
        var place = number switch {
            "intent" => 64,
            "tags" => 128,
            _ => profile.AsSpan().LastIndexOf("curv"u8) + 8,
        };
        Assert.True(place > 8);
        profile.AsSpan(place, 4).Fill(0xFF);
        // White, from the alternate space.
        var pdf = ColorSpacePage(
            "[/ICCBased 8 0 R]",
            "1 0 0 rg 0 0 100 100 re f q 100 0 0 100 0 0 cm /I Do Q ",
            Stream("/N 3/Alternate/DeviceRGB", profile),
            sample: 0xFF
        );

        using var page = RenderPage(pdf);

        Assert.Equal(SKColors.White, page.GetPixel(80, 20));
        Assert.Contains(
            messages.All,
            message => message.Contains("Can't read embedded ICC profile")
        );
    }

    [Fact]
    public void AJpegWithAnUnknownColorTransformIsLeftOut() {
        var jpeg =
            File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory, "Fixtures", "cmyk.jpg"));
        var adobe = jpeg.AsSpan().IndexOf("Adobe"u8);
        Assert.True(adobe > 0);
        jpeg[adobe + 11] = 7;

        var error = Assert.ThrowsAny<IOException>(() => new DCTFilter().Decode(
            new MemoryStream(jpeg),
            new MemoryStream(),
            new COSDictionary(),
            0
        ));
        Assert.Contains("colorTransform", error.Message);

        using var page = RenderPage(
            Pdf(
                "/MediaBox[0 0 100 100]/Resources<</XObject<</I 5 0 R>>>>",
                "4 0 R",
                Stream("", Bytes("1 0 0 rg 0 0 100 100 re f q 100 0 0 100 0 0 cm /I Do Q")),
                Stream(
                    "/Subtype/Image/Width 8/Height 8/ColorSpace/DeviceCMYK/BitsPerComponent 8/Filter/DCTDecode",
                    jpeg
                )
            )
        );
        Assert.Equal(SKColors.Red, page.GetPixel(50, 50));
    }

    // ---------- Matrices ----------

    // Without the point, this would be an integer, and those end much lower.
    static readonly string Huge = "1" + new string('0', 38) + ".0";

    static readonly string Tiny = "." + new string('0', 35) + "1";

    // Each is followed by a blue square and the text B, which must still be there.
    [Theory]
    [InlineData("q H 0 0 H 0 0 cm H 0 0 H 0 0 cm Q")]
    [InlineData("BT H 0 0 H 0 0 Tm H H Td ET")]
    [InlineData("BT H 0 0 H 0 0 Tm H H TD ET")]
    [InlineData("BT /F H Tf H 0 0 H 0 0 Tm (A) Tj ET")]
    [InlineData("BT /F H Tf H 0 0 H 0 0 Tm [1 (A)] TJ ET")]
    [InlineData("BT /F H Tf H 0 0 H 0 0 Tm (A) ' ET")]
    [InlineData("BT /T H Tf H 0 0 H 0 0 Tm (A) Tj ET")]
    [InlineData("q H 0 0 H 0 0 cm /Form Do Q")]
    [InlineData("q H 0 0 H 0 0 cm /Group Do Q")]
    [InlineData("q H 0 0 H 0 0 cm /Outer Do Q")]
    [InlineData("/FillTiling Do")]
    [InlineData("/StrokeTiling Do")]
    [InlineData("/FillShading Do")]
    [InlineData("q H 0 0 H 0 0 cm /Mask gs 50 50 50 50 re f Q")]
    public void AMatrixThatOverflowsLeavesTheRestOfThePage(string contents) {
        var pdf = MatrixPage(contents.Replace("H", Huge), "");

        AssertRedSquare(pdf);
        Assert.Contains(messages.All, message => message.Contains("illegal values"));
        Assert.Contains("B", TextOf(pdf));
    }

    [Theory]
    [InlineData("", "")]
    [InlineData("/F 16", "/Rotate 180")] // one that does not turn with the page
    public void AnAnnotationWhoseMatrixOverflowsIsLeftOut(string flags, string rotation) {
        var annotation = $"<</Type/Annot/Subtype/Stamp{flags}/Rect[0 0 {Huge} {Huge}]/AP<</N 8 0 R>>>>";
        var pdf = MatrixPage(
            "",
            $"{rotation}/Annots[{annotation}<</Type/Annot/Subtype/Stamp/Rect[50 50 100 100]/AP<</N 9 0 R>>>>]"
        );

        using var page = RenderPage(pdf);

        var turned = rotation != "";
        Assert.Equal(SKColors.Red, turned ? page.GetPixel(80, 20) : page.GetPixel(20, 80));
        Assert.Equal(SKColors.Lime, turned ? page.GetPixel(25, 75) : page.GetPixel(75, 25));
        Assert.Contains(messages.All, message => message.Contains("Annotation is left out"));
    }

    // Each fails after the page has changed something to draw it. The red square comes after it.
    [Theory]
    // The mask overflows once the group has its own transform.
    [InlineData("q 10 0 0 10 0 0 cm /Mask gs .1 0 0 .1 0 0 cm /Group Do Q", "illegal values")]
    [InlineData("q 10 0 0 10 0 0 cm /Mask gs .1 0 0 .1 0 0 cm /Image Do Q", "illegal values")]
    [InlineData("q 10 0 0 10 0 0 cm /Mask gs .1 0 0 .1 0 0 cm /Shading sh Q", "illegal values")]
    // The pattern overflows once its cell is open.
    [InlineData("/Tiled Do", "illegal values")]
    [InlineData("/DamagedSpaceGroup Do", "")]
    public void WhatFailsWhileItIsDrawnLeavesNothingBehind(string contents, string message) {
        const string rest =
            " q 20 0 0 20 5 60 cm /Smooth Do Q /RedGroup Do /Multiply Do 1 0 0 rg 0 0 50 50 re f";
        using var expected = RenderPage(StatePage(rest));
        using var page = RenderPage(StatePage(contents + rest));

        Assert.Equal(SKColors.Red, expected.GetPixel(20, 20));
        Assert.Equal(SKColors.Red, expected.GetPixel(65, 65));
        Assert.Equal(SKColors.Lime, expected.GetPixel(15, 85));
        Assert.Equal(expected.Bytes, page.Bytes);
        Assert.Contains(messages.All, text => text.Contains(message));
    }

    [Fact]
    public void AFormThatOverflowsKeepsThePathAroundIt() {
        var pdf =
            MatrixPage($"1 0 0 rg 60 60 30 30 re q {Huge} 0 0 {Huge} 0 0 cm /Form Do Q f", "");

        using var page = RenderPage(pdf);

        Assert.Equal(SKColors.Red, page.GetPixel(75, 25));
    }

    [Fact]
    public void MultiplyingMatricesStillThrowsAnArgumentException() {
        var large = new Matrix(1e38f, 0, 0, 1e38f, 0, 0);

        Assert.ThrowsAny<ArgumentException>(() => large.Multiply(large));
    }

    // ---------- Input ----------

    static byte[] MatrixPage(string contents, string entries) {
        var matrix = $"/Matrix[{Huge} 0 0 {Huge} 0 0]";
        const string box = "/BBox[0 0 9 9]";
        const string square = "0 1 0 rg 0 0 9 9 re f";
        return Pdf(
            $"/MediaBox[0 0 100 100]{entries}/Resources<<"
                + "/Font<</F<</Type/Font/Subtype/Type1/BaseFont/Helvetica>>"
                + "/T<</Type/Font/Subtype/Type3/FontBBox[0 0 9 9]/FontMatrix[1 0 0 1 0 0]/FirstChar 65/LastChar 65"
                + "/Widths[9]/Encoding<</Differences[65/A]>>/CharProcs<</A 7 0 R>>>>>>"
                + "/XObject<</Form 5 0 R/Group 6 0 R/Outer 10 0 R/FillTiling 12 0 R/StrokeTiling 13 0 R/FillShading 14 0 R>>"
                + $"/Pattern<</Tiling 11 0 R/Shading<</PatternType 2{matrix}/Shading<</ShadingType 2"
                + "/ColorSpace/DeviceGray/Coords[0 0 9 9]/Function<</FunctionType 2/Domain[0 1]/N 1>>>>>>>>"
                + "/ExtGState<</Mask<</SMask<</S/Alpha/G 6 0 R>>>>>>>>",
            "4 0 R",
            Stream("", Bytes(contents + " 1 0 0 rg 0 0 50 50 re f BT /F 9 Tf 60 10 Td (B) Tj ET")),
            Stream($"/Subtype/Form{box}{matrix}", Bytes(square)),
            Stream($"/Subtype/Form{box}{matrix}/Group<</S/Transparency>>", Bytes(square)),
            Stream("", Bytes("9 0 0 0 9 9 d1 " + square)),
            // A tiny one, which an annotation enlarges.
            Stream($"/Subtype/Form/BBox[0 0 {Tiny} {Tiny}]", Bytes(square)),
            Stream($"/Subtype/Form{box}", Bytes(square)),
            Stream(
                $"/Subtype/Form{box}/Resources<</XObject<</Form 5 0 R/Group 6 0 R>>>>",
                Bytes("/Form Do /Group Do " + square)
            ),
            Stream(
                $"/PatternType 1/PaintType 1/TilingType 1{box}/XStep 9/YStep 9/Resources<<>>{matrix}",
                Bytes(square)
            ),
            // The matrix of a pattern is multiplied with that of the form that paints with it.
            Stream(
                $"/Subtype/Form{box}/Matrix[10 0 0 10 0 0]",
                Bytes("/Pattern cs /Tiling scn 0 0 9 9 re f")
            ),
            Stream(
                $"/Subtype/Form{box}/Matrix[10 0 0 10 0 0]",
                Bytes("/Pattern CS /Tiling SCN 0 0 9 9 re S")
            ),
            Stream(
                $"/Subtype/Form{box}/Matrix[10 0 0 10 0 0]",
                Bytes("/Pattern cs /Shading scn 0 0 9 9 re f")
            )
        );
    }

    // On yellow, so that a group that multiplies shows what it was drawn over. The page is turned,
    // so that a transform without that shows.
    static byte[] StatePage(string contents) {
        const string box = "/BBox[0 0 9 9]";
        const string group = "/Subtype/Form/Group<</S/Transparency>>";
        var small = "." + new string('0', 19) + "1";
        var large = "1" + new string('0', 20) + ".0";
        return Pdf(
            "/MediaBox[0 0 100 100]/Rotate 90/Resources<</XObject<</Group 5 0 R/Image 7 0 R/Tiled 8 0 R"
                + "/DamagedSpaceGroup 10 0 R/RedGroup 11 0 R/Smooth 12 0 R/Multiply 13 0 R>>"
                + "/Shading<</Shading<</ShadingType 2/ColorSpace/DeviceGray/Coords[0 0 9 9]"
                + "/Function<</FunctionType 2/Domain[0 1]/N 1>>>>>>"
                + "/ExtGState<</Mask<</SMask<</S/Alpha/G 6 0 R>>>>>>>>",
            "4 0 R",
            Stream("", Bytes("1 1 0 rg 0 0 100 100 re f " + contents)),
            Stream($"{group}{box}", Bytes("0 0 9 9 re f")),
            Stream($"{group}{box}/Matrix[{Huge} 0 0 {Huge} 0 0]", Bytes("0 0 9 9 re f")),
            Stream("/Subtype/Image/Width 1/Height 1/BitsPerComponent 8/ColorSpace/DeviceGray", [0]),
            Stream(
                $"/Subtype/Form/BBox[0 0 {small} {small}]/Matrix[{large} 0 0 {large} 0 0]/Resources<</Pattern<</P 9 0 R>>>>",
                Bytes($"/Pattern cs /P scn 0 0 {small} {small} re f")
            ),
            Stream(
                $"/PatternType 1/PaintType 1/TilingType 1/BBox[0 0 {small} {small}]/XStep {small}/YStep {small}/Resources<<>>",
                Bytes($"0 0 {small} {small} re f")
            ),
            Stream($"/Subtype/Form{box}/Group<</S/Transparency/CS[/Separation]>>", []),
            Stream($"{group}/BBox[60 60 70 70]", Bytes("1 0 0 rg 60 60 10 10 re f")),
            Stream(
                "/Subtype/Image/Width 2/Height 2/BitsPerComponent 8/ColorSpace/DeviceGray/Interpolate true",
                [0, 255, 255, 0]
            ),
            // Not isolated, so it gets a copy of what is below it.
            Stream(
                $"{group}/BBox[80 10 90 20]/Resources<</ExtGState<</M<</BM/Multiply>>>>>>",
                Bytes("/M gs 0 1 1 rg 80 10 10 10 re f")
            )
        );
    }

    static byte[] ColorSpacePage(
        string colorSpace,
        string contents,
        byte[]? profile = null,
        byte sample = 0
    ) => Pdf(
        $"/MediaBox[0 0 100 100]/Resources<</XObject<</I 5 0 R>>/ColorSpace<</C {colorSpace}>>>>",
        "4 0 R",
        Stream("", Bytes(contents + "0 0 1 rg 0 0 50 50 re f")),
        Stream(
            $"/Subtype/Image/Width 1/Height 1/BitsPerComponent 8/ColorSpace {colorSpace}",
            [sample, sample, sample]
        ),
        Bytes("<</FunctionType 2/Domain[0 1]/C0[0 0 0]/C1[1 1 1]/N 1>>"),
        // This one says how many values it gives.
        Stream("/FunctionType 4/Domain[0 1]/Range[0 1]", Bytes("{ }")),
        profile ?? Bytes("null")
    );

    static byte[] FontPage(string font, byte[] file) => Pdf(
        "/MediaBox[0 0 100 100]/Resources<</Font<</F 5 0 R>>>>",
        "4 0 R",
        Stream("", Bytes("BT /F 50 Tf 10 60 Td (A) Tj ET 1 0 0 rg 0 0 50 50 re f")),
        Bytes(font),
        file
    );

    static byte[] VerticalFontPage(string metrics) => FontPage(
        "<</Type/Font/Subtype/Type0/BaseFont/X/Encoding/Identity-V/DescendantFonts["
            + $"<</Type/Font/Subtype/CIDFontType2/BaseFont/X/CIDToGIDMap/Identity{metrics}"
            + "/CIDSystemInfo<</Registry(Adobe)/Ordering(Identity)/Supplement 0>>"
            + "/FontDescriptor<</Type/FontDescriptor/FontName/X/Flags 4/FontFile2 6 0 R>>>>]>>",
        Stream("", TrueTypeFont(9, BigEndian32(0)))
    );

    static void AssertRedSquare(byte[] pdf) {
        using var page = RenderPage(pdf);
        Assert.Equal(SKColors.Red, page.GetPixel(20, 80));
    }

    static string TextOf(byte[] pdf) {
        using var document = Loader.LoadPDF(pdf);
        return new PDFTextStripper().GetText(document).Trim();
    }

    static byte[] Numbers(string bytes) => [.. bytes.Split(' ').Select(byte.Parse)];

    static byte[] CffTable(byte[] font) {
        var entry = font.AsSpan(font.AsSpan().IndexOf("CFF "u8));
        var offset = System.Buffers.Binary.BinaryPrimitives.ReadInt32BigEndian(entry[8..]);
        var length = System.Buffers.Binary.BinaryPrimitives.ReadInt32BigEndian(entry[12..]);
        return font[offset..(offset + length)];
    }

    static byte[] Encrypted(byte[] plain) => Crypt(plain, encrypt: true);

    static byte[] Decrypted(byte[] cipher) => Crypt(cipher, encrypt: false);

    static byte[] Crypt(byte[] data, bool encrypt) {
        var key = 55665;
        var output = new byte[data.Length];
        for (var i = 0; i < data.Length; i++) {
            output[i] = (byte)(data[i] ^ (key >> 8));
            key = (((encrypt ? output[i] : data[i]) + key) * 52845 + 22719) & 0xffff;
        }
        return output;
    }

    static readonly string[] CMapTokens = [
        "[",
        "]",
        "<<",
        ">>",
        "<",
        ">",
        "<>",
        "<00>",
        "<ffff>",
        "<ffffffffff>",
        "-1",
        "2000000000",
        "/X",
        "(",
        "beginbfrange",
        "endbfrange",
        "begincidrange",
        "beginbfchar",
        "begincodespacerange",
        "endcmap",
        "1.5",
    ];

    static byte[] Mutated(byte[] data, int seed, string kind) {
        var random = new Random(seed);
        var changed = (byte[])data.Clone();
        for (var change = random.Next(1, 5); change > 0; change--) {
            // Half of the changes are at the start, where the tables and dictionaries are.
            var end = random.Next(2) == 0 ? Math.Min(2000, changed.Length) : changed.Length;
            var place = random.Next(end - 4);
            if (kind == "cmap") {
                var token = Encoding.ASCII.GetBytes($" {CMapTokens[random.Next(CMapTokens.Length)]} ");
                var skipped = random.Next(2) * random.Next(20);
                changed = [
                    .. changed[..place],
                    .. token,
                    .. changed[Math.Min(changed.Length, place + skipped)..],
                ];
                continue;
            }
            byte[] value = random.Next(4) switch {
                0 => [(byte)random.Next(256)],
                1 => [0xFF, 0xFF, 0xFF, 0xFF],
                2 => [0, 0],
                _ => BigEndian32(random.Next()),
            };
            value.CopyTo(changed, place);
        }
        return changed;
    }

    // A glyph may fail, and then the others are still tried.
    static void Try(Action action) {
        try {
            action();
        } catch (IOException) { }
    }

    static void Use(TrueTypeFont font) {
        using (font) {
            var glyphs = font.NumberOfGlyphs;
            _ = font.Name;
            Try(() => _ = font.FontBBox);
            var lookup = font.GetUnicodeCmapLookup(false);
            for (var code = 0; lookup != null && code < 1000; code += 7) {
                lookup.GetGlyphId(code);
            }
            lookup?.GetCharCodes(glyphs - 1);
            foreach (var name in (string[])["A", "uni0041", "g5", "g99999999999"]) {
                Try(() => font.NameToGID(name));
                Try(() => font.GetPath(name));
                Try(() => font.GetWidth(name));
            }
            Try(() => _ = font.GsubData);
            font.Kerning?.GetHorizontalKerningSubtable(false)?.GetKerning(1, 2);
            if (font is OpenTypeFont { IsPostScript: true } openType) {
                if (openType.CFF?.Font is { } cff) {
                    UseCff([cff]);
                }
                return;
            }
            for (var glyph = 0; glyph < glyphs; glyph += Math.Max(1, glyphs / 50)) {
                font.GetAdvanceWidth(glyph);
                Try(() => _ = font.Glyph.GetGlyph(glyph)?.Path);
            }
        }
    }

    static void UseCff(IList<CFFFont> fonts) {
        foreach (var font in fonts) {
            _ = font.Name;
            _ = font.FontMatrix;
            Try(() => _ = font.FontBBox);
            for (var glyph = 0; glyph < font.NumCharStrings; glyph += 9) {
                Try(() => {
                    var program = font.GetType2CharString(glyph);
                    _ = program.Path;
                    _ = program.Width;
                });
            }
            Try(() => font.GetPath("A"));
        }
    }

    static void Use(Type1Font font) {
        Try(() => _ = font.FontBBox);
        foreach (var name in font.CharStringsDict.Keys) {
            Try(() => font.GetPath(name));
            Try(() => font.GetWidth(name));
        }
    }

    static void Use(CMap cmap) {
        for (var code = 0; code < 70_000; code += 137) {
            cmap.ToUnicode(code);
            cmap.ToCID(code);
        }
        cmap.GetCodesFromUnicode("A");
        var codes = new MemoryStream([0, 1, 255, 254, 128, 129, 65, 66, 255, 255, 255, 255]);
        while (codes.Position < codes.Length) {
            cmap.ReadCode(codes);
        }
    }

    sealed class FontBytes(byte[] data) : CFFParser.IByteSource {
        public byte[] GetBytes() => data;
    }

    sealed class FailingInput(Exception error) : RandomAccessReadBuffer(new byte[100]) {
        public override int Read() => throw error;

        public override int Read(byte[] b, int offset, int length) => throw error;
    }
}
