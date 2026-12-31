// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

using System.Buffers.Binary;
using System.Text;
using DripSharp.PdfCarton.Fonts;
using DripSharp.PdfCarton.Fonts.Ttf;
using DripSharp.PdfCarton.Fonts.Type1;
using DripSharp.PdfCarton.PdModel;
using DripSharp.PdfCarton.PdModel.Font;
using DripSharp.PdfCarton.Preflight;
using DripSharp.PdfCarton.Preflight.Font.Container;
using DripSharp.PdfCarton.Preflight.Font.Util;
using DripSharp.PdfCarton.Text;
using SkiaSharp;
using Xunit;
using static DripSharp.PdfCarton.Tests.AttackFileTests;

namespace DripSharp.PdfCarton.Tests;

/// <summary>
/// A subroutine of a Type 1 font whose number is outside of the array is left out with a warning.
/// No glyph can call it, so the font is still used.
/// </summary>
public sealed class Type1SubroutineIndexTests : IDisposable {
    const string Warning = "outside of the array";

    readonly SettingsTests.Messages messages = new();

    public Type1SubroutineIndexTests() => PdfCartonSettings.LoggerFactory = messages;

    public void Dispose() => PdfCartonSettings.LoggerFactory = null;

    public static TheoryData<string> IndexesOutside => [
        "-1",
        "-2147483648",
        "-99999999999999999999",
        "2",
        "2147483647",
        "99999999999999999999",
    ];

    [Theory]
    [MemberData(nameof(IndexesOutside))]
    public void ASubroutineOutsideOfTheArrayIsLeftOut(string index) {
        var (clear, encrypted) = Type1(Subroutines(index));
        Type1Font[] fonts = [
            Type1Font.CreateWithSegments(clear, encrypted),
            Type1Font.CreateWithPFB(Pfb(clear, encrypted)),
            Type1Font.CreateWithPFB(new MemoryStream(Pfb(clear, encrypted))),
        ];

        foreach (var font in fonts) {
            // The one after it is still read.
            Assert.Equal([null, "abcde"u8.ToArray()], font.SubrsArray);
            Assert.False(font.GetPath("A").IsEmpty);
        }
        Assert.Equal(fonts.Length, messages.All.Count(message => message.Contains(Warning)));
    }

    // Another font would show the B that the page has, as only this one knows that it is an A.
    [Theory]
    [MemberData(nameof(IndexesOutside))]
    public void ThePageIsReadWithTheEmbeddedFont(string index) {
        var (clear, encrypted) = Type1(Subroutines(index));
        clear = Replaced(
            clear,
            "/Encoding StandardEncoding def",
            "/Encoding 256 array\ndup 66 /A put\nreadonly def"
        );
        var pdf = Replaced(Type1Page(clear, encrypted), "(A) Tj", "(B) Tj");

        using (var document = Loader.LoadPDF(pdf)) {
            Assert.Equal("A", new PDFTextStripper().GetText(document).Trim());
            AssertEmbedded(document);
        }
        RenderPage(pdf).Dispose();
        Assert.Contains(messages.All, message => message.Contains(Warning));
    }

    // The glyph calls subroutine 0, which came with the number -1.
    [Fact]
    public void AGlyphThatNeedsTheSubroutineDoesNotEndThePage() {
        // 0 500 hsbw, 0 callsubr, endchar. It is not encrypted.
        byte[] glyph = [139, 248, 136, 13, 139, 10, 14];
        var (clear, encrypted) = Type1([
            .. Bytes("/lenIV -1 def\n"),
            .. Subroutines("-1"),
            .. Bytes($"2 index /CharStrings 1 dict dup begin\n/A {glyph.Length} RD "),
            .. glyph,
            .. Bytes(" ND\nend\n"),
        ]);
        var pdf = Replaced(
            Type1Page(clear, encrypted),
            "BT /F 50 Tf 10 10 Td (A) Tj ET",
            "BT /F 9 Tf(A)Tj ET 0 0 50 50re f"
        );

        using (var document = Loader.LoadPDF(pdf)) {
            Assert.Equal("A", new PDFTextStripper().GetText(document).Trim());
        }
        using var page = RenderPage(pdf);
        Assert.Equal(SKColors.Black, page.GetPixel(20, 80));
    }

