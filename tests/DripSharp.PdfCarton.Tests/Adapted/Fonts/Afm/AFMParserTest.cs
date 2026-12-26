// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Fonts.Util;
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.Fonts.Afm;

public class AFMParserTest {
    public const string HelveticaAfm = "src/test/resources/afm/Helvetica.afm";

    internal virtual void TestStartFontMetrics() {
        JavaAssertions.Throws<IOException>(
            () => new AFMParser(
                JavaCompat.NewMemoryStream(
                    JavaCompat.StringGetBytes("huhu", JavaStandardCharsets.USASCII)
                )
            ).Parse(),
            Support.TestPath(
                "fontbox",
                $"The AFMParser should have thrown an IOException because of a missing {AFMParser.StartFontMetrics}"
            )
        );
    }

    internal virtual void TestEndFontMetrics() {
        using (var @is = JavaCompat.OpenFileInput(
            Support.TestPath("fontbox", "src/test/resources/afm/NoEndFontMetrics.afm")
        )) {
            var parser = new AFMParser(@is);
            var e = JavaAssertions.Throws<IOException>(
                () => { parser.Parse(); },
                Support.TestPath(
                    "fontbox",
                    $"The AFMParser should have thrown an IOException because of a missing {AFMParser.EndFontMetrics}"
                )
            );
            JavaAssertions.True(e.Message.Contains("Unknown AFM key"), null);
        }
    }

    internal virtual void TestMalformedFloat() {
        using (var @is = JavaCompat.OpenFileInput(
            Support.TestPath("fontbox", "src/test/resources/afm/MalformedFloat.afm")
        )) {
            var parser = new AFMParser(@is);
            var e = JavaAssertions.Throws<IOException>(
                () => { parser.Parse(); },
                "The AFMParser should have thrown an IOException because of a malformed float value"
            );
            JavaAssertions.InstanceOf<JavaNumberFormatException>(JavaCompat.GetCause(e), null);
            JavaAssertions.True(e.Message.Contains("4,1ab"), null);
        }
    }

    internal virtual void TestMalformedInteger() {
        using (var @is = JavaCompat.OpenFileInput(
            Support.TestPath("fontbox", "src/test/resources/afm/MalformedInteger.afm")
        )) {
            var parser = new AFMParser(@is);
            var e = JavaAssertions.Throws<IOException>(
                () => { parser.Parse(); },
                "The AFMParser should have thrown an IOException because of a malformed int value"
            );
            JavaAssertions.InstanceOf<JavaNumberFormatException>(JavaCompat.GetCause(e), null);
            JavaAssertions.True(e.Message.Contains("3.4"), null);
        }
    }

    internal virtual void TestHelveticaFontMetrics() {
        using (var @is = JavaCompat.OpenFileInput(Support.TestPath("fontbox", HelveticaAfm))) {
            var parser = new AFMParser(@is);
            CheckHelveticaFontMetrics(parser.Parse());
        }
    }

    internal virtual void TestHelveticaCharMetrics() {
        using (var @is = JavaCompat.OpenFileInput(Support.TestPath("fontbox", HelveticaAfm))) {
            var parser = new AFMParser(@is);
            var fontMetrics = parser.Parse();
            CheckHelveticaCharMetrics(fontMetrics.CharMetrics);
        }
    }

    internal virtual void TestHelveticaKernPairs() {
        using (var @is = JavaCompat.OpenFileInput(Support.TestPath("fontbox", HelveticaAfm))) {
            var parser = new AFMParser(@is);
            var fontMetrics = parser.Parse();
            var kernPairs = fontMetrics.KernPairs;
            JavaAssertions.Equal(2705, kernPairs.Count, null);
            CheckKernPair(kernPairs, "A", "Ucircumflex", -50, 0);
            CheckKernPair(kernPairs, "W", "agrave", -40, 0);
            JavaAssertions.True(fontMetrics.KernPairs0.Count == 0, null);
            JavaAssertions.True(fontMetrics.KernPairs1.Count == 0, null);
            JavaAssertions.True(fontMetrics.Composites.Count == 0, null);
        }
    }

    internal virtual void TestHelveticaFontMetricsReducedDataset() {
        using (var @is = JavaCompat.OpenFileInput(Support.TestPath("fontbox", HelveticaAfm))) {
            var parser = new AFMParser(@is);
            CheckHelveticaFontMetrics(parser.Parse(true));
        }
    }

