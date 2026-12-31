// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

using DripSharp.PdfCarton.Fonts.Ttf;
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.PdModel.Font;
using DripSharp.PdfCarton.Rendering;
using DripSharp.PdfCarton.Text;
using SkiaSharp;
using Xunit;
using static DripSharp.PdfCarton.Tests.AttackFileTests;

namespace DripSharp.PdfCarton.Tests;

/// <summary>Small subtables of a TrueType cmap that each take a lot of memory.</summary>
public sealed class CmapMemoryTests {
    const int Glyphs = 65535;

    const long Megabyte = 1024 * 1024;

    // Most of what the largest number of entries takes. A single subtable of format 4 takes about 8 MB.
    const long MostBytes = 256 * Megabyte;

    // The numbers of records are low enough that a failure does not use up the memory of the computer.
    [Theory]
    [InlineData("4, all codes", 30)]
    [InlineData("4, one code", 400)]
    [InlineData("0, overlapping", 6000)]
    [InlineData("2, no codes", 400)]
    [InlineData("2, overlapping", 30)]
    [InlineData("6, overlapping", 30)]
    [InlineData("8, all codes", 30)]
    [InlineData("12, overlapping", 200)]
    [InlineData("13, overlapping", 200)]
    public void DistinctSubtablesStayWithinOneTotal(string subtables, int records) {
        var font = TrueTypeFont(Glyphs, Cmap(subtables, records));

        var allocated =
            Allocated(() => Assert.Throws<LimitExceededException>(() => Parse(font).Dispose()));

        Assert.InRange(allocated, 0, MostBytes);
    }

    [Fact]
    public void SubtablesWithinTheTotalAreAllRead() {
        // More subtables with all codes of format 4 than any real font has.
        using var font = Parse(TrueTypeFont(Glyphs, Cmap("4, all codes", 12)));

        Assert.Equal(12, font.Cmap.Cmaps.Length);
        Assert.All(
            font.Cmap.Cmaps,
            cmap => {
                Assert.Equal(65534, cmap.GetGlyphId(65534));
                Assert.Equal(['A'], cmap.GetCharCodes('A'));
            }
        );
    }

    [Fact]
    public void EachFontHasTheWholeTotal() {
        var font = TrueTypeFont(Glyphs, Cmap("4, all codes", 12));

        for (var i = 0; i < 3; i++) {
            using var parsed = Parse(font);
            Assert.Equal('A', parsed.Cmap.Cmaps[11].GetGlyphId('A'));
        }
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void AFontOverTheTotalIsReplacedAndTheRestOfThePageIsDrawn(bool simple) {
        using var document =
            Loader.LoadPDF(FontPage(TrueTypeFont(Glyphs, Cmap("4, all codes", 30)), simple));

        var font = document.GetPage(0).Resources.GetFont(Cos.COSName.GetPDFName("F"));
        Assert.True(font.IsDamaged);
        Assert.False(font.IsEmbedded);
        new PDFTextStripper().GetText(document);
        using var page = new PDFRenderer(document).RenderImage(0).ToSKBitmap();
        Assert.Equal(SKColors.Red, page.GetPixel(5, 95));
    }

    static TrueTypeFont Parse(byte[] font) => new TTFParser(true).Parse(new RandomAccessReadBuffer(font));

    /// <summary>A cmap table whose records all have an offset of their own.</summary>
    static byte[] Cmap(string subtables, int records) {
        // The step is from one subtable to the next. What follows the last one is for the glyphs of all.
        var (subtable, step, end) = subtables switch {
            // The codes 0 to 65534. The second segment is the one that ends the table.
            "4, all codes" => (
                Words(4, 32, 0, 4, 0, 0, 0, 65534, 65535, 0, 0, 65535, 0, 1, 0, 0),
                32,
                0
            ),
            // The code 1 has the last glyph.
            "4, one code" => (Words(4, 24, 0, 2, 0, 0, 0, 1, 0, 1, 65533, 0), 24, 0),
            // Zeros are a subtable of format 0 wherever it starts.
            "0, overlapping" => (new byte[2], 2, 262),
            // A single subheader without codes.
            "2, no codes" => (Words([2, 0, 0, .. new int[256], 0, 0, 0, 2]), 526, 0),
            "2, overlapping" => (Words([2, 0, 0, .. new int[256], 0, 65535, 0, 2]), 526, 131070),
            "6, overlapping" => (Words(6, 0, 0, 0, 65535), 10, 131070),
            "8, all codes" => (
                (byte[])
                    [.. Words(8, 0, 0, 0, 0, 0), .. new byte[8192], .. BigEndian32(1, 0, 65534, 0)],
                8220,
                0
            ),
            // The groups after the first few are zeros.
            "12, overlapping" => (CmapGroupsHeader(12), 16, 240_000),
            "13, overlapping" => (CmapGroupsHeader(13), 16, 240_000),
            _ => throw new ArgumentException(subtables),
        };
        return [
            .. Words(0, records),
            .. Enumerable
                .Range(0, records)
                .SelectMany(i => BigEndian32((3 << 16) + 10, 4 + 8 * records + i * step)),
            .. Enumerable.Repeat(subtable, records).SelectMany(copy => copy),
            .. new byte[end],
        ];
    }

    // Each has 20,000 groups, which are the headers that follow and then zeros. The codes in them are
    // valid, and some of the groups are empty.
    static byte[] CmapGroupsHeader(int format) => [
        .. Words(format, 0),
        .. BigEndian32(0, 0, 20_000),
    ];

    static byte[] Words(params int[] values) => [
        .. values.SelectMany(value => (byte[])[(byte)(value >> 8), (byte)value]),
    ];

    static byte[] FontPage(byte[] font, bool simple) => Pdf(
        "/MediaBox[0 0 100 100]/Resources<</Font<</F 5 0 R>>>>",
        "4 0 R",
        Stream("", Bytes("BT /F 10 Tf 10 50 Td <0041> Tj ET 1 0 0 rg 0 0 10 10 re f")),
        Bytes(
            simple
                ? "<</Type/Font/Subtype/TrueType/BaseFont/X/FontDescriptor 6 0 R>>"
                : "<</Type/Font/Subtype/Type0/BaseFont/X/Encoding/Identity-H/DescendantFonts["
                    + "<</Type/Font/Subtype/CIDFontType2/BaseFont/X/CIDToGIDMap/Identity"
                    + "/CIDSystemInfo<</Registry(Adobe)/Ordering(Identity)/Supplement 0>>"
                    + "/FontDescriptor 6 0 R>>]>>"
        ),
        Bytes("<</Type/FontDescriptor/FontName/X/Flags 32/FontFile2 7 0 R>>"),
        Stream($"/Length1 {font.Length}", font)
    );
}
