// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
namespace DripSharp.PdfCarton.IO;

public class RandomAccessReadViewTest {
  internal virtual void TestPositionSkip() {
    byte[] values = new byte[] { unchecked((byte)(0)), unchecked((byte)(1)),
      unchecked((byte)(2)), unchecked((byte)(3)), unchecked((byte)(4)), unchecked((byte)(5)),
      unchecked((byte)(6)), unchecked((byte)(7)), unchecked((byte)(8)), unchecked((byte)(9)),
      unchecked((byte)(10)), unchecked((byte)(11)), unchecked((byte)(12)),
      unchecked((byte)(13)), unchecked((byte)(14)), unchecked((byte)(15)),
      unchecked((byte)(16)), unchecked((byte)(17)), unchecked((byte)(18)),
      unchecked((byte)(19)), unchecked((byte)(20)) }; {
      global::DripSharp.PdfCarton.IO.RandomAccessReadBuffer randomAccessSource
        = new global::DripSharp.PdfCarton.IO.RandomAccessReadBuffer(global::DripSharp.Runtime.JavaCompat.NewMemoryStream(values));
      global::System.Exception __dripsharpPrimary_40_37_0 = null!;
      try {
        global::DripSharp.PdfCarton.IO.RandomAccessReadView randomAccessReadView
          = new global::DripSharp.PdfCarton.IO.RandomAccessReadView(randomAccessSource, (long)(10),
          (long)(20));
        global::System.Exception __dripsharpPrimary_42_35_0 = null!;
        try {
          global::DripSharp.Testing.JavaAssertions.Equal((long)(0),
            randomAccessReadView.GetPosition(), null);
          global::DripSharp.Testing.JavaAssertions.Equal(10,
            ((global::DripSharp.PdfCarton.IO.RandomAccessRead)(randomAccessReadView)).Peek(), null);
          ((global::DripSharp.PdfCarton.IO.RandomAccessRead)(randomAccessReadView)).Skip(5);
          global::DripSharp.Testing.JavaAssertions.Equal((long)(5),
            randomAccessReadView.GetPosition(), null);
          global::DripSharp.Testing.JavaAssertions.Equal(15,
            ((global::DripSharp.PdfCarton.IO.RandomAccessRead)(randomAccessReadView)).Peek(), null);
        } catch (global::System.Exception __dripsharpCaught_42_35_0) {
          __dripsharpPrimary_42_35_0 = __dripsharpCaught_42_35_0;
          throw;
        } finally {
          global::DripSharp.Runtime.JavaCompat.CloseResource(randomAccessReadView,
            __dripsharpPrimary_42_35_0);
        }
      } catch (global::System.Exception __dripsharpCaught_40_37_0) {
        __dripsharpPrimary_40_37_0 = __dripsharpCaught_40_37_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(randomAccessSource,
          __dripsharpPrimary_40_37_0);
      }
    }
  }

  internal virtual void TestPositionRead() {
    byte[] values = new byte[] { unchecked((byte)(0)), unchecked((byte)(1)),
      unchecked((byte)(2)), unchecked((byte)(3)), unchecked((byte)(4)), unchecked((byte)(5)),
      unchecked((byte)(6)), unchecked((byte)(7)), unchecked((byte)(8)), unchecked((byte)(9)),
      unchecked((byte)(10)), unchecked((byte)(11)), unchecked((byte)(12)),
      unchecked((byte)(13)), unchecked((byte)(14)), unchecked((byte)(15)),
      unchecked((byte)(16)), unchecked((byte)(17)), unchecked((byte)(18)),
      unchecked((byte)(19)), unchecked((byte)(20)) }; {
      global::DripSharp.PdfCarton.IO.RandomAccessReadBuffer randomAccessSource
        = new global::DripSharp.PdfCarton.IO.RandomAccessReadBuffer(global::DripSharp.Runtime.JavaCompat.NewMemoryStream(values));
      global::System.Exception __dripsharpPrimary_58_37_0 = null!;
      try {
        global::DripSharp.PdfCarton.IO.RandomAccessReadView randomAccessReadView
          = new global::DripSharp.PdfCarton.IO.RandomAccessReadView(randomAccessSource, (long)(10),
          (long)(20));
        global::DripSharp.Testing.JavaAssertions.Equal((long)(0),
          randomAccessReadView.GetPosition(), null);
        global::DripSharp.Testing.JavaAssertions.Equal(10, randomAccessReadView.Read(), null);
        global::DripSharp.Testing.JavaAssertions.Equal(11, randomAccessReadView.Read(), null);
        global::DripSharp.Testing.JavaAssertions.Equal(12, randomAccessReadView.Read(), null);
        global::DripSharp.Testing.JavaAssertions.Equal((long)(3),
          randomAccessReadView.GetPosition(), null);
        global::DripSharp.Testing.JavaAssertions.False(randomAccessReadView.IsClosed(), null);
        randomAccessReadView.Dispose();
        global::DripSharp.Testing.JavaAssertions.True(randomAccessReadView.IsClosed(), null);
        randomAccessReadView.Dispose();
      } catch (global::System.Exception __dripsharpCaught_58_37_0) {
        __dripsharpPrimary_58_37_0 = __dripsharpCaught_58_37_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(randomAccessSource,
          __dripsharpPrimary_58_37_0);
      }
    }
  }

