// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.Fonts.Cmap;

public class TestCMapParser {
    internal virtual void TestLookup() {
        string resourceDir = "src/test/resources/cmap";
        var inDir = Support.TestFile(Support.TestPath("fontbox", resourceDir));
        var cMap = new CMapParser().Parse(
            new RandomAccessReadBufferedFile(JavaCompat.NewJavaFile(inDir, "CMapTest"))
        );
        var bytes1 = new byte[] { (byte)0, (byte)1 };
        JavaAssertions.Equal(
            "A",
            cMap.ToUnicode(bytes1),
            "bytes 00 01 from bfrange <0001> <0005> <0041>"
        );
        var bytes2 = new byte[] { (byte)1, (byte)0 };
        string str2 = "0";
        JavaAssertions.Equal(
            str2,
            cMap.ToUnicode(bytes2),
            "bytes 01 00 from bfrange <0100> <0109> <0030>"
        );
        var bytes3 = new byte[] { (byte)1, (byte)32 };
        JavaAssertions.Equal(
            "P",
            cMap.ToUnicode(bytes3),
            "bytes 01 00 from bfrange <0100> <0109> <0030>"
        );
        var bytes4 = new byte[] { (byte)1, (byte)33 };
        JavaAssertions.Equal(
            "R",
            cMap.ToUnicode(bytes4),
            "bytes 01 00 from bfrange <0100> <0109> <0030>"
        );
        var bytes5 = new byte[] { (byte)0, (byte)10 };
        string str5 = "*";
        JavaAssertions.Equal(str5, cMap.ToUnicode(bytes5), "bytes 00 0A from bfchar <000A> <002A>");
        var bytes6 = new byte[] { (byte)1, (byte)10 };
        string str6 = "+";
        JavaAssertions.Equal(str6, cMap.ToUnicode(bytes6), "bytes 01 0A from bfchar <010A> <002B>");
        var cid1 = new byte[] { (byte)0, (byte)65 };
        JavaAssertions.Equal(65, cMap.ToCID(cid1), "CID 65 from cidrange <0000> <00ff> 0 ");
        var cid2 = new byte[] { (byte)1, (byte)24 };
        int strCID2 = 280;
        JavaAssertions.Equal(strCID2, cMap.ToCID(cid2), "CID 280 from cidrange <0100> <01ff> 256");
        var cid3 = new byte[] { (byte)2, (byte)8 };
        int strCID3 = 520;
        JavaAssertions.Equal(strCID3, cMap.ToCID(cid3), "CID 520 from cidchar <0208> 520");
        var cid4 = new byte[] { (byte)1, (byte)44 };
        int strCID4 = 300;
        JavaAssertions.Equal(strCID4, cMap.ToCID(cid4), "CID 300 from cidrange <0300> <0300> 300");
    }

    internal virtual void TestIdentity() {
        var cMap = new CMapParser().ParsePredefined("Identity-H");
        JavaAssertions.Equal(
            65,
            cMap.ToCID(new byte[] { (byte)0, (byte)65 }),
            "Indentity-H CID 65"
        );
        JavaAssertions.Equal(
            12345,
            cMap.ToCID(new byte[] { (byte)48, (byte)57 }),
            "Indentity-H CID 12345"
        );
        JavaAssertions.Equal(
            65535,
            cMap.ToCID(new byte[] { (byte)0xFF, (byte)0xFF }),
            "Indentity-H CID 0xFFFF"
        );
    }

    internal virtual void TestUniJIS_UTF16_H() {
        var cMap = new CMapParser().ParsePredefined("UniJIS-UTF16-H");
        JavaAssertions.Equal(694, cMap.ToCID(177), "UniJIS-UTF16-H CID 0xb1 -> 694");
        JavaAssertions.NotEqual(694, cMap.ToCID(177, 1), "UniJIS-UTF16-H CID 0xb1 -> 694");
        JavaAssertions.Equal(694, cMap.ToCID(177, 2), "UniJIS-UTF16-H CID 0x00b1 -> 694");
        JavaAssertions.Equal(
            694,
            cMap.ToCID(new byte[] { (byte)0, (byte)0xB1 }),
            "UniJIS-UTF16-H CID 0x00b1 -> 694"
        );
        JavaAssertions.Equal(
            20168,
            cMap.ToCID(new byte[] { (byte)0xD8, (byte)80, (byte)0xDC, (byte)75 }),
            "UniJIS-UTF16-H CID 0xd850dc4b -> 20168"
        );
        JavaAssertions.Equal(
            19223,
            cMap.ToCID(new byte[] { (byte)84, (byte)52 }),
            "UniJIS-UTF16-H CID 0x5434 -> 19223"
        );
        JavaAssertions.Equal(
            10006,
            cMap.ToCID(new byte[] { (byte)0xD8, (byte)60, (byte)0xDD, (byte)18 }),
            "UniJIS-UTF16-H CID 0xd83cdd12 -> 10006"
        );
    }

