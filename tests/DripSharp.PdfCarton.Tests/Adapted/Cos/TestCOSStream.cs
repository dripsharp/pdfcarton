// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
namespace DripSharp.PdfCarton.Cos;

public class TestCOSStream {
  internal virtual void TestUncompressedStreamEncode() {
    byte[] testString
      = global::DripSharp.Runtime.JavaCompat.StringGetBytes("This is a test string to be used as input for TestCOSStream",
      global::DripSharp.Runtime.JavaStandardCharsets.USASCII);
    global::DripSharp.PdfCarton.Cos.COSStream stream = this.CreateStream(testString,
      (global::DripSharp.PdfCarton.Cos.COSBase)default!);
    this.ValidateEncoded(stream, testString);
  }

  internal virtual void TestUncompressedStreamDecode() {
    byte[] testString
      = global::DripSharp.Runtime.JavaCompat.StringGetBytes("This is a test string to be used as input for TestCOSStream",
      global::DripSharp.Runtime.JavaStandardCharsets.USASCII);
    global::DripSharp.PdfCarton.Cos.COSStream stream = this.CreateStream(testString,
      (global::DripSharp.PdfCarton.Cos.COSBase)default!);
    this.ValidateDecoded(stream, testString);
  }

  internal virtual void TestCompressedStream1Encode() {
    byte[] testString
      = global::DripSharp.Runtime.JavaCompat.StringGetBytes("This is a test string to be used as input for TestCOSStream",
      global::DripSharp.Runtime.JavaStandardCharsets.USASCII);
    byte[] testStringEncoded = this.EncodeData(testString,
      global::DripSharp.PdfCarton.Cos.COSName.FlateDecode);
    global::DripSharp.PdfCarton.Cos.COSStream stream = this.CreateStream(testString,
      global::DripSharp.PdfCarton.Cos.COSName.FlateDecode);
    this.ValidateEncoded(stream, testStringEncoded);
  }

  internal virtual void TestCompressedStream1Decode() {
    byte[] testString
      = global::DripSharp.Runtime.JavaCompat.StringGetBytes("This is a test string to be used as input for TestCOSStream",
      global::DripSharp.Runtime.JavaStandardCharsets.USASCII);
    byte[] testStringEncoded = this.EncodeData(testString,
      global::DripSharp.PdfCarton.Cos.COSName.FlateDecode);
    global::DripSharp.PdfCarton.Cos.COSStream stream
      = new global::DripSharp.PdfCarton.Cos.COSStream(); {
      global::System.IO.Stream output = stream.CreateRawOutputStream();
      global::System.Exception __dripsharpPrimary_89_27_0 = null!;
      try {
        global::DripSharp.Runtime.JavaCompat.OutputStreamWrite(output, testStringEncoded);
      } catch (global::System.Exception __dripsharpCaught_89_27_0) {
        __dripsharpPrimary_89_27_0 = __dripsharpCaught_89_27_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(output, __dripsharpPrimary_89_27_0);
      }
    }
    stream.SetItem(global::DripSharp.PdfCarton.Cos.COSName.Filter,
      global::DripSharp.PdfCarton.Cos.COSName.FlateDecode);
    this.ValidateDecoded(stream, testString);
  }

  internal virtual void TestCompressedStream2Encode() {
    byte[] testString
      = global::DripSharp.Runtime.JavaCompat.StringGetBytes("This is a test string to be used as input for TestCOSStream",
      global::DripSharp.Runtime.JavaStandardCharsets.USASCII);
    byte[] testStringEncoded = this.EncodeData(testString,
      global::DripSharp.PdfCarton.Cos.COSName.FlateDecode);
    testStringEncoded = this.EncodeData(testStringEncoded,
      global::DripSharp.PdfCarton.Cos.COSName.Ascii85Decode);
    global::DripSharp.PdfCarton.Cos.COSArray filters
      = new global::DripSharp.PdfCarton.Cos.COSArray();
    filters.Add(global::DripSharp.PdfCarton.Cos.COSName.Ascii85Decode);
    filters.Add(global::DripSharp.PdfCarton.Cos.COSName.FlateDecode);
    global::DripSharp.PdfCarton.Cos.COSStream stream = this.CreateStream(testString, filters);
    this.ValidateEncoded(stream, testStringEncoded);
  }

