// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Fonts.Ttf;
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.Tests;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.Fonts.Cmap;

public class TestCMap {
    internal virtual void TestLookup() {
        var bs = new byte[] { (byte)0xC8 };
        var cMap = new CMap();
        cMap.AddCharMapping(bs, "a");
        JavaAssertions.Equal("a", cMap.ToUnicode(bs), null);
    }

    internal virtual void TestPDFBox3997() {
        using (var ttf = new TTFParser().Parse(
            new RandomAccessReadBufferedFile(
                Support.TestPath("fontbox", "target/fonts/NotoEmoji-Regular.ttf")
            )
        )) {
            var cmap = ttf.GetUnicodeCmapLookup(false);
            JavaAssertions.Equal(886, cmap.GetGlyphId(128641), null);
        }
    }

    [Xunit.Fact]
    public void __Upstream_3670123692_e14a4774b2d417c9() {
        try {
            TestLookup();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1724552495_2e4a79ed7f23a252() {
        try {
            TestPDFBox3997();
        } finally { }
    }
}
