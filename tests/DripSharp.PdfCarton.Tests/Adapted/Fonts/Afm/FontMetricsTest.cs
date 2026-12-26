// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Fonts.Util;
using DripSharp.Runtime;
using DripSharp.Testing;
using Xunit;

namespace DripSharp.PdfCarton.Fonts.Afm;

public class FontMetricsTest {
    [Fact]
    public void TestFontMetricsNames() {
        var fontMetrics = new FontMetrics();
        fontMetrics.FontName = "fontName";
        fontMetrics.FamilyName = "familyName";
        fontMetrics.FullName = "fullName";
        fontMetrics.FontVersion = "fontVersion";
        fontMetrics.Notice = "notice";
        JavaAssertions.Equal("fontName", fontMetrics.FontName, null);
        JavaAssertions.Equal("familyName", fontMetrics.FamilyName, null);
        JavaAssertions.Equal("fullName", fontMetrics.FullName, null);
        JavaAssertions.Equal("fontVersion", fontMetrics.FontVersion, null);
        JavaAssertions.Equal("notice", fontMetrics.Notice, null);
        JavaAssertions.Equal(0, fontMetrics.Comments.Count, null);
        fontMetrics.AddComment("comment");
        var comments = fontMetrics.Comments;
        JavaAssertions.Equal(1, comments.Count, null);
        JavaAssertions.Throws<NotSupportedException>(
            () => JavaCompat.Add(comments, "comment"),
            null
        );
    }

    [Fact]
    public void TestFontMetricsSimpleValues() {
        var fontMetrics = new FontMetrics();
        fontMetrics.AFMVersion = 4.3F;
        fontMetrics.Weight = "weight";
        fontMetrics.EncodingScheme = "encodingScheme";
        fontMetrics.MappingScheme = 0;
        fontMetrics.EscChar = 0;
        fontMetrics.CharacterSet = "characterSet";
        fontMetrics.Characters = 10;
        fontMetrics.IsBaseFont = true;
        fontMetrics.IsFixedV = true;
        fontMetrics.CapHeight = 10.0F;
        fontMetrics.XHeight = 20.0F;
        fontMetrics.Ascender = 30.0F;
        fontMetrics.Descender = 40.0F;
        fontMetrics.StandardHorizontalWidth = 50.0F;
        fontMetrics.StandardVerticalWidth = 60.0F;
        fontMetrics.UnderlinePosition = 70.0F;
        fontMetrics.UnderlineThickness = 80.0F;
        fontMetrics.ItalicAngle = 90.0F;
        fontMetrics.SetFixedPitch(true);
        JavaAssertions.Equal(4.3F, fontMetrics.AFMVersion, null, 0.0F);
        JavaAssertions.Equal("weight", fontMetrics.Weight, null);
        JavaAssertions.Equal("encodingScheme", fontMetrics.EncodingScheme, null);
        JavaAssertions.Equal(0, fontMetrics.MappingScheme, null);
        JavaAssertions.Equal(0, fontMetrics.EscChar, null);
        JavaAssertions.Equal("characterSet", fontMetrics.CharacterSet, null);
        JavaAssertions.Equal(10, fontMetrics.Characters, null);
        JavaAssertions.True(fontMetrics.IsBaseFont, null);
        JavaAssertions.True(fontMetrics.IsFixedV, null);
        JavaAssertions.Equal(10.0F, fontMetrics.CapHeight, null, 0.0F);
        JavaAssertions.Equal(20.0F, fontMetrics.XHeight, null, 0.0F);
        JavaAssertions.Equal(30.0F, fontMetrics.Ascender, null, 0.0F);
        JavaAssertions.Equal(40.0F, fontMetrics.Descender, null, 0.0F);
        JavaAssertions.Equal(50.0F, fontMetrics.StandardHorizontalWidth, null, 0.0F);
        JavaAssertions.Equal(60.0F, fontMetrics.StandardVerticalWidth, null, 0.0F);
        JavaAssertions.Equal(70.0F, fontMetrics.UnderlinePosition, null, 0.0F);
        JavaAssertions.Equal(80.0F, fontMetrics.UnderlineThickness, null, 0.0F);
        JavaAssertions.Equal(90.0F, fontMetrics.ItalicAngle, null, 0.0F);
        JavaAssertions.True(fontMetrics.IsFixedPitch, null);
    }

    [Fact]
    public void TestFontMetricsComplexValues() {
        var fontMetrics = new FontMetrics();
        fontMetrics.FontBBox = new BoundingBox(10, 20, 30, 40);
        fontMetrics.VVector = new float[] { 10, 20 };
        fontMetrics.CharWidth = new float[] { 30, 40 };
        JavaAssertions.Equal((float)10, fontMetrics.FontBBox.LowerLeftX, null, (float)0);
        JavaAssertions.Equal((float)20, fontMetrics.FontBBox.LowerLeftY, null, (float)0);
        JavaAssertions.Equal((float)30, fontMetrics.FontBBox.UpperRightX, null, (float)0);
        JavaAssertions.Equal((float)40, fontMetrics.FontBBox.UpperRightY, null, (float)0);
        JavaAssertions.Equal((float)10, fontMetrics.VVector[0], null, (float)0);
        JavaAssertions.Equal((float)20, fontMetrics.VVector[1], null, (float)0);
        JavaAssertions.Equal((float)30, fontMetrics.CharWidth[0], null, (float)0);
        JavaAssertions.Equal((float)40, fontMetrics.CharWidth[1], null, (float)0);
    }

