// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
namespace DripSharp.PdfCarton.IO;

public class NonSeekableRandomAccessReadInputStreamTest {
  internal virtual void TestPositionSkip() {
    byte[] inputValues = new byte[] { unchecked((byte)(0)), unchecked((byte)(1)),
      unchecked((byte)(2)), unchecked((byte)(3)), unchecked((byte)(4)), unchecked((byte)(5)),
      unchecked((byte)(6)), unchecked((byte)(7)), unchecked((byte)(8)), unchecked((byte)(9)),
      unchecked((byte)(10)) };
    global::System.IO.MemoryStream bais
      = global::DripSharp.Runtime.JavaCompat.NewMemoryStream(inputValues); {
      global::DripSharp.PdfCarton.IO.NonSeekableRandomAccessReadInputStream randomAccessSource
        = new global::DripSharp.PdfCarton.IO.NonSeekableRandomAccessReadInputStream(bais);
      global::System.Exception __dripsharpPrimary_46_53_0 = null!;
      try {
        global::DripSharp.Testing.JavaAssertions.Equal((long)(0), randomAccessSource.GetPosition(),
          null);
        randomAccessSource.Skip(5);
        global::DripSharp.Testing.JavaAssertions.Equal(5, randomAccessSource.Read(), null);
        global::DripSharp.Testing.JavaAssertions.Equal((long)(6), randomAccessSource.GetPosition(),
          null);
      } catch (global::System.Exception __dripsharpCaught_46_53_0) {
        __dripsharpPrimary_46_53_0 = __dripsharpCaught_46_53_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(randomAccessSource,
          __dripsharpPrimary_46_53_0);
      }
    }
  }

  internal virtual void TestPositionRead() {
    byte[] inputValues = new byte[] { unchecked((byte)(0)), unchecked((byte)(1)),
      unchecked((byte)(2)), unchecked((byte)(3)), unchecked((byte)(4)), unchecked((byte)(5)),
      unchecked((byte)(6)), unchecked((byte)(7)), unchecked((byte)(8)), unchecked((byte)(9)),
      unchecked((byte)(10)) };
    global::System.IO.MemoryStream bais
      = global::DripSharp.Runtime.JavaCompat.NewMemoryStream(inputValues);
    global::DripSharp.PdfCarton.IO.NonSeekableRandomAccessReadInputStream randomAccessSource
      = new global::DripSharp.PdfCarton.IO.NonSeekableRandomAccessReadInputStream(bais);
    global::DripSharp.Testing.JavaAssertions.Equal((long)(0), randomAccessSource.GetPosition(),
      null);
    global::DripSharp.Testing.JavaAssertions.Equal(0, randomAccessSource.Read(), null);
    global::DripSharp.Testing.JavaAssertions.Equal(1, randomAccessSource.Read(), null);
    global::DripSharp.Testing.JavaAssertions.Equal(2, randomAccessSource.Read(), null);
    global::DripSharp.Testing.JavaAssertions.Equal((long)(3), randomAccessSource.GetPosition(),
      null);
    global::DripSharp.Testing.JavaAssertions.False(randomAccessSource.IsClosed(), null);
    randomAccessSource.Dispose();
    global::DripSharp.Testing.JavaAssertions.True(randomAccessSource.IsClosed(), null);
  }

  internal virtual void TestSeekEOF() {
    byte[] inputValues = new byte[] { unchecked((byte)(0)), unchecked((byte)(1)),
      unchecked((byte)(2)), unchecked((byte)(3)), unchecked((byte)(4)), unchecked((byte)(5)),
      unchecked((byte)(6)), unchecked((byte)(7)), unchecked((byte)(8)), unchecked((byte)(9)),
      unchecked((byte)(10)) };
    global::System.IO.MemoryStream bais
      = global::DripSharp.Runtime.JavaCompat.NewMemoryStream(inputValues); {
      global::DripSharp.PdfCarton.IO.NonSeekableRandomAccessReadInputStream randomAccessSource
        = new global::DripSharp.PdfCarton.IO.NonSeekableRandomAccessReadInputStream(bais);
      global::System.Exception __dripsharpPrimary_82_53_0 = null!;
      try {
        global::DripSharp.Testing.JavaAssertions.Throws<global::System.IO.IOException>(()
          => randomAccessSource.Seek((long)(3)),
          global::DripSharp.PdfCarton.Tests.Support.TestPath("io",
          "seek should have thrown an IOException"));
      } catch (global::System.Exception __dripsharpCaught_82_53_0) {
        __dripsharpPrimary_82_53_0 = __dripsharpCaught_82_53_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(randomAccessSource,
          __dripsharpPrimary_82_53_0);
      }
    }
  }

