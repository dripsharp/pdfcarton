// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
namespace DripSharp.PdfCarton.Fonts.Afm;

public class FontMetricsTest {
  internal virtual void TestFontMetricsNames() {
    global::DripSharp.PdfCarton.Fonts.Afm.FontMetrics fontMetrics
      = new global::DripSharp.PdfCarton.Fonts.Afm.FontMetrics();
    fontMetrics.FontName = global::DripSharp.PdfCarton.Tests.Support.TestPath("fontbox",
      "fontName");
    fontMetrics.FamilyName = global::DripSharp.PdfCarton.Tests.Support.TestPath("fontbox",
      "familyName");
    fontMetrics.FullName = global::DripSharp.PdfCarton.Tests.Support.TestPath("fontbox",
      "fullName");
    fontMetrics.FontVersion = global::DripSharp.PdfCarton.Tests.Support.TestPath("fontbox",
      "fontVersion");
    fontMetrics.Notice = global::DripSharp.PdfCarton.Tests.Support.TestPath("fontbox", "notice");
    global::DripSharp.Testing.JavaAssertions.Equal("fontName", fontMetrics.FontName, null);
    global::DripSharp.Testing.JavaAssertions.Equal("familyName", fontMetrics.FamilyName, null);
    global::DripSharp.Testing.JavaAssertions.Equal("fullName", fontMetrics.FullName, null);
    global::DripSharp.Testing.JavaAssertions.Equal("fontVersion", fontMetrics.FontVersion,
      null);
    global::DripSharp.Testing.JavaAssertions.Equal("notice", fontMetrics.Notice, null);
    global::DripSharp.Testing.JavaAssertions.Equal(0,
      global::DripSharp.Runtime.JavaCompat.CollectionCount(fontMetrics.Comments), null);
    fontMetrics.AddComment(global::DripSharp.PdfCarton.Tests.Support.TestPath("fontbox",
      "comment"));
    global::System.Collections.Generic.IList<string> comments = fontMetrics.Comments;
    global::DripSharp.Testing.JavaAssertions.Equal(1,
      global::DripSharp.Runtime.JavaCompat.CollectionCount(comments), null);
    global::DripSharp.Testing.JavaAssertions.Throws<global::System.NotSupportedException>(()
      => global::DripSharp.Runtime.JavaCompat.Add(comments, "comment"), null);
  }

  internal virtual void TestFontMetricsSimpleValues() {
    global::DripSharp.PdfCarton.Fonts.Afm.FontMetrics fontMetrics
      = new global::DripSharp.PdfCarton.Fonts.Afm.FontMetrics();
    fontMetrics.AFMVersion = 4.3F;
    fontMetrics.Weight = global::DripSharp.PdfCarton.Tests.Support.TestPath("fontbox", "weight");
    fontMetrics.EncodingScheme = global::DripSharp.PdfCarton.Tests.Support.TestPath("fontbox",
      "encodingScheme");
    fontMetrics.MappingScheme = 0;
    fontMetrics.EscChar = 0;
    fontMetrics.CharacterSet = global::DripSharp.PdfCarton.Tests.Support.TestPath("fontbox",
      "characterSet");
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
    global::DripSharp.Testing.JavaAssertions.Equal(4.3F, fontMetrics.AFMVersion, null, 0.0F);
    global::DripSharp.Testing.JavaAssertions.Equal("weight", fontMetrics.Weight, null);
    global::DripSharp.Testing.JavaAssertions.Equal("encodingScheme",
      fontMetrics.EncodingScheme, null);
    global::DripSharp.Testing.JavaAssertions.Equal(0, fontMetrics.MappingScheme, null);
    global::DripSharp.Testing.JavaAssertions.Equal(0, fontMetrics.EscChar, null);
    global::DripSharp.Testing.JavaAssertions.Equal("characterSet", fontMetrics.CharacterSet,
      null);
    global::DripSharp.Testing.JavaAssertions.Equal(10, fontMetrics.Characters, null);
    global::DripSharp.Testing.JavaAssertions.True(fontMetrics.IsBaseFont, null);
    global::DripSharp.Testing.JavaAssertions.True(fontMetrics.IsFixedV, null);
    global::DripSharp.Testing.JavaAssertions.Equal(10.0F, fontMetrics.CapHeight, null, 0.0F);
    global::DripSharp.Testing.JavaAssertions.Equal(20.0F, fontMetrics.XHeight, null, 0.0F);
    global::DripSharp.Testing.JavaAssertions.Equal(30.0F, fontMetrics.Ascender, null, 0.0F);
    global::DripSharp.Testing.JavaAssertions.Equal(40.0F, fontMetrics.Descender, null, 0.0F);
    global::DripSharp.Testing.JavaAssertions.Equal(50.0F, fontMetrics.StandardHorizontalWidth,
      null, 0.0F);
    global::DripSharp.Testing.JavaAssertions.Equal(60.0F, fontMetrics.StandardVerticalWidth,
      null, 0.0F);
    global::DripSharp.Testing.JavaAssertions.Equal(70.0F, fontMetrics.UnderlinePosition, null,
      0.0F);
    global::DripSharp.Testing.JavaAssertions.Equal(80.0F, fontMetrics.UnderlineThickness, null,
      0.0F);
    global::DripSharp.Testing.JavaAssertions.Equal(90.0F, fontMetrics.ItalicAngle, null, 0.0F);
    global::DripSharp.Testing.JavaAssertions.True(fontMetrics.IsFixedPitch, null);
  }

