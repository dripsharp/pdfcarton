// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.Fonts.Ttf;

public class TestCMapSubtable {
    internal virtual void TestPDFBox5328() {
        var expectedCharCodes = JavaCompat.AsList(19981, 63847);
        int gid = 8712;
        var fontFile = JavaCompat.NewJavaFile(
            Support.TestPath("fontbox", "target/fonts"),
            Support.TestPath("fontbox", "NotoSansSC-Regular.otf")
        );
        var otfParser = new OTFParser(false);
        var otf = otfParser.Parse(new RandomAccessReadBufferedFile(fontFile));
        var unicodeCmapLookup = otf.UnicodeCmapLookup;
        var charCodes = unicodeCmapLookup.GetCharCodes(gid);
        JavaAssertions.Equal(expectedCharCodes, charCodes, null);
        var cmapTable = otf.Cmap;
        var unicodeFullCmapTable =
            cmapTable.GetSubtable(CmapTable.PlatformUnicode, CmapTable.EncodingUnicode20Full);
        var unicodeBmpCmapTable =
            cmapTable.GetSubtable(CmapTable.PlatformUnicode, CmapTable.EncodingUnicode20Bmp);
        var unicodeBmpCharCodes = unicodeBmpCmapTable.GetCharCodes(gid);
        var unicodeFullCharCodes = unicodeFullCmapTable.GetCharCodes(gid);
        JavaAssertions.Equal(expectedCharCodes, unicodeBmpCharCodes, null);
        JavaAssertions.Equal(expectedCharCodes, unicodeFullCharCodes, null);
    }

    internal virtual void TestVerticalSubstitution() {
        var ipaFont = JavaCompat.NewJavaFile(
            Support.TestPath("fontbox", "target/fonts/ipag00303"),
            Support.TestPath("fontbox", "ipag.ttf")
        );
        var ttf = new TTFParser().Parse(new RandomAccessReadBufferedFile(ipaFont));
        var unicodeCmapLookup1 = ttf.UnicodeCmapLookup;
        var hgid1 = unicodeCmapLookup1.GetGlyphId((int)'\u300C');
        var hgid2 = unicodeCmapLookup1.GetGlyphId((int)'\u300D');
        ttf.EnableVerticalSubstitutions();
        var unicodeCmapLookup2 = ttf.UnicodeCmapLookup;
        var vgid1 = unicodeCmapLookup2.GetGlyphId((int)'\u300C');
        var vgid2 = unicodeCmapLookup2.GetGlyphId((int)'\u300D');
        JavaAssertions.Equal(441, hgid1, null);
        JavaAssertions.Equal(442, hgid2, null);
        JavaAssertions.Equal(7392, vgid1, null);
        JavaAssertions.Equal(7393, vgid2, null);
    }

    [Xunit.Fact]
    public void __Upstream_1724606095_17e858cb733c41b8() {
        try {
            TestPDFBox5328();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3627399493_4e37dff01c469cbe() {
        try {
            TestVerticalSubstitution();
        } finally { }
    }
}
