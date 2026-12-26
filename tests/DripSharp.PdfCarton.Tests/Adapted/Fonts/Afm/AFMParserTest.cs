// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
namespace DripSharp.PdfCarton.Fonts.Afm;

public class AFMParserTest {
  public const string HelveticaAfm = "src/test/resources/afm/Helvetica.afm";

  internal virtual void TestStartFontMetrics() {
    global::DripSharp.Testing.JavaAssertions.Throws<global::System.IO.IOException>(()
      => new global::DripSharp.PdfCarton.Fonts.Afm.AFMParser(global::DripSharp.Runtime.JavaCompat.NewMemoryStream(global::DripSharp.Runtime.JavaCompat.StringGetBytes("huhu",
      global::DripSharp.Runtime.JavaStandardCharsets.USASCII))).Parse(),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("fontbox",
      global::DripSharp.Runtime.JavaCompat.Concat("The AFMParser should have thrown an IOException because of a missing ",
      global::DripSharp.PdfCarton.Fonts.Afm.AFMParser.StartFontMetrics)));
  }

  internal virtual void TestEndFontMetrics() { {
      global::System.IO.Stream @is
        = global::DripSharp.Runtime.JavaCompat.OpenFileInput(global::DripSharp.PdfCarton.Tests.Support.TestPath("fontbox",
        "src/test/resources/afm/NoEndFontMetrics.afm"));
      global::System.Exception __dripsharpPrimary_58_26_0 = null!;
      try {
        global::DripSharp.PdfCarton.Fonts.Afm.AFMParser parser
          = new global::DripSharp.PdfCarton.Fonts.Afm.AFMParser(@is);
        global::System.IO.IOException e
          = global::DripSharp.Testing.JavaAssertions.Throws<global::System.IO.IOException>(()
          => { parser.Parse(); }, global::DripSharp.PdfCarton.Tests.Support.TestPath("fontbox",
          global::DripSharp.Runtime.JavaCompat.Concat("The AFMParser should have thrown an IOException because of a missing ",
          global::DripSharp.PdfCarton.Fonts.Afm.AFMParser.EndFontMetrics)));
        global::DripSharp.Testing.JavaAssertions.True(global::DripSharp.Runtime.JavaCompat.StringContains(global::DripSharp.Runtime.JavaCompat.ExceptionMessage(e),
          "Unknown AFM key"), null);
      } catch (global::System.Exception __dripsharpCaught_58_26_0) {
        __dripsharpPrimary_58_26_0 = __dripsharpCaught_58_26_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(@is, __dripsharpPrimary_58_26_0);
      }
    }
  }

  internal virtual void TestMalformedFloat() { {
      global::System.IO.Stream @is
        = global::DripSharp.Runtime.JavaCompat.OpenFileInput(global::DripSharp.PdfCarton.Tests.Support.TestPath("fontbox",
        "src/test/resources/afm/MalformedFloat.afm"));
      global::System.Exception __dripsharpPrimary_70_26_0 = null!;
      try {
        global::DripSharp.PdfCarton.Fonts.Afm.AFMParser parser
          = new global::DripSharp.PdfCarton.Fonts.Afm.AFMParser(@is);
        global::System.IO.IOException e
          = global::DripSharp.Testing.JavaAssertions.Throws<global::System.IO.IOException>(()
          => { parser.Parse(); }, global::DripSharp.PdfCarton.Tests.Support.TestPath("fontbox",
          "The AFMParser should have thrown an IOException because of a malformed float value"));
        global::DripSharp.Testing.JavaAssertions.InstanceOf<global::DripSharp.Runtime.JavaNumberFormatException>(global::DripSharp.Runtime.JavaCompat.GetCause(e)!,
          null);
        global::DripSharp.Testing.JavaAssertions.True(global::DripSharp.Runtime.JavaCompat.StringContains(global::DripSharp.Runtime.JavaCompat.ExceptionMessage(e),
          "4,1ab"), null);
      } catch (global::System.Exception __dripsharpCaught_70_26_0) {
        __dripsharpPrimary_70_26_0 = __dripsharpCaught_70_26_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(@is, __dripsharpPrimary_70_26_0);
      }
    }
  }

