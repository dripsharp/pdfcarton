// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Fonts.Util.Autodetect;
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.Fonts.Ttf;

public class TTFSubsetterTest {
    internal virtual void TestEmptySubset() {
        var x = new TTFParser().Parse(
            new RandomAccessReadBufferedFile(
                Support.TestPath("fontbox", "src/test/resources/ttf/LiberationSans-Regular.ttf")
            )
        );
        var ttfSubsetter = new TTFSubsetter(x);
        var baos = new JavaByteArrayOutputStream();
        ttfSubsetter.WriteToStream(baos);
        using (var subset = new TTFParser(true).Parse(new RandomAccessReadBuffer(baos.ToArray()))) {
            JavaAssertions.Equal(1, subset.NumberOfGlyphs, null);
            JavaAssertions.Equal(0, subset.NameToGID(Support.TestPath("fontbox", ".notdef")), null);
            JavaAssertions.NotNull(subset.Glyph.GetGlyph(0), null);
        }
    }

    internal virtual void TestEmptySubset2() {
        var x = new TTFParser().Parse(
            new RandomAccessReadBufferedFile(
                Support.TestPath("fontbox", "src/test/resources/ttf/LiberationSans-Regular.ttf")
            )
        );
        IList<string> tables = new List<string>();
        tables.Add("head");
        tables.Add("hhea");
        tables.Add("loca");
        tables.Add("maxp");
        tables.Add("cvt ");
        tables.Add("prep");
        tables.Add("glyf");
        tables.Add("hmtx");
        tables.Add("fpgm");
        tables.Add("gasp");
        var ttfSubsetter = new TTFSubsetter(x, tables);
        var baos = new JavaByteArrayOutputStream();
        ttfSubsetter.WriteToStream(baos);
        using (var subset = new TTFParser(true).Parse(new RandomAccessReadBuffer(baos.ToArray()))) {
            JavaAssertions.Equal(1, subset.NumberOfGlyphs, null);
            JavaAssertions.Equal(0, subset.NameToGID(Support.TestPath("fontbox", ".notdef")), null);
            JavaAssertions.NotNull(subset.Glyph.GetGlyph(0), null);
        }
    }

    internal virtual void TestNonEmptySubset() {
        var full = new TTFParser().Parse(
            new RandomAccessReadBufferedFile(
                Support.TestPath("fontbox", "src/test/resources/ttf/LiberationSans-Regular.ttf")
            )
        );
        var ttfSubsetter = new TTFSubsetter(full);
        ttfSubsetter.Add((int)'a');
        var baos = new JavaByteArrayOutputStream();
        ttfSubsetter.WriteToStream(baos);
        using (var subset = new TTFParser(true).Parse(new RandomAccessReadBuffer(baos.ToArray()))) {
            JavaAssertions.Equal(2, subset.NumberOfGlyphs, null);
            JavaAssertions.Equal(0, subset.NameToGID(Support.TestPath("fontbox", ".notdef")), null);
            JavaAssertions.Equal(1, subset.NameToGID("a"), null);
            JavaAssertions.NotNull(subset.Glyph.GetGlyph(0), null);
            JavaAssertions.NotNull(subset.Glyph.GetGlyph(1), null);
            JavaAssertions.Null(subset.Glyph.GetGlyph(2), null);
            JavaAssertions.Equal(
                full.GetAdvanceWidth(full.NameToGID("a")),
                subset.GetAdvanceWidth(subset.NameToGID("a")),
                null
            );
            JavaAssertions.Equal(
                full.HorizontalMetrics.GetLeftSideBearing(full.NameToGID("a")),
                subset.HorizontalMetrics.GetLeftSideBearing(subset.NameToGID("a")),
                null
            );
        }
    }