  internal virtual void TestSeekEOF() {
    byte[] values = new byte[] { unchecked((byte)(0)), unchecked((byte)(1)),
      unchecked((byte)(2)), unchecked((byte)(3)), unchecked((byte)(4)), unchecked((byte)(5)),
      unchecked((byte)(6)), unchecked((byte)(7)), unchecked((byte)(8)), unchecked((byte)(9)),
      unchecked((byte)(10)), unchecked((byte)(11)), unchecked((byte)(12)),
      unchecked((byte)(13)), unchecked((byte)(14)), unchecked((byte)(15)),
      unchecked((byte)(16)), unchecked((byte)(17)), unchecked((byte)(18)),
      unchecked((byte)(19)), unchecked((byte)(20)) };
    global::DripSharp.PdfCarton.IO.RandomAccessReadView randomAccessReadView; {
      global::DripSharp.PdfCarton.IO.RandomAccessReadBuffer randomAccessSource
        = new global::DripSharp.PdfCarton.IO.RandomAccessReadBuffer(global::DripSharp.Runtime.JavaCompat.NewMemoryStream(values));
      global::System.Exception __dripsharpPrimary_84_37_0 = null!;
      try {
        randomAccessReadView
          = new global::DripSharp.PdfCarton.IO.RandomAccessReadView(randomAccessSource, (long)(10),
          (long)(20));
        randomAccessReadView.Seek((long)(3));
        global::DripSharp.Testing.JavaAssertions.Equal((long)(3),
          randomAccessReadView.GetPosition(), null);
        global::DripSharp.Testing.JavaAssertions.Throws<global::System.IO.IOException>(()
          => randomAccessReadView.Seek((long)(unchecked(-1))),
          global::DripSharp.PdfCarton.Tests.Support.TestPath("io",
          "seek should have thrown an IOException"));
        global::DripSharp.Testing.JavaAssertions.False(randomAccessReadView.IsEOF(), null);
        randomAccessReadView.Seek((long)(20));
        global::DripSharp.Testing.JavaAssertions.True(randomAccessReadView.IsEOF(), null);
        global::DripSharp.Testing.JavaAssertions.Equal(unchecked(-1), randomAccessReadView.Read(),
          null);
        global::DripSharp.Testing.JavaAssertions.Equal(unchecked(-1),
          randomAccessReadView.Read(new byte[1], 0, 1), null);
        randomAccessReadView.Dispose();
      } catch (global::System.Exception __dripsharpCaught_84_37_0) {
        __dripsharpPrimary_84_37_0 = __dripsharpCaught_84_37_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(randomAccessSource,
          __dripsharpPrimary_84_37_0);
      }
    }
    global::DripSharp.Testing.JavaAssertions.Throws<global::System.IO.IOException>(()
      => { randomAccessReadView.Read(); }, global::DripSharp.PdfCarton.Tests.Support.TestPath("io",
      "checkClosed should have thrown an IOException"));
  }