  internal virtual void TestMalformedInteger() { {
      global::System.IO.Stream @is
        = global::DripSharp.Runtime.JavaCompat.OpenFileInput(global::DripSharp.PdfCarton.Tests.Support.TestPath("fontbox",
        "src/test/resources/afm/MalformedInteger.afm"));
      global::System.Exception __dripsharpPrimary_83_26_0 = null!;
      try {
        global::DripSharp.PdfCarton.Fonts.Afm.AFMParser parser
          = new global::DripSharp.PdfCarton.Fonts.Afm.AFMParser(@is);
        global::System.IO.IOException e
          = global::DripSharp.Testing.JavaAssertions.Throws<global::System.IO.IOException>(()
          => { parser.Parse(); }, global::DripSharp.PdfCarton.Tests.Support.TestPath("fontbox",
          "The AFMParser should have thrown an IOException because of a malformed int value"));
        global::DripSharp.Testing.JavaAssertions.InstanceOf<global::DripSharp.Runtime.JavaNumberFormatException>(global::DripSharp.Runtime.JavaCompat.GetCause(e)!,
          null);
        global::DripSharp.Testing.JavaAssertions.True(global::DripSharp.Runtime.JavaCompat.StringContains(global::DripSharp.Runtime.JavaCompat.ExceptionMessage(e),
          "3.4"), null);
      } catch (global::System.Exception __dripsharpCaught_83_26_0) {
        __dripsharpPrimary_83_26_0 = __dripsharpCaught_83_26_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(@is, __dripsharpPrimary_83_26_0);
      }
    }
  }

  internal virtual void TestHelveticaFontMetrics() { {
      global::System.IO.Stream @is
        = global::DripSharp.Runtime.JavaCompat.OpenFileInput(global::DripSharp.PdfCarton.Tests.Support.TestPath("fontbox",
        global::DripSharp.PdfCarton.Fonts.Afm.AFMParserTest.HelveticaAfm));
      global::System.Exception __dripsharpPrimary_96_26_0 = null!;
      try {
        global::DripSharp.PdfCarton.Fonts.Afm.AFMParser parser
          = new global::DripSharp.PdfCarton.Fonts.Afm.AFMParser(@is);
        this.CheckHelveticaFontMetrics(parser.Parse());
      } catch (global::System.Exception __dripsharpCaught_96_26_0) {
        __dripsharpPrimary_96_26_0 = __dripsharpCaught_96_26_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(@is, __dripsharpPrimary_96_26_0);
      }
    }
  }

  internal virtual void TestHelveticaCharMetrics() { {
      global::System.IO.Stream @is
        = global::DripSharp.Runtime.JavaCompat.OpenFileInput(global::DripSharp.PdfCarton.Tests.Support.TestPath("fontbox",
        global::DripSharp.PdfCarton.Fonts.Afm.AFMParserTest.HelveticaAfm));
      global::System.Exception __dripsharpPrimary_106_26_0 = null!;
      try {
        global::DripSharp.PdfCarton.Fonts.Afm.AFMParser parser
          = new global::DripSharp.PdfCarton.Fonts.Afm.AFMParser(@is);
        global::DripSharp.PdfCarton.Fonts.Afm.FontMetrics fontMetrics = parser.Parse();
        this.CheckHelveticaCharMetrics(fontMetrics.CharMetrics);
      } catch (global::System.Exception __dripsharpCaught_106_26_0) {
        __dripsharpPrimary_106_26_0 = __dripsharpCaught_106_26_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(@is, __dripsharpPrimary_106_26_0);
      }
    }
  }