  internal virtual void TestPositionReadBytes() {
    byte[] inputValues = new byte[] { unchecked((byte)(0)), unchecked((byte)(1)),
      unchecked((byte)(2)), unchecked((byte)(3)), unchecked((byte)(4)), unchecked((byte)(5)),
      unchecked((byte)(6)), unchecked((byte)(7)), unchecked((byte)(8)), unchecked((byte)(9)),
      unchecked((byte)(10)) };
    global::System.IO.MemoryStream bais
      = global::DripSharp.Runtime.JavaCompat.NewMemoryStream(inputValues); {
      global::DripSharp.PdfCarton.IO.NonSeekableRandomAccessReadInputStream randomAccessSource
        = new global::DripSharp.PdfCarton.IO.NonSeekableRandomAccessReadInputStream(bais);
      global::System.Exception __dripsharpPrimary_96_53_0 = null!;
      try {
        global::DripSharp.Testing.JavaAssertions.Equal((long)(0), randomAccessSource.GetPosition(),
          null);
        byte[] buffer = new byte[4];
        ((global::DripSharp.PdfCarton.IO.RandomAccessRead)(randomAccessSource)).Read(buffer);
        global::DripSharp.Testing.JavaAssertions.Equal(0, (int)((sbyte)(buffer[0])), null);
        global::DripSharp.Testing.JavaAssertions.Equal(3, (int)((sbyte)(buffer[3])), null);
        global::DripSharp.Testing.JavaAssertions.Equal((long)(4), randomAccessSource.GetPosition(),
          null);
        randomAccessSource.Read(buffer, 1, 2);
        global::DripSharp.Testing.JavaAssertions.Equal(0, (int)((sbyte)(buffer[0])), null);
        global::DripSharp.Testing.JavaAssertions.Equal(4, (int)((sbyte)(buffer[1])), null);
        global::DripSharp.Testing.JavaAssertions.Equal(5, (int)((sbyte)(buffer[2])), null);
        global::DripSharp.Testing.JavaAssertions.Equal(3, (int)((sbyte)(buffer[3])), null);
        global::DripSharp.Testing.JavaAssertions.Equal((long)(6), randomAccessSource.GetPosition(),
          null);
      } catch (global::System.Exception __dripsharpCaught_96_53_0) {
        __dripsharpPrimary_96_53_0 = __dripsharpCaught_96_53_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(randomAccessSource,
          __dripsharpPrimary_96_53_0);
      }
    }
  }

  internal virtual void TestPositionPeek() {
    byte[] inputValues = new byte[] { unchecked((byte)(0)), unchecked((byte)(1)),
      unchecked((byte)(2)), unchecked((byte)(3)), unchecked((byte)(4)), unchecked((byte)(5)),
      unchecked((byte)(6)), unchecked((byte)(7)), unchecked((byte)(8)), unchecked((byte)(9)),
      unchecked((byte)(10)) };
    global::System.IO.MemoryStream bais
      = global::DripSharp.Runtime.JavaCompat.NewMemoryStream(inputValues); {
      global::DripSharp.PdfCarton.IO.NonSeekableRandomAccessReadInputStream randomAccessSource
        = new global::DripSharp.PdfCarton.IO.NonSeekableRandomAccessReadInputStream(bais);
      global::System.Exception __dripsharpPrimary_121_53_0 = null!;
      try {
        global::DripSharp.Testing.JavaAssertions.Equal((long)(0), randomAccessSource.GetPosition(),
          null);
        randomAccessSource.Skip(6);
        global::DripSharp.Testing.JavaAssertions.Equal((long)(6), randomAccessSource.GetPosition(),
          null);
        global::DripSharp.Testing.JavaAssertions.Equal(6,
          ((global::DripSharp.PdfCarton.IO.RandomAccessRead)(randomAccessSource)).Peek(), null);
        global::DripSharp.Testing.JavaAssertions.Equal((long)(6), randomAccessSource.GetPosition(),
          null);
      } catch (global::System.Exception __dripsharpCaught_121_53_0) {
        __dripsharpPrimary_121_53_0 = __dripsharpCaught_121_53_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(randomAccessSource,
          __dripsharpPrimary_121_53_0);
      }
    }
  }