  internal virtual void TestPositionReadBytes() {
    byte[] values = new byte[] { unchecked((byte)(0)), unchecked((byte)(1)),
      unchecked((byte)(2)), unchecked((byte)(3)), unchecked((byte)(4)), unchecked((byte)(5)),
      unchecked((byte)(6)), unchecked((byte)(7)), unchecked((byte)(8)), unchecked((byte)(9)),
      unchecked((byte)(10)), unchecked((byte)(11)), unchecked((byte)(12)),
      unchecked((byte)(13)), unchecked((byte)(14)), unchecked((byte)(15)),
      unchecked((byte)(16)), unchecked((byte)(17)), unchecked((byte)(18)),
      unchecked((byte)(19)), unchecked((byte)(20)) }; {
      global::DripSharp.PdfCarton.IO.RandomAccessReadBuffer randomAccessSource
        = new global::DripSharp.PdfCarton.IO.RandomAccessReadBuffer(global::DripSharp.Runtime.JavaCompat.NewMemoryStream(values));
      global::System.Exception __dripsharpPrimary_108_37_0 = null!;
      try {
        global::DripSharp.PdfCarton.IO.RandomAccessReadView randomAccessReadView
          = new global::DripSharp.PdfCarton.IO.RandomAccessReadView(randomAccessSource, (long)(10),
          (long)(20));
        global::System.Exception __dripsharpPrimary_110_35_0 = null!;
        try {
          global::DripSharp.Testing.JavaAssertions.Equal((long)(0),
            randomAccessReadView.GetPosition(), null);
          byte[] buffer = new byte[4];
          ((global::DripSharp.PdfCarton.IO.RandomAccessRead)(randomAccessReadView)).Read(buffer);
          global::DripSharp.Testing.JavaAssertions.Equal(10, (int)((sbyte)(buffer[0])), null);
          global::DripSharp.Testing.JavaAssertions.Equal(13, (int)((sbyte)(buffer[3])), null);
          global::DripSharp.Testing.JavaAssertions.Equal((long)(4),
            randomAccessReadView.GetPosition(), null);
          randomAccessReadView.Read(buffer, 1, 2);
          global::DripSharp.Testing.JavaAssertions.Equal(10, (int)((sbyte)(buffer[0])), null);
          global::DripSharp.Testing.JavaAssertions.Equal(14, (int)((sbyte)(buffer[1])), null);
          global::DripSharp.Testing.JavaAssertions.Equal(15, (int)((sbyte)(buffer[2])), null);
          global::DripSharp.Testing.JavaAssertions.Equal(13, (int)((sbyte)(buffer[3])), null);
          global::DripSharp.Testing.JavaAssertions.Equal((long)(6),
            randomAccessReadView.GetPosition(), null);
        } catch (global::System.Exception __dripsharpCaught_110_35_0) {
          __dripsharpPrimary_110_35_0 = __dripsharpCaught_110_35_0;
          throw;
        } finally {
          global::DripSharp.Runtime.JavaCompat.CloseResource(randomAccessReadView,
            __dripsharpPrimary_110_35_0);
        }
      } catch (global::System.Exception __dripsharpCaught_108_37_0) {
        __dripsharpPrimary_108_37_0 = __dripsharpCaught_108_37_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(randomAccessSource,
          __dripsharpPrimary_108_37_0);
      }
    }
  }

