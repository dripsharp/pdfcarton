// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
namespace DripSharp.PdfCarton.IO;

public class RandomAccessReadWriteBufferTest {
  private const int NUM_ITERATIONS = 3;

  internal virtual void TestClose() {
    global::DripSharp.PdfCarton.IO.RandomAccess randomAccessReadWrite
      = new global::DripSharp.PdfCarton.IO.RandomAccessReadWriteBuffer();
    randomAccessReadWrite.Write(new byte[] { unchecked((byte)(1)), unchecked((byte)(2)),
        unchecked((byte)(3)), unchecked((byte)(4)) });
    global::DripSharp.Testing.JavaAssertions.False(randomAccessReadWrite.IsClosed(), null);
    randomAccessReadWrite.Dispose();
    global::DripSharp.Testing.JavaAssertions.True(randomAccessReadWrite.IsClosed(), null);
  }

  internal virtual void TestClear() { {
      global::DripSharp.PdfCarton.IO.RandomAccess randomAccessReadWrite
        = new global::DripSharp.PdfCarton.IO.RandomAccessReadWriteBuffer(4);
      global::System.Exception __dripsharpPrimary_49_27_0 = null!;
      try {
        randomAccessReadWrite.Write(new byte[] { unchecked((byte)(1)), unchecked((byte)(2)),
            unchecked((byte)(3)), unchecked((byte)(4)), unchecked((byte)(5)),
            unchecked((byte)(6)), unchecked((byte)(7)), unchecked((byte)(8)),
            unchecked((byte)(9)), unchecked((byte)(10)) });
        global::DripSharp.Testing.JavaAssertions.Equal((long)(10), randomAccessReadWrite.Length(),
          null);
        global::DripSharp.Testing.JavaAssertions.Equal((long)(10),
          randomAccessReadWrite.GetPosition(), null);
        randomAccessReadWrite.Clear();
        global::DripSharp.Testing.JavaAssertions.False(randomAccessReadWrite.IsClosed(), null);
        global::DripSharp.Testing.JavaAssertions.Equal((long)(0), randomAccessReadWrite.Length(),
          null);
        global::DripSharp.Testing.JavaAssertions.Equal((long)(0),
          randomAccessReadWrite.GetPosition(), null);
      } catch (global::System.Exception __dripsharpCaught_49_27_0) {
        __dripsharpPrimary_49_27_0 = __dripsharpCaught_49_27_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(randomAccessReadWrite,
          __dripsharpPrimary_49_27_0);
      }
    }
  }

  internal virtual void TestLengthWriteByte() { {
      global::DripSharp.PdfCarton.IO.RandomAccess randomAccessReadWrite
        = new global::DripSharp.PdfCarton.IO.RandomAccessReadWriteBuffer();
      global::System.Exception __dripsharpPrimary_64_27_0 = null!;
      try {
        global::DripSharp.Testing.JavaAssertions.Equal((long)(0), randomAccessReadWrite.Length(),
          null);
        randomAccessReadWrite.Write(1);
        randomAccessReadWrite.Write(2);
        randomAccessReadWrite.Write(3);
        global::DripSharp.Testing.JavaAssertions.Equal((long)(3), randomAccessReadWrite.Length(),
          null);
      } catch (global::System.Exception __dripsharpCaught_64_27_0) {
        __dripsharpPrimary_64_27_0 = __dripsharpCaught_64_27_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(randomAccessReadWrite,
          __dripsharpPrimary_64_27_0);
      }
    }
  }