  internal virtual void TestCompressedStream2Decode() {
    byte[] testString
      = global::DripSharp.Runtime.JavaCompat.StringGetBytes("This is a test string to be used as input for TestCOSStream",
      global::DripSharp.Runtime.JavaStandardCharsets.USASCII);
    byte[] testStringEncoded = this.EncodeData(testString,
      global::DripSharp.PdfCarton.Cos.COSName.FlateDecode);
    testStringEncoded = this.EncodeData(testStringEncoded,
      global::DripSharp.PdfCarton.Cos.COSName.Ascii85Decode);
    global::DripSharp.PdfCarton.Cos.COSStream stream
      = new global::DripSharp.PdfCarton.Cos.COSStream();
    global::DripSharp.PdfCarton.Cos.COSArray filters
      = new global::DripSharp.PdfCarton.Cos.COSArray();
    filters.Add(global::DripSharp.PdfCarton.Cos.COSName.Ascii85Decode);
    filters.Add(global::DripSharp.PdfCarton.Cos.COSName.FlateDecode);
    stream.SetItem(global::DripSharp.PdfCarton.Cos.COSName.Filter, filters); {
      global::System.IO.Stream output = stream.CreateRawOutputStream();
      global::System.Exception __dripsharpPrimary_136_27_0 = null!;
      try {
        global::DripSharp.Runtime.JavaCompat.OutputStreamWrite(output, testStringEncoded);
      } catch (global::System.Exception __dripsharpCaught_136_27_0) {
        __dripsharpPrimary_136_27_0 = __dripsharpCaught_136_27_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(output, __dripsharpPrimary_136_27_0);
      }
    }
    this.ValidateDecoded(stream, testString);
  }

  internal virtual void TestCompressedStreamDoubleClose() {
    byte[] testString
      = global::DripSharp.Runtime.JavaCompat.StringGetBytes("This is a test string to be used as input for TestCOSStream",
      global::DripSharp.Runtime.JavaStandardCharsets.USASCII);
    byte[] testStringEncoded = this.EncodeData(testString,
      global::DripSharp.PdfCarton.Cos.COSName.FlateDecode);
    global::DripSharp.PdfCarton.Cos.COSStream stream
      = new global::DripSharp.PdfCarton.Cos.COSStream();
    global::System.IO.Stream output
      = stream.CreateOutputStream(global::DripSharp.PdfCarton.Cos.COSName.FlateDecode);
    global::DripSharp.Runtime.JavaCompat.OutputStreamWrite(output, testString);
    output.Dispose();
    output.Dispose();
    this.ValidateEncoded(stream, testStringEncoded);
  }