  internal virtual void TestPositionPeek() {
    byte[] values = new byte[] { unchecked((byte)(0)), unchecked((byte)(1)),
      unchecked((byte)(2)), unchecked((byte)(3)), unchecked((byte)(4)), unchecked((byte)(5)),
      unchecked((byte)(6)), unchecked((byte)(7)), unchecked((byte)(8)), unchecked((byte)(9)),
      unchecked((byte)(10)), unchecked((byte)(11)), unchecked((byte)(12)),
      unchecked((byte)(13)), unchecked((byte)(14)), unchecked((byte)(15)),
      unchecked((byte)(16)), unchecked((byte)(17)), unchecked((byte)(18)),
      unchecked((byte)(19)), unchecked((byte)(20)) }; {
      global::DripSharp.PdfCarton.IO.RandomAccessReadBuffer randomAccessSource
        = new global::DripSharp.PdfCarton.IO.RandomAccessReadBuffer(global::DripSharp.Runtime.JavaCompat.NewMemoryStream(values));
      global::System.Exception __dripsharpPrimary_134_37_0 = null!;
      try {
        global::DripSharp.PdfCarton.IO.RandomAccessReadView randomAccessReadView
          = new global::DripSharp.PdfCarton.IO.RandomAccessReadView(randomAccessSource, (long)(10),
          (long)(20));
        global::System.Exception __dripsharpPrimary_136_35_0 = null!;
        try {
          global::DripSharp.Testing.JavaAssertions.Equal((long)(0),
            randomAccessReadView.GetPosition(), null);
          ((global::DripSharp.PdfCarton.IO.RandomAccessRead)(randomAccessReadView)).Skip(6);
          global::DripSharp.Testing.JavaAssertions.Equal((long)(6),
            randomAccessReadView.GetPosition(), null);
          global::DripSharp.Testing.JavaAssertions.Equal(16,
            ((global::DripSharp.PdfCarton.IO.RandomAccessRead)(randomAccessReadView)).Peek(), null);
          global::DripSharp.Testing.JavaAssertions.Equal((long)(6),
            randomAccessReadView.GetPosition(), null);
        } catch (global::System.Exception __dripsharpCaught_136_35_0) {
          __dripsharpPrimary_136_35_0 = __dripsharpCaught_136_35_0;
          throw;
        } finally {
          global::DripSharp.Runtime.JavaCompat.CloseResource(randomAccessReadView,
            __dripsharpPrimary_136_35_0);
        }
      } catch (global::System.Exception __dripsharpCaught_134_37_0) {
        __dripsharpPrimary_134_37_0 = __dripsharpCaught_134_37_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(randomAccessSource,
          __dripsharpPrimary_134_37_0);
      }
    }
  }

  internal virtual void TestPositionUnreadBytes() {
    byte[] values = new byte[] { unchecked((byte)(0)), unchecked((byte)(1)),
      unchecked((byte)(2)), unchecked((byte)(3)), unchecked((byte)(4)), unchecked((byte)(5)),
      unchecked((byte)(6)), unchecked((byte)(7)), unchecked((byte)(8)), unchecked((byte)(9)),
      unchecked((byte)(10)), unchecked((byte)(11)), unchecked((byte)(12)),
      unchecked((byte)(13)), unchecked((byte)(14)), unchecked((byte)(15)),
      unchecked((byte)(16)), unchecked((byte)(17)), unchecked((byte)(18)),
      unchecked((byte)(19)), unchecked((byte)(20)) }; {
      global::DripSharp.PdfCarton.IO.RandomAccessReadBuffer randomAccessSource
        = new global::DripSharp.PdfCarton.IO.RandomAccessReadBuffer(global::DripSharp.Runtime.JavaCompat.NewMemoryStream(values));
      global::System.Exception __dripsharpPrimary_153_37_0 = null!;
      try {
        global::DripSharp.PdfCarton.IO.RandomAccessReadView randomAccessReadView
          = new global::DripSharp.PdfCarton.IO.RandomAccessReadView(randomAccessSource, (long)(10),
          (long)(20));
        global::System.Exception __dripsharpPrimary_155_35_0 = null!;
        try {
          global::DripSharp.Testing.JavaAssertions.Equal((long)(0),
            randomAccessReadView.GetPosition(), null);
          randomAccessReadView.Read();
          randomAccessReadView.Read();
          byte[] readBytes = new byte[6];
          global::DripSharp.Testing.JavaAssertions.Equal(readBytes.Length,
            ((global::DripSharp.PdfCarton.IO.RandomAccessRead)(randomAccessReadView)).Read(readBytes),
            null);
          global::DripSharp.Testing.JavaAssertions.Equal((long)(8),
            randomAccessReadView.GetPosition(), null);
          randomAccessReadView.Rewind(readBytes.Length);
          global::DripSharp.Testing.JavaAssertions.Equal((long)(2),
            randomAccessReadView.GetPosition(), null);
          global::DripSharp.Testing.JavaAssertions.Equal(12, randomAccessReadView.Read(), null);
          global::DripSharp.Testing.JavaAssertions.Equal((long)(3),
            randomAccessReadView.GetPosition(), null);
          randomAccessReadView.Read(readBytes, 2, 4);
          global::DripSharp.Testing.JavaAssertions.Equal(12, (int)((sbyte)(readBytes[0])), null);
          global::DripSharp.Testing.JavaAssertions.Equal(13, (int)((sbyte)(readBytes[2])), null);
          global::DripSharp.Testing.JavaAssertions.Equal(16, (int)((sbyte)(readBytes[5])), null);
          global::DripSharp.Testing.JavaAssertions.Equal((long)(7),
            randomAccessReadView.GetPosition(), null);
          randomAccessReadView.Rewind(4);
          global::DripSharp.Testing.JavaAssertions.Equal((long)(3),
            randomAccessReadView.GetPosition(), null);
        } catch (global::System.Exception __dripsharpCaught_155_35_0) {
          __dripsharpPrimary_155_35_0 = __dripsharpCaught_155_35_0;
          throw;
        } finally {
          global::DripSharp.Runtime.JavaCompat.CloseResource(randomAccessReadView,
            __dripsharpPrimary_155_35_0);
        }
      } catch (global::System.Exception __dripsharpCaught_153_37_0) {
        __dripsharpPrimary_153_37_0 = __dripsharpCaught_153_37_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(randomAccessSource,
          __dripsharpPrimary_153_37_0);
      }
    }
  }