  internal virtual void TestPositionUnreadBytes() {
    byte[] inputValues = new byte[] { unchecked((byte)(0)), unchecked((byte)(1)),
      unchecked((byte)(2)), unchecked((byte)(3)), unchecked((byte)(4)), unchecked((byte)(5)),
      unchecked((byte)(6)), unchecked((byte)(7)), unchecked((byte)(8)), unchecked((byte)(9)),
      unchecked((byte)(10)) };
    global::System.IO.MemoryStream bais
      = global::DripSharp.Runtime.JavaCompat.NewMemoryStream(inputValues); {
      global::DripSharp.PdfCarton.IO.NonSeekableRandomAccessReadInputStream randomAccessSource
        = new global::DripSharp.PdfCarton.IO.NonSeekableRandomAccessReadInputStream(bais);
      global::System.Exception __dripsharpPrimary_139_53_0 = null!;
      try {
        global::DripSharp.Testing.JavaAssertions.Equal((long)(0), randomAccessSource.GetPosition(),
          null);
        randomAccessSource.Read();
        randomAccessSource.Read();
        byte[] readBytes = new byte[6];
        global::DripSharp.Testing.JavaAssertions.Equal(readBytes.Length,
          ((global::DripSharp.PdfCarton.IO.RandomAccessRead)(randomAccessSource)).Read(readBytes),
          null);
        global::DripSharp.Testing.JavaAssertions.Equal((long)(8), randomAccessSource.GetPosition(),
          null);
        randomAccessSource.Rewind(readBytes.Length);
        global::DripSharp.Testing.JavaAssertions.Equal((long)(2), randomAccessSource.GetPosition(),
          null);
        global::DripSharp.Testing.JavaAssertions.Equal(2, randomAccessSource.Read(), null);
        global::DripSharp.Testing.JavaAssertions.Equal((long)(3), randomAccessSource.GetPosition(),
          null);
        randomAccessSource.Read(readBytes, 2, 4);
        global::DripSharp.Testing.JavaAssertions.Equal((long)(7), randomAccessSource.GetPosition(),
          null);
        randomAccessSource.Rewind(4);
        global::DripSharp.Testing.JavaAssertions.Equal((long)(3), randomAccessSource.GetPosition(),
          null);
        global::DripSharp.Testing.JavaAssertions.Equal(3, randomAccessSource.Read(), null);
        global::DripSharp.Testing.JavaAssertions.Equal(4, randomAccessSource.Read(), null);
        global::DripSharp.Testing.JavaAssertions.Equal(5, randomAccessSource.Read(), null);
        global::DripSharp.Testing.JavaAssertions.Equal(6, randomAccessSource.Read(), null);
        global::DripSharp.Testing.JavaAssertions.Equal(7, randomAccessSource.Read(), null);
        global::DripSharp.Testing.JavaAssertions.Equal(8, randomAccessSource.Read(), null);
        global::DripSharp.Testing.JavaAssertions.Equal(9, randomAccessSource.Read(), null);
        global::DripSharp.Testing.JavaAssertions.Equal(10, randomAccessSource.Read(), null);
        global::DripSharp.Testing.JavaAssertions.Equal(unchecked(-1), randomAccessSource.Read(),
          null);
        global::DripSharp.Testing.JavaAssertions.True(randomAccessSource.IsEOF(), null);
        randomAccessSource.Rewind(4);
        global::DripSharp.Testing.JavaAssertions.False(randomAccessSource.IsEOF(), null);
        global::DripSharp.Testing.JavaAssertions.Equal(7, randomAccessSource.Read(), null);
        global::DripSharp.Testing.JavaAssertions.Equal(8, randomAccessSource.Read(), null);
        global::DripSharp.Testing.JavaAssertions.Equal(9, randomAccessSource.Read(), null);
        global::DripSharp.Testing.JavaAssertions.Equal(10, randomAccessSource.Read(), null);
        global::DripSharp.Testing.JavaAssertions.Equal(unchecked(-1), randomAccessSource.Read(),
          null);
      } catch (global::System.Exception __dripsharpCaught_139_53_0) {
        __dripsharpPrimary_139_53_0 = __dripsharpCaught_139_53_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(randomAccessSource,
          __dripsharpPrimary_139_53_0);
      }
    }
  }

  internal virtual void TestView() {
    byte[] inputValues = new byte[] { unchecked((byte)(0)), unchecked((byte)(1)),
      unchecked((byte)(2)), unchecked((byte)(3)), unchecked((byte)(4)), unchecked((byte)(5)),
      unchecked((byte)(6)), unchecked((byte)(7)), unchecked((byte)(8)), unchecked((byte)(9)),
      unchecked((byte)(10)) };
    global::System.IO.MemoryStream bais
      = global::DripSharp.Runtime.JavaCompat.NewMemoryStream(inputValues); {
      global::DripSharp.PdfCarton.IO.NonSeekableRandomAccessReadInputStream randomAccessSource
        = new global::DripSharp.PdfCarton.IO.NonSeekableRandomAccessReadInputStream(bais);
      global::System.Exception __dripsharpPrimary_184_53_0 = null!;
      try {
        global::DripSharp.Testing.JavaAssertions.Throws<global::System.IO.IOException>(()
          => randomAccessSource.CreateView((long)(3), (long)(5)),
          global::DripSharp.PdfCarton.Tests.Support.TestPath("io",
          "createView should have thrown an IOException"));
      } catch (global::System.Exception __dripsharpCaught_184_53_0) {
        __dripsharpPrimary_184_53_0 = __dripsharpCaught_184_53_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(randomAccessSource,
          __dripsharpPrimary_184_53_0);
      }
    }
  }