    // Each leaves subroutine 0 empty. The last two are also in fonts without damage.
    public static TheoryData<string> EmptySlots => [
        "dup -1 5 RD abcde NP\n",
        "dup 2 5 RD abcde NP\n",
        "",
    ];

    // Without widths in the PDF font, the width comes from the glyph, which cannot be read.
    [Theory]
    [MemberData(nameof(EmptySlots))]
    public void AGlyphThatNeedsAnEmptySubroutineCanBeShownWithoutWidths(string entries) {
        var (clear, encrypted) = GlyphThatCallsSubroutine0(entries);
        var pdf = Page("", clear, encrypted);

        using (var document = Loader.LoadPDF(pdf)) {
            // The second A would be dropped as a copy if the first had no width.
            Assert.Equal("AA", new PDFTextStripper().GetText(document).Trim());
            AssertEmbedded(document);
        }
        Assert.Single(messages.All, message => message.Contains("No width for damaged glyph A"));
        using var page = RenderPage(pdf);
        Assert.Equal(SKColors.Black, page.GetPixel(20, 80));
    }

    [Theory]
    [MemberData(nameof(EmptySlots))]
    public void TheFontStillTellsThatTheGlyphIsDamaged(string entries) {
        var (clear, encrypted) = GlyphThatCallsSubroutine0(entries);
        using var document = Loader.LoadPDF(Page("", clear, encrypted));
        var font = OnlyFont(document);

        Assert.Equal(250, font.GetWidth('A'));
        Assert.Equal(0, font.GetHeight('A'));
        Assert.Throws<IOException>(() => font.GetWidthFromFont('A'));
        // Preflight must not accept the glyph because of the width that replaces its own.
        var error =
            Assert.Throws<GlyphException>(() => new Type1Container(font).CheckGlyphWidth('A'));
        Assert.Equal(PreflightConstants.ErrorFontsGlyph, error.ErrorCode);
    }

    // Drawing compares the widths of the PDF font with those of a font of the computer.
    [Theory]
    [InlineData("")]
    [InlineData("/FirstChar 65/LastChar 65/Widths[500]")]
    public void AFontOfTheComputerCanHaveAnEmptySubroutine(string widths) {
        var (clear, encrypted) = GlyphThatCallsSubroutine0("dup -1 5 RD abcde NP\n");
        var pdf = Page(widths, clear, encrypted, embedded: false);
        var mapper = FontMappers.Instance;
        FontMappers.Set(new OneFontMapper(Type1Font.CreateWithSegments(clear, encrypted)));
        try {
            using (var document = Loader.LoadPDF(pdf)) {
                Assert.False(OnlyFont(document).IsEmbedded);
                Assert.Equal("AA", new PDFTextStripper().GetText(document).Trim());
            }
            using var page = RenderPage(pdf);
            Assert.Equal(SKColors.Black, page.GetPixel(20, 80));
        } finally {
            FontMappers.Set(mapper);
        }
    }

    // A file can have very many of them.
    [Fact]
    public void OneWarningIsForAllSubroutinesOfTheArray() {
        const int count = 1000;
        var entries = string.Concat(Enumerable.Repeat("dup -1 5 RD abcde NP\n", count));
        var (clear, encrypted) = Type1(Bytes($"/Subrs {count} array\n{entries}ND\n"));

        var subroutines = Type1Font.CreateWithSegments(clear, encrypted).SubrsArray;

        Assert.Equal(count, subroutines.Count);
        Assert.All(subroutines, Assert.Null);
        Assert.Contains($"{count} subroutines", Assert.Single(messages.All));
    }