  internal virtual void TestHelveticaKernPairs() { {
      global::System.IO.Stream @is
        = global::DripSharp.Runtime.JavaCompat.OpenFileInput(global::DripSharp.PdfCarton.Tests.Support.TestPath("fontbox",
        global::DripSharp.PdfCarton.Fonts.Afm.AFMParserTest.HelveticaAfm));
      global::System.Exception __dripsharpPrimary_119_26_0 = null!;
      try {
        global::DripSharp.PdfCarton.Fonts.Afm.AFMParser parser
          = new global::DripSharp.PdfCarton.Fonts.Afm.AFMParser(@is);
        global::DripSharp.PdfCarton.Fonts.Afm.FontMetrics fontMetrics = parser.Parse();
        global::System.Collections.Generic.IList<global::DripSharp.PdfCarton.Fonts.Afm.KernPair> kernPairs
          = fontMetrics.KernPairs;
        global::DripSharp.Testing.JavaAssertions.Equal(2705,
          global::DripSharp.Runtime.JavaCompat.CollectionCount(kernPairs), null);
        this.CheckKernPair(kernPairs, global::DripSharp.PdfCarton.Tests.Support.TestPath("fontbox",
          "A"), global::DripSharp.PdfCarton.Tests.Support.TestPath("fontbox", "Ucircumflex"),
          (float)(unchecked(-50)), (float)(0));
        this.CheckKernPair(kernPairs, global::DripSharp.PdfCarton.Tests.Support.TestPath("fontbox",
          "W"), global::DripSharp.PdfCarton.Tests.Support.TestPath("fontbox", "agrave"),
          (float)(unchecked(-40)), (float)(0));
        global::DripSharp.Testing.JavaAssertions.True(global::DripSharp.Runtime.JavaCompat.ListIsEmpty(fontMetrics.KernPairs0),
          null);
        global::DripSharp.Testing.JavaAssertions.True(global::DripSharp.Runtime.JavaCompat.ListIsEmpty(fontMetrics.KernPairs1),
          null);
        global::DripSharp.Testing.JavaAssertions.True(global::DripSharp.Runtime.JavaCompat.ListIsEmpty(fontMetrics.Composites),
          null);
      } catch (global::System.Exception __dripsharpCaught_119_26_0) {
        __dripsharpPrimary_119_26_0 = __dripsharpCaught_119_26_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(@is, __dripsharpPrimary_119_26_0);
      }
    }
  }

  internal virtual void TestHelveticaFontMetricsReducedDataset() { {
      global::System.IO.Stream @is
        = global::DripSharp.Runtime.JavaCompat.OpenFileInput(global::DripSharp.PdfCarton.Tests.Support.TestPath("fontbox",
        global::DripSharp.PdfCarton.Fonts.Afm.AFMParserTest.HelveticaAfm));
      global::System.Exception __dripsharpPrimary_143_26_0 = null!;
      try {
        global::DripSharp.PdfCarton.Fonts.Afm.AFMParser parser
          = new global::DripSharp.PdfCarton.Fonts.Afm.AFMParser(@is);
        this.CheckHelveticaFontMetrics(parser.Parse(true));
      } catch (global::System.Exception __dripsharpCaught_143_26_0) {
        __dripsharpPrimary_143_26_0 = __dripsharpCaught_143_26_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(@is, __dripsharpPrimary_143_26_0);
      }
    }
  }

  internal virtual void TestHelveticaCharMetricsReducedDataset() { {
      global::System.IO.Stream @is
        = global::DripSharp.Runtime.JavaCompat.OpenFileInput(global::DripSharp.PdfCarton.Tests.Support.TestPath("fontbox",
        global::DripSharp.PdfCarton.Fonts.Afm.AFMParserTest.HelveticaAfm));
      global::System.Exception __dripsharpPrimary_153_26_0 = null!;
      try {
        global::DripSharp.PdfCarton.Fonts.Afm.AFMParser parser
          = new global::DripSharp.PdfCarton.Fonts.Afm.AFMParser(@is);
        global::DripSharp.PdfCarton.Fonts.Afm.FontMetrics fontMetrics = parser.Parse(true);
        this.CheckHelveticaCharMetrics(fontMetrics.CharMetrics);
      } catch (global::System.Exception __dripsharpCaught_153_26_0) {
        __dripsharpPrimary_153_26_0 = __dripsharpCaught_153_26_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(@is, __dripsharpPrimary_153_26_0);
      }
    }
  }

