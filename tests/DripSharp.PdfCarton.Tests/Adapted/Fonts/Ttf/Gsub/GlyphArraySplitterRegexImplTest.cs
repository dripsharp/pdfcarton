// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.Fonts.Ttf.Gsub;

public class GlyphArraySplitterRegexImplTest {
    internal virtual void TestSplit_1() {
        ISet<IList<int>> matchers = new HashSet<IList<int>>(
            JavaCompat.AsList(
                JavaCompat.AsList(84, 93),
                JavaCompat.AsList(102, 82),
                JavaCompat.AsList(104, 87)
            )
        );
        IGlyphArraySplitter testClass = new GlyphArraySplitterRegexImpl(matchers);
        var glyphIds = JavaCompat.AsList(84, 112, 93, 104, 82, 61, 96, 102, 93, 104, 87, 110);
        var tokens = testClass.Split(glyphIds);
        JavaAssertions.Equal(
            JavaCompat.AsList(
                JavaCompat.AsList(84, 112, 93, 104, 82, 61, 96, 102, 93),
                JavaCompat.AsList(104, 87),
                JavaCompat.AsList(110)
            ),
            tokens,
            null
        );
    }

    internal virtual void TestSplit_2() {
        ISet<IList<int>> matchers = new HashSet<IList<int>>(
            JavaCompat.AsList(JavaCompat.AsList(67, 112, 96), JavaCompat.AsList(74, 112, 76))
        );
        IGlyphArraySplitter testClass = new GlyphArraySplitterRegexImpl(matchers);
        var glyphIds = JavaCompat.AsList(67, 112, 96, 103, 93, 108, 93);
        var tokens = testClass.Split(glyphIds);
        JavaAssertions.Equal(
            JavaCompat.AsList(JavaCompat.AsList(67, 112, 96), JavaCompat.AsList(103, 93, 108, 93)),
            tokens,
            null
        );
    }

    internal virtual void TestSplit_3() {
        ISet<IList<int>> matchers = new HashSet<IList<int>>(
            JavaCompat.AsList(JavaCompat.AsList(67, 112, 96), JavaCompat.AsList(74, 112, 76))
        );
        IGlyphArraySplitter testClass = new GlyphArraySplitterRegexImpl(matchers);
        var glyphIds = JavaCompat.AsList(94, 67, 112, 96, 112, 91, 103);
        var tokens = testClass.Split(glyphIds);
        JavaAssertions.Equal(
            JavaCompat.AsList(
                JavaCompat.AsList(94),
                JavaCompat.AsList(67, 112, 96),
                JavaCompat.AsList(112, 91, 103)
            ),
            tokens,
            null
        );
    }

    internal virtual void TestSplit_4() {
        ISet<IList<int>> matchers = new HashSet<IList<int>>(
            JavaCompat.AsList(JavaCompat.AsList(67, 112), JavaCompat.AsList(76, 112))
        );
        IGlyphArraySplitter testClass = new GlyphArraySplitterRegexImpl(matchers);
        var glyphIds = JavaCompat.AsList(94, 167, 112, 91, 103);
        var tokens = testClass.Split(glyphIds);
        JavaAssertions.Equal(
            JavaCompat.AsList(JavaCompat.AsList(94, 167, 112, 91, 103)),
            tokens,
            null
        );
    }

    [Xunit.Fact]
    public void __Upstream_4048040794_af323b5de5e35eae() {
        try {
            TestSplit_1();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_4048040795_5b1cc80375a3c243() {
        try {
            TestSplit_2();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_4048040796_3c5b69f4324489d9() {
        try {
            TestSplit_3();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_4048040797_5bc3715643d10e6b() {
        try {
            TestSplit_4();
        } finally { }
    }
}