    [Fact]
    public void TestMetricSets() {
        var fontMetrics = new FontMetrics();
        fontMetrics.MetricSets = 1;
        JavaAssertions.Equal(1, fontMetrics.MetricSets, null);
        JavaAssertions.Throws<ArgumentException>(() => fontMetrics.MetricSets = -1, null);
        JavaAssertions.Throws<ArgumentException>(() => fontMetrics.MetricSets = 3, null);
    }

    [Fact]
    public void TestCharMetrics() {
        var fontMetrics = new FontMetrics();
        JavaAssertions.Equal(0, fontMetrics.CharMetrics.Count, null);
        var charMetric = new CharMetric();
        fontMetrics.AddCharMetric(charMetric);
        var charMetrics = fontMetrics.CharMetrics;
        JavaAssertions.Equal(1, charMetrics.Count, null);
        JavaAssertions.Throws<NotSupportedException>(
            () => JavaCompat.Add(charMetrics, charMetric),
            null
        );
    }

    [Fact]
    public void TestComposites() {
        var fontMetrics = new FontMetrics();
        JavaAssertions.Equal(0, fontMetrics.Composites.Count, null);
        var composite = new Composite("name");
        fontMetrics.AddComposite(composite);
        var composites = fontMetrics.Composites;
        JavaAssertions.Equal(1, composites.Count, null);
        JavaAssertions.Throws<NotSupportedException>(
            () => JavaCompat.Add(composites, composite),
            null
        );
    }

    [Fact]
    public void TestKernData() {
        var fontMetrics = new FontMetrics();
        JavaAssertions.Equal(0, fontMetrics.KernPairs.Count, null);
        var kernPair = new KernPair("first", "second", 10, 20);
        fontMetrics.AddKernPair(kernPair);
        var kernPairs = fontMetrics.KernPairs;
        JavaAssertions.Equal(1, kernPairs.Count, null);
        JavaAssertions.Throws<NotSupportedException>(
            () => JavaCompat.Add(kernPairs, kernPair),
            null
        );
        JavaAssertions.Equal(0, fontMetrics.KernPairs0.Count, null);
        fontMetrics.AddKernPair0(kernPair);
        var kernPairs0 = fontMetrics.KernPairs0;
        JavaAssertions.Equal(1, kernPairs0.Count, null);
        JavaAssertions.Throws<NotSupportedException>(
            () => JavaCompat.Add(kernPairs0, kernPair),
            null
        );
        JavaAssertions.Equal(0, fontMetrics.KernPairs1.Count, null);
        fontMetrics.AddKernPair1(kernPair);
        var kernPairs1 = fontMetrics.KernPairs1;
        JavaAssertions.Equal(1, kernPairs1.Count, null);
        JavaAssertions.Throws<NotSupportedException>(
            () => JavaCompat.Add(kernPairs1, kernPair),
            null
        );
        JavaAssertions.Equal(0, fontMetrics.TrackKern.Count, null);
        var trackKern = new TrackKern(0, 1, 1, 10, 10);
        fontMetrics.AddTrackKern(trackKern);
        var trackKerns = fontMetrics.TrackKern;
        JavaAssertions.Equal(1, trackKerns.Count, null);
        JavaAssertions.Throws<NotSupportedException>(
            () => JavaCompat.Add(trackKerns, trackKern),
            null
        );
    }

    [Fact]
    public void TestCharMetricDimensions() {
        var fontMetrics = new FontMetrics();
        JavaAssertions.Equal((float)0, fontMetrics.AverageCharacterWidth, null, 0.0F);
        var charMetric10 = new CharMetric();
        charMetric10.Name = "ten";
        charMetric10.Wx = 10.0F;
        charMetric10.Wy = 20.0F;
        fontMetrics.AddCharMetric(charMetric10);
        var charMetric20 = new CharMetric();
        charMetric20.Name = "twenty";
        charMetric20.Wx = 20.0F;
        charMetric20.Wy = 40.0F;
        fontMetrics.AddCharMetric(charMetric20);
        var charMetric30 = new CharMetric();
        charMetric30.Name = "thirty";
        charMetric30.Wx = 30.0F;
        charMetric30.Wy = 60.0F;
        fontMetrics.AddCharMetric(charMetric30);
        var charMetric40 = new CharMetric();
        charMetric40.Name = "forty";
        charMetric40.Wx = 40.0F;
        charMetric40.Wy = 80.0F;
        fontMetrics.AddCharMetric(charMetric40);
        JavaAssertions.Equal(10.0F, fontMetrics.GetCharacterWidth("ten"), null, 0.0F);
        JavaAssertions.Equal(30.0F, fontMetrics.GetCharacterWidth("thirty"), null, 0.0F);
        JavaAssertions.Equal(0.0F, fontMetrics.GetCharacterWidth("unknown"), null, 0.0F);
        JavaAssertions.Equal(40.0F, fontMetrics.GetCharacterHeight("twenty"), null, 0.0F);
        JavaAssertions.Equal(80.0F, fontMetrics.GetCharacterHeight("forty"), null, 0.0F);
        JavaAssertions.Equal(0.0F, fontMetrics.GetCharacterHeight("unknown"), null, 0.0F);
        JavaAssertions.Equal((float)25, fontMetrics.AverageCharacterWidth, null, 0.0F);
    }
}
