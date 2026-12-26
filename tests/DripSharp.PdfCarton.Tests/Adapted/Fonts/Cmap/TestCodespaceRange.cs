// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
namespace DripSharp.PdfCarton.Fonts.Cmap;

public class TestCodespaceRange {
  internal virtual void testCodeLength() {
    byte[] startBytes1 = new byte[] { unchecked((byte)(0)) };
    byte[] endBytes1 = new byte[] { unchecked((byte)(32)) };
    global::DripSharp.PdfCarton.Fonts.Cmap.CodespaceRange range1
      = new global::DripSharp.PdfCarton.Fonts.Cmap.CodespaceRange(startBytes1, endBytes1);
    global::DripSharp.Testing.JavaAssertions.Equal(1, range1.GetCodeLength(), null);
    byte[] startBytes2 = new byte[] { unchecked((byte)(0)), unchecked((byte)(0)) };
    byte[] endBytes2 = new byte[] { unchecked((byte)(1)), unchecked((byte)(32)) };
    global::DripSharp.PdfCarton.Fonts.Cmap.CodespaceRange range2
      = new global::DripSharp.PdfCarton.Fonts.Cmap.CodespaceRange(startBytes2, endBytes2);
    global::DripSharp.Testing.JavaAssertions.Equal(2, range2.GetCodeLength(), null);
  }

  internal virtual void testConstructor() {
    byte[] startBytes1 = new byte[] { unchecked((byte)(0)) };
    byte[] endBytes2 = new byte[] { unchecked((byte)0xFF),
      unchecked((byte)0xFF) };
    new global::DripSharp.PdfCarton.Fonts.Cmap.CodespaceRange(startBytes1, endBytes2);
    byte[] startBytes3 = new byte[] { unchecked((byte)(1)) };
    byte[] endBytes4 = new byte[] { unchecked((byte)(1)), unchecked((byte)(32)) };
    global::DripSharp.Testing.JavaAssertions.Throws<global::System.ArgumentException>(()
      => new global::DripSharp.PdfCarton.Fonts.Cmap.CodespaceRange(startBytes3, endBytes4), null);
  }

  internal virtual void testMatches() {
    byte[] startBytes1 = new byte[] { unchecked((byte)(0)) };
    byte[] endBytes1 = new byte[] { unchecked((byte)0xA0) };
    global::DripSharp.PdfCarton.Fonts.Cmap.CodespaceRange range1
      = new global::DripSharp.PdfCarton.Fonts.Cmap.CodespaceRange(startBytes1, endBytes1);
    global::DripSharp.Testing.JavaAssertions.True(range1.Matches(new byte[] { unchecked((byte)(0)) }),
      null);
    global::DripSharp.Testing.JavaAssertions.True(range1.Matches(new byte[] { unchecked((byte)0xA0) }),
      null);
    global::DripSharp.Testing.JavaAssertions.True(range1.Matches(new byte[] { unchecked((byte)(16)) }),
      null);
    global::DripSharp.Testing.JavaAssertions.False(range1.Matches(new byte[] { unchecked((byte)0xA1) }),
      null);
    global::DripSharp.Testing.JavaAssertions.False(range1.Matches(new byte[] { unchecked((byte)0xD0) }),
      null);
    global::DripSharp.Testing.JavaAssertions.False(range1.Matches(new byte[] { unchecked((byte)(0)),
        unchecked((byte)(16)) }), null);
    byte[] startBytes2 = new byte[] { unchecked((byte)0x81), unchecked((byte)(64)) };
    byte[] endBytes2 = new byte[] { unchecked((byte)0x9F), unchecked((byte)0xFC) };
    global::DripSharp.PdfCarton.Fonts.Cmap.CodespaceRange range2
      = new global::DripSharp.PdfCarton.Fonts.Cmap.CodespaceRange(startBytes2, endBytes2);
    global::DripSharp.Testing.JavaAssertions.True(range2.Matches(new byte[] { unchecked((byte)0x81),
        unchecked((byte)(64)) }), null);
    global::DripSharp.Testing.JavaAssertions.True(range2.Matches(new byte[] { unchecked((byte)0x81),
        unchecked((byte)0xFC) }), null);
    global::DripSharp.Testing.JavaAssertions.True(range2.Matches(new byte[] { unchecked((byte)0x81),
        unchecked((byte)(64)) }), null);
    global::DripSharp.Testing.JavaAssertions.True(range2.Matches(new byte[] { unchecked((byte)0x9F),
        unchecked((byte)(64)) }), null);
    global::DripSharp.Testing.JavaAssertions.True(range2.Matches(new byte[] { unchecked((byte)0x81),
        unchecked((byte)(101)) }), null);
    global::DripSharp.Testing.JavaAssertions.True(range2.Matches(new byte[] { unchecked((byte)0x90),
        unchecked((byte)(64)) }), null);
    global::DripSharp.Testing.JavaAssertions.False(range2.Matches(new byte[] { unchecked((byte)0x81),
        unchecked((byte)0xFD) }), null);
    global::DripSharp.Testing.JavaAssertions.False(range2.Matches(new byte[] { unchecked((byte)0xA0),
        unchecked((byte)(64)) }), null);
    global::DripSharp.Testing.JavaAssertions.False(range2.Matches(new byte[] { unchecked((byte)0x81),
        unchecked((byte)(32)) }), null);
    global::DripSharp.Testing.JavaAssertions.False(range2.Matches(new byte[] { unchecked((byte)(16)),
        unchecked((byte)(64)) }), null);
    global::DripSharp.Testing.JavaAssertions.False(range2.Matches(new byte[] { unchecked((byte)0x82),
        unchecked((byte)(32)) }), null);
    global::DripSharp.Testing.JavaAssertions.False(range2.Matches(new byte[] { unchecked((byte)(0)) }),
      null);
  }

  [Xunit.Fact]
  public void __Upstream_0297927013_11b313f19262d04c() {
    try {
      this.testCodeLength();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_4194569224_b5761cb612b0f651() {
    try {
      this.testConstructor();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_2595746881_ae057b5348642a96() {
    try {
      this.testMatches();
    } finally {
    }
  }
}