    internal virtual void TestPDFBox3319() {
        JavaCompat.@out.WriteLine(Support.TestPath("fontbox", "Searching for SimHei font..."));
        var fontFileFinder = new FontFileFinder();
        var files = fontFileFinder.Find();
        JavaFile simhei = null;
        foreach (var uri in files) {
            var path = JavaCompat.UriPath(uri);
            if (path != null
                && path
                    .ToLowerInvariant()
                    .EndsWith(Support.TestPath("fontbox", "simhei.ttf"), StringComparison.Ordinal)
            ) {
                simhei = JavaCompat.NewJavaFile(uri);
                break;
            }
        }
        JavaAssertions.AssumeTrue(
            simhei != null,
            "SimHei font not available on this machine, test skipped"
        );
        JavaCompat.@out.WriteLine("SimHei font found!");
        var full = new TTFParser().Parse(new RandomAccessReadBufferedFile(simhei));
        IList<string> tables = new List<string>();
        tables.Add("head");
        tables.Add("hhea");
        tables.Add("loca");
        tables.Add("maxp");
        tables.Add("cvt ");
        tables.Add("prep");
        tables.Add("glyf");
        tables.Add("hmtx");
        tables.Add("fpgm");
        tables.Add("gasp");
        var ttfSubsetter = new TTFSubsetter(full, tables);
        string chinese = "\u4E2D\u56FD\u4F60\u597D!";
        for (int offset = 0; offset < chinese.Length; ) {
            var codePoint = JavaCompat.CodePointAt(chinese, offset);
            ttfSubsetter.Add(codePoint);
            offset += JavaCompat.CharacterCharCount(codePoint);
        }
        var baos = new JavaByteArrayOutputStream();
        ttfSubsetter.WriteToStream(baos);
        using (var subset = new TTFParser(true).Parse(new RandomAccessReadBuffer(baos.ToArray()))) {
            JavaAssertions.Equal(6, subset.NumberOfGlyphs, null);
            foreach (var entry in JavaCompat.MapEntrySet(ttfSubsetter.GetGIDMap())) {
                var newGID = entry.Key;
                var oldGID = entry.Value;
                JavaAssertions.Equal(
                    full.GetAdvanceWidth(oldGID),
                    subset.GetAdvanceWidth(newGID),
                    null
                );
                JavaAssertions.Equal(
                    full.HorizontalMetrics.GetLeftSideBearing(oldGID),
                    subset.HorizontalMetrics.GetLeftSideBearing(newGID),
                    null
                );
            }
        }
    }

    internal virtual void TestPDFBox3379() {
        var full = new TTFParser().Parse(
            new RandomAccessReadBufferedFile(
                Support.TestPath("fontbox", "target/fonts/DejaVuSansMono.ttf")
            )
        );
        var ttfSubsetter = new TTFSubsetter(full);
        ttfSubsetter.Add((int)'A');
        ttfSubsetter.Add((int)' ');
        ttfSubsetter.Add((int)'B');
        var baos = new JavaByteArrayOutputStream();
        ttfSubsetter.WriteToStream(baos);
        using (var subset = new TTFParser().Parse(new RandomAccessReadBuffer(baos.ToArray()))) {
            JavaAssertions.Equal(4, subset.NumberOfGlyphs, null);
            JavaAssertions.Equal(0, subset.NameToGID(Support.TestPath("fontbox", ".notdef")), null);
            JavaAssertions.Equal(1, subset.NameToGID("space"), null);
            JavaAssertions.Equal(2, subset.NameToGID("A"), null);
            JavaAssertions.Equal(3, subset.NameToGID("B"), null);
            var names = new string[] { "A", "B", "space" };
            foreach (var name in names) {
                JavaAssertions.Equal(
                    full.GetAdvanceWidth(full.NameToGID(Support.TestPath("fontbox", name))),
                    subset.GetAdvanceWidth(subset.NameToGID(Support.TestPath("fontbox", name))),
                    null
                );
                JavaAssertions.Equal(
                    full.HorizontalMetrics.GetLeftSideBearing(
                        full.NameToGID(Support.TestPath("fontbox", name))
                    ),
                    subset.HorizontalMetrics.GetLeftSideBearing(
                        subset.NameToGID(Support.TestPath("fontbox", name))
                    ),
                    null
                );
            }
        }
    }