  internal virtual void TestHasStreamData() { {
      global::DripSharp.PdfCarton.Cos.COSStream stream
        = new global::DripSharp.PdfCarton.Cos.COSStream();
      global::System.Exception __dripsharpPrimary_167_24_0 = null!;
      try {
        global::DripSharp.Testing.JavaAssertions.False(stream.HasData(), null);
        global::DripSharp.Testing.JavaAssertions.Throws<global::System.IO.IOException>(()
          => { stream.CreateInputStream(); },
          global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
          "createInputStream should have thrown an IOException"));
        byte[] testString
          = global::DripSharp.Runtime.JavaCompat.StringGetBytes("This is a test string to be used as input for TestCOSStream",
          global::DripSharp.Runtime.JavaStandardCharsets.USASCII); {
          global::System.IO.Stream output = stream.CreateOutputStream();
          global::System.Exception __dripsharpPrimary_175_31_0 = null!;
          try {
            global::DripSharp.Runtime.JavaCompat.OutputStreamWrite(output, testString);
          } catch (global::System.Exception __dripsharpCaught_175_31_0) {
            __dripsharpPrimary_175_31_0 = __dripsharpCaught_175_31_0;
            throw;
          } finally {
            global::DripSharp.Runtime.JavaCompat.CloseResource(output, __dripsharpPrimary_175_31_0);
          }
        }
        global::DripSharp.Testing.JavaAssertions.True(stream.HasData(), null);
      } catch (global::System.Exception __dripsharpCaught_167_24_0) {
        __dripsharpPrimary_167_24_0 = __dripsharpCaught_167_24_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(stream, __dripsharpPrimary_167_24_0);
      }
    }
  }

  private byte[] EncodeData(byte[] original, global::DripSharp.PdfCarton.Cos.COSName filter) {
    global::DripSharp.PdfCarton.Filters.Filter encodingFilter
      = global::DripSharp.PdfCarton.Filters.FilterFactory.Instance.GetFilter(filter);
    global::DripSharp.Runtime.JavaByteArrayOutputStream encoded
      = new global::DripSharp.Runtime.JavaByteArrayOutputStream();
    encodingFilter.Encode(global::DripSharp.Runtime.JavaCompat.NewMemoryStream(original), encoded,
      new global::DripSharp.PdfCarton.Cos.COSDictionary(), 0);
    return encoded.ToArray();
  }

  private global::DripSharp.PdfCarton.Cos.COSStream CreateStream(byte[] testString,
    global::DripSharp.PdfCarton.Cos.COSBase filters) {
    global::DripSharp.PdfCarton.Cos.COSStream stream
      = new global::DripSharp.PdfCarton.Cos.COSStream(); {
      global::System.IO.Stream output = stream.CreateOutputStream(filters);
      global::System.Exception __dripsharpPrimary_194_27_0 = null!;
      try {
        global::DripSharp.Runtime.JavaCompat.OutputStreamWrite(output, testString);
      } catch (global::System.Exception __dripsharpCaught_194_27_0) {
        __dripsharpPrimary_194_27_0 = __dripsharpCaught_194_27_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(output, __dripsharpPrimary_194_27_0);
      }
    }
    return stream;
  }

  private void ValidateEncoded(global::DripSharp.PdfCarton.Cos.COSStream stream, byte[] expected) {
    byte[] decoded
      = global::DripSharp.PdfCarton.IO.IOUtils.ToByteArray(stream.CreateRawInputStream());
    stream.Dispose();
    global::DripSharp.Testing.JavaAssertions.True(global::DripSharp.Runtime.JavaCompat.ArrayEquals(expected,
      decoded), global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "Encoded data doesn't match input"));
  }

  private void ValidateDecoded(global::DripSharp.PdfCarton.Cos.COSStream stream, byte[] expected) {
    byte[] encoded
      = global::DripSharp.PdfCarton.IO.IOUtils.ToByteArray(stream.CreateInputStream());
    stream.Dispose();
    global::DripSharp.Testing.JavaAssertions.True(global::DripSharp.Runtime.JavaCompat.ArrayEquals(expected,
      encoded), global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "Decoded data doesn't match input"));
  }

  [Xunit.Fact]
  public void __Upstream_0498018060_2ccd3e62346c7ea7() {
    try {
      this.TestCompressedStream1Decode();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_0534958900_5b2f204acf282353() {
    try {
      this.TestCompressedStream1Encode();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_1385521741_4f970dfc7235e8a1() {
    try {
      this.TestCompressedStream2Decode();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_1422462581_8fc9063e3e3270b8() {
    try {
      this.TestCompressedStream2Encode();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_0662149012_7f7e03ccb818d40d() {
    try {
      this.TestCompressedStreamDoubleClose();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_3540963858_30ccedcb7446139a() {
    try {
      this.TestHasStreamData();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_2320984122_a1e511bd3e47aeb6() {
    try {
      this.TestUncompressedStreamDecode();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_2357924962_6baf56f097182399() {
    try {
      this.TestUncompressedStreamEncode();
    } finally {
    }
  }
}
