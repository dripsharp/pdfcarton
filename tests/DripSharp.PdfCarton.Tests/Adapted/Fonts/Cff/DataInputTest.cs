// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
namespace DripSharp.PdfCarton.Fonts.Cff;

public class DataInputTest {
  internal virtual void testReadBytes() {
    byte[] data = new byte[] { unchecked((byte)(0)), unchecked((byte)0xFF),
      unchecked((byte)(2)), unchecked((byte)0xFD), unchecked((byte)(4)),
      unchecked((byte)0xFB), unchecked((byte)(6)), unchecked((byte)0xF9),
      unchecked((byte)(8)), unchecked((byte)0xF7) };
    global::DripSharp.PdfCarton.Fonts.Cff.DataInput dataInput
      = new global::DripSharp.PdfCarton.Fonts.Cff.DataInputByteArray(data);
    global::DripSharp.Testing.JavaAssertions.Throws<global::System.IO.IOException>(()
      => dataInput.ReadBytes(20), null);
    global::DripSharp.Testing.JavaAssertions.Equal(new byte[] { unchecked((byte)(0)) },
      dataInput.ReadBytes(1), null);
    global::DripSharp.Testing.JavaAssertions.Equal(new byte[] { unchecked((byte)0xFF),
        unchecked((byte)(2)), unchecked((byte)0xFD) }, dataInput.ReadBytes(3), null);
    dataInput.SetPosition(6);
    global::DripSharp.Testing.JavaAssertions.Equal(new byte[] { unchecked((byte)(6)),
        unchecked((byte)0xF9), unchecked((byte)(8)) }, dataInput.ReadBytes(3), null);
    global::DripSharp.Testing.JavaAssertions.Throws<global::System.IO.IOException>(()
      => dataInput.ReadBytes(unchecked(-1)), null);
    global::DripSharp.Testing.JavaAssertions.Throws<global::System.IO.IOException>(()
      => dataInput.ReadBytes(5), null);
  }

  internal virtual void testReadByte() {
    byte[] data = new byte[] { unchecked((byte)(0)), unchecked((byte)0xFF),
      unchecked((byte)(2)), unchecked((byte)0xFD), unchecked((byte)(4)),
      unchecked((byte)0xFB), unchecked((byte)(6)), unchecked((byte)0xF9),
      unchecked((byte)(8)), unchecked((byte)0xF7) };
    global::DripSharp.PdfCarton.Fonts.Cff.DataInput dataInput
      = new global::DripSharp.PdfCarton.Fonts.Cff.DataInputByteArray(data);
    global::DripSharp.Testing.JavaAssertions.Equal(0, (int)((sbyte)(dataInput.ReadByte())), null);
    global::DripSharp.Testing.JavaAssertions.Equal(unchecked(-1), (int)((sbyte)(dataInput.ReadByte())),
      null);
    dataInput.SetPosition(6);
    global::DripSharp.Testing.JavaAssertions.Equal(6, (int)((sbyte)(dataInput.ReadByte())), null);
    global::DripSharp.Testing.JavaAssertions.Equal(unchecked(-7), (int)((sbyte)(dataInput.ReadByte())),
      null);
    dataInput.SetPosition(unchecked((dataInput.Length() - 1)));
    global::DripSharp.Testing.JavaAssertions.Equal(unchecked(-9), (int)((sbyte)(dataInput.ReadByte())),
      null);
    global::DripSharp.Testing.JavaAssertions.Throws<global::System.IO.IOException>(()
      => { dataInput.ReadByte(); }, null);
  }