    internal virtual void TestPDFBox3757() {
        var testFile = Support.TestFile(
            Support.TestPath("fontbox", "src/test/resources/ttf/LiberationSans-Regular.ttf")
        );
        var ttf = new TTFParser().Parse(new RandomAccessReadBufferedFile(testFile));
        var ttfSubsetter = new TTFSubsetter(ttf);
        ttfSubsetter.Add((int)'\u00D6');
        ttfSubsetter.Add((int)'\u200A');
        var baos = new JavaByteArrayOutputStream();
        ttfSubsetter.WriteToStream(baos);
        using (var subset = new TTFParser(true).Parse(new RandomAccessReadBuffer(baos.ToArray()))) {
            JavaAssertions.Equal(5, subset.NumberOfGlyphs, null);
            JavaAssertions.Equal(0, subset.NameToGID(Support.TestPath("fontbox", ".notdef")), null);
            JavaAssertions.Equal(1, subset.NameToGID("O"), null);
            JavaAssertions.Equal(2, subset.NameToGID("Odieresis"), null);
            JavaAssertions.Equal(3, subset.NameToGID("uni200A"), null);
            JavaAssertions.Equal(
                4,
                subset.NameToGID(Support.TestPath("fontbox", "dieresis.uc")),
                null
            );
            var pst = subset.PostScript;
            JavaAssertions.Equal(".notdef", pst.GetName(0), null);
            JavaAssertions.Equal("O", pst.GetName(1), null);
            JavaAssertions.Equal("Odieresis", pst.GetName(2), null);
            JavaAssertions.Equal("uni200A", pst.GetName(3), null);
            JavaAssertions.Equal("dieresis.uc", pst.GetName(4), null);
            JavaAssertions.True(
                subset.GetPath("uni200A").Bounds.IsEmpty,
                "Hair space path should be empty"
            );
            JavaAssertions.False(
                subset.GetPath(Support.TestPath("fontbox", "dieresis.uc")).Bounds.IsEmpty,
                "UC dieresis path should not be empty"
            );
        }
    }

    internal virtual void TestPDFBox5728() {
        using (var ttf = new TTFParser().Parse(
            new RandomAccessReadBufferedFile(
                Support.TestPath("fontbox", "target/fonts/NotoMono-Regular.ttf")
            )
        )) {
            var postScript = ttf.PostScript;
            JavaAssertions.Equal(3.0D, (double)postScript.FormatType, null);
            JavaAssertions.Null(postScript.GlyphNames, null);
            var subsetter = new TTFSubsetter(ttf);
            subsetter.Add((int)'a');
            var output = new JavaByteArrayOutputStream();
            subsetter.WriteToStream(output);
        }
    }