    internal virtual void TestHelveticaCharMetricsReducedDataset() {
        using (var @is = JavaCompat.OpenFileInput(Support.TestPath("fontbox", HelveticaAfm))) {
            var parser = new AFMParser(@is);
            var fontMetrics = parser.Parse(true);
            CheckHelveticaCharMetrics(fontMetrics.CharMetrics);
        }
    }

    internal virtual void TestHelveticaKernPairsReducedDataset() {
        using (var @is = JavaCompat.OpenFileInput(Support.TestPath("fontbox", HelveticaAfm))) {
            var parser = new AFMParser(@is);
            var fontMetrics = parser.Parse(true);
            JavaAssertions.True(fontMetrics.KernPairs.Count == 0, null);
            JavaAssertions.True(fontMetrics.KernPairs0.Count == 0, null);
            JavaAssertions.True(fontMetrics.KernPairs1.Count == 0, null);
            JavaAssertions.True(fontMetrics.Composites.Count == 0, null);
        }
    }

    void CheckHelveticaCharMetrics(IList<CharMetric> charMetrics) {
        JavaAssertions.Equal(315, charMetrics.Count, null);
        var space = JavaCompat.FindFirstOptional(
            JavaCompat.StreamFilter(JavaCompat.Stream(charMetrics), (c) => "space" == c.Name)
        );
        JavaAssertions.True(space.IsPresent(), null);
        var spaceCharMetric = space.Get();
        JavaAssertions.Equal(278.0F, spaceCharMetric.Wx, null, 0.0F);
        JavaAssertions.Equal(32, spaceCharMetric.CharacterCode, null);
        CheckBBox(spaceCharMetric.BoundingBox, 0, 0, 0, 0);
        JavaAssertions.True(spaceCharMetric.Ligatures.Count == 0, null);
        JavaAssertions.Null(spaceCharMetric.W, null);
        JavaAssertions.Null(spaceCharMetric.W0, null);
        JavaAssertions.Null(spaceCharMetric.W1, null);
        JavaAssertions.Null(spaceCharMetric.Vv, null);
        var ring = JavaCompat.FindFirstOptional(
            JavaCompat.StreamFilter(JavaCompat.Stream(charMetrics), (c) => "ring" == c.Name)
        );
        JavaAssertions.True(ring.IsPresent(), null);
        var ringCharMetric = ring.Get();
        JavaAssertions.Equal(333.0F, ringCharMetric.Wx, null, 0.0F);
        JavaAssertions.Equal(202, ringCharMetric.CharacterCode, null);
        CheckBBox(ringCharMetric.BoundingBox, 75, 572, 259, 756);
        JavaAssertions.True(ringCharMetric.Ligatures.Count == 0, null);
        JavaAssertions.Null(ringCharMetric.W, null);
        JavaAssertions.Null(ringCharMetric.W0, null);
        JavaAssertions.Null(ringCharMetric.W1, null);
        JavaAssertions.Null(ringCharMetric.Vv, null);
    }