  internal virtual void TestHelveticaKernPairsReducedDataset() { {
      global::System.IO.Stream @is
        = global::DripSharp.Runtime.JavaCompat.OpenFileInput(global::DripSharp.PdfCarton.Tests.Support.TestPath("fontbox",
        global::DripSharp.PdfCarton.Fonts.Afm.AFMParserTest.HelveticaAfm));
      global::System.Exception __dripsharpPrimary_166_26_0 = null!;
      try {
        global::DripSharp.PdfCarton.Fonts.Afm.AFMParser parser
          = new global::DripSharp.PdfCarton.Fonts.Afm.AFMParser(@is);
        global::DripSharp.PdfCarton.Fonts.Afm.FontMetrics fontMetrics = parser.Parse(true);
        global::DripSharp.Testing.JavaAssertions.True(global::DripSharp.Runtime.JavaCompat.ListIsEmpty(fontMetrics.KernPairs),
          null);
        global::DripSharp.Testing.JavaAssertions.True(global::DripSharp.Runtime.JavaCompat.ListIsEmpty(fontMetrics.KernPairs0),
          null);
        global::DripSharp.Testing.JavaAssertions.True(global::DripSharp.Runtime.JavaCompat.ListIsEmpty(fontMetrics.KernPairs1),
          null);
        global::DripSharp.Testing.JavaAssertions.True(global::DripSharp.Runtime.JavaCompat.ListIsEmpty(fontMetrics.Composites),
          null);
      } catch (global::System.Exception __dripsharpCaught_166_26_0) {
        __dripsharpPrimary_166_26_0 = __dripsharpCaught_166_26_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(@is, __dripsharpPrimary_166_26_0);
      }
    }
  }

  private void CheckHelveticaCharMetrics(global::System.Collections.Generic.IList<global::DripSharp.PdfCarton.Fonts.Afm.CharMetric> charMetrics) {
    global::DripSharp.Testing.JavaAssertions.Equal(315,
      global::DripSharp.Runtime.JavaCompat.CollectionCount(charMetrics), null);
    global::DripSharp.Runtime.JavaOptional<global::DripSharp.PdfCarton.Fonts.Afm.CharMetric> space
      = global::DripSharp.Runtime.JavaCompat.FindFirstOptional(global::DripSharp.Runtime.JavaCompat.StreamFilter(global::DripSharp.Runtime.JavaCompat.Stream(charMetrics),
      (c) => global::DripSharp.Runtime.JavaCompat.Equals("space", c.Name)));
    global::DripSharp.Testing.JavaAssertions.True(space.IsPresent(), null);
    global::DripSharp.PdfCarton.Fonts.Afm.CharMetric spaceCharMetric = space.Get();
    global::DripSharp.Testing.JavaAssertions.Equal(278.0F, spaceCharMetric.Wx, null, 0.0F);
    global::DripSharp.Testing.JavaAssertions.Equal(32, spaceCharMetric.CharacterCode, null);
    this.CheckBBox(spaceCharMetric.BoundingBox, (float)(0), (float)(0), (float)(0),
      (float)(0));
    global::DripSharp.Testing.JavaAssertions.True(global::DripSharp.Runtime.JavaCompat.ListIsEmpty(spaceCharMetric.Ligatures),
      null);
    global::DripSharp.Testing.JavaAssertions.Null(spaceCharMetric.W, null);
    global::DripSharp.Testing.JavaAssertions.Null(spaceCharMetric.W0, null);
    global::DripSharp.Testing.JavaAssertions.Null(spaceCharMetric.W1, null);
    global::DripSharp.Testing.JavaAssertions.Null(spaceCharMetric.Vv, null);
    global::DripSharp.Runtime.JavaOptional<global::DripSharp.PdfCarton.Fonts.Afm.CharMetric> ring
      = global::DripSharp.Runtime.JavaCompat.FindFirstOptional(global::DripSharp.Runtime.JavaCompat.StreamFilter(global::DripSharp.Runtime.JavaCompat.Stream(charMetrics),
      (c) => global::DripSharp.Runtime.JavaCompat.Equals("ring", c.Name)));
    global::DripSharp.Testing.JavaAssertions.True(ring.IsPresent(), null);
    global::DripSharp.PdfCarton.Fonts.Afm.CharMetric ringCharMetric = ring.Get();
    global::DripSharp.Testing.JavaAssertions.Equal(333.0F, ringCharMetric.Wx, null, 0.0F);
    global::DripSharp.Testing.JavaAssertions.Equal(202, ringCharMetric.CharacterCode, null);
    this.CheckBBox(ringCharMetric.BoundingBox, (float)(75), (float)(572), (float)(259),
      (float)(756));
    global::DripSharp.Testing.JavaAssertions.True(global::DripSharp.Runtime.JavaCompat.ListIsEmpty(ringCharMetric.Ligatures),
      null);
    global::DripSharp.Testing.JavaAssertions.Null(ringCharMetric.W, null);
    global::DripSharp.Testing.JavaAssertions.Null(ringCharMetric.W0, null);
    global::DripSharp.Testing.JavaAssertions.Null(ringCharMetric.W1, null);
    global::DripSharp.Testing.JavaAssertions.Null(ringCharMetric.Vv, null);
  }

