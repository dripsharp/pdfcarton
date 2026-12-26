// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.Fonts.Ttf;

public class TestTTFParser {
    internal virtual void TestUTCDate() {
        var testFile = Support.TestFile(
            Support.TestPath("fontbox", "src/test/resources/ttf/LiberationSans-Regular.ttf")
        );
        var utc = JavaCompat.GetTimeZone("UTC");
        Support.SetDefaultTimeZone(
            JavaCompat.GetTimeZone(Support.TestPath("fontbox", "America/Los Angeles"))
        );
        var parser = new TTFParser();
        var ttf = parser.Parse(new RandomAccessReadBufferedFile(testFile));
        var created = ttf.Header.Created;
        JavaAssertions.Equal(JavaCompat.CalendarGetTimeZone(created), utc, null);
        DateTimeOffset? target = JavaCompat.CalendarInstance(utc);
        target = JavaCompat.CalendarSet(target, 2010, 5, 18, 10, 23, 22);
        target = JavaCompat.CalendarSet(target, 14, 0);
        JavaAssertions.Equal(target, created, null);
    }

    internal virtual void TestPostTable() {
        TrueTypeFont font;
        using (var @is = Support.ResourceStream(
            typeof(TestTTFParser),
            Support.TestPath("fontbox", "/ttf/LiberationSans-Regular.ttf")
        )) {
            var parser = new TTFParser();
            font = parser.Parse(new RandomAccessReadBuffer(@is));
        }
        var cmapTable = font.Cmap;
        JavaAssertions.NotNull(cmapTable, null);
        var cmaps = cmapTable.Cmaps;
        JavaAssertions.NotNull(cmaps, null);
        CmapSubtable cmap = null;
        foreach (var e in cmaps) {
            if (e.PlatformId == NameRecord.PlatformWindows
                && e.PlatformEncodingId == NameRecord.EncodingWindowsUnicodeBmp
            ) {
                cmap = e;
                break;
            }
        }
        JavaAssertions.NotNull(cmap, null);
        var post = font.PostScript;
        JavaAssertions.NotNull(post, null);
        var glyphNames = font.PostScript.GlyphNames;
        JavaAssertions.NotNull(glyphNames, null);
        var gid = cmap.GetGlyphId(8482);
        JavaAssertions.Equal("trademark", glyphNames[gid], null);
        gid = cmap.GetGlyphId(8364);
        JavaAssertions.Equal("Euro", glyphNames[gid], null);
    }

    [Xunit.Fact]
    public void __Upstream_0514455196_65f592dbc79f212b() {
        try {
            TestPostTable();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0687480448_2f5f29809b9b482e() {
        try {
            TestUTCDate();
        } finally { }
    }
}