  internal virtual void TestFontMetricsComplexValues() {
    global::DripSharp.PdfCarton.Fonts.Afm.FontMetrics fontMetrics
      = new global::DripSharp.PdfCarton.Fonts.Afm.FontMetrics();
    fontMetrics.FontBBox = new global::DripSharp.PdfCarton.Fonts.Util.BoundingBox((float)(10),
      (float)(20), (float)(30), (float)(40));
    fontMetrics.VVector = new float[] { 10, 20 };
    fontMetrics.CharWidth = new float[] { 30, 40 };
    global::DripSharp.Testing.JavaAssertions.Equal((float)(10),
      fontMetrics.FontBBox.LowerLeftX, null, (float)(0));
    global::DripSharp.Testing.JavaAssertions.Equal((float)(20),
      fontMetrics.FontBBox.LowerLeftY, null, (float)(0));
    global::DripSharp.Testing.JavaAssertions.Equal((float)(30),
      fontMetrics.FontBBox.UpperRightX, null, (float)(0));
    global::DripSharp.Testing.JavaAssertions.Equal((float)(40),
      fontMetrics.FontBBox.UpperRightY, null, (float)(0));
    global::DripSharp.Testing.JavaAssertions.Equal((float)(10), fontMetrics.VVector[0], null,
      (float)(0));
    global::DripSharp.Testing.JavaAssertions.Equal((float)(20), fontMetrics.VVector[1], null,
      (float)(0));
    global::DripSharp.Testing.JavaAssertions.Equal((float)(30), fontMetrics.CharWidth[0], null,
      (float)(0));
    global::DripSharp.Testing.JavaAssertions.Equal((float)(40), fontMetrics.CharWidth[1], null,
      (float)(0));
  }

  internal virtual void TestMetricSets() {
    global::DripSharp.PdfCarton.Fonts.Afm.FontMetrics fontMetrics
      = new global::DripSharp.PdfCarton.Fonts.Afm.FontMetrics();
    fontMetrics.MetricSets = 1;
    global::DripSharp.Testing.JavaAssertions.Equal(1, fontMetrics.MetricSets, null);
    global::DripSharp.Testing.JavaAssertions.Throws<global::System.ArgumentException>(()
      => fontMetrics.MetricSets = unchecked(-1), null);
    global::DripSharp.Testing.JavaAssertions.Throws<global::System.ArgumentException>(()
      => fontMetrics.MetricSets = 3, null);
  }

  internal virtual void TestCharMetrics() {
    global::DripSharp.PdfCarton.Fonts.Afm.FontMetrics fontMetrics
      = new global::DripSharp.PdfCarton.Fonts.Afm.FontMetrics();
    global::DripSharp.Testing.JavaAssertions.Equal(0,
      global::DripSharp.Runtime.JavaCompat.CollectionCount(fontMetrics.CharMetrics), null);
    global::DripSharp.PdfCarton.Fonts.Afm.CharMetric charMetric
      = new global::DripSharp.PdfCarton.Fonts.Afm.CharMetric();
    fontMetrics.AddCharMetric(charMetric);
    global::System.Collections.Generic.IList<global::DripSharp.PdfCarton.Fonts.Afm.CharMetric> charMetrics
      = fontMetrics.CharMetrics;
    global::DripSharp.Testing.JavaAssertions.Equal(1,
      global::DripSharp.Runtime.JavaCompat.CollectionCount(charMetrics), null);
    global::DripSharp.Testing.JavaAssertions.Throws<global::System.NotSupportedException>(()
      => global::DripSharp.Runtime.JavaCompat.Add(charMetrics, charMetric), null);
  }

