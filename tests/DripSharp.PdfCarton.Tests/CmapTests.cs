// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

using DripSharp.PdfCarton.Fonts.Ttf;
using DripSharp.PdfCarton.IO;
using Xunit;
using static DripSharp.PdfCarton.Tests.AttackFileTests;

namespace DripSharp.PdfCarton.Tests;

/// <summary>The groups of TrueType cmaps of format 12 and 13, which are kept as ranges.</summary>
public sealed class CmapTests {
    const int Glyphs = 40;

    // As in PDFBox, which writes every code of every group into one map.
    [Theory]
    [InlineData(12)]
    [InlineData(13)]
    public void GroupsMapLikeOneEntryForEachCode(int format) {
        const int codes = 120;
        var random = new Random(17);
        for (var round = 0; round < 500; round++) {
            var groups = Enumerable
                .Range(0, random.Next(12))
                .Select(_ => {
                    var first = random.Next(codes);
                    var last = Math.Min(codes - 1, first + random.Next(30));
                    // Some groups of format 12 go beyond the glyphs of the font.
                    return (first, last, random.Next(format == 12 ? Glyphs + 5 : Glyphs));
                })
                .ToArray();
            var glyphs = new Dictionary<int, int>();
            var lastCodes = new Dictionary<int, int>();
            foreach (var (first, last, glyph) in groups) {
                for (var code = first; code <= last; code++) {
                    var mapped = format == 12 ? glyph + code - first : glyph;
                    if (mapped < Glyphs) {
                        glyphs[code] = mapped;
                        lastCodes[mapped] = code;
                    }
                }
            }

            var cmap = Read(CmapGroups(format, groups));

            for (var code = -1; code <= codes; code++) {
                Assert.Equal(glyphs.GetValueOrDefault(code), cmap.GetGlyphId(code));
            }
            for (var glyph = -1; glyph <= Glyphs; glyph++) {
                // Format 13 only keeps the last code of a glyph.
                int[] expected = format == 12
                    ? [
                        .. glyphs
                            .Where(entry => entry.Value == glyph)
                            .Select(entry => entry.Key)
                            .Order(),
                    ]
                    : lastCodes.TryGetValue(glyph, out var code)
                        ? [code]
                        : [];
                Assert.Equal(expected.Length == 0 ? null : expected, cmap.GetCharCodes(glyph));
            }
        }
    }

    [Fact]
    public void AGroupOfFormat13WithAGlyphTheFontLacksIsLeftOut() {
        var cmap = Read(CmapGroups(13, ('A', 'B', 1), ('C', 'D', Glyphs)));

        Assert.Equal(1, cmap.GetGlyphId('B'));
        Assert.Equal(0, cmap.GetGlyphId('C'));
        Assert.Null(cmap.GetCharCodes(Glyphs));
    }

    [Fact]
    public void RecordsThatShareASubtableKeepTheirOwnEncoding() {
        var subtable = CmapGroups(12, ('A', 'Z', 1));
        var table = Cmap(2, true, subtable);
        table[5] = 0; // The first record is for platform 0, not 3.

        using var font = Parse(table);

        Assert.Equal([0, 3], font.Cmap.Cmaps.Select(cmap => cmap.PlatformId));
        Assert.All(
            font.Cmap.Cmaps,
            cmap => {
                Assert.Equal(2, cmap.GetGlyphId('B'));
                Assert.Equal(['B'], cmap.GetCharCodes(2));
            }
        );
    }

    static CmapSubtable Read(byte[] subtable) {
        using var font = Parse(Cmap(1, true, subtable));
        return font.Cmap.Cmaps.Single();
    }

    static TrueTypeFont Parse(byte[] cmap) =>
        new TTFParser(true).Parse(new RandomAccessReadBuffer(TrueTypeFont(Glyphs, cmap)));
}
