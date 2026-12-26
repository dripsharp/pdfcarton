// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
namespace DripSharp.PdfCarton.PdModel.Graphics.Image;

public class PDInlineImageTest {
  private static readonly global::DripSharp.Runtime.JavaFile TESTRESULTSDIR;

  internal static void SetUp() {
    global::DripSharp.PdfCarton.Tests.Support.Mkdirs(global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDInlineImageTest.TESTRESULTSDIR);
  }

  internal virtual void TestInlineImage() {
    global::DripSharp.PdfCarton.Cos.COSDictionary dict
      = new global::DripSharp.PdfCarton.Cos.COSDictionary();
    dict.SetBoolean(global::DripSharp.PdfCarton.Cos.COSName.Im, true);
    int width = 31;
    int height = 27;
    dict.SetInt(global::DripSharp.PdfCarton.Cos.COSName.W, width);
    dict.SetInt(global::DripSharp.PdfCarton.Cos.COSName.H, height);
    dict.SetInt(global::DripSharp.PdfCarton.Cos.COSName.Bpc, 1);
    int rowbytes = global::DripSharp.Runtime.JavaCompat.IntegralDivide(width, 8);
    if ((unchecked((rowbytes * 8)) < width)) {
      ++rowbytes;
    }
    int datalen = unchecked((rowbytes * height));
    byte[] data = new byte[datalen];
    for (int i = 0; (i < datalen); ++i) {
      data[i]
        = unchecked((byte)(((global::DripSharp.Runtime.JavaCompat.IntegralRemainder(global::DripSharp.Runtime.JavaCompat.IntegralDivide(i,
        4), 2) == 0)
        ? ((sbyte)(unchecked((byte)(global::DripSharp.Runtime.JavaCompat.ParseInt(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
        "10101010"), 2))))) : 0)));
    }
    global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDInlineImage inlineImage1
      = new global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDInlineImage(dict, data,
      (global::DripSharp.PdfCarton.PdModel.PDResources)default!);
    global::DripSharp.Testing.JavaAssertions.True(inlineImage1.IsStencil(), null);
    global::DripSharp.Testing.JavaAssertions.Equal(width, inlineImage1.GetWidth(), null);
    global::DripSharp.Testing.JavaAssertions.Equal(height, inlineImage1.GetHeight(), null);
    global::DripSharp.Testing.JavaAssertions.Equal(1, inlineImage1.GetBitsPerComponent(), null);
    global::DripSharp.PdfCarton.Cos.COSDictionary dict2
      = new global::DripSharp.PdfCarton.Cos.COSDictionary();
    dict2.AddAll(dict);
    global::DripSharp.PdfCarton.Cos.COSArray decodeArray
      = new global::DripSharp.PdfCarton.Cos.COSArray();
    decodeArray.Add(global::DripSharp.PdfCarton.Cos.COSInteger.One);
    decodeArray.Add(global::DripSharp.PdfCarton.Cos.COSInteger.Zero);
    dict2.SetItem(global::DripSharp.PdfCarton.Cos.COSName.Decode, decodeArray);
    global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDInlineImage inlineImage2
      = new global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDInlineImage(dict2, data,
      (global::DripSharp.PdfCarton.PdModel.PDResources)default!);
    global::DripSharp.PdfCarton.Drawing.IPaint paint
      = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.ColorFromComponents(0, 0, 0);
    global::DripSharp.PdfCarton.Drawing.Bitmap stencilImage
      = inlineImage1.GetStencilImage(paint);
    global::DripSharp.Testing.JavaAssertions.Equal(width,
      global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageWidth(stencilImage), null);
    global::DripSharp.Testing.JavaAssertions.Equal(height,
      global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageHeight(stencilImage), null);
    global::DripSharp.PdfCarton.Drawing.Bitmap stencilImage2
      = inlineImage2.GetStencilImage(paint);
    global::DripSharp.Testing.JavaAssertions.Equal(width,
      global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageWidth(stencilImage2), null);
    global::DripSharp.Testing.JavaAssertions.Equal(height,
      global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageHeight(stencilImage2), null);
    global::DripSharp.PdfCarton.Drawing.Bitmap image1 = inlineImage1.GetImage();
    global::DripSharp.Testing.JavaAssertions.Equal(width,
      global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageWidth(image1), null);
    global::DripSharp.Testing.JavaAssertions.Equal(height,
      global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageHeight(image1), null);
    global::DripSharp.PdfCarton.Drawing.Bitmap image2 = inlineImage2.GetImage();
    global::DripSharp.Testing.JavaAssertions.Equal(width,
      global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageWidth(image2), null);
    global::DripSharp.Testing.JavaAssertions.Equal(height,
      global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageHeight(image2), null);
    bool writeOk = global::DripSharp.PdfCarton.Tests.Support.WriteImage(image1,
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "png"),
      global::DripSharp.PdfCarton.Tests.Support.TestFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      global::DripSharp.Runtime.JavaCompat.Concat(global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDInlineImageTest.TESTRESULTSDIR,
      "/inline-grid1.png"))));
    global::DripSharp.Testing.JavaAssertions.True(writeOk, null);
    global::DripSharp.PdfCarton.Drawing.Bitmap bim1
      = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.ReadImage(global::DripSharp.PdfCarton.Tests.Support.TestFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      global::DripSharp.Runtime.JavaCompat.Concat(global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDInlineImageTest.TESTRESULTSDIR,
      "/inline-grid1.png"))));
    global::DripSharp.Testing.JavaAssertions.NotNull(bim1, null);
    global::DripSharp.Testing.JavaAssertions.Equal(width,
      global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageWidth(bim1), null);
    global::DripSharp.Testing.JavaAssertions.Equal(height,
      global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageHeight(bim1), null);
    writeOk = global::DripSharp.PdfCarton.Tests.Support.WriteImage(image2,
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "png"),
      global::DripSharp.PdfCarton.Tests.Support.TestFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      global::DripSharp.Runtime.JavaCompat.Concat(global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDInlineImageTest.TESTRESULTSDIR,
      "/inline-grid2.png"))));
    global::DripSharp.Testing.JavaAssertions.True(writeOk, null);
    global::DripSharp.PdfCarton.Drawing.Bitmap bim2
      = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.ReadImage(global::DripSharp.PdfCarton.Tests.Support.TestFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      global::DripSharp.Runtime.JavaCompat.Concat(global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDInlineImageTest.TESTRESULTSDIR,
      "/inline-grid2.png"))));
    global::DripSharp.Testing.JavaAssertions.NotNull(bim2, null);
    global::DripSharp.Testing.JavaAssertions.Equal(width,
      global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageWidth(bim2), null);
    global::DripSharp.Testing.JavaAssertions.Equal(height,
      global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageHeight(bim2), null);
    for (int x__140_18 = 0; (x__140_18 < width); ++x__140_18) {
      for (int y__142_22 = 0; (y__142_22 < height); ++y__142_22) {
        if (((global::DripSharp.Runtime.JavaCompat.IntegralRemainder(x__140_18, 2) == 0)
          && (global::DripSharp.Runtime.JavaCompat.IntegralRemainder(y__142_22, 2) == 0))) {
          global::DripSharp.Testing.JavaAssertions.Equal(16777215,
            (global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetRgb(bim1, x__140_18,
            y__142_22) & 16777215), null);
        } else {
          global::DripSharp.Testing.JavaAssertions.Equal(0,
            (global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetRgb(bim1, x__140_18,
            y__142_22) & 16777215), null);
        }
      }
    }
    for (int x__156_18 = 0; (x__156_18 < width); ++x__156_18) {
      for (int y__158_22 = 0; (y__158_22 < height); ++y__158_22) {
        if (((global::DripSharp.Runtime.JavaCompat.IntegralRemainder(x__156_18, 2) == 0)
          && (global::DripSharp.Runtime.JavaCompat.IntegralRemainder(y__158_22, 2) == 0))) {
          global::DripSharp.Testing.JavaAssertions.Equal(0,
            (global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetRgb(bim2, x__156_18,
            y__158_22) & 16777215), null);
        } else {
          global::DripSharp.Testing.JavaAssertions.Equal(16777215,
            (global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetRgb(bim2, x__156_18,
            y__158_22) & 16777215), null);
        }
      }
    }
    global::DripSharp.Runtime.JavaFile pdfFile
      = global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDInlineImageTest.TESTRESULTSDIR,
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "inline.pdf")); {
      global::DripSharp.PdfCarton.PdModel.PDDocument document__173_25
        = new global::DripSharp.PdfCarton.PdModel.PDDocument();
      global::System.Exception __dripsharpPrimary_173_25_0 = null!;
      try {
        global::DripSharp.PdfCarton.PdModel.PDPage page
          = new global::DripSharp.PdfCarton.PdModel.PDPage();
        document__173_25.AddPage(page); {
          global::DripSharp.PdfCarton.PdModel.PDPageContentStream contentStream
            = new global::DripSharp.PdfCarton.PdModel.PDPageContentStream(document__173_25, page,
            global::DripSharp.PdfCarton.PdModel.PDPageContentStream.AppendMode.Append, false);
          global::System.Exception __dripsharpPrimary_177_38_0 = null!;
          try {
            contentStream.DrawImage(inlineImage1, (float)(150), (float)(400));
            contentStream.DrawImage(inlineImage1, (float)(150), (float)(500),
              (float)(unchecked((inlineImage1.GetWidth() * 2))),
              (float)(unchecked((inlineImage1.GetHeight() * 2))));
            contentStream.DrawImage(inlineImage1, (float)(150), (float)(600),
              (float)(unchecked((inlineImage1.GetWidth() * 4))),
              (float)(unchecked((inlineImage1.GetHeight() * 4))));
            contentStream.DrawImage(inlineImage2, (float)(350), (float)(400));
            contentStream.DrawImage(inlineImage2, (float)(350), (float)(500),
              (float)(unchecked((inlineImage2.GetWidth() * 2))),
              (float)(unchecked((inlineImage2.GetHeight() * 2))));
            contentStream.DrawImage(inlineImage2, (float)(350), (float)(600),
              (float)(unchecked((inlineImage2.GetWidth() * 4))),
              (float)(unchecked((inlineImage2.GetHeight() * 4))));
          } catch (global::System.Exception __dripsharpCaught_177_38_0) {
            __dripsharpPrimary_177_38_0 = __dripsharpCaught_177_38_0;
            throw;
          } finally {
            global::DripSharp.Runtime.JavaCompat.CloseResource(contentStream,
              __dripsharpPrimary_177_38_0);
          }
        }
        global::DripSharp.Runtime.JavaFileBridge.Call(document__173_25, "Save",
          new global::System.Type[] { typeof(global::System.IO.FileInfo) },
          new object[] { (global::DripSharp.Runtime.JavaFile)pdfFile });
      } catch (global::System.Exception __dripsharpCaught_173_25_0) {
        __dripsharpPrimary_173_25_0 = __dripsharpCaught_173_25_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(document__173_25,
          __dripsharpPrimary_173_25_0);
      }
    } {
      global::DripSharp.PdfCarton.PdModel.PDDocument document__189_25
        = global::DripSharp.Runtime.JavaFileBridge.Call<global::DripSharp.PdfCarton.PdModel.PDDocument>(typeof(global::DripSharp.PdfCarton.Loader),
        "LoadPDF", new global::System.Type[] { typeof(global::System.IO.FileInfo) },
        new object[] { (global::DripSharp.Runtime.JavaFile)pdfFile });
      global::System.Exception __dripsharpPrimary_189_25_0 = null!;
      try {
        new global::DripSharp.PdfCarton.Rendering.PDFRenderer(document__189_25).RenderImage(0);
      } catch (global::System.Exception __dripsharpCaught_189_25_0) {
        __dripsharpPrimary_189_25_0 = __dripsharpCaught_189_25_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(document__189_25,
          __dripsharpPrimary_189_25_0);
      }
    }
  }

  internal virtual void TestShortCCITT1() {
    byte[] ba = new byte[] { unchecked((byte)(8)), unchecked((byte)(16)),
      unchecked((byte)(32)), unchecked((byte)(64)), unchecked((byte)0x81),
      unchecked((byte)(2)), unchecked((byte)(4)), unchecked((byte)(8)), unchecked((byte)(16)),
      unchecked((byte)(0)), unchecked((byte)(64)), unchecked((byte)(4)), unchecked((byte)(0)),
      unchecked((byte)(64)), unchecked((byte)(4)), unchecked((byte)(0)), unchecked((byte)(64)),
      unchecked((byte)(4)) };
    this.DoInlineCcittImage(23, 10, ba);
  }

  internal virtual void TestShortCCITT2() {
    byte[] ba = new byte[] { unchecked((byte)(8)), unchecked((byte)(16)),
      unchecked((byte)(32)), unchecked((byte)(64)), unchecked((byte)0x81),
      unchecked((byte)(2)), unchecked((byte)(0)), unchecked((byte)(8)), unchecked((byte)(0)),
      unchecked((byte)0x80), unchecked((byte)(8)), unchecked((byte)(8)),
      unchecked((byte)0x80), unchecked((byte)(8)), unchecked((byte)(0)),
      unchecked((byte)0x80) };
    this.DoInlineCcittImage(23, 7, ba);
  }

  internal virtual void TestShortCCITT3() {
    byte[] ba = new byte[] { unchecked((byte)(103)), unchecked((byte)(44)),
      unchecked((byte)(103)), unchecked((byte)(44)), unchecked((byte)(103)),
      unchecked((byte)(44)), unchecked((byte)(103)), unchecked((byte)(44)),
      unchecked((byte)(0)), unchecked((byte)(16)), unchecked((byte)(1)), unchecked((byte)(0)),
      unchecked((byte)(16)), unchecked((byte)(1)), unchecked((byte)(0)), unchecked((byte)(16)),
      unchecked((byte)(1)), unchecked((byte)(10)) };
    this.DoInlineCcittImage(683, 4, ba);
  }

  private void DoInlineCcittImage(int width, int height, byte[] ba) {
    global::DripSharp.PdfCarton.Cos.COSDictionary dict
      = new global::DripSharp.PdfCarton.Cos.COSDictionary();
    dict.SetInt(global::DripSharp.PdfCarton.Cos.COSName.W, width);
    dict.SetInt(global::DripSharp.PdfCarton.Cos.COSName.H, height);
    dict.SetInt(global::DripSharp.PdfCarton.Cos.COSName.Bpc, 1);
    global::DripSharp.PdfCarton.Cos.COSArray array = new global::DripSharp.PdfCarton.Cos.COSArray();
    array.Add(global::DripSharp.PdfCarton.Cos.COSInteger.One);
    array.Add(global::DripSharp.PdfCarton.Cos.COSInteger.Zero);
    dict.SetItem(global::DripSharp.PdfCarton.Cos.COSName.D, array);
    dict.SetBoolean(global::DripSharp.PdfCarton.Cos.COSName.Im, true);
    dict.SetItem(global::DripSharp.PdfCarton.Cos.COSName.F,
      global::DripSharp.PdfCarton.Cos.COSName.CcittfaxDecodeAbbreviation);
    global::DripSharp.PdfCarton.Cos.COSDictionary dict2
      = new global::DripSharp.PdfCarton.Cos.COSDictionary();
    dict2.SetInt(global::DripSharp.PdfCarton.Cos.COSName.Columns,
      dict.GetInt(global::DripSharp.PdfCarton.Cos.COSName.W));
    dict.SetItem(global::DripSharp.PdfCarton.Cos.COSName.Dp, dict2);
    global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDInlineImage inlineImage
      = new global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDInlineImage(dict, ba,
      (global::DripSharp.PdfCarton.PdModel.PDResources)default!);
    global::DripSharp.Testing.JavaAssertions.Equal(true, inlineImage.IsStencil(), null);
    global::DripSharp.Testing.JavaAssertions.Equal(false, inlineImage.IsEmpty(), null);
    global::DripSharp.Testing.JavaAssertions.Equal(false, inlineImage.GetInterpolate(), null);
    global::DripSharp.Testing.JavaAssertions.Equal(dict, inlineImage.GetCOSObject(), null);
    global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.PdfCarton.PdModel.Graphics.Color.PDDeviceGray.Instance,
      inlineImage.GetColorSpace(), null);
    global::DripSharp.Testing.JavaAssertions.Equal(1, inlineImage.GetBitsPerComponent(), null);
    global::DripSharp.Testing.JavaAssertions.Equal("tiff", inlineImage.GetSuffix(), null);
    global::DripSharp.PdfCarton.Drawing.Bitmap bim = inlineImage.GetImage();
    global::DripSharp.Testing.JavaAssertions.Equal(width,
      global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageWidth(bim), null);
    global::DripSharp.Testing.JavaAssertions.Equal(height,
      global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageHeight(bim), null);
    global::DripSharp.Testing.JavaAssertions.Equal(inlineImage.GetWidth(),
      global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageWidth(bim), null);
    global::DripSharp.Testing.JavaAssertions.Equal(inlineImage.GetHeight(),
      global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageHeight(bim), null);
    global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.PdfCarton.Drawing.DrawingHelpers.TYPE_BYTE_GRAY,
      global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageType(bim), null);
    global::DripSharp.PdfCarton.Drawing.DataBufferByte dbb
      = (global::DripSharp.PdfCarton.Drawing.DataBufferByte)(global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetRaster(bim).GetDataBuffer()!);
    global::DripSharp.Testing.JavaAssertions.Equal(unchecked((global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageWidth(bim)
      * global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageHeight(bim))), dbb.Size, null);
    byte[] data = dbb.GetData();
    for (int i = 0; (i < data.Length); ++i) {
      global::DripSharp.Testing.JavaAssertions.Equal(0, (int)((sbyte)(data[i])), null);
    }
  }

  internal virtual void TestGetDecodeWithInvalidType() {
    global::DripSharp.PdfCarton.Cos.COSDictionary dict
      = new global::DripSharp.PdfCarton.Cos.COSDictionary();
    dict.SetBoolean(global::DripSharp.PdfCarton.Cos.COSName.Im, true);
    dict.SetInt(global::DripSharp.PdfCarton.Cos.COSName.W, 1);
    dict.SetInt(global::DripSharp.PdfCarton.Cos.COSName.H, 1);
    dict.SetInt(global::DripSharp.PdfCarton.Cos.COSName.Bpc, 1);
    dict.SetInt(global::DripSharp.PdfCarton.Cos.COSName.D, 123);
    byte[] data = new byte[] { unchecked((byte)(0)) };
    global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDInlineImage inlineImage
      = new global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDInlineImage(dict, data,
      (global::DripSharp.PdfCarton.PdModel.PDResources)default!);
    global::DripSharp.Testing.JavaAssertions.Null(inlineImage.GetDecode(),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "getDecode() should return null for non-array /D value"));
    global::DripSharp.PdfCarton.Cos.COSDictionary dict2
      = new global::DripSharp.PdfCarton.Cos.COSDictionary();
    dict2.SetBoolean(global::DripSharp.PdfCarton.Cos.COSName.Im, true);
    dict2.SetInt(global::DripSharp.PdfCarton.Cos.COSName.W, 1);
    dict2.SetInt(global::DripSharp.PdfCarton.Cos.COSName.H, 1);
    dict2.SetInt(global::DripSharp.PdfCarton.Cos.COSName.Bpc, 1);
    global::DripSharp.PdfCarton.Cos.COSArray decodeArray
      = new global::DripSharp.PdfCarton.Cos.COSArray();
    decodeArray.Add(global::DripSharp.PdfCarton.Cos.COSInteger.One);
    decodeArray.Add(global::DripSharp.PdfCarton.Cos.COSInteger.Zero);
    dict2.SetItem(global::DripSharp.PdfCarton.Cos.COSName.D, decodeArray);
    global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDInlineImage inlineImage2
      = new global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDInlineImage(dict2, data,
      (global::DripSharp.PdfCarton.PdModel.PDResources)default!);
    global::DripSharp.Testing.JavaAssertions.NotNull(inlineImage2.GetDecode(),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "getDecode() should return array for valid /D value"));
    global::DripSharp.Testing.JavaAssertions.Equal(2, inlineImage2.GetDecode().Size(), null);
    global::DripSharp.PdfCarton.Cos.COSDictionary dict3
      = new global::DripSharp.PdfCarton.Cos.COSDictionary();
    dict3.SetBoolean(global::DripSharp.PdfCarton.Cos.COSName.Im, true);
    dict3.SetInt(global::DripSharp.PdfCarton.Cos.COSName.W, 1);
    dict3.SetInt(global::DripSharp.PdfCarton.Cos.COSName.H, 1);
    dict3.SetInt(global::DripSharp.PdfCarton.Cos.COSName.Bpc, 1);
    global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDInlineImage inlineImage3
      = new global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDInlineImage(dict3, data,
      (global::DripSharp.PdfCarton.PdModel.PDResources)default!);
    global::DripSharp.Testing.JavaAssertions.Null(inlineImage3.GetDecode(),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "getDecode() should return null when /D is not set"));
  }

  [Xunit.Fact]
  public void __Upstream_2701292121_2d1dba1ceccccd6c() {
    if (!__UpstreamBeforeAll)
    throw new global::System.InvalidOperationException("Upstream @BeforeAll initialization failed.");
    try {
      this.TestGetDecodeWithInvalidType();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_4123394640_d94a1c9e7d3f221a() {
    if (!__UpstreamBeforeAll)
    throw new global::System.InvalidOperationException("Upstream @BeforeAll initialization failed.");
    try {
      this.TestInlineImage();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_1940895922_4bcf937853fb99bc() {
    if (!__UpstreamBeforeAll)
    throw new global::System.InvalidOperationException("Upstream @BeforeAll initialization failed.");
    try {
      this.TestShortCCITT1();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_1940895923_00255b1a3ffe4d7a() {
    if (!__UpstreamBeforeAll)
    throw new global::System.InvalidOperationException("Upstream @BeforeAll initialization failed.");
    try {
      this.TestShortCCITT2();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_1940895924_7e96819c067b281b() {
    if (!__UpstreamBeforeAll)
    throw new global::System.InvalidOperationException("Upstream @BeforeAll initialization failed.");
    try {
      this.TestShortCCITT3();
    } finally {
    }
  }

  private static readonly bool __UpstreamBeforeAll;

  private static bool __RunUpstreamBeforeAll() {
    SetUp();
    return true;
  }

  static PDInlineImageTest() {
    TESTRESULTSDIR
      = global::DripSharp.PdfCarton.Tests.Support.TestFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "target/test-output/graphics"));
    __UpstreamBeforeAll = __RunUpstreamBeforeAll();
  }
}
