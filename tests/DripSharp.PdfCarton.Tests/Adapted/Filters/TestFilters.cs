// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
namespace DripSharp.PdfCarton.Filters;

public class TestFilters {
  internal virtual void testFilters() {
    int COUNT = 10;
    global::DripSharp.PdfCarton.Tests.JavaRandom rd
      = new global::DripSharp.PdfCarton.Tests.JavaRandom((long)(123456));
    for (int iter = 0; (iter < unchecked((COUNT * 2))); iter++) {
      long seed;
      if ((iter < COUNT)) {
        seed = rd.NextLong();
      } else {
        seed = new global::DripSharp.PdfCarton.Tests.JavaRandom().NextLong();
      }
      bool success = false;
      try {
        global::DripSharp.PdfCarton.Tests.JavaRandom random
          = new global::DripSharp.PdfCarton.Tests.JavaRandom(seed);
        int numBytes = unchecked((10000 + random.NextInt(20000)));
        byte[] original = new byte[numBytes];
        int upto = 0;
        while ((upto < numBytes)) {
          int left = unchecked((numBytes - upto));
          if ((random.NextBoolean() || (left < 2))) {
            int end__82_35 = unchecked((upto + global::System.Math.Min(left, unchecked((10
              + random.NextInt(100))))));
            while ((upto < end__82_35)) {
              original[upto++] = unchecked((byte)(unchecked((byte)(random.NextInt()))));
            }
          } else {
            int end__91_35 = unchecked((upto + global::System.Math.Min(left, unchecked((2
              + random.NextInt(10))))));
            byte value = unchecked((byte)(unchecked((byte)(random.NextInt(4)))));
            while ((upto < end__91_35)) {
              original[upto++] = unchecked((byte)(value));
            }
          }
        }
        foreach (global::DripSharp.PdfCarton.Filters.Filter filter in global::DripSharp.PdfCarton.Filters.FilterFactory.Instance.getAllFilters()) {
          if (((((filter is global::DripSharp.PdfCarton.Filters.DCTFilter)
            || (filter is global::DripSharp.PdfCarton.Filters.CCITTFaxFilter))
            || (filter is global::DripSharp.PdfCarton.Filters.JPXFilter))
            || (filter is global::DripSharp.PdfCarton.Filters.JBIG2Filter))) {
            continue;
          }
          this.checkEncodeDecode(filter, original);
        }
        success = true;
      } finally {
        if (!success) {
          global::DripSharp.PdfCarton.Tests.Support.ErrorStream.WriteLine(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
            global::DripSharp.Runtime.JavaCompat.Concat("NOTE: test failed with seed=", seed)));
        }
      }
    }
  }

  internal virtual void testPDFBOX4517() { {
      global::DripSharp.PdfCarton.PdModel.PDDocument doc
        = global::DripSharp.Runtime.JavaFileBridge.Call<global::DripSharp.PdfCarton.PdModel.PDDocument>(typeof(global::DripSharp.PdfCarton.Loader),
        "LoadPDF", new global::System.Type[] { typeof(global::System.IO.FileInfo), typeof(string) },
        new object[] { (global::DripSharp.Runtime.JavaFile)global::DripSharp.PdfCarton.Tests.Support.TestFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
          "target/pdfs/PDFBOX-4517-cryptfilter.pdf")),
          (string)global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "userpassword1234") });
      global::System.Exception __dripsharpPrimary_134_25_0 = null!;
      try {
        global::DripSharp.Testing.JavaAssertions.Equal(1, doc.GetNumberOfPages(), null);
      } catch (global::System.Exception __dripsharpCaught_134_25_0) {
        __dripsharpPrimary_134_25_0 = __dripsharpCaught_134_25_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(doc, __dripsharpPrimary_134_25_0);
      }
    }
  }

  internal virtual void testPDFBOX1977() { {
      global::System.IO.Stream @is
        = global::DripSharp.PdfCarton.Tests.Support.ResourceStream(((object)(this)).GetType(),
        global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "PDFBOX-1977.bin"));
      global::System.Exception __dripsharpPrimary_151_26_0 = null!;
      try {
        global::DripSharp.PdfCarton.Filters.Filter lzwFilter
          = global::DripSharp.PdfCarton.Filters.FilterFactory.Instance.GetFilter(global::DripSharp.PdfCarton.Cos.COSName.LzwDecode);
        byte[] byteArray = global::DripSharp.PdfCarton.IO.IOUtils.ToByteArray(@is);
        this.checkEncodeDecode(lzwFilter, byteArray);
      } catch (global::System.Exception __dripsharpCaught_151_26_0) {
        __dripsharpPrimary_151_26_0 = __dripsharpCaught_151_26_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(@is, __dripsharpPrimary_151_26_0);
      }
    }
  }

  internal virtual void testRLE() {
    global::DripSharp.PdfCarton.Filters.Filter rleFilter
      = global::DripSharp.PdfCarton.Filters.FilterFactory.Instance.GetFilter(global::DripSharp.PdfCarton.Cos.COSName.RunLengthDecode);
    byte[] input0 = new byte[0];
    this.checkEncodeDecode(rleFilter, input0);
    byte[] input1 = new byte[] { unchecked((byte)(1)), unchecked((byte)(2)),
      unchecked((byte)(3)), unchecked((byte)(4)), unchecked((byte)(5)), unchecked((byte)0x80),
      unchecked((byte)0x8C), unchecked((byte)0xB4), unchecked((byte)0xFF) };
    this.checkEncodeDecode(rleFilter, input1);
    byte[] input2 = new byte[10];
    this.checkEncodeDecode(rleFilter, input2);
    byte[] input3 = new byte[128];
    this.checkEncodeDecode(rleFilter, input3);
    byte[] input4 = new byte[129];
    this.checkEncodeDecode(rleFilter, input4);
    byte[] input5 = new byte[unchecked((128 + 128))];
    this.checkEncodeDecode(rleFilter, input5);
    byte[] input6 = new byte[1];
    this.checkEncodeDecode(rleFilter, input6);
    byte[] input7 = new byte[] { unchecked((byte)(1)), unchecked((byte)(2)) };
    this.checkEncodeDecode(rleFilter, input7);
    byte[] input8 = new byte[2];
    this.checkEncodeDecode(rleFilter, input8);
  }

  internal virtual void testEmptyFilterList() {
    global::DripSharp.Testing.JavaAssertions.Throws<global::System.ArgumentException>(() => {
        global::DripSharp.PdfCarton.Filters.Filter.Decode((global::System.IO.Stream)default!,
        new global::System.Collections.Generic.List<global::DripSharp.PdfCarton.Filters.Filter>(),
        new global::DripSharp.PdfCarton.Cos.COSDictionary(),
        (global::DripSharp.PdfCarton.Filters.DecodeOptions)default!,
        (global::System.Collections.Generic.IList<global::DripSharp.PdfCarton.Filters.DecodeResult>)default!);
      }, null);
  }

  private void checkEncodeDecode(global::DripSharp.PdfCarton.Filters.Filter filter,
    byte[] original) {
    global::DripSharp.Runtime.JavaByteArrayOutputStream encoded
      = new global::DripSharp.Runtime.JavaByteArrayOutputStream();
    filter.Encode(global::DripSharp.Runtime.JavaCompat.NewMemoryStream(original), encoded,
      new global::DripSharp.PdfCarton.Cos.COSDictionary());
    global::DripSharp.Runtime.JavaByteArrayOutputStream decoded
      = new global::DripSharp.Runtime.JavaByteArrayOutputStream();
    filter.Decode(global::DripSharp.Runtime.JavaCompat.NewMemoryStream(encoded.ToArray()),
      decoded, new global::DripSharp.PdfCarton.Cos.COSDictionary(), 0);
    global::DripSharp.Testing.JavaAssertions.Equal(original,
      decoded.ToArray(),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      global::DripSharp.Runtime.JavaCompat.Concat(global::DripSharp.Runtime.JavaCompat.Concat("Data that is encoded and then decoded through ",
      ((object)(filter)).GetType()), " does not match the original data")));
  }

  [Xunit.Fact]
  public void __Upstream_1692587633_2f3c54a8f7853bed() {
    try {
      this.testEmptyFilterList();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_0900337417_76ae6214d87d2aa3() {
    try {
      this.testFilters();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_0778807347_143680755b477192() {
    try {
      this.testPDFBOX1977();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_0778892690_85f31f5eabfe618a() {
    try {
      this.testPDFBOX4517();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_0725014393_e83bc42416bf19a8() {
    try {
      this.testRLE();
    } finally {
    }
  }
}