  internal virtual void TestBufferSwitch() {
    byte[] original = this.CreateRandomData();
    global::System.IO.MemoryStream byteArrayInputStream
      = global::DripSharp.Runtime.JavaCompat.NewMemoryStream(original); {
      global::DripSharp.PdfCarton.IO.RandomAccessRead rar
        = new global::DripSharp.PdfCarton.IO.NonSeekableRandomAccessReadInputStream(byteArrayInputStream);
      global::System.Exception __dripsharpPrimary_198_31_0 = null!;
      try {
        ((global::DripSharp.PdfCarton.IO.RandomAccessRead)(rar)).Skip(4098);
        global::DripSharp.Testing.JavaAssertions.Equal((long)(4098), rar.GetPosition(), null);
        ((global::DripSharp.PdfCarton.IO.RandomAccessRead)(rar)).Rewind(4);
        global::DripSharp.Testing.JavaAssertions.Equal((long)(4094), rar.GetPosition(), null);
        global::DripSharp.Testing.JavaAssertions.Equal((original[4094] & 255), rar.Read(), null);
      } catch (global::System.Exception __dripsharpCaught_198_31_0) {
        __dripsharpPrimary_198_31_0 = __dripsharpCaught_198_31_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(rar, __dripsharpPrimary_198_31_0);
      }
    }
  }

  internal virtual void TestRewindException() {
    global::System.IO.MemoryStream byteArrayInputStream
      = global::DripSharp.Runtime.JavaCompat.NewMemoryStream(this.CreateRandomData()); {
      global::DripSharp.PdfCarton.IO.RandomAccessRead rar
        = new global::DripSharp.PdfCarton.IO.NonSeekableRandomAccessReadInputStream(byteArrayInputStream);
      global::System.Exception __dripsharpPrimary_213_31_0 = null!;
      try {
        ((global::DripSharp.PdfCarton.IO.RandomAccessRead)(rar)).Skip(10000);
        global::DripSharp.Testing.JavaAssertions.Equal((long)(10000), rar.GetPosition(), null);
        ((global::DripSharp.PdfCarton.IO.RandomAccessRead)(rar)).Rewind(4096);
        global::DripSharp.Testing.JavaAssertions.Equal((long)(5904), rar.GetPosition(), null);
        global::DripSharp.Testing.JavaAssertions.Throws<global::System.IO.IOException>(()
          => ((global::DripSharp.PdfCarton.IO.RandomAccessRead)(rar)).Rewind(4096),
          global::DripSharp.PdfCarton.Tests.Support.TestPath("io",
          "createView should have thrown an IOException"));
      } catch (global::System.Exception __dripsharpCaught_213_31_0) {
        __dripsharpPrimary_213_31_0 = __dripsharpCaught_213_31_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(rar, __dripsharpPrimary_213_31_0);
      }
    }
  }

  internal virtual void TestRewindAcrossBuffers() {
    byte[] ba = new byte[unchecked((4096 + 5))];
    int rewSize = 7;
    byte testVal = unchecked((byte)(123));
    ba[unchecked((ba.Length - rewSize))] = unchecked((byte)(testVal));
    global::System.IO.MemoryStream bais = global::DripSharp.Runtime.JavaCompat.NewMemoryStream(ba);
    {
      global::DripSharp.PdfCarton.IO.RandomAccessRead rar
        = new global::DripSharp.PdfCarton.IO.NonSeekableRandomAccessReadInputStream(bais);
      global::System.Exception __dripsharpPrimary_233_31_0 = null!;
      try {
        int len
          = ((global::DripSharp.PdfCarton.IO.RandomAccessRead)(rar)).Read(new byte[unchecked((ba.Length
          - rewSize))]);
        global::DripSharp.Testing.JavaAssertions.Equal(unchecked((ba.Length - rewSize)), len, null);
        len = ((global::DripSharp.PdfCarton.IO.RandomAccessRead)(rar)).Read(new byte[rewSize]);
        global::DripSharp.Testing.JavaAssertions.Equal(rewSize, len, null);
        int by = rar.Read();
        global::DripSharp.Testing.JavaAssertions.Equal(unchecked(-1), by, null);
        global::DripSharp.Testing.JavaAssertions.True(rar.IsEOF(), null);
        ((global::DripSharp.PdfCarton.IO.RandomAccessRead)(rar)).Rewind(len);
        by = rar.Read();
        global::DripSharp.Testing.JavaAssertions.Equal((int)((sbyte)(testVal)), by, null);
      } catch (global::System.Exception __dripsharpCaught_233_31_0) {
        __dripsharpPrimary_233_31_0 = __dripsharpCaught_233_31_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(rar, __dripsharpPrimary_233_31_0);
      }
    }
  }