  private void CheckHelveticaFontMetrics(global::DripSharp.PdfCarton.Fonts.Afm.FontMetrics fontMetrics) {
    global::DripSharp.Testing.JavaAssertions.Equal(4.1F, fontMetrics.AFMVersion, null, 0.0F);
    global::DripSharp.Testing.JavaAssertions.Equal("Helvetica", fontMetrics.FontName, null);
    global::DripSharp.Testing.JavaAssertions.Equal("Helvetica", fontMetrics.FullName, null);
    global::DripSharp.Testing.JavaAssertions.Equal("Helvetica", fontMetrics.FamilyName, null);
    global::DripSharp.Testing.JavaAssertions.Equal("Medium", fontMetrics.Weight, null);
    this.CheckBBox(fontMetrics.FontBBox, -166.0F, -225.0F, 1000.0F, 931.0F);
    global::DripSharp.Testing.JavaAssertions.Equal("002.000", fontMetrics.FontVersion, null);
    global::DripSharp.Testing.JavaAssertions.Equal("Copyright (c) 1985, 1987, 1989, 1990, 1997 Adobe Systems Incorporated.  All Rights Reserved.Helvetica is a trademark of Linotype-Hell AG and/or its subsidiaries.",
      fontMetrics.Notice, null);
    global::DripSharp.Testing.JavaAssertions.Equal("AdobeStandardEncoding",
      fontMetrics.EncodingScheme, null);
    global::DripSharp.Testing.JavaAssertions.Equal(0, fontMetrics.MappingScheme, null);
    global::DripSharp.Testing.JavaAssertions.Equal(0, fontMetrics.EscChar, null);
    global::DripSharp.Testing.JavaAssertions.Equal("ExtendedRoman", fontMetrics.CharacterSet,
      null);
    global::DripSharp.Testing.JavaAssertions.Equal(0, fontMetrics.Characters, null);
    global::DripSharp.Testing.JavaAssertions.True(fontMetrics.IsBaseFont, null);
    global::DripSharp.Testing.JavaAssertions.Null(fontMetrics.VVector, null);
    global::DripSharp.Testing.JavaAssertions.False(fontMetrics.IsFixedV, null);
    global::DripSharp.Testing.JavaAssertions.Equal(718.0F, fontMetrics.CapHeight, null, 0.0F);
    global::DripSharp.Testing.JavaAssertions.Equal(523.0F, fontMetrics.XHeight, null, 0.0F);
    global::DripSharp.Testing.JavaAssertions.Equal(718.0F, fontMetrics.Ascender, null, 0.0F);
    global::DripSharp.Testing.JavaAssertions.Equal(-207.0F, fontMetrics.Descender, null, 0.0F);
    global::DripSharp.Testing.JavaAssertions.Equal(76.0F, fontMetrics.StandardHorizontalWidth,
      null, 0.0F);
    global::DripSharp.Testing.JavaAssertions.Equal(88.0F, fontMetrics.StandardVerticalWidth,
      null, 0.0F);
    global::System.Collections.Generic.IList<string> comments = fontMetrics.Comments;
    global::DripSharp.Testing.JavaAssertions.Equal(4,
      global::DripSharp.Runtime.JavaCompat.CollectionCount(comments), null);
    global::DripSharp.Testing.JavaAssertions.Equal("Copyright (c) 1985, 1987, 1989, 1990, 1997 Adobe Systems Incorporated.  All Rights Reserved.",
      global::DripSharp.Runtime.JavaCompat.ListGet(comments, 0), null);
    global::DripSharp.Testing.JavaAssertions.Equal("UniqueID 43054",
      global::DripSharp.Runtime.JavaCompat.ListGet(comments, 2), null);
    global::DripSharp.Testing.JavaAssertions.Equal(-100.0F, fontMetrics.UnderlinePosition,
      null, 0.0F);
    global::DripSharp.Testing.JavaAssertions.Equal(50.0F, fontMetrics.UnderlineThickness, null,
      0.0F);
    global::DripSharp.Testing.JavaAssertions.Equal(0.0F, fontMetrics.ItalicAngle, null, 0.0F);
    global::DripSharp.Testing.JavaAssertions.Null(fontMetrics.CharWidth, null);
    global::DripSharp.Testing.JavaAssertions.False(fontMetrics.IsFixedPitch, null);
  }