    // The numbers of an encoding are keys, so none is outside.
    [Fact]
    public void ANegativeCodeInTheEncodingDoesNoHarm() {
        var (clear, encrypted) = Type1([]);
        clear = Replaced(
            clear,
            "/Encoding StandardEncoding def",
            "/Encoding 1 array\ndup -1 /B put\ndup 65 /A put\nreadonly def"
        );

        using var document = Loader.LoadPDF(Type1Page(clear, encrypted));

        Assert.Equal("A", new PDFTextStripper().GetText(document).Trim());
        AssertEmbedded(document);
    }

    static PDType1Font OnlyFont(PDDocument document) {
        var resources = document.GetPage(0).Resources;
        return Assert.IsType<PDType1Font>(resources.GetFont(resources.FontNames.Single()));
    }

    /// <summary>A font of two subroutines with the glyph A: 0 500 hsbw, 0 callsubr, endchar.</summary>
    static (byte[] Clear, byte[] Encrypted) GlyphThatCallsSubroutine0(string entries) {
        byte[] glyph = [139, 248, 136, 13, 139, 10, 14];
        return Type1([
            .. Bytes($"/lenIV -1 def\n/Subrs 2 array\n{entries}ND\n"),
            .. Bytes($"2 index /CharStrings 1 dict dup begin\n/A {glyph.Length} RD "),
            .. glyph,
            .. Bytes(" ND\nend\n"),
        ]);
    }

    /// <summary>Shows A twice, and then fills a square.</summary>
    static byte[] Page(string widths, byte[] clear, byte[] encrypted, bool embedded = true) => Pdf(
        "/MediaBox[0 0 100 100]/Resources<</Font<</F 5 0 R>>>>",
        "4 0 R",
        Stream("", Bytes("BT /F 9 Tf 10 60 Td (AA) Tj ET 0 0 50 50 re f")),
        Bytes(
            $"<</Type/Font/Subtype/Type1/BaseFont/X{widths}/FontDescriptor"
                + "<</Type/FontDescriptor/FontName/X/Flags 32"
                + (embedded ? "/FontFile 6 0 R>>>>" : ">>>>")
        ),
        Stream(
            $"/Length1 {clear.Length}/Length2 {encrypted.Length}/Length3 0",
            [.. clear, .. encrypted]
        )
    );

    sealed class OneFontMapper(IFontBoxFont font) : IFontMapper {
        public FontMapping<IFontBoxFont> GetFontBoxFont(
            string baseFont,
            PDFontDescriptor descriptor
        ) => new(font, false);

        public FontMapping<TrueTypeFont> GetTrueTypeFont(
            string baseFont,
            PDFontDescriptor descriptor
        ) => throw new NotSupportedException();

        public CIDFontMapping GetCIDFont(
            string baseFont,
            PDFontDescriptor descriptor,
            PDCIDSystemInfo systemInfo
        ) => throw new NotSupportedException();
    }

    static void AssertEmbedded(PDDocument document) {
        var font = OnlyFont(document);
        Assert.True(font.IsEmbedded);
        Assert.False(font.IsDamaged);
    }

    /// <summary>Two subroutines without encryption. The first has the given number, the second is 1.</summary>
    static byte[] Subroutines(string index) => Bytes(
        $"/lenIV -1 def\n/Subrs 2 array\ndup {index} 5 RD 12345 NP\ndup 1 5 RD abcde NP\nND\n"
            + "/lenIV 4 def\n"
    );

    static byte[] Pfb(byte[] clear, byte[] encrypted) {
        return [.. Segment(1, clear), .. Segment(2, encrypted), 128, 3];

        static byte[] Segment(byte type, byte[] data) {
            var length = new byte[4];
            BinaryPrimitives.WriteInt32LittleEndian(length, data.Length);
            return [128, type, .. length, .. data];
        }
    }

    static byte[] Replaced(byte[] data, string old, string replacement) {
        var text = Encoding.Latin1.GetString(data);
        Assert.Contains(old, text);
        return Bytes(text.Replace(old, replacement));
    }
}