  internal virtual void TestLengthWriteBytes() { {
      global::DripSharp.PdfCarton.IO.RandomAccess randomAccessReadWrite
        = new global::DripSharp.PdfCarton.IO.RandomAccessReadWriteBuffer();
      global::System.Exception __dripsharpPrimary_77_27_0 = null!;
      try {
        global::DripSharp.Testing.JavaAssertions.Equal((long)(0), randomAccessReadWrite.Length(),
          null);
        randomAccessReadWrite.Write(new byte[] { unchecked((byte)(1)), unchecked((byte)(2)),
            unchecked((byte)(3)), unchecked((byte)(4)), unchecked((byte)(5)),
            unchecked((byte)(6)), unchecked((byte)(7)) });
        global::DripSharp.Testing.JavaAssertions.Equal((long)(7), randomAccessReadWrite.Length(),
          null);
        randomAccessReadWrite.Write(new byte[] { unchecked((byte)(8)), unchecked((byte)(9)),
            unchecked((byte)(10)), unchecked((byte)(11)) });
        global::DripSharp.Testing.JavaAssertions.Equal((long)(11), randomAccessReadWrite.Length(),
          null);
      } catch (global::System.Exception __dripsharpCaught_77_27_0) {
        __dripsharpPrimary_77_27_0 = __dripsharpCaught_77_27_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(randomAccessReadWrite,
          __dripsharpPrimary_77_27_0);
      }
    }
  }

  internal virtual void TestPaging() { {
      global::DripSharp.PdfCarton.IO.RandomAccess randomAccessReadWrite
        = new global::DripSharp.PdfCarton.IO.RandomAccessReadWriteBuffer(5);
      global::System.Exception __dripsharpPrimary_90_27_0 = null!;
      try {
        global::DripSharp.Testing.JavaAssertions.Equal((long)(0), randomAccessReadWrite.Length(),
          null);
        randomAccessReadWrite.Write(new byte[] { unchecked((byte)(1)), unchecked((byte)(2)),
            unchecked((byte)(3)), unchecked((byte)(4)), unchecked((byte)(5)),
            unchecked((byte)(6)), unchecked((byte)(7)) });
        global::DripSharp.Testing.JavaAssertions.Equal((long)(7), randomAccessReadWrite.Length(),
          null);
        randomAccessReadWrite.Write(new byte[] { unchecked((byte)(8)), unchecked((byte)(9)),
            unchecked((byte)(10)), unchecked((byte)(11)) });
        global::DripSharp.Testing.JavaAssertions.Equal((long)(11), randomAccessReadWrite.Length(),
          null);
      } catch (global::System.Exception __dripsharpCaught_90_27_0) {
        __dripsharpPrimary_90_27_0 = __dripsharpCaught_90_27_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(randomAccessReadWrite,
          __dripsharpPrimary_90_27_0);
      }
    }
  }

  internal virtual void TestRandomAccessRead() { {
      global::DripSharp.PdfCarton.IO.RandomAccess randomAccessReadWrite
        = new global::DripSharp.PdfCarton.IO.RandomAccessReadWriteBuffer();
      global::System.Exception __dripsharpPrimary_103_27_0 = null!;
      try {
        randomAccessReadWrite.Write(new byte[] { unchecked((byte)(1)), unchecked((byte)(2)),
            unchecked((byte)(3)), unchecked((byte)(4)), unchecked((byte)(5)),
            unchecked((byte)(6)), unchecked((byte)(7)), unchecked((byte)(8)),
            unchecked((byte)(9)), unchecked((byte)(10)), unchecked((byte)(11)) });
        global::DripSharp.Testing.JavaAssertions.Equal((long)(11), randomAccessReadWrite.Length(),
          null);
        randomAccessReadWrite.Seek((long)(0));
        global::DripSharp.Testing.JavaAssertions.Equal((long)(11), randomAccessReadWrite.Length(),
          null);
        byte[] bytesRead = new byte[11];
        global::DripSharp.Testing.JavaAssertions.Equal(11,
          ((global::DripSharp.PdfCarton.IO.RandomAccessRead)(randomAccessReadWrite)).Read(bytesRead),
          null);
        global::DripSharp.Testing.JavaAssertions.Equal(1, (int)((sbyte)(bytesRead[0])), null);
        global::DripSharp.Testing.JavaAssertions.Equal(7, (int)((sbyte)(bytesRead[6])), null);
        global::DripSharp.Testing.JavaAssertions.Equal(8, (int)((sbyte)(bytesRead[7])), null);
        global::DripSharp.Testing.JavaAssertions.Equal(11, (int)((sbyte)(bytesRead[10])), null);
      } catch (global::System.Exception __dripsharpCaught_103_27_0) {
        __dripsharpPrimary_103_27_0 = __dripsharpCaught_103_27_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(randomAccessReadWrite,
          __dripsharpPrimary_103_27_0);
      }
    }
  }