  internal virtual void testReadUnsignedByte() {
    byte[] data = new byte[] { unchecked((byte)(0)), unchecked((byte)0xFF),
      unchecked((byte)(2)), unchecked((byte)0xFD), unchecked((byte)(4)),
      unchecked((byte)0xFB), unchecked((byte)(6)), unchecked((byte)0xF9),
      unchecked((byte)(8)), unchecked((byte)0xF7) };
    global::DripSharp.PdfCarton.Fonts.Cff.DataInput dataInput
      = new global::DripSharp.PdfCarton.Fonts.Cff.DataInputByteArray(data);
    global::DripSharp.Testing.JavaAssertions.Equal(0, dataInput.ReadUnsignedByte(), null);
    global::DripSharp.Testing.JavaAssertions.Equal(255, dataInput.ReadUnsignedByte(), null);
    dataInput.SetPosition(6);
    global::DripSharp.Testing.JavaAssertions.Equal(6, dataInput.ReadUnsignedByte(), null);
    global::DripSharp.Testing.JavaAssertions.Equal(249, dataInput.ReadUnsignedByte(), null);
    dataInput.SetPosition(unchecked((dataInput.Length() - 1)));
    global::DripSharp.Testing.JavaAssertions.Equal(247, dataInput.ReadUnsignedByte(), null);
    global::DripSharp.Testing.JavaAssertions.Throws<global::System.IO.IOException>(()
      => { dataInput.ReadUnsignedByte(); }, null);
  }

  internal virtual void testBasics() {
    byte[] data = new byte[] { unchecked((byte)(0)), unchecked((byte)0xFF),
      unchecked((byte)(2)), unchecked((byte)0xFD), unchecked((byte)(4)),
      unchecked((byte)0xFB), unchecked((byte)(6)), unchecked((byte)0xF9),
      unchecked((byte)(8)), unchecked((byte)0xF7) };
    global::DripSharp.PdfCarton.Fonts.Cff.DataInput dataInput
      = new global::DripSharp.PdfCarton.Fonts.Cff.DataInputByteArray(data);
    global::DripSharp.Testing.JavaAssertions.Equal(10, dataInput.Length(), null);
    global::DripSharp.Testing.JavaAssertions.True(dataInput.HasRemaining(), null);
    global::DripSharp.Testing.JavaAssertions.Throws<global::System.IO.IOException>(()
      => dataInput.SetPosition(unchecked(-1)), null);
    int length = dataInput.Length();
    global::DripSharp.Testing.JavaAssertions.Throws<global::System.IO.IOException>(()
      => dataInput.SetPosition(length), null);
  }

  internal virtual void testPeek() {
    byte[] data = new byte[] { unchecked((byte)(0)), unchecked((byte)0xFF),
      unchecked((byte)(2)), unchecked((byte)0xFD), unchecked((byte)(4)),
      unchecked((byte)0xFB), unchecked((byte)(6)), unchecked((byte)0xF9),
      unchecked((byte)(8)), unchecked((byte)0xF7) };
    global::DripSharp.PdfCarton.Fonts.Cff.DataInput dataInput
      = new global::DripSharp.PdfCarton.Fonts.Cff.DataInputByteArray(data);
    global::DripSharp.Testing.JavaAssertions.Equal(0, dataInput.PeekUnsignedByte(0), null);
    global::DripSharp.Testing.JavaAssertions.Equal(251, dataInput.PeekUnsignedByte(5), null);
    global::DripSharp.Testing.JavaAssertions.Throws<global::System.IO.IOException>(()
      => dataInput.PeekUnsignedByte(unchecked(-1)), null);
    int length = dataInput.Length();
    global::DripSharp.Testing.JavaAssertions.Throws<global::System.IO.IOException>(()
      => dataInput.PeekUnsignedByte(length), null);
  }

  internal virtual void testReadShort() {
    byte[] data = new byte[] { unchecked((byte)(0)), unchecked((byte)(15)),
      unchecked((byte)0xAA), unchecked((byte)(0)), unchecked((byte)0xFE),
      unchecked((byte)0xFF) };
    global::DripSharp.PdfCarton.Fonts.Cff.DataInput dataInput
      = new global::DripSharp.PdfCarton.Fonts.Cff.DataInputByteArray(data);
    global::DripSharp.Testing.JavaAssertions.Equal(unchecked((short)(15)),
      ((global::DripSharp.PdfCarton.Fonts.Cff.DataInput)(dataInput)).ReadShort(), null);
    global::DripSharp.Testing.JavaAssertions.Equal(unchecked((short)(43520)),
      ((global::DripSharp.PdfCarton.Fonts.Cff.DataInput)(dataInput)).ReadShort(), null);
    global::DripSharp.Testing.JavaAssertions.Equal(unchecked((short)(65279)),
      ((global::DripSharp.PdfCarton.Fonts.Cff.DataInput)(dataInput)).ReadShort(), null);
    global::DripSharp.Testing.JavaAssertions.Throws<global::System.IO.IOException>(()
      => { dataInput.ReadShort(); }, null);
  }