  internal virtual void TestRewindAcrossBuffers2() {
    byte[] ba = new byte[unchecked((4096 * 2))];
    ba[4095] = unchecked((byte)(1));
    ba[4096] = unchecked((byte)(2));
    ba[4097] = unchecked((byte)(3));
    ba[unchecked((unchecked((4096 * 2)) - 1))] = unchecked((byte)(4));
    global::System.IO.MemoryStream bais = global::DripSharp.Runtime.JavaCompat.NewMemoryStream(ba);
    {
      global::DripSharp.PdfCarton.IO.RandomAccessRead rar
        = new global::DripSharp.PdfCarton.IO.NonSeekableRandomAccessReadInputStream(bais);
      global::System.Exception __dripsharpPrimary_257_31_0 = null!;
      try {
        global::DripSharp.Testing.JavaAssertions.Equal((long)(unchecked((4096 * 2))), rar.Length(),
          null);
        int len
          = ((global::DripSharp.PdfCarton.IO.RandomAccessRead)(rar)).Read(new byte[unchecked((4096
          + 1))]);
        global::DripSharp.Testing.JavaAssertions.Equal((long)(unchecked((4096 * 2))), rar.Length(),
          null);
        global::DripSharp.Testing.JavaAssertions.Equal(unchecked((4096 + 1)), len, null);
        ((global::DripSharp.PdfCarton.IO.RandomAccessRead)(rar)).Rewind(2);
        global::DripSharp.Testing.JavaAssertions.Equal(1, rar.Read(), null);
        global::DripSharp.Testing.JavaAssertions.Equal(2, rar.Read(), null);
        global::DripSharp.Testing.JavaAssertions.Equal(3, rar.Read(), null);
        global::DripSharp.Testing.JavaAssertions.Equal((long)(unchecked((4096 * 2))), rar.Length(),
          null);
        byte[] buf = new byte[4096];
        len = ((global::DripSharp.PdfCarton.IO.RandomAccessRead)(rar)).Read(buf);
        global::DripSharp.Testing.JavaAssertions.Equal(unchecked((4096 - 2)), len, null);
        global::DripSharp.Testing.JavaAssertions.Equal(4, (int)((sbyte)(buf[unchecked((len - 1))])), null);
        global::DripSharp.Testing.JavaAssertions.Equal(unchecked(-1), rar.Read(), null);
        global::DripSharp.Testing.JavaAssertions.Equal(unchecked(-1),
          ((global::DripSharp.PdfCarton.IO.RandomAccessRead)(rar)).Read(new byte[1]), null);
      } catch (global::System.Exception __dripsharpCaught_257_31_0) {
        __dripsharpPrimary_257_31_0 = __dripsharpCaught_257_31_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(rar, __dripsharpPrimary_257_31_0);
      }
    }
  }

  internal virtual void TestAccessClosed() {
    byte[] ba = new byte[1];
    ba[0] = unchecked((byte)(1));
    global::System.IO.MemoryStream bais = global::DripSharp.Runtime.JavaCompat.NewMemoryStream(ba);
    global::DripSharp.PdfCarton.IO.RandomAccessRead rar
      = new global::DripSharp.PdfCarton.IO.NonSeekableRandomAccessReadInputStream(bais);
    global::DripSharp.Testing.JavaAssertions.Equal(1, rar.Read(), null);
    global::DripSharp.Testing.JavaAssertions.Equal(unchecked(-1), rar.Read(), null);
    rar.Dispose();
    global::DripSharp.Testing.JavaAssertions.Throws<global::System.IO.IOException>(()
      => { rar.Read(); }, global::DripSharp.PdfCarton.Tests.Support.TestPath("io",
      "read() should have thrown an IOException"));
  }

  internal virtual void TestClosedStreamMethods() {
    global::System.IO.MemoryStream bais
      = global::DripSharp.Runtime.JavaCompat.NewMemoryStream(new byte[] { unchecked((byte)(1)),
        unchecked((byte)(2)), unchecked((byte)(3)) });
    global::DripSharp.PdfCarton.IO.NonSeekableRandomAccessReadInputStream rar
      = new global::DripSharp.PdfCarton.IO.NonSeekableRandomAccessReadInputStream(bais);
    rar.Dispose();
    global::DripSharp.Testing.JavaAssertions.Throws<global::System.IO.IOException>(()
      => { rar.Read(); }, global::DripSharp.PdfCarton.Tests.Support.TestPath("io",
      "read() on closed stream should throw IOException"));
    global::DripSharp.Testing.JavaAssertions.Throws<global::System.IO.IOException>(()
      => rar.Read(new byte[1], 0, 1), global::DripSharp.PdfCarton.Tests.Support.TestPath("io",
      "read(byte[], int, int) on closed stream should throw IOException"));
    global::DripSharp.Testing.JavaAssertions.Throws<global::System.IO.IOException>(()
      => rar.ReadFully(new byte[1], 0, 1), global::DripSharp.PdfCarton.Tests.Support.TestPath("io",
      "readFully() on closed stream should throw IOException"));
    global::DripSharp.Testing.JavaAssertions.Throws<global::System.IO.IOException>(()
      => { rar.GetPosition(); }, global::DripSharp.PdfCarton.Tests.Support.TestPath("io",
      "getPosition() on closed stream should throw IOException"));
    global::DripSharp.Testing.JavaAssertions.Throws<global::System.IO.IOException>(()
      => { rar.Available(); }, global::DripSharp.PdfCarton.Tests.Support.TestPath("io",
      "available() on closed stream should throw IOException"));
    global::DripSharp.Testing.JavaAssertions.Throws<global::System.IO.IOException>(()
      => { rar.Length(); }, global::DripSharp.PdfCarton.Tests.Support.TestPath("io",
      "length() on closed stream should throw IOException"));
    global::DripSharp.Testing.JavaAssertions.Throws<global::System.IO.IOException>(()
      => { rar.IsEOF(); }, global::DripSharp.PdfCarton.Tests.Support.TestPath("io",
      "isEOF() on closed stream should throw IOException"));
  }

