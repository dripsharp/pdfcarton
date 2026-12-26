// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
namespace DripSharp.PdfCarton.Fonts.Pfb;

public class PfbParserTest {
  internal virtual void TestPfb() {
    global::DripSharp.PdfCarton.Fonts.Type1.Type1Font font; {
      global::System.IO.Stream @is
        = global::DripSharp.Runtime.JavaCompat.OpenFileInput(global::DripSharp.PdfCarton.Tests.Support.TestPath("fontbox",
        "target/fonts/OpenSans-Regular.pfb"));
      global::System.Exception __dripsharpPrimary_44_26_0 = null!;
      try {
        font = global::DripSharp.PdfCarton.Fonts.Type1.Type1Font.CreateWithPFB(@is);
      } catch (global::System.Exception __dripsharpCaught_44_26_0) {
        __dripsharpPrimary_44_26_0 = __dripsharpCaught_44_26_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(@is, __dripsharpPrimary_44_26_0);
      }
    }
    global::DripSharp.Testing.JavaAssertions.Equal("1.10", font.GetVersion(), null);
    global::DripSharp.Testing.JavaAssertions.Equal("OpenSans-Regular", font.GetFontName(), null);
    global::DripSharp.Testing.JavaAssertions.Equal("Open Sans Regular", font.GetFullName(), null);
    global::DripSharp.Testing.JavaAssertions.Equal("Open Sans", font.GetFamilyName(), null);
    global::DripSharp.Testing.JavaAssertions.Equal("Digitized data copyright (c) 2010-2011, Google Corporation.",
      font.GetNotice(), null);
    global::DripSharp.Testing.JavaAssertions.False(font.IsFixedPitch(), null);
    global::DripSharp.Testing.JavaAssertions.False(font.IsForceBold(), null);
    global::DripSharp.Testing.JavaAssertions.Equal((float)(0), font.GetItalicAngle(), null);
    global::DripSharp.Testing.JavaAssertions.Equal("Book", font.GetWeight(), null);
    global::DripSharp.Testing.JavaAssertions.InstanceOf<global::DripSharp.PdfCarton.Fonts.Encodings.BuiltInEncoding>(font.GetEncoding(),
      null);
    global::DripSharp.Testing.JavaAssertions.Equal(4498, font.GetASCIISegment().Length, null);
    global::DripSharp.Testing.JavaAssertions.Equal(95911, font.GetBinarySegment().Length, null);
    global::DripSharp.Testing.JavaAssertions.Equal(938,
      global::DripSharp.Runtime.JavaCompat.MapCount(font.GetCharStringsDict()), null);
    foreach (string s in global::DripSharp.Runtime.JavaCompat.MapKeySet(font.GetCharStringsDict())) {
      global::DripSharp.Testing.JavaAssertions.NotNull(font.GetPath(global::DripSharp.PdfCarton.Tests.Support.TestPath("fontbox",
        s)), null);
      global::DripSharp.Testing.JavaAssertions.True(font.HasGlyph(global::DripSharp.PdfCarton.Tests.Support.TestPath("fontbox",
        s)), null);
    }
  }

  internal virtual void TestPfbPDFBox5713() {
    global::DripSharp.PdfCarton.Fonts.Type1.Type1Font font; {
      global::System.IO.Stream @is
        = global::DripSharp.Runtime.JavaCompat.OpenFileInput(global::DripSharp.PdfCarton.Tests.Support.TestPath("fontbox",
        "target/fonts/DejaVuSerifCondensed.pfb"));
      global::System.Exception __dripsharpPrimary_77_26_0 = null!;
      try {
        font = global::DripSharp.PdfCarton.Fonts.Type1.Type1Font.CreateWithPFB(@is);
      } catch (global::System.Exception __dripsharpCaught_77_26_0) {
        __dripsharpPrimary_77_26_0 = __dripsharpCaught_77_26_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(@is, __dripsharpPrimary_77_26_0);
      }
    }
    global::DripSharp.Testing.JavaAssertions.Equal("Version 2.33", font.GetVersion(), null);
    global::DripSharp.Testing.JavaAssertions.Equal("DejaVuSerifCondensed", font.GetFontName(),
      null);
    global::DripSharp.Testing.JavaAssertions.Equal("DejaVu Serif Condensed", font.GetFullName(),
      null);
    global::DripSharp.Testing.JavaAssertions.Equal("DejaVu Serif Condensed", font.GetFamilyName(),
      null);
    global::DripSharp.Testing.JavaAssertions.Equal("Copyright [c] 2003 by Bitstream, Inc. All Rights Reserved.",
      font.GetNotice(), null);
    global::DripSharp.Testing.JavaAssertions.False(font.IsFixedPitch(), null);
    global::DripSharp.Testing.JavaAssertions.False(font.IsForceBold(), null);
    global::DripSharp.Testing.JavaAssertions.Equal((float)(0), font.GetItalicAngle(), null);
    global::DripSharp.Testing.JavaAssertions.Equal("Book", font.GetWeight(), null);
    global::DripSharp.Testing.JavaAssertions.InstanceOf<global::DripSharp.PdfCarton.Fonts.Encodings.BuiltInEncoding>(font.GetEncoding(),
      null);
    global::DripSharp.Testing.JavaAssertions.Equal(5959, font.GetASCIISegment().Length, null);
    global::DripSharp.Testing.JavaAssertions.Equal(1056090, font.GetBinarySegment().Length, null);
    global::DripSharp.Testing.JavaAssertions.Equal(3399,
      global::DripSharp.Runtime.JavaCompat.MapCount(font.GetCharStringsDict()), null);
  }

  internal virtual void TestEmpty() {
    global::DripSharp.Testing.JavaAssertions.Throws<global::System.IO.IOException>(()
      => global::DripSharp.PdfCarton.Fonts.Type1.Type1Font.CreateWithPFB(new byte[0]), null);
  }

  internal virtual void TestNegativeRecordSize() {
    byte[] crashInput = new byte[] { unchecked((byte)0x80), unchecked((byte)(1)),
      unchecked((byte)(1)), unchecked((byte)(0)), unchecked((byte)(0)), unchecked((byte)0xFF),
      unchecked((byte)0xFF), unchecked((byte)0xFF), unchecked((byte)0xFF),
      unchecked((byte)0xFF), unchecked((byte)0xFF), unchecked((byte)0xFF),
      unchecked((byte)(39)), unchecked((byte)(5)), unchecked((byte)0xF8),
      unchecked((byte)0xFF), unchecked((byte)0xD2), unchecked((byte)(64)) };
    global::DripSharp.Testing.JavaAssertions.Throws<global::System.IO.IOException>(()
      => new global::DripSharp.PdfCarton.Fonts.Pfb.PfbParser(crashInput), null);
  }

  [Xunit.Fact]
  public void __Upstream_0943152091_3f578c7f862f2c60() {
    try {
      this.TestEmpty();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_1243404857_2dda0afbc33b6741() {
    try {
      this.TestNegativeRecordSize();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_0725013306_d2be8d82c59e8ac4() {
    try {
      this.TestPfb();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_3808940567_2f1f03db27154302() {
    try {
      this.TestPfbPDFBox5713();
    } finally {
    }
  }
}