    internal virtual void TestUniJIS_UCS2_H() {
        var cMap = new CMapParser().ParsePredefined("UniJIS-UCS2-H");
        JavaAssertions.Equal(
            34,
            cMap.ToCID(new byte[] { (byte)0, (byte)65 }),
            "UniJIS-UCS2-H CID 65 -> 34"
        );
    }

    internal virtual void TestAdobe_GB1_UCS2() {
        var cMap = new CMapParser().ParsePredefined("Adobe-GB1-UCS2");
        JavaAssertions.Equal(
            "0",
            cMap.ToUnicode(new byte[] { (byte)0, (byte)17 }),
            "Adobe-GB1-UCS2 CID 0x11 -> \"0\""
        );
    }

    internal virtual void TestParserWithPoorWhitespace() {
        var cMap = new CMapParser().Parse(
            new RandomAccessReadBufferedFile(
                JavaCompat.NewJavaFile(
                    Support.TestPath("fontbox", "src/test/resources/cmap"),
                    "CMapNoWhitespace"
                )
            )
        );
        JavaAssertions.NotNull(cMap, "Failed to parse nasty CMap file");
    }

    internal virtual void TestParserWithMalformedbfrange1() {
        var cMap = new CMapParser().Parse(
            new RandomAccessReadBufferedFile(
                JavaCompat.NewJavaFile(
                    Support.TestPath("fontbox", "src/test/resources/cmap"),
                    "CMapMalformedbfrange1"
                )
            )
        );
        JavaAssertions.NotNull(cMap, "Failed to parse malformed CMap file");
        var bytes1 = new byte[] { (byte)0, (byte)1 };
        JavaAssertions.Equal(
            "A",
            cMap.ToUnicode(bytes1),
            "bytes 00 01 from bfrange <0001> <0009> <0041>"
        );
        var bytes2 = new byte[] { (byte)1, (byte)0 };
        JavaAssertions.Null(cMap.ToUnicode(bytes2), null);
    }

    internal virtual void TestParserWithMalformedbfrange2() {
        var cMap = new CMapParser().Parse(
            new RandomAccessReadBufferedFile(
                JavaCompat.NewJavaFile(
                    Support.TestPath("fontbox", "src/test/resources/cmap"),
                    "CMapMalformedbfrange2"
                )
            )
        );
        JavaAssertions.NotNull(cMap, "Failed to parse malformed CMap file");
        JavaAssertions.Equal(
            "0",
            cMap.ToUnicode(new byte[] { (byte)0, (byte)1 }),
            "bytes 00 01 from bfrange <0001> <0009> <0030>"
        );
        JavaAssertions.Equal(
            "A",
            cMap.ToUnicode(new byte[] { (byte)2, (byte)50 }),
            "bytes 02 32 from bfrange <0232> <0432> <0041>"
        );
        JavaAssertions.NotNull(cMap.ToUnicode(new byte[] { (byte)2, (byte)0xF0 }), null);
        JavaAssertions.NotNull(cMap.ToUnicode(new byte[] { (byte)2, (byte)0xF1 }), null);
        cMap = new CMapParser(true).Parse(
            new RandomAccessReadBufferedFile(
                JavaCompat.NewJavaFile(
                    Support.TestPath("fontbox", "src/test/resources/cmap"),
                    "CMapMalformedbfrange2"
                )
            )
        );
        JavaAssertions.NotNull(cMap.ToUnicode(new byte[] { (byte)2, (byte)0xF0 }), null);
        JavaAssertions.Null(cMap.ToUnicode(new byte[] { (byte)2, (byte)0xF1 }), null);
    }