  private void CheckBBox(global::DripSharp.PdfCarton.Fonts.Util.BoundingBox bBox, float lowerX,
    float lowerY, float upperX, float upperY) {
    global::DripSharp.Testing.JavaAssertions.NotNull(bBox, null);
    global::DripSharp.Testing.JavaAssertions.Equal(lowerX, bBox.LowerLeftX, null, 0.0F);
    global::DripSharp.Testing.JavaAssertions.Equal(lowerY, bBox.LowerLeftY, null, 0.0F);
    global::DripSharp.Testing.JavaAssertions.Equal(upperX, bBox.UpperRightX, null, 0.0F);
    global::DripSharp.Testing.JavaAssertions.Equal(upperY, bBox.UpperRightY, null, 0.0F);
  }

  private void CheckKernPair(global::System.Collections.Generic.IList<global::DripSharp.PdfCarton.Fonts.Afm.KernPair> kernPairs,
    string firstKernChar, string secondKernChar, float x, float y) {
    global::DripSharp.Runtime.JavaOptional<global::DripSharp.PdfCarton.Fonts.Afm.KernPair> kernPair
      = global::DripSharp.Runtime.JavaCompat.FindFirstOptional(global::DripSharp.Runtime.JavaCompat.StreamFilter(global::DripSharp.Runtime.JavaCompat.StreamFilter(global::DripSharp.Runtime.JavaCompat.Stream(kernPairs),
      (k) => global::DripSharp.Runtime.JavaCompat.Equals(firstKernChar, k.FirstKernCharacter)),
      (k) => global::DripSharp.Runtime.JavaCompat.Equals(secondKernChar,
      k.SecondKernCharacter)));
    global::DripSharp.Testing.JavaAssertions.True(kernPair.IsPresent(), null);
    global::DripSharp.Testing.JavaAssertions.Equal(x, kernPair.Get().X, null, 0.0F);
    global::DripSharp.Testing.JavaAssertions.Equal(y, kernPair.Get().Y, null, 0.0F);
  }

  [Xunit.Fact]
  public void __Upstream_3582781131_410e1d71d70953fe() {
    try {
      this.TestEndFontMetrics();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_1111395054_e6fc38871c1dd1ff() {
    try {
      this.TestHelveticaCharMetrics();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_0339911016_3364426f2a7bcfe4() {
    try {
      this.TestHelveticaCharMetricsReducedDataset();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_0103462869_eecefff6015dd2e9() {
    try {
      this.TestHelveticaFontMetrics();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_1450094095_747e34df4e0b1773() {
    try {
      this.TestHelveticaFontMetricsReducedDataset();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_2470891524_5bbfc4c6155e682a() {
    try {
      this.TestHelveticaKernPairs();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_3553183742_b2f2bc6edae127cd() {
    try {
      this.TestHelveticaKernPairsReducedDataset();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_0221691027_1282cbb067aa1abd() {
    try {
      this.TestMalformedFloat();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_1021209013_334e299826bfdc2f() {
    try {
      this.TestMalformedInteger();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_2611575908_28367511b84df86f() {
    try {
      this.TestStartFontMetrics();
    } finally {
    }
  }
}