  internal virtual void TestReadBytesParameterValidation() {
    byte[] inputValues = new byte[] { unchecked((byte)(0)), unchecked((byte)(1)),
      unchecked((byte)(2)), unchecked((byte)(3)), unchecked((byte)(4)) };
    global::System.IO.MemoryStream bais
      = global::DripSharp.Runtime.JavaCompat.NewMemoryStream(inputValues); {
      global::DripSharp.PdfCarton.IO.NonSeekableRandomAccessReadInputStream rar
        = new global::DripSharp.PdfCarton.IO.NonSeekableRandomAccessReadInputStream(bais);
      global::System.Exception __dripsharpPrimary_327_53_0 = null!;
      try {
        global::DripSharp.Testing.JavaAssertions.Throws<global::System.NullReferenceException>(()
          => rar.Read((byte[])default!, 0, 1),
          global::DripSharp.PdfCarton.Tests.Support.TestPath("io",
          "null buffer should throw NullPointerException"));
        byte[] buf = new byte[4];
        global::DripSharp.Testing.JavaAssertions.Throws<global::System.ArgumentOutOfRangeException>(()
          => rar.Read(buf, unchecked(-1), 2),
          global::DripSharp.PdfCarton.Tests.Support.TestPath("io",
          "negative offset should throw IndexOutOfBoundsException"));
        global::DripSharp.Testing.JavaAssertions.Throws<global::System.ArgumentOutOfRangeException>(()
          => rar.Read(buf, 0, unchecked(-1)),
          global::DripSharp.PdfCarton.Tests.Support.TestPath("io",
          "negative length should throw IndexOutOfBoundsException"));
        global::DripSharp.Testing.JavaAssertions.Throws<global::System.ArgumentOutOfRangeException>(()
          => rar.Read(buf, 2, 4), global::DripSharp.PdfCarton.Tests.Support.TestPath("io",
          "offset + length > buf.length should throw IndexOutOfBoundsException"));
        global::DripSharp.Testing.JavaAssertions.Equal(0, rar.Read(buf, 0, 0), null);
        global::DripSharp.Testing.JavaAssertions.Equal((long)(0), rar.GetPosition(), null);
      } catch (global::System.Exception __dripsharpCaught_327_53_0) {
        __dripsharpPrimary_327_53_0 = __dripsharpCaught_327_53_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(rar, __dripsharpPrimary_327_53_0);
      }
    }
  }

  internal virtual void TestReadFully() {
    byte[] inputValues = new byte[10];
    for (int i__361_18 = 0; (i__361_18 < inputValues.Length); i__361_18++) {
      inputValues[i__361_18] = unchecked((byte)(unchecked((byte)(i__361_18))));
    }
    global::System.IO.MemoryStream bais
      = global::DripSharp.Runtime.JavaCompat.NewMemoryStream(inputValues); {
      global::DripSharp.PdfCarton.IO.NonSeekableRandomAccessReadInputStream rar
        = new global::DripSharp.PdfCarton.IO.NonSeekableRandomAccessReadInputStream(bais);
      global::System.Exception __dripsharpPrimary_366_53_0 = null!;
      try {
        byte[] buf = new byte[10];
        rar.ReadFully(buf, 0, 10);
        for (int i__371_22 = 0; (i__371_22 < 10); i__371_22++) {
          global::DripSharp.Testing.JavaAssertions.Equal(i__371_22, (int)((sbyte)(buf[i__371_22])), null);
        }
        global::DripSharp.Testing.JavaAssertions.Equal((long)(10), rar.GetPosition(), null);
      } catch (global::System.Exception __dripsharpCaught_366_53_0) {
        __dripsharpPrimary_366_53_0 = __dripsharpCaught_366_53_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(rar, __dripsharpPrimary_366_53_0);
      }
    }
  }

  internal virtual void TestReadFullyEOF() {
    byte[] inputValues = new byte[] { unchecked((byte)(0)), unchecked((byte)(1)),
      unchecked((byte)(2)) };
    global::System.IO.MemoryStream bais
      = global::DripSharp.Runtime.JavaCompat.NewMemoryStream(inputValues); {
      global::DripSharp.PdfCarton.IO.NonSeekableRandomAccessReadInputStream rar
        = new global::DripSharp.PdfCarton.IO.NonSeekableRandomAccessReadInputStream(bais);
      global::System.Exception __dripsharpPrimary_388_53_0 = null!;
      try {
        global::DripSharp.Testing.JavaAssertions.Throws<global::System.IO.EndOfStreamException>(()
          => rar.ReadFully(new byte[10], 0, 10),
          global::DripSharp.PdfCarton.Tests.Support.TestPath("io",
          "readFully() should throw EOFException when stream ends before length bytes"));
      } catch (global::System.Exception __dripsharpCaught_388_53_0) {
        __dripsharpPrimary_388_53_0 = __dripsharpCaught_388_53_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(rar, __dripsharpPrimary_388_53_0);
      }
    }
  }

