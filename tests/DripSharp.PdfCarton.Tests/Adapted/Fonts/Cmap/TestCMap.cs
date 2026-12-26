// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
namespace DripSharp.PdfCarton.Fonts.Cmap;

public class TestCMap {
  internal virtual void TestLookup() {
    byte[] bs = new byte[] { unchecked((byte)0xC8) };
    global::DripSharp.PdfCarton.Fonts.Cmap.CMap cMap
      = new global::DripSharp.PdfCarton.Fonts.Cmap.CMap();
    cMap.AddCharMapping(bs, global::DripSharp.PdfCarton.Tests.Support.TestPath("fontbox", "a"));
    global::DripSharp.Testing.JavaAssertions.Equal("a", cMap.ToUnicode(bs), null);
  }

  internal virtual void TestPDFBox3997() { {
      global::DripSharp.PdfCarton.Fonts.Ttf.TrueTypeFont ttf
        = new global::DripSharp.PdfCarton.Fonts.Ttf.TTFParser().Parse(new global::DripSharp.PdfCarton.IO.RandomAccessReadBufferedFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("fontbox",
        "target/fonts/NotoEmoji-Regular.ttf")));
      global::System.Exception __dripsharpPrimary_58_27_0 = null!;
      try {
        global::DripSharp.PdfCarton.Fonts.Ttf.CmapLookup cmap = ttf.GetUnicodeCmapLookup(false);
        global::DripSharp.Testing.JavaAssertions.Equal(886, cmap.GetGlyphId(128641), null);
      } catch (global::System.Exception __dripsharpCaught_58_27_0) {
        __dripsharpPrimary_58_27_0 = __dripsharpCaught_58_27_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(ttf, __dripsharpPrimary_58_27_0);
      }
    }
  }

  [Xunit.Fact]
  public void __Upstream_3670123692_e14a4774b2d417c9() {
    try {
      this.TestLookup();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_1724552495_2e4a79ed7f23a252() {
    try {
      this.TestPDFBox3997();
    } finally {
    }
  }
}