    internal virtual void TestPredefinedMap() {
        var cMap = new CMapParser().ParsePredefined("Adobe-Korea1-UCS2");
        JavaAssertions.NotNull(cMap, "Failed to parse predefined CMap Adobe-Korea1-UCS2");
        JavaAssertions.Equal("Adobe-Korea1-UCS2", cMap.Name, "wrong CMap name");
        JavaAssertions.Equal(0, cMap.WMode, "wrong WMode");
        JavaAssertions.False(cMap.HasCIDMappings, null);
        JavaAssertions.True(cMap.HasUnicodeMappings, null);
        cMap = new CMapParser().ParsePredefined("Identity-V");
        JavaAssertions.NotNull(cMap, "Failed to parse predefined CMap Identity-V");
    }

    internal virtual void TestIdentitybfrange() {
        var cMap = new CMapParser(true).Parse(
            new RandomAccessReadBufferedFile(
                JavaCompat.NewJavaFile(
                    Support.TestPath("fontbox", "src/test/resources/cmap"),
                    "Identitybfrange"
                )
            )
        );
        JavaAssertions.Equal("Adobe-Identity-UCS", cMap.Name, "wrong CMap name");
        var bytes = new byte[] { (byte)0, (byte)65 };
        JavaAssertions.Equal(
            JavaCompat.NewString(bytes, JavaStandardCharsets.UTF16BE),
            cMap.ToUnicode(bytes),
            "Indentity 0x0048"
        );
        bytes = new byte[] { (byte)48, (byte)57 };
        JavaAssertions.Equal(
            JavaCompat.NewString(bytes, JavaStandardCharsets.UTF16BE),
            cMap.ToUnicode(bytes),
            "Indentity 0x3039"
        );
        bytes = new byte[] { (byte)48, (byte)0xFF };
        JavaAssertions.Equal(
            JavaCompat.NewString(bytes, JavaStandardCharsets.UTF16BE),
            cMap.ToUnicode(bytes),
            "Indentity 0x30FF"
        );
        bytes = new byte[] { (byte)49, (byte)0 };
        JavaAssertions.Equal(
            JavaCompat.NewString(bytes, JavaStandardCharsets.UTF16BE),
            cMap.ToUnicode(bytes),
            "Indentity 0x3100"
        );
        bytes = new byte[] { (byte)0xFF, (byte)0xFF };
        JavaAssertions.Equal(
            JavaCompat.NewString(bytes, JavaStandardCharsets.UTF16BE),
            cMap.ToUnicode(bytes),
            "Indentity 0xFFFF"
        );
    }

    internal virtual void TestBadIncrement() {
        var cmapData =
            JavaCompat.StringGetBytes("1 beginbfrange\n<> <> <2223>\nendbfrange", "US-ASCII");
        var parser = new CMapParser();
        var cmap = parser.Parse(new RandomAccessReadBuffer(cmapData));
        JavaAssertions.NotNull(cmap, null);
    }

    [Xunit.Fact]
    public void __Upstream_2102468280_dc9a4f98d099a94a() {
        try {
            TestAdobe_GB1_UCS2();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2925998748_132f6732ac12921e() {
        try {
            TestBadIncrement();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2726061936_b39a8c81fe583ae8() {
        try {
            TestIdentity();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3661271561_3e965c095cdc126f() {
        try {
            TestIdentitybfrange();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3670123692_35fae1bbff65f97b() {
        try {
            TestLookup();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3898212764_4c8485e867fcd300() {
        try {
            TestParserWithMalformedbfrange1();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3898212765_5c5c0c1c7309b589() {
        try {
            TestParserWithMalformedbfrange2();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0575034326_19536bf8a6f25d6e() {
        try {
            TestParserWithPoorWhitespace();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0958829060_49270c23c005d2d6() {
        try {
            TestPredefinedMap();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0474692351_c349927f30a83859() {
        try {
            TestUniJIS_UCS2_H();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2305182380_4d7db9ed002f55c4() {
        try {
            TestUniJIS_UTF16_H();
        } finally { }
    }
}