  internal virtual void TestEOFBugInSeek() { {
      global::DripSharp.PdfCarton.IO.RandomAccess randomAccessRwedWrite
        = new global::DripSharp.PdfCarton.IO.RandomAccessReadWriteBuffer();
      global::System.Exception __dripsharpPrimary_127_27_0 = null!;
      try {
        byte[] bytes
          = new byte[global::DripSharp.PdfCarton.IO.RandomAccessReadBuffer.DefaultChunkSize4kb];
        for (int i = 0;
          (i < global::DripSharp.PdfCarton.IO.RandomAccessReadWriteBufferTest.NUM_ITERATIONS);
          i++) {
          long p0 = randomAccessRwedWrite.GetPosition();
          randomAccessRwedWrite.Write(bytes);
          long p1 = randomAccessRwedWrite.GetPosition();
          global::DripSharp.Testing.JavaAssertions.Equal((long)(global::DripSharp.PdfCarton.IO.RandomAccessReadBuffer.DefaultChunkSize4kb),
            unchecked((p1 - p0)), null);
          randomAccessRwedWrite.Write(bytes);
          long p2 = randomAccessRwedWrite.GetPosition();
          global::DripSharp.Testing.JavaAssertions.Equal((long)(global::DripSharp.PdfCarton.IO.RandomAccessReadBuffer.DefaultChunkSize4kb),
            unchecked((p2 - p1)), null);
          randomAccessRwedWrite.Seek((long)(0));
          randomAccessRwedWrite.Seek((long)(unchecked((unchecked((i * 2))
            * global::DripSharp.PdfCarton.IO.RandomAccessReadBuffer.DefaultChunkSize4kb))));
        }
      } catch (global::System.Exception __dripsharpCaught_127_27_0) {
        __dripsharpPrimary_127_27_0 = __dripsharpCaught_127_27_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(randomAccessRwedWrite,
          __dripsharpPrimary_127_27_0);
      }
    }
  }

  internal virtual void TestBufferLength() { {
      global::DripSharp.PdfCarton.IO.RandomAccess randomAccessReadWrite
        = new global::DripSharp.PdfCarton.IO.RandomAccessReadWriteBuffer();
      global::System.Exception __dripsharpPrimary_149_27_0 = null!;
      try {
        byte[] bytes
          = new byte[global::DripSharp.PdfCarton.IO.RandomAccessReadBuffer.DefaultChunkSize4kb];
        randomAccessReadWrite.Write(bytes);
        global::DripSharp.Testing.JavaAssertions.Equal((long)(global::DripSharp.PdfCarton.IO.RandomAccessReadBuffer.DefaultChunkSize4kb),
          randomAccessReadWrite.Length(), null);
      } catch (global::System.Exception __dripsharpCaught_149_27_0) {
        __dripsharpPrimary_149_27_0 = __dripsharpCaught_149_27_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(randomAccessReadWrite,
          __dripsharpPrimary_149_27_0);
      }
    }
  }