  internal virtual void TestSkipPastEOF() {
    byte[] inputValues = new byte[] { unchecked((byte)(0)), unchecked((byte)(1)),
      unchecked((byte)(2)), unchecked((byte)(3)), unchecked((byte)(4)) };
    global::System.IO.MemoryStream bais
      = global::DripSharp.Runtime.JavaCompat.NewMemoryStream(inputValues); {
      global::DripSharp.PdfCarton.IO.NonSeekableRandomAccessReadInputStream rar
        = new global::DripSharp.PdfCarton.IO.NonSeekableRandomAccessReadInputStream(bais);
      global::System.Exception __dripsharpPrimary_404_53_0 = null!;
      try {
        rar.Skip(100);
        global::DripSharp.Testing.JavaAssertions.Equal((long)(5), rar.GetPosition(), null);
        global::DripSharp.Testing.JavaAssertions.True(rar.IsEOF(), null);
      } catch (global::System.Exception __dripsharpCaught_404_53_0) {
        __dripsharpPrimary_404_53_0 = __dripsharpCaught_404_53_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(rar, __dripsharpPrimary_404_53_0);
      }
    }
  }

  internal virtual void TestAvailable() {
    byte[] inputValues = new byte[10];
    global::System.IO.MemoryStream bais
      = global::DripSharp.Runtime.JavaCompat.NewMemoryStream(inputValues); {
      global::DripSharp.PdfCarton.IO.NonSeekableRandomAccessReadInputStream rar
        = new global::DripSharp.PdfCarton.IO.NonSeekableRandomAccessReadInputStream(bais);
      global::System.Exception __dripsharpPrimary_423_53_0 = null!;
      try {
        global::DripSharp.Testing.JavaAssertions.Equal(10, rar.Available(), null);
        rar.Read();
        global::DripSharp.Testing.JavaAssertions.Equal(9, rar.Available(), null);
        while ((rar.Read() != unchecked(-1))) {}
        global::DripSharp.Testing.JavaAssertions.Equal(0, rar.Available(), null);
      } catch (global::System.Exception __dripsharpCaught_423_53_0) {
        __dripsharpPrimary_423_53_0 = __dripsharpCaught_423_53_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(rar, __dripsharpPrimary_423_53_0);
      }
    }
  }

  internal virtual void TestLengthAfterFullConsumption() {
    byte[] inputValues = new byte[100];
    global::System.IO.MemoryStream bais
      = global::DripSharp.Runtime.JavaCompat.NewMemoryStream(inputValues); {
      global::DripSharp.PdfCarton.IO.NonSeekableRandomAccessReadInputStream rar
        = new global::DripSharp.PdfCarton.IO.NonSeekableRandomAccessReadInputStream(bais);
      global::System.Exception __dripsharpPrimary_449_53_0 = null!;
      try {
        while ((rar.Read() != unchecked(-1))) {}
        global::DripSharp.Testing.JavaAssertions.True(rar.IsEOF(), null);
        global::DripSharp.Testing.JavaAssertions.Equal((long)(100), rar.Length(), null);
      } catch (global::System.Exception __dripsharpCaught_449_53_0) {
        __dripsharpPrimary_449_53_0 = __dripsharpCaught_449_53_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(rar, __dripsharpPrimary_449_53_0);
      }
    }
  }

  private byte[] CreateRandomData() {
    long seed = new global::DripSharp.PdfCarton.Tests.JavaRandom().NextLong();
    global::DripSharp.PdfCarton.Tests.JavaRandom random
      = new global::DripSharp.PdfCarton.Tests.JavaRandom(seed);
    int numBytes = unchecked((10000 + random.NextInt(20000)));
    byte[] original = new byte[numBytes];
    int upto = 0;
    while ((upto < numBytes)) {
      int left = unchecked((numBytes - upto));
      if ((random.NextBoolean() || (left < 2))) {
        int end__472_27 = unchecked((upto + global::System.Math.Min(left, unchecked((10
          + random.NextInt(100))))));
        while ((upto < end__472_27)) {
          original[upto++] = unchecked((byte)(unchecked((byte)(random.NextInt()))));
        }
      } else {
        int end__481_27 = unchecked((upto + global::System.Math.Min(left, unchecked((2
          + random.NextInt(10))))));
        byte value = unchecked((byte)(unchecked((byte)(random.NextInt(4)))));
        while ((upto < end__481_27)) {
          original[upto++] = unchecked((byte)(value));
        }
      }
    }
    return original;
  }