    void CheckHelveticaFontMetrics(FontMetrics fontMetrics) {
        JavaAssertions.Equal(4.1F, fontMetrics.AFMVersion, null, 0.0F);
        JavaAssertions.Equal("Helvetica", fontMetrics.FontName, null);
        JavaAssertions.Equal("Helvetica", fontMetrics.FullName, null);
        JavaAssertions.Equal("Helvetica", fontMetrics.FamilyName, null);
        JavaAssertions.Equal("Medium", fontMetrics.Weight, null);
        CheckBBox(fontMetrics.FontBBox, -166.0F, -225.0F, 1000.0F, 931.0F);
        JavaAssertions.Equal("002.000", fontMetrics.FontVersion, null);
        JavaAssertions.Equal(
            "Copyright (c) 1985, 1987, 1989, 1990, 1997 Adobe Systems Incorporated.  All Rights Reserved.Helvetica is a trademark of Linotype-Hell AG and/or its subsidiaries.",
            fontMetrics.Notice,
            null
        );
        JavaAssertions.Equal("AdobeStandardEncoding", fontMetrics.EncodingScheme, null);
        JavaAssertions.Equal(0, fontMetrics.MappingScheme, null);
        JavaAssertions.Equal(0, fontMetrics.EscChar, null);
        JavaAssertions.Equal("ExtendedRoman", fontMetrics.CharacterSet, null);
        JavaAssertions.Equal(0, fontMetrics.Characters, null);
        JavaAssertions.True(fontMetrics.IsBaseFont, null);
        JavaAssertions.Null(fontMetrics.VVector, null);
        JavaAssertions.False(fontMetrics.IsFixedV, null);
        JavaAssertions.Equal(718.0F, fontMetrics.CapHeight, null, 0.0F);
        JavaAssertions.Equal(523.0F, fontMetrics.XHeight, null, 0.0F);
        JavaAssertions.Equal(718.0F, fontMetrics.Ascender, null, 0.0F);
        JavaAssertions.Equal(-207.0F, fontMetrics.Descender, null, 0.0F);
        JavaAssertions.Equal(76.0F, fontMetrics.StandardHorizontalWidth, null, 0.0F);
        JavaAssertions.Equal(88.0F, fontMetrics.StandardVerticalWidth, null, 0.0F);
        var comments = fontMetrics.Comments;
        JavaAssertions.Equal(4, comments.Count, null);
        JavaAssertions.Equal(
            "Copyright (c) 1985, 1987, 1989, 1990, 1997 Adobe Systems Incorporated.  All Rights Reserved.",
            comments[0],
            null
        );
        JavaAssertions.Equal("UniqueID 43054", comments[2], null);
        JavaAssertions.Equal(-100.0F, fontMetrics.UnderlinePosition, null, 0.0F);
        JavaAssertions.Equal(50.0F, fontMetrics.UnderlineThickness, null, 0.0F);
        JavaAssertions.Equal(0.0F, fontMetrics.ItalicAngle, null, 0.0F);
        JavaAssertions.Null(fontMetrics.CharWidth, null);
        JavaAssertions.False(fontMetrics.IsFixedPitch, null);
    }

    void CheckBBox(BoundingBox bBox, float lowerX, float lowerY, float upperX, float upperY) {
        JavaAssertions.NotNull(bBox, null);
        JavaAssertions.Equal(lowerX, bBox.LowerLeftX, null, 0.0F);
        JavaAssertions.Equal(lowerY, bBox.LowerLeftY, null, 0.0F);
        JavaAssertions.Equal(upperX, bBox.UpperRightX, null, 0.0F);
        JavaAssertions.Equal(upperY, bBox.UpperRightY, null, 0.0F);
    }

    void CheckKernPair(
        IList<KernPair> kernPairs,
        string firstKernChar,
        string secondKernChar,
        float x,
        float y
    ) {
        var kernPair = JavaCompat.FindFirstOptional(
            JavaCompat.StreamFilter(
                JavaCompat.StreamFilter(
                    JavaCompat.Stream(kernPairs),
                    (k) => firstKernChar == k.FirstKernCharacter
                ),
                (k) => secondKernChar == k.SecondKernCharacter
            )
        );
        JavaAssertions.True(kernPair.IsPresent(), null);
        JavaAssertions.Equal(x, kernPair.Get().X, null, 0.0F);
        JavaAssertions.Equal(y, kernPair.Get().Y, null, 0.0F);
    }

    [Xunit.Fact]
    public void __Upstream_3582781131_410e1d71d70953fe() {
        try {
            TestEndFontMetrics();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1111395054_e6fc38871c1dd1ff() {
        try {
            TestHelveticaCharMetrics();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0339911016_3364426f2a7bcfe4() {
        try {
            TestHelveticaCharMetricsReducedDataset();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0103462869_eecefff6015dd2e9() {
        try {
            TestHelveticaFontMetrics();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1450094095_747e34df4e0b1773() {
        try {
            TestHelveticaFontMetricsReducedDataset();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2470891524_5bbfc4c6155e682a() {
        try {
            TestHelveticaKernPairs();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3553183742_b2f2bc6edae127cd() {
        try {
            TestHelveticaKernPairsReducedDataset();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0221691027_1282cbb067aa1abd() {
        try {
            TestMalformedFloat();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1021209013_334e299826bfdc2f() {
        try {
            TestMalformedInteger();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2611575908_28367511b84df86f() {
        try {
            TestStartFontMetrics();
        } finally { }
    }
}