    internal virtual void TestPDFBox5230() {
        var testFile = Support.TestFile(
            Support.TestPath("fontbox", "src/test/resources/ttf/LiberationSans-Regular.ttf")
        );
        var ttf = new TTFParser().Parse(new RandomAccessReadBufferedFile(testFile));
        var ttfSubsetter = new TTFSubsetter(ttf);
        ttfSubsetter.Add((int)'A');
        ttfSubsetter.Add((int)'B');
        ttfSubsetter.Add((int)'\u200C');
        var baos = new JavaByteArrayOutputStream();
        ttfSubsetter.WriteToStream(baos);
        using (var subset = new TTFParser(true).Parse(new RandomAccessReadBuffer(baos.ToArray()))) {
            JavaAssertions.Equal(4, subset.NumberOfGlyphs, null);
            JavaAssertions.Equal(0, subset.NameToGID(Support.TestPath("fontbox", ".notdef")), null);
            JavaAssertions.Equal(1, subset.NameToGID("A"), null);
            JavaAssertions.Equal(2, subset.NameToGID("B"), null);
            JavaAssertions.Equal(3, subset.NameToGID("uni200C"), null);
            var pst = subset.PostScript;
            JavaAssertions.Equal(".notdef", pst.GetName(0), null);
            JavaAssertions.Equal("A", pst.GetName(1), null);
            JavaAssertions.Equal("B", pst.GetName(2), null);
            JavaAssertions.Equal("uni200C", pst.GetName(3), null);
            JavaAssertions.False(subset.GetPath("A").Bounds.IsEmpty, "A path should not be empty");
            JavaAssertions.False(subset.GetPath("B").Bounds.IsEmpty, "B path should not be empty");
            JavaAssertions.False(
                subset.GetPath("uni200C").Bounds.IsEmpty,
                "ZWNJ path should not be empty"
            );
            JavaAssertions.NotEqual(
                (float)0,
                subset.GetWidth("A"),
                Support.TestPath("fontbox", "A width should not be zero.")
            );
            JavaAssertions.NotEqual(
                (float)0,
                subset.GetWidth("B"),
                Support.TestPath("fontbox", "B width should not be zero.")
            );
            JavaAssertions.Equal((float)0, subset.GetWidth("uni200C"), "ZWNJ width should be zero");
        }
        ttfSubsetter.ForceInvisible((int)'B');
        ttfSubsetter.ForceInvisible((int)'\u200C');
        var baos2 = new JavaByteArrayOutputStream();
        ttfSubsetter.WriteToStream(baos2);
        using (var subset = new TTFParser(true).Parse(new RandomAccessReadBuffer(baos2.ToArray()))) {
            JavaAssertions.Equal(4, subset.NumberOfGlyphs, null);
            JavaAssertions.Equal(0, subset.NameToGID(Support.TestPath("fontbox", ".notdef")), null);
            JavaAssertions.Equal(1, subset.NameToGID("A"), null);
            JavaAssertions.Equal(2, subset.NameToGID("B"), null);
            JavaAssertions.Equal(3, subset.NameToGID("uni200C"), null);
            var pst = subset.PostScript;
            JavaAssertions.Equal(".notdef", pst.GetName(0), null);
            JavaAssertions.Equal("A", pst.GetName(1), null);
            JavaAssertions.Equal("B", pst.GetName(2), null);
            JavaAssertions.Equal("uni200C", pst.GetName(3), null);
            JavaAssertions.False(subset.GetPath("A").Bounds.IsEmpty, "A path should not be empty");
            JavaAssertions.True(subset.GetPath("B").Bounds.IsEmpty, "B path should be empty");
            JavaAssertions.True(
                subset.GetPath("uni200C").Bounds.IsEmpty,
                "ZWNJ path should be empty"
            );
            JavaAssertions.NotEqual(
                (float)0,
                subset.GetWidth("A"),
                Support.TestPath("fontbox", "A width should not be zero.")
            );
            JavaAssertions.Equal(
                (float)0,
                subset.GetWidth("B"),
                Support.TestPath("fontbox", "B width should be zero.")
            );
            JavaAssertions.Equal((float)0, subset.GetWidth("uni200C"), "ZWNJ width should be zero");
        }
    }

    internal virtual void TestPDFBox6015() {
        using (var ttf = new TTFParser().Parse(
            new RandomAccessReadBufferedFile(
                Support.TestPath("fontbox", "target/fonts/Keyboard.ttf")
            )
        )) {
            var unicodeCmapLookup = ttf.UnicodeCmapLookup;
            JavaAssertions.Equal(185, unicodeCmapLookup.GetGlyphId((int)'a'), null);
            JavaAssertions.Equal(210, unicodeCmapLookup.GetGlyphId((int)'z'), null);
            JavaAssertions.Equal(159, unicodeCmapLookup.GetGlyphId((int)'A'), null);
            JavaAssertions.Equal(184, unicodeCmapLookup.GetGlyphId((int)'Z'), null);
            JavaAssertions.Equal(49, unicodeCmapLookup.GetGlyphId((int)'0'), null);
            JavaAssertions.Equal(58, unicodeCmapLookup.GetGlyphId((int)'9'), null);
        }
    }

    [Xunit.Fact]
    public void __Upstream_2671578589_0d3e2b5c85e718b4() {
        try {
            TestEmptySubset();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1214557685_c3dab7de554d9504() {
        try {
            TestEmptySubset2();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2780802548_aaf6139fa8460918() {
        try {
            TestNonEmptySubset();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1724546483_d2d6a6cf0f3e874b() {
        try {
            TestPDFBox3319();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1724546669_271cd26fce7b7e14() {
        try {
            TestPDFBox3379();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1724550449_fd0d6ec97d4eaa3b() {
        try {
            TestPDFBox3757();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1724605157_19b7acb6bc97e8cf() {
        try {
            TestPDFBox5230();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1724609939_935205c88f2ea8d8() {
        try {
            TestPDFBox5728();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1724632969_71d28b6a84950693() {
        try {
            TestPDFBox6015();
        } finally { }
    }
}