  internal virtual void TestComposites() {
    global::DripSharp.PdfCarton.Fonts.Afm.FontMetrics fontMetrics
      = new global::DripSharp.PdfCarton.Fonts.Afm.FontMetrics();
    global::DripSharp.Testing.JavaAssertions.Equal(0,
      global::DripSharp.Runtime.JavaCompat.CollectionCount(fontMetrics.Composites), null);
    global::DripSharp.PdfCarton.Fonts.Afm.Composite composite
      = new global::DripSharp.PdfCarton.Fonts.Afm.Composite(global::DripSharp.PdfCarton.Tests.Support.TestPath("fontbox",
      "name"));
    fontMetrics.AddComposite(composite);
    global::System.Collections.Generic.IList<global::DripSharp.PdfCarton.Fonts.Afm.Composite> composites
      = fontMetrics.Composites;
    global::DripSharp.Testing.JavaAssertions.Equal(1,
      global::DripSharp.Runtime.JavaCompat.CollectionCount(composites), null);
    global::DripSharp.Testing.JavaAssertions.Throws<global::System.NotSupportedException>(()
      => global::DripSharp.Runtime.JavaCompat.Add(composites, composite), null);
  }

  internal virtual void TestKernData() {
    global::DripSharp.PdfCarton.Fonts.Afm.FontMetrics fontMetrics
      = new global::DripSharp.PdfCarton.Fonts.Afm.FontMetrics();
    global::DripSharp.Testing.JavaAssertions.Equal(0,
      global::DripSharp.Runtime.JavaCompat.CollectionCount(fontMetrics.KernPairs), null);
    global::DripSharp.PdfCarton.Fonts.Afm.KernPair kernPair
      = new global::DripSharp.PdfCarton.Fonts.Afm.KernPair(global::DripSharp.PdfCarton.Tests.Support.TestPath("fontbox",
      "first"), global::DripSharp.PdfCarton.Tests.Support.TestPath("fontbox", "second"),
      (float)(10), (float)(20));
    fontMetrics.AddKernPair(kernPair);
    global::System.Collections.Generic.IList<global::DripSharp.PdfCarton.Fonts.Afm.KernPair> kernPairs
      = fontMetrics.KernPairs;
    global::DripSharp.Testing.JavaAssertions.Equal(1,
      global::DripSharp.Runtime.JavaCompat.CollectionCount(kernPairs), null);
    global::DripSharp.Testing.JavaAssertions.Throws<global::System.NotSupportedException>(()
      => global::DripSharp.Runtime.JavaCompat.Add(kernPairs, kernPair), null);
    global::DripSharp.Testing.JavaAssertions.Equal(0,
      global::DripSharp.Runtime.JavaCompat.CollectionCount(fontMetrics.KernPairs0), null);
    fontMetrics.AddKernPair0(kernPair);
    global::System.Collections.Generic.IList<global::DripSharp.PdfCarton.Fonts.Afm.KernPair> kernPairs0
      = fontMetrics.KernPairs0;
    global::DripSharp.Testing.JavaAssertions.Equal(1,
      global::DripSharp.Runtime.JavaCompat.CollectionCount(kernPairs0), null);
    global::DripSharp.Testing.JavaAssertions.Throws<global::System.NotSupportedException>(()
      => global::DripSharp.Runtime.JavaCompat.Add(kernPairs0, kernPair), null);
    global::DripSharp.Testing.JavaAssertions.Equal(0,
      global::DripSharp.Runtime.JavaCompat.CollectionCount(fontMetrics.KernPairs1), null);
    fontMetrics.AddKernPair1(kernPair);
    global::System.Collections.Generic.IList<global::DripSharp.PdfCarton.Fonts.Afm.KernPair> kernPairs1
      = fontMetrics.KernPairs1;
    global::DripSharp.Testing.JavaAssertions.Equal(1,
      global::DripSharp.Runtime.JavaCompat.CollectionCount(kernPairs1), null);
    global::DripSharp.Testing.JavaAssertions.Throws<global::System.NotSupportedException>(()
      => global::DripSharp.Runtime.JavaCompat.Add(kernPairs1, kernPair), null);
    global::DripSharp.Testing.JavaAssertions.Equal(0,
      global::DripSharp.Runtime.JavaCompat.CollectionCount(fontMetrics.TrackKern), null);
    global::DripSharp.PdfCarton.Fonts.Afm.TrackKern trackKern
      = new global::DripSharp.PdfCarton.Fonts.Afm.TrackKern(0, (float)(1), (float)(1), (float)(10),
      (float)(10));
    fontMetrics.AddTrackKern(trackKern);
    global::System.Collections.Generic.IList<global::DripSharp.PdfCarton.Fonts.Afm.TrackKern> trackKerns
      = fontMetrics.TrackKern;
    global::DripSharp.Testing.JavaAssertions.Equal(1,
      global::DripSharp.Runtime.JavaCompat.CollectionCount(trackKerns), null);
    global::DripSharp.Testing.JavaAssertions.Throws<global::System.NotSupportedException>(()
      => global::DripSharp.Runtime.JavaCompat.Add(trackKerns, trackKern), null);
  }

