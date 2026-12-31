// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Fonts.Cff;
using DripSharp.PdfCarton.Fonts.Ttf;
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.Text;
using SkiaSharp;
using Xunit;
using static DripSharp.PdfCarton.Tests.AttackFileTests;

namespace DripSharp.PdfCarton.Tests;

/// <summary>
/// CFF fonts with a negative offset in an INDEX. The difference to the next offset is the length of
/// an item, so a font of a few bytes could ask for an item of up to 2 GB.
/// </summary>
public sealed class CffIndexOffsetTests {
    // Up to -2^31 is possible. This is enough to show, and does not use up the memory of the other tests.
    const int Negative = -200_000_000;

    const string Refused = "illegal offset value -200000000 in CFF font";

    const long MaxAllocated = 20L << 20;

    public enum Part {
        None,
        Names,
        TopDicts,
        Strings,
        GlobalSubrs,
        CharStrings,
    }

    [Fact]
    public void TheFontIsValidWithoutTheNegativeOffset() {
        var font = new CFFParser().ParseFirst(new RandomAccessReadBuffer(Font(Part.None)));

        Assert.Equal("X", font.Name);
        Assert.Equal(1, font.NumCharStrings);
        Assert.False(LoadedFontIsDamaged(Page(Font(Part.None), cid: false)));
        Assert.False(LoadedFontIsDamaged(Page(Font(Part.None), cid: true)));
    }

    [Theory]
    [InlineData(Part.Names)]
    [InlineData(Part.TopDicts)]
    [InlineData(Part.Strings)]
    [InlineData(Part.GlobalSubrs)]
    [InlineData(Part.CharStrings)]
    public void NegativeOffsetsAreRefused(Part part) {
        var cff = Font(part);

        var allocated = Allocated(() => {
            var error = Assert.Throws<IOException>(() =>
                new CFFParser().ParseFirst(new RandomAccessReadBuffer(cff))
            );
            Assert.Equal(Refused, error.Message);
            error = Assert.Throws<IOException>(() => new CFFParser().ParseFirst(cff, null));
            Assert.Equal(Refused, error.Message);
        });

        Assert.InRange(allocated, 0, MaxAllocated);
    }

    // This is how installed OpenType fonts are read to list them.
    [Theory]
    [InlineData(Part.Names)]
    [InlineData(Part.TopDicts)]
    [InlineData(Part.Strings)]
    public void NegativeOffsetsAreRefusedWhenOnlyTheHeadersAreRead(Part part) {
        var cff = Font(part);

        var allocated = Allocated(() => {
            var error = Assert.Throws<IOException>(() => new CFFParser().ParseFirstSubFontROS(
                new RandomAccessReadBuffer(cff),
                new FontHeaders()
            ));
            Assert.Equal(Refused, error.Message);
        });

        Assert.InRange(allocated, 0, MaxAllocated);
    }

    [Theory]
    [InlineData(Part.Names, false)]
    [InlineData(Part.Names, true)]
    [InlineData(Part.CharStrings, false)]
    [InlineData(Part.CharStrings, true)]
    public void APageWithSuchAFontIsDrawnWithASubstitute(Part part, bool cid) {
        var pdf = Page(Font(part), cid);

        // The first time also looks for the fonts of the computer.
        ReadText();
        Assert.InRange(Allocated(ReadText), 0, MaxAllocated);

        // What follows the text is drawn too.
        using var page = RenderPage(pdf);
        Assert.Equal(SKColors.Black, page.GetPixel(85, 15));

        void ReadText() {
            Assert.True(LoadedFontIsDamaged(pdf));
            using var document = Loader.LoadPDF(pdf);
            Assert.Equal("A", new PDFTextStripper().GetText(document).Trim());
        }
    }

    static bool LoadedFontIsDamaged(byte[] pdf) {
        using var document = Loader.LoadPDF(pdf);
        var font = document.GetPage(0).Resources.GetFont(COSName.GetPDFName("F"));
        Assert.Equal(font.IsDamaged, !font.IsEmbedded);
        return font.IsDamaged;
    }

    /// <summary>A font with one empty glyph, and negative offsets in the given part.</summary>
    static byte[] Font(Part hostile) {
        // CharStrings, with a number that always takes five bytes, and an empty Private
        static byte[] Top(int charStrings) => [29, .. BigEndian32(charStrings), 17, 139, 139, 18];

        byte[] start = [1, 0, 4, 4, .. Index(Part.Names, (byte)'X')];
        byte[] rest = [.. Index(Part.Strings, (byte)'Y'), .. Index(Part.GlobalSubrs, 11)];
        var charStrings = start.Length + Index(Part.TopDicts, Top(0)).Length + rest.Length;
        return [
            .. start,
            .. Index(Part.TopDicts, Top(charStrings)),
            .. rest,
            .. Index(Part.CharStrings, 14),
        ];

        // The first and the last offset of the hostile one are the same, so in all it seems to be empty.
        byte[] Index(Part part, params byte[] item) => part == hostile
            ? [0, 2, 4, .. BigEndian32(Negative, 1, Negative), .. item]
            : [0, 1, 4, .. BigEndian32(1, 1 + item.Length), .. item];
    }

    static byte[] Page(byte[] cff, bool cid) => Pdf(
        "/MediaBox[0 0 100 100]/Resources<</Font<</F 5 0 R>>>>",
        "4 0 R",
        Stream(
            "",
            Bytes($"BT /F 40 Tf 10 50 Td {(cid ? "<0000>" : "(A)")} Tj ET 80 80 10 10 re f")
        ),
        Bytes(
            cid
                ? "<</Type/Font/BaseFont/X/Subtype/Type0/Encoding/Identity-H/ToUnicode 8 0 R/DescendantFonts[<</Type/Font"
                    + "/Subtype/CIDFontType0/BaseFont/X/CIDSystemInfo<</Registry(Adobe)/Ordering(Identity)"
                    + "/Supplement 0>>/FontDescriptor 6 0 R>>]>>"
                : "<</Type/Font/Subtype/Type1/BaseFont/X/Encoding/WinAnsiEncoding/FirstChar 65/LastChar 65"
                    + "/Widths[500]/FontDescriptor 6 0 R>>"
        ),
        Bytes("<</Type/FontDescriptor/FontName/X/Flags 32/FontFile3 7 0 R>>"),
        Stream(cid ? "/Subtype/CIDFontType0C" : "/Subtype/Type1C", cff),
        Stream(
            "",
            Bytes("1 begincodespacerange <0000> <ffff> endcodespacerange 1 beginbfchar <0000> <0041> endbfchar")
        )
    );
}