  internal virtual void TestCreateView() {
    byte[] values = new byte[] { unchecked((byte)(0)), unchecked((byte)(1)),
      unchecked((byte)(2)), unchecked((byte)(3)), unchecked((byte)(4)), unchecked((byte)(5)),
      unchecked((byte)(6)), unchecked((byte)(7)), unchecked((byte)(8)), unchecked((byte)(9)),
      unchecked((byte)(10)), unchecked((byte)(11)), unchecked((byte)(12)),
      unchecked((byte)(13)), unchecked((byte)(14)), unchecked((byte)(15)),
      unchecked((byte)(16)), unchecked((byte)(17)), unchecked((byte)(18)),
      unchecked((byte)(19)), unchecked((byte)(20)) }; {
      global::DripSharp.PdfCarton.IO.RandomAccessReadBuffer randomAccessSource
        = new global::DripSharp.PdfCarton.IO.RandomAccessReadBuffer(global::DripSharp.Runtime.JavaCompat.NewMemoryStream(values));
      global::System.Exception __dripsharpPrimary_183_37_0 = null!;
      try {
        global::DripSharp.PdfCarton.IO.RandomAccessReadView randomAccessReadView
          = new global::DripSharp.PdfCarton.IO.RandomAccessReadView(randomAccessSource, (long)(10),
          (long)(20));
        global::System.Exception __dripsharpPrimary_185_35_0 = null!;
        try {
          global::System.IO.IOException ex
            = global::DripSharp.Testing.JavaAssertions.Throws<global::System.IO.IOException>(()
            => randomAccessReadView.CreateView((long)(0), (long)(20)), null);
          global::DripSharp.Testing.JavaAssertions.Equal("org.apache.pdfbox.io.RandomAccessReadView.createView isn't supported.",
            global::DripSharp.Runtime.JavaCompat.ExceptionMessage(ex), null);
        } catch (global::System.Exception __dripsharpCaught_185_35_0) {
          __dripsharpPrimary_185_35_0 = __dripsharpCaught_185_35_0;
          throw;
        } finally {
          global::DripSharp.Runtime.JavaCompat.CloseResource(randomAccessReadView,
            __dripsharpPrimary_185_35_0);
        }
      } catch (global::System.Exception __dripsharpCaught_183_37_0) {
        __dripsharpPrimary_183_37_0 = __dripsharpCaught_183_37_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(randomAccessSource,
          __dripsharpPrimary_183_37_0);
      }
    }
  }

  [Xunit.Fact]
  public void __Upstream_2802746355_3e86a66c343c2423() {
    try {
      this.TestCreateView();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_3212513238_da7978eb92f5914b() {
    try {
      this.TestPositionPeek();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_3212572689_85fecde9cabfc554() {
    try {
      this.TestPositionRead();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_0136067802_c02fb02f7ae521b2() {
    try {
      this.TestPositionReadBytes();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_3212608506_5597e7de1e8d0378() {
    try {
      this.TestPositionSkip();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_1224508193_430e9802858a9b33() {
    try {
      this.TestPositionUnreadBytes();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_3726669426_0acccf37aac05166() {
    try {
      this.TestSeekEOF();
    } finally {
    }
  }
}