  internal virtual void TestCharMetricDimensions() {
    global::DripSharp.PdfCarton.Fonts.Afm.FontMetrics fontMetrics
      = new global::DripSharp.PdfCarton.Fonts.Afm.FontMetrics();
    global::DripSharp.Testing.JavaAssertions.Equal((float)(0),
      fontMetrics.AverageCharacterWidth, null, 0.0F);
    global::DripSharp.PdfCarton.Fonts.Afm.CharMetric charMetric10
      = new global::DripSharp.PdfCarton.Fonts.Afm.CharMetric();
    charMetric10.Name = global::DripSharp.PdfCarton.Tests.Support.TestPath("fontbox", "ten");
    charMetric10.Wx = 10.0F;
    charMetric10.Wy = 20.0F;
    fontMetrics.AddCharMetric(charMetric10);
    global::DripSharp.PdfCarton.Fonts.Afm.CharMetric charMetric20
      = new global::DripSharp.PdfCarton.Fonts.Afm.CharMetric();
    charMetric20.Name = global::DripSharp.PdfCarton.Tests.Support.TestPath("fontbox", "twenty");
    charMetric20.Wx = 20.0F;
    charMetric20.Wy = 40.0F;
    fontMetrics.AddCharMetric(charMetric20);
    global::DripSharp.PdfCarton.Fonts.Afm.CharMetric charMetric30
      = new global::DripSharp.PdfCarton.Fonts.Afm.CharMetric();
    charMetric30.Name = global::DripSharp.PdfCarton.Tests.Support.TestPath("fontbox", "thirty");
    charMetric30.Wx = 30.0F;
    charMetric30.Wy = 60.0F;
    fontMetrics.AddCharMetric(charMetric30);
    global::DripSharp.PdfCarton.Fonts.Afm.CharMetric charMetric40
      = new global::DripSharp.PdfCarton.Fonts.Afm.CharMetric();
    charMetric40.Name = global::DripSharp.PdfCarton.Tests.Support.TestPath("fontbox", "forty");
    charMetric40.Wx = 40.0F;
    charMetric40.Wy = 80.0F;
    fontMetrics.AddCharMetric(charMetric40);
    global::DripSharp.Testing.JavaAssertions.Equal(10.0F,
      fontMetrics.GetCharacterWidth(global::DripSharp.PdfCarton.Tests.Support.TestPath("fontbox",
      "ten")), null, 0.0F);
    global::DripSharp.Testing.JavaAssertions.Equal(30.0F,
      fontMetrics.GetCharacterWidth(global::DripSharp.PdfCarton.Tests.Support.TestPath("fontbox",
      "thirty")), null, 0.0F);
    global::DripSharp.Testing.JavaAssertions.Equal(0.0F,
      fontMetrics.GetCharacterWidth(global::DripSharp.PdfCarton.Tests.Support.TestPath("fontbox",
      "unknown")), null, 0.0F);
    global::DripSharp.Testing.JavaAssertions.Equal(40.0F,
      fontMetrics.GetCharacterHeight(global::DripSharp.PdfCarton.Tests.Support.TestPath("fontbox",
      "twenty")), null, 0.0F);
    global::DripSharp.Testing.JavaAssertions.Equal(80.0F,
      fontMetrics.GetCharacterHeight(global::DripSharp.PdfCarton.Tests.Support.TestPath("fontbox",
      "forty")), null, 0.0F);
    global::DripSharp.Testing.JavaAssertions.Equal(0.0F,
      fontMetrics.GetCharacterHeight(global::DripSharp.PdfCarton.Tests.Support.TestPath("fontbox",
      "unknown")), null, 0.0F);
    global::DripSharp.Testing.JavaAssertions.Equal((float)(25),
      fontMetrics.AverageCharacterWidth, null, 0.0F);
  }

  [Xunit.Fact]
  public void __Upstream_3561069765_1bfbda74ba98f3e7() {
    try {
      this.TestCharMetricDimensions();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_0928885915_13ac2f8fcce28f88() {
    try {
      this.TestCharMetrics();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_0990769406_0d05b82250443ad7() {
    try {
      this.TestComposites();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_0178127760_ce555ae51da17a4e() {
    try {
      this.TestFontMetricsComplexValues();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_3628379878_732f01d4d2f2e286() {
    try {
      this.TestFontMetricsNames();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_1083189270_1652522fd5de55ab() {
    try {
      this.TestFontMetricsSimpleValues();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_3174960274_20cb2d14231b918d() {
    try {
      this.TestKernData();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_0822867027_811752a1741f29fd() {
    try {
      this.TestMetricSets();
    } finally {
    }
  }
}