  internal virtual void TestBufferSeek() { {
      global::DripSharp.PdfCarton.IO.RandomAccess randomAccessReadWrite
        = new global::DripSharp.PdfCarton.IO.RandomAccessReadWriteBuffer();
      global::System.Exception __dripsharpPrimary_160_27_0 = null!;
      try {
        byte[] bytes
          = new byte[global::DripSharp.PdfCarton.IO.RandomAccessReadBuffer.DefaultChunkSize4kb];
        randomAccessReadWrite.Write(bytes);
        global::DripSharp.Testing.JavaAssertions.Throws<global::System.IO.IOException>(()
          => randomAccessReadWrite.Seek((long)(unchecked(-1))), null);
      } catch (global::System.Exception __dripsharpCaught_160_27_0) {
        __dripsharpPrimary_160_27_0 = __dripsharpCaught_160_27_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(randomAccessReadWrite,
          __dripsharpPrimary_160_27_0);
      }
    }
  }

  internal virtual void TestBufferEOF() { {
      global::DripSharp.PdfCarton.IO.RandomAccess randomAccessReadWrite
        = new global::DripSharp.PdfCarton.IO.RandomAccessReadWriteBuffer();
      global::System.Exception __dripsharpPrimary_171_27_0 = null!;
      try {
        byte[] bytes
          = new byte[global::DripSharp.PdfCarton.IO.RandomAccessReadBuffer.DefaultChunkSize4kb];
        randomAccessReadWrite.Write(bytes);
        randomAccessReadWrite.Seek((long)(0));
        global::DripSharp.Testing.JavaAssertions.False(randomAccessReadWrite.IsEOF(), null);
        randomAccessReadWrite.Seek((long)(global::DripSharp.PdfCarton.IO.RandomAccessReadBuffer.DefaultChunkSize4kb));
        global::DripSharp.Testing.JavaAssertions.True(randomAccessReadWrite.IsEOF(), null);
      } catch (global::System.Exception __dripsharpCaught_171_27_0) {
        __dripsharpPrimary_171_27_0 = __dripsharpCaught_171_27_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(randomAccessReadWrite,
          __dripsharpPrimary_171_27_0);
      }
    }
  }

  internal virtual void TestAlreadyClose() { {
      global::DripSharp.PdfCarton.IO.RandomAccess randomAccessReadWrite
        = new global::DripSharp.PdfCarton.IO.RandomAccessReadWriteBuffer();
      global::System.Exception __dripsharpPrimary_185_27_0 = null!;
      try {
        byte[] bytes
          = new byte[global::DripSharp.PdfCarton.IO.RandomAccessReadBuffer.DefaultChunkSize4kb];
        randomAccessReadWrite.Write(bytes);
        randomAccessReadWrite.Dispose();
        global::DripSharp.Testing.JavaAssertions.Throws<global::System.IO.IOException>(()
          => randomAccessReadWrite.Seek((long)(0)), null);
      } catch (global::System.Exception __dripsharpCaught_185_27_0) {
        __dripsharpPrimary_185_27_0 = __dripsharpCaught_185_27_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(randomAccessReadWrite,
          __dripsharpPrimary_185_27_0);
      }
    }
  }

  [Xunit.Fact]
  public void __Upstream_2559771186_da842f384b1a4d7a() {
    try {
      this.TestAlreadyClose();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_2878664746_d480391b2c873558() {
    try {
      this.TestBufferEOF();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_0911464696_ed55b5e9aa5e0ba9() {
    try {
      this.TestBufferLength();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_3339700490_4cac0c9f45ce9c37() {
    try {
      this.TestBufferSeek();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_0941264091_f95b617b31b20a0e() {
    try {
      this.TestClear();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_0941274246_8d404e4487336801() {
    try {
      this.TestClose();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_0069909735_5b6dfd1ffea2c74d() {
    try {
      this.TestEOFBugInSeek();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_3902958159_c2d8d0741964c8ac() {
    try {
      this.TestLengthWriteByte();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_0732618756_6c6270a4d8f0cb06() {
    try {
      this.TestLengthWriteBytes();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_3771470526_a15fe758e51f2f07() {
    try {
      this.TestPaging();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_3884728047_1e54b5ba13f58c72() {
    try {
      this.TestRandomAccessRead();
    } finally {
    }
  }
}