  internal virtual void TestPDFBOX5158() {
    global::DripSharp.Runtime.JavaPath path
      = global::DripSharp.Runtime.JavaCompat.createTempFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("io",
      "len4096"), global::DripSharp.PdfCarton.Tests.Support.TestPath("io", ".pdf")); {
      global::System.IO.Stream os = global::DripSharp.Runtime.JavaCompat.NewOutputStream(path);
      global::System.Exception __dripsharpPrimary_502_27_0 = null!;
      try {
        global::DripSharp.Runtime.JavaCompat.OutputStreamWrite(os, new byte[4096]);
      } catch (global::System.Exception __dripsharpCaught_502_27_0) {
        __dripsharpPrimary_502_27_0 = __dripsharpCaught_502_27_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(os, __dripsharpPrimary_502_27_0);
      }
    }
    global::DripSharp.Testing.JavaAssertions.Equal((long)(4096),
      global::DripSharp.Runtime.JavaCompat.NewJavaFile(path).Length, null); {
      global::DripSharp.PdfCarton.IO.RandomAccessRead rar
        = new global::DripSharp.PdfCarton.IO.NonSeekableRandomAccessReadInputStream(global::DripSharp.Runtime.JavaCompat.OpenInputStream(path));
      global::System.Exception __dripsharpPrimary_507_31_0 = null!;
      try {
        global::DripSharp.Testing.JavaAssertions.Equal(0, rar.Read(), null);
      } catch (global::System.Exception __dripsharpCaught_507_31_0) {
        __dripsharpPrimary_507_31_0 = __dripsharpCaught_507_31_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(rar, __dripsharpPrimary_507_31_0);
      }
    }
    global::DripSharp.Runtime.JavaCompat.DeleteIfExists(path);
  }

  internal virtual void TestPDFBOX5161() { {
      global::DripSharp.PdfCarton.IO.RandomAccessRead rar
        = new global::DripSharp.PdfCarton.IO.NonSeekableRandomAccessReadInputStream(global::DripSharp.Runtime.JavaCompat.NewMemoryStream(new byte[4099]));
      global::System.Exception __dripsharpPrimary_523_31_0 = null!;
      try {
        byte[] buf = new byte[4096];
        int bytesRead = ((global::DripSharp.PdfCarton.IO.RandomAccessRead)(rar)).Read(buf);
        global::DripSharp.Testing.JavaAssertions.Equal(4096, bytesRead, null);
        bytesRead = rar.Read(buf, 0, 3);
        global::DripSharp.Testing.JavaAssertions.Equal(3, bytesRead, null);
      } catch (global::System.Exception __dripsharpCaught_523_31_0) {
        __dripsharpPrimary_523_31_0 = __dripsharpCaught_523_31_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(rar, __dripsharpPrimary_523_31_0);
      }
    }
  }

  [Xunit.Fact]
  public void __Upstream_0430650786_7f62de105f63c456() {
    try {
      this.TestAccessClosed();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_2083285591_d4030f3c49b85fb6() {
    try {
      this.TestAvailable();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_1128355142_40cd8444f60c0f2a() {
    try {
      this.TestBufferSwitch();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_0294807572_944eaf05012ae50a() {
    try {
      this.TestClosedStreamMethods();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_0533907016_ec8b555ab7f81928() {
    try {
      this.TestLengthAfterFullConsumption();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_0778918762_a00754678b706cce() {
    try {
      this.TestPDFBOX5158();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_0778918786_3b236224784d734c() {
    try {
      this.TestPDFBOX5161();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_3212513238_e5ff871f6141af0a() {
    try {
      this.TestPositionPeek();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_3212572689_6991321ec0aa933b() {
    try {
      this.TestPositionRead();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_0136067802_3d650f6cd4f6b221() {
    try {
      this.TestPositionReadBytes();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_3212608506_5b3f45526260fffe() {
    try {
      this.TestPositionSkip();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_1224508193_b9f65b2be6b924ec() {
    try {
      this.TestPositionUnreadBytes();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_4160618495_8ffe96de1539de9f() {
    try {
      this.TestReadBytesParameterValidation();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_1680692066_a985d8880e8c937e() {
    try {
      this.TestReadFully();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_3063637562_0b549dc1bf968bd8() {
    try {
      this.TestReadFullyEOF();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_2423878599_e9e4c2474c249f18() {
    try {
      this.TestRewindAcrossBuffers();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_2125792587_38d0cc648be7f159() {
    try {
      this.TestRewindAcrossBuffers2();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_3547210466_e1b8bd6239a8b5ad() {
    try {
      this.TestRewindException();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_3726669426_1a8a10a075f14fdc() {
    try {
      this.TestSeekEOF();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_3434602777_9319339cefd7c62a() {
    try {
      this.TestSkipPastEOF();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_1000757847_a7a1bf26290fadbd() {
    try {
      this.TestView();
    } finally {
    }
  }
}