  internal virtual void testReadUnsignedShort() {
    byte[] data = new byte[] { unchecked((byte)(0)), unchecked((byte)(15)),
      unchecked((byte)0xAA), unchecked((byte)(0)), unchecked((byte)0xFE),
      unchecked((byte)0xFF) };
    global::DripSharp.PdfCarton.Fonts.Cff.DataInput dataInput
      = new global::DripSharp.PdfCarton.Fonts.Cff.DataInputByteArray(data);
    global::DripSharp.Testing.JavaAssertions.Equal(15,
      ((global::DripSharp.PdfCarton.Fonts.Cff.DataInput)(dataInput)).ReadUnsignedShort(), null);
    global::DripSharp.Testing.JavaAssertions.Equal(43520,
      ((global::DripSharp.PdfCarton.Fonts.Cff.DataInput)(dataInput)).ReadUnsignedShort(), null);
    global::DripSharp.Testing.JavaAssertions.Equal(65279,
      ((global::DripSharp.PdfCarton.Fonts.Cff.DataInput)(dataInput)).ReadUnsignedShort(), null);
    global::DripSharp.Testing.JavaAssertions.Throws<global::System.IO.IOException>(()
      => { dataInput.ReadUnsignedShort(); }, null);
    byte[] data2 = new byte[] { unchecked((byte)(0)) };
    global::DripSharp.PdfCarton.Fonts.Cff.DataInput dataInput2
      = new global::DripSharp.PdfCarton.Fonts.Cff.DataInputByteArray(data2);
    global::DripSharp.Testing.JavaAssertions.Throws<global::System.IO.IOException>(()
      => { dataInput2.ReadUnsignedShort(); }, null);
  }

  internal virtual void testReadInt() {
    byte[] data = new byte[] { unchecked((byte)(0)), unchecked((byte)(15)),
      unchecked((byte)0xAA), unchecked((byte)(0)), unchecked((byte)0xFE),
      unchecked((byte)0xFF), unchecked((byte)(48)), unchecked((byte)(80)) };
    global::DripSharp.PdfCarton.Fonts.Cff.DataInput dataInput
      = new global::DripSharp.PdfCarton.Fonts.Cff.DataInputByteArray(data);
    global::DripSharp.Testing.JavaAssertions.Equal(1026560,
      ((global::DripSharp.PdfCarton.Fonts.Cff.DataInput)(dataInput)).ReadInt(), null);
    global::DripSharp.Testing.JavaAssertions.Equal(-16830384,
      ((global::DripSharp.PdfCarton.Fonts.Cff.DataInput)(dataInput)).ReadInt(), null);
    global::DripSharp.Testing.JavaAssertions.Throws<global::System.IO.IOException>(()
      => { dataInput.ReadInt(); }, null);
    byte[] data2 = new byte[] { unchecked((byte)(0)), unchecked((byte)(15)),
      unchecked((byte)0xAA) };
    global::DripSharp.PdfCarton.Fonts.Cff.DataInput dataInput2
      = new global::DripSharp.PdfCarton.Fonts.Cff.DataInputByteArray(data2);
    global::DripSharp.Testing.JavaAssertions.Throws<global::System.IO.IOException>(()
      => { dataInput2.ReadInt(); }, null);
  }

  [Xunit.Fact]
  public void __Upstream_3371019575_4ac489cb4016ae90() {
    try {
      this.testBasics();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_1000575245_deafd2cf3f00259d() {
    try {
      this.testPeek();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_1993763440_b284a05d57050441() {
    try {
      this.testReadByte();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_1677124611_db2a71e3f2adb3e2() {
    try {
      this.testReadBytes();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_2835267975_9c7a3841b9c99cba() {
    try {
      this.testReadInt();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_1692313620_4513c53f93e07f59() {
    try {
      this.testReadShort();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_0912382725_91bf7268fb7053af() {
    try {
      this.testReadUnsignedByte();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_2529249823_a4150b68dbb2bcf0() {
    try {
      this.testReadUnsignedShort();
    } finally {
    }
  }
}
