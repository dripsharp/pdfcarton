// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
namespace DripSharp.PdfCarton.PdModel.Graphics.Image;

public class LosslessFactoryTest {
  private static readonly global::DripSharp.Runtime.JavaFile TESTRESULTSDIR;

  internal static void setUp() {
    global::DripSharp.PdfCarton.Tests.Support.Mkdirs(global::DripSharp.PdfCarton.PdModel.Graphics.Image.LosslessFactoryTest.TESTRESULTSDIR);
  }

  internal virtual void testCreateLosslessFromImageRGB() {
    global::DripSharp.PdfCarton.PdModel.PDDocument document
      = new global::DripSharp.PdfCarton.PdModel.PDDocument();
    global::DripSharp.PdfCarton.Drawing.Bitmap image
      = global::DripSharp.PdfCarton.Tests.Support.ReadImage(global::DripSharp.PdfCarton.Tests.Support.ResourceUri(((object)(this)).GetType(),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "png.png")));
    global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDImageXObject ximage1
      = global::DripSharp.PdfCarton.PdModel.Graphics.Image.LosslessFactory.CreateFromImage(document,
      image);
    global::DripSharp.PdfCarton.PdModel.Graphics.Image.ValidateXImage.Validate(ximage1, 8,
      global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageWidth(image),
      global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageHeight(image),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "png"),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      global::DripSharp.PdfCarton.PdModel.Graphics.Color.PDDeviceRGB.Instance.GetName()));
    global::DripSharp.PdfCarton.PdModel.Graphics.Image.ValidateXImage.CheckIdent(image,
      ximage1.GetImage());
    global::DripSharp.PdfCarton.Drawing.Bitmap grayImage
      = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.CreateBitmap(global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageWidth(image),
      global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageHeight(image),
      global::DripSharp.PdfCarton.Drawing.DrawingHelpers.TYPE_BYTE_GRAY);
    global::DripSharp.PdfCarton.Drawing.Graphics2D g
      = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.CreateGraphics(grayImage);
    g.DrawImage(image, 0, 0, (object)default!);
    g.Dispose();
    global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDImageXObject ximage2
      = global::DripSharp.PdfCarton.PdModel.Graphics.Image.LosslessFactory.CreateFromImage(document,
      grayImage);
    global::DripSharp.PdfCarton.PdModel.Graphics.Image.ValidateXImage.Validate(ximage2, 8,
      global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageWidth(grayImage),
      global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageHeight(grayImage),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "png"),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      global::DripSharp.PdfCarton.PdModel.Graphics.Color.PDDeviceGray.Instance.GetName()));
    global::DripSharp.PdfCarton.PdModel.Graphics.Image.ValidateXImage.CheckIdent(grayImage,
      ximage2.GetImage());
    global::DripSharp.PdfCarton.Drawing.Bitmap bitonalImage
      = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.CreateBitmap(global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageWidth(image),
      global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageHeight(image),
      global::DripSharp.PdfCarton.Drawing.DrawingHelpers.TYPE_BYTE_BINARY);
    global::DripSharp.Testing.JavaAssertions.NotEqual(0,
      global::DripSharp.Runtime.JavaCompat.IntegralRemainder(global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageWidth(bitonalImage),
      8), null);
    g = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.CreateGraphics(bitonalImage);
    g.DrawImage(image, 0, 0, (object)default!);
    g.Dispose();
    global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDImageXObject ximage3
      = global::DripSharp.PdfCarton.PdModel.Graphics.Image.LosslessFactory.CreateFromImage(document,
      bitonalImage);
    global::DripSharp.PdfCarton.PdModel.Graphics.Image.ValidateXImage.Validate(ximage3, 1,
      global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageWidth(bitonalImage),
      global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageHeight(bitonalImage),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "png"),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      global::DripSharp.PdfCarton.PdModel.Graphics.Color.PDDeviceGray.Instance.GetName()));
    global::DripSharp.PdfCarton.PdModel.Graphics.Image.ValidateXImage.CheckIdent(bitonalImage,
      ximage3.GetImage());
    global::DripSharp.PdfCarton.PdModel.PDPage page
      = new global::DripSharp.PdfCarton.PdModel.PDPage();
    document.AddPage(page);
    global::DripSharp.PdfCarton.PdModel.PDPageContentStream contentStream
      = new global::DripSharp.PdfCarton.PdModel.PDPageContentStream(document, page,
      global::DripSharp.PdfCarton.PdModel.PDPageContentStream.AppendMode.Append, false);
    contentStream.DrawImage(ximage1, (float)(200), (float)(300),
      (float)(global::DripSharp.Runtime.JavaCompat.IntegralDivide(ximage1.GetWidth(), 2)),
      (float)(global::DripSharp.Runtime.JavaCompat.IntegralDivide(ximage1.GetHeight(), 2)));
    contentStream.DrawImage(ximage2, (float)(200), (float)(450),
      (float)(global::DripSharp.Runtime.JavaCompat.IntegralDivide(ximage2.GetWidth(), 2)),
      (float)(global::DripSharp.Runtime.JavaCompat.IntegralDivide(ximage2.GetHeight(), 2)));
    contentStream.DrawImage(ximage3, (float)(200), (float)(600),
      (float)(global::DripSharp.Runtime.JavaCompat.IntegralDivide(ximage3.GetWidth(), 2)),
      (float)(global::DripSharp.Runtime.JavaCompat.IntegralDivide(ximage3.GetHeight(), 2)));
    contentStream.Dispose();
    global::DripSharp.Runtime.JavaFile pdfFile
      = global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.PdModel.Graphics.Image.LosslessFactoryTest.TESTRESULTSDIR,
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "misc.pdf"));
    global::DripSharp.Runtime.JavaFileBridge.Call(document, "Save",
      new global::System.Type[] { typeof(global::System.IO.FileInfo) },
      new object[] { (global::DripSharp.Runtime.JavaFile)pdfFile });
    document.Dispose();
    document
      = global::DripSharp.Runtime.JavaFileBridge.Call<global::DripSharp.PdfCarton.PdModel.PDDocument>(typeof(global::DripSharp.PdfCarton.Loader),
      "LoadPDF", new global::System.Type[] { typeof(global::System.IO.FileInfo), typeof(string) },
      new object[] { (global::DripSharp.Runtime.JavaFile)pdfFile, (string)((string)default!) });
    new global::DripSharp.PdfCarton.Rendering.PDFRenderer(document).RenderImage(0);
    document.Dispose();
  }

  internal virtual void testCreateLosslessFromImageINT_ARGB() {
    global::DripSharp.PdfCarton.PdModel.PDDocument document
      = new global::DripSharp.PdfCarton.PdModel.PDDocument();
    global::DripSharp.PdfCarton.Drawing.Bitmap image
      = global::DripSharp.PdfCarton.Tests.Support.ReadImage(global::DripSharp.PdfCarton.Tests.Support.ResourceUri(((object)(this)).GetType(),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "png.png")));
    int w = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageWidth(image);
    int h = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageHeight(image);
    global::DripSharp.PdfCarton.Drawing.Bitmap argbImage
      = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.CreateBitmap(w, h,
      global::DripSharp.PdfCarton.Drawing.DrawingHelpers.TYPE_INT_ARGB);
    global::DripSharp.PdfCarton.Drawing.Graphics2D ag
      = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.CreateGraphics(argbImage);
    ag.DrawImage(image, 0, 0, (object)default!);
    ag.Dispose();
    for (int x = 0; (x < global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageWidth(argbImage));
      ++x) {
      for (int y = 0; (y < global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageHeight(argbImage));
        ++y) {
        global::DripSharp.PdfCarton.Drawing.DrawingHelpers.SetRgb(argbImage, x, y,
          ((global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetRgb(argbImage, x,
          y) & 16777215) | (unchecked((global::DripSharp.Runtime.JavaCompat.IntegralDivide(y, 10)
          * 10)) << unchecked((int)(24)))));
      }
    }
    global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDImageXObject ximage
      = global::DripSharp.PdfCarton.PdModel.Graphics.Image.LosslessFactory.CreateFromImage(document,
      argbImage);
    global::DripSharp.PdfCarton.PdModel.Graphics.Image.ValidateXImage.Validate(ximage, 8,
      global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageWidth(argbImage),
      global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageHeight(argbImage),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "png"),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      global::DripSharp.PdfCarton.PdModel.Graphics.Color.PDDeviceRGB.Instance.GetName()));
    global::DripSharp.PdfCarton.PdModel.Graphics.Image.ValidateXImage.CheckIdent(argbImage,
      ximage.GetImage());
    this.checkIdentRGB(argbImage, ximage.GetOpaqueImage((global::SkiaSharp.SKRectI)default!, 1));
    global::DripSharp.Testing.JavaAssertions.NotNull(ximage.GetSoftMask(), null);
    global::DripSharp.PdfCarton.PdModel.Graphics.Image.ValidateXImage.Validate(ximage.GetSoftMask(),
      8, global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageWidth(argbImage),
      global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageHeight(argbImage),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "png"),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      global::DripSharp.PdfCarton.PdModel.Graphics.Color.PDDeviceGray.Instance.GetName()));
    global::DripSharp.Testing.JavaAssertions.True((global::DripSharp.PdfCarton.PdModel.Graphics.Image.ValidateXImage.ColorCount(ximage.GetSoftMask().GetImage()) > global::DripSharp.Runtime.JavaCompat.IntegralDivide(global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageHeight(image),
      10)), null);
    global::DripSharp.PdfCarton.PdModel.Graphics.Image.ValidateXImage.doWritePDF(document, ximage,
      global::DripSharp.PdfCarton.PdModel.Graphics.Image.LosslessFactoryTest.TESTRESULTSDIR,
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "intargb.pdf"));
  }

  internal virtual void testCreateLosslessFromImageBITMASK_INT_ARGB() {
    this.doBitmaskTransparencyTest(global::DripSharp.PdfCarton.Drawing.DrawingHelpers.TYPE_INT_ARGB,
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "bitmaskintargb.pdf"));
  }

  internal virtual void testCreateLosslessFromImageBITMASK4BYTE_ABGR() {
    this.doBitmaskTransparencyTest(global::DripSharp.PdfCarton.Drawing.DrawingHelpers.TYPE_4BYTE_ABGR,
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "bitmask4babgr.pdf"));
  }

  internal virtual void testCreateLosslessFromImage4BYTE_ABGR() {
    global::DripSharp.PdfCarton.PdModel.PDDocument document
      = new global::DripSharp.PdfCarton.PdModel.PDDocument();
    global::DripSharp.PdfCarton.Drawing.Bitmap image
      = global::DripSharp.PdfCarton.Tests.Support.ReadImage(global::DripSharp.PdfCarton.Tests.Support.ResourceUri(((object)(this)).GetType(),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "png.png")));
    int w = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageWidth(image);
    int h = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageHeight(image);
    global::DripSharp.PdfCarton.Drawing.Bitmap argbImage
      = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.CreateBitmap(w, h,
      global::DripSharp.PdfCarton.Drawing.DrawingHelpers.TYPE_4BYTE_ABGR);
    global::DripSharp.PdfCarton.Drawing.Graphics2D ag
      = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.CreateGraphics(argbImage);
    ag.DrawImage(image, 0, 0, (object)default!);
    ag.Dispose();
    for (int x = 0; (x < global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageWidth(argbImage));
      ++x) {
      for (int y = 0; (y < global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageHeight(argbImage));
        ++y) {
        global::DripSharp.PdfCarton.Drawing.DrawingHelpers.SetRgb(argbImage, x, y,
          ((global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetRgb(argbImage, x,
          y) & 16777215) | (unchecked((global::DripSharp.Runtime.JavaCompat.IntegralDivide(y, 10)
          * 10)) << unchecked((int)(24)))));
      }
    }
    argbImage = global::DripSharp.PdfCarton.Tests.Support.Subimage(argbImage, 1, 1,
      unchecked((global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageWidth(argbImage) - 2)),
      unchecked((global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageHeight(argbImage) - 2)));
    w -= 2;
    h -= 2;
    global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDImageXObject ximage
      = global::DripSharp.PdfCarton.PdModel.Graphics.Image.LosslessFactory.CreateFromImage(document,
      argbImage);
    global::DripSharp.PdfCarton.PdModel.Graphics.Image.ValidateXImage.Validate(ximage, 8, w, h,
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "png"),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      global::DripSharp.PdfCarton.PdModel.Graphics.Color.PDDeviceRGB.Instance.GetName()));
    global::DripSharp.PdfCarton.PdModel.Graphics.Image.ValidateXImage.CheckIdent(argbImage,
      ximage.GetImage());
    this.checkIdentRGB(argbImage, ximage.GetOpaqueImage((global::SkiaSharp.SKRectI)default!, 1));
    global::DripSharp.Testing.JavaAssertions.NotNull(ximage.GetSoftMask(), null);
    global::DripSharp.PdfCarton.PdModel.Graphics.Image.ValidateXImage.Validate(ximage.GetSoftMask(),
      8, w, h, global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "png"),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      global::DripSharp.PdfCarton.PdModel.Graphics.Color.PDDeviceGray.Instance.GetName()));
    global::DripSharp.Testing.JavaAssertions.True((global::DripSharp.PdfCarton.PdModel.Graphics.Image.ValidateXImage.ColorCount(ximage.GetSoftMask().GetImage()) > global::DripSharp.Runtime.JavaCompat.IntegralDivide(global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageHeight(image),
      10)), null);
    global::DripSharp.PdfCarton.PdModel.Graphics.Image.ValidateXImage.doWritePDF(document, ximage,
      global::DripSharp.PdfCarton.PdModel.Graphics.Image.LosslessFactoryTest.TESTRESULTSDIR,
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "4babgr.pdf"));
  }

  internal virtual void testCreateLosslessFromImageUSHORT_555_RGB() {
    global::DripSharp.PdfCarton.PdModel.PDDocument document
      = new global::DripSharp.PdfCarton.PdModel.PDDocument();
    global::DripSharp.PdfCarton.Drawing.Bitmap image
      = global::DripSharp.PdfCarton.Tests.Support.ReadImage(global::DripSharp.PdfCarton.Tests.Support.ResourceUri(((object)(this)).GetType(),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "png.png")));
    int w = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageWidth(image);
    int h = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageHeight(image);
    global::DripSharp.PdfCarton.Drawing.Bitmap rgbImage
      = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.CreateBitmap(w, h,
      global::DripSharp.PdfCarton.Drawing.DrawingHelpers.TYPE_INT_RGB);
    global::DripSharp.PdfCarton.Drawing.Graphics2D ag
      = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.CreateGraphics(rgbImage);
    ag.DrawImage(image, 0, 0, (object)default!);
    ag.Dispose();
    for (int x = 0; (x < global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageWidth(rgbImage));
      ++x) {
      for (int y = 0; (y < global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageHeight(rgbImage));
        ++y) {
        global::DripSharp.PdfCarton.Drawing.DrawingHelpers.SetRgb(rgbImage, x, y,
          ((global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetRgb(rgbImage, x,
          y) & 16777215) | (unchecked((global::DripSharp.Runtime.JavaCompat.IntegralDivide(y, 10)
          * 10)) << unchecked((int)(24)))));
      }
    }
    global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDImageXObject ximage
      = global::DripSharp.PdfCarton.PdModel.Graphics.Image.LosslessFactory.CreateFromImage(document,
      rgbImage);
    global::DripSharp.PdfCarton.PdModel.Graphics.Image.ValidateXImage.Validate(ximage, 8, w, h,
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "png"),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      global::DripSharp.PdfCarton.PdModel.Graphics.Color.PDDeviceRGB.Instance.GetName()));
    global::DripSharp.PdfCarton.PdModel.Graphics.Image.ValidateXImage.CheckIdent(rgbImage,
      ximage.GetImage());
    this.checkIdentRGB(rgbImage, ximage.GetOpaqueImage((global::SkiaSharp.SKRectI)default!, 1));
    global::DripSharp.Testing.JavaAssertions.Null(ximage.GetSoftMask(), null);
    global::DripSharp.PdfCarton.PdModel.Graphics.Image.ValidateXImage.doWritePDF(document, ximage,
      global::DripSharp.PdfCarton.PdModel.Graphics.Image.LosslessFactoryTest.TESTRESULTSDIR,
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "ushort555rgb.pdf"));
  }

  internal virtual void testCreateLosslessFromTransparentGIF() {
    global::DripSharp.PdfCarton.PdModel.PDDocument document
      = new global::DripSharp.PdfCarton.PdModel.PDDocument();
    global::DripSharp.PdfCarton.Drawing.Bitmap image
      = global::DripSharp.PdfCarton.Tests.Support.ReadImage(global::DripSharp.PdfCarton.Tests.Support.ResourceUri(((object)(this)).GetType(),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "gif.gif")));
    global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.PdfCarton.Drawing.Transparency.BITMASK,
      global::DripSharp.PdfCarton.Tests.Support.ColorModelTransparency(global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetColorModel(image)),
      null);
    global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDImageXObject ximage
      = global::DripSharp.PdfCarton.PdModel.Graphics.Image.LosslessFactory.CreateFromImage(document,
      image);
    int w = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageWidth(image);
    int h = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageHeight(image);
    global::DripSharp.PdfCarton.PdModel.Graphics.Image.ValidateXImage.Validate(ximage, 8, w, h,
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "png"),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      global::DripSharp.PdfCarton.PdModel.Graphics.Color.PDDeviceRGB.Instance.GetName()));
    global::DripSharp.PdfCarton.PdModel.Graphics.Image.ValidateXImage.CheckIdent(image,
      ximage.GetImage());
    this.checkIdentRGB(image, ximage.GetOpaqueImage((global::SkiaSharp.SKRectI)default!, 1));
    global::DripSharp.Testing.JavaAssertions.NotNull(ximage.GetSoftMask(), null);
    global::DripSharp.PdfCarton.PdModel.Graphics.Image.ValidateXImage.Validate(ximage.GetSoftMask(),
      1, w, h, global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "png"),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      global::DripSharp.PdfCarton.PdModel.Graphics.Color.PDDeviceGray.Instance.GetName()));
    global::DripSharp.Testing.JavaAssertions.Equal(2,
      global::DripSharp.PdfCarton.PdModel.Graphics.Image.ValidateXImage.ColorCount(ximage.GetSoftMask().GetImage()),
      null);
    global::DripSharp.PdfCarton.PdModel.Graphics.Image.ValidateXImage.doWritePDF(document, ximage,
      global::DripSharp.PdfCarton.PdModel.Graphics.Image.LosslessFactoryTest.TESTRESULTSDIR,
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "gif.pdf"));
  }

  internal virtual void testCreateLosslessFromTransparent1BitGIF() {
    global::DripSharp.PdfCarton.PdModel.PDDocument document
      = new global::DripSharp.PdfCarton.PdModel.PDDocument();
    global::DripSharp.PdfCarton.Drawing.Bitmap image
      = global::DripSharp.PdfCarton.Tests.Support.ReadImage(global::DripSharp.PdfCarton.Tests.Support.ResourceUri(((object)(this)).GetType(),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "gif-1bit-transparent.gif")));
    global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.PdfCarton.Drawing.Transparency.BITMASK,
      global::DripSharp.PdfCarton.Tests.Support.ColorModelTransparency(global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetColorModel(image)),
      null);
    global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.PdfCarton.Drawing.DrawingHelpers.TYPE_BYTE_BINARY,
      global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageType(image), null);
    global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDImageXObject ximage
      = global::DripSharp.PdfCarton.PdModel.Graphics.Image.LosslessFactory.CreateFromImage(document,
      image);
    int w = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageWidth(image);
    int h = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageHeight(image);
    global::DripSharp.PdfCarton.PdModel.Graphics.Image.ValidateXImage.Validate(ximage, 8, w, h,
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "png"),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      global::DripSharp.PdfCarton.PdModel.Graphics.Color.PDDeviceRGB.Instance.GetName()));
    global::DripSharp.PdfCarton.PdModel.Graphics.Image.ValidateXImage.CheckIdent(image,
      ximage.GetImage());
    this.checkIdentRGB(image, ximage.GetOpaqueImage((global::SkiaSharp.SKRectI)default!, 1));
    global::DripSharp.Testing.JavaAssertions.NotNull(ximage.GetSoftMask(), null);
    global::DripSharp.PdfCarton.PdModel.Graphics.Image.ValidateXImage.Validate(ximage.GetSoftMask(),
      1, w, h, global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "png"),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      global::DripSharp.PdfCarton.PdModel.Graphics.Color.PDDeviceGray.Instance.GetName()));
    global::DripSharp.Testing.JavaAssertions.Equal(2,
      global::DripSharp.PdfCarton.PdModel.Graphics.Image.ValidateXImage.ColorCount(ximage.GetSoftMask().GetImage()),
      null);
    global::DripSharp.PdfCarton.PdModel.Graphics.Image.ValidateXImage.doWritePDF(document, ximage,
      global::DripSharp.PdfCarton.PdModel.Graphics.Image.LosslessFactoryTest.TESTRESULTSDIR,
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "gif-1bit-transparent.pdf"));
  }

  internal virtual void testCreateLosslessFromGovdocs032163() {
    global::DripSharp.PdfCarton.PdModel.PDDocument document
      = new global::DripSharp.PdfCarton.PdModel.PDDocument();
    global::DripSharp.PdfCarton.Drawing.Bitmap image
      = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.ReadImage(global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "target/imgs"), global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "PDFBOX-4184-032163.jpg")));
    global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDImageXObject ximage
      = global::DripSharp.PdfCarton.PdModel.Graphics.Image.LosslessFactory.CreateFromImage(document,
      image);
    global::DripSharp.PdfCarton.PdModel.Graphics.Image.ValidateXImage.Validate(ximage, 8,
      global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageWidth(image),
      global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageHeight(image),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "png"),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      global::DripSharp.PdfCarton.PdModel.Graphics.Color.PDDeviceRGB.Instance.GetName()));
    global::DripSharp.PdfCarton.PdModel.Graphics.Image.ValidateXImage.CheckIdent(image,
      ximage.GetImage());
    global::DripSharp.PdfCarton.PdModel.Graphics.Image.ValidateXImage.doWritePDF(document, ximage,
      global::DripSharp.PdfCarton.PdModel.Graphics.Image.LosslessFactoryTest.TESTRESULTSDIR,
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "PDFBOX-4184-032163.pdf"));
  }

  private void checkIdentRGB(global::DripSharp.PdfCarton.Drawing.Bitmap expectedImage,
    global::DripSharp.PdfCarton.Drawing.Bitmap actualImage) {
    string errMsg = "";
    int w = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageWidth(expectedImage);
    int h = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageHeight(expectedImage);
    global::DripSharp.Testing.JavaAssertions.Equal(w,
      global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageWidth(actualImage), null);
    global::DripSharp.Testing.JavaAssertions.Equal(h,
      global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageHeight(actualImage), null);
    for (int y = 0; (y < h); ++y) {
      for (int x = 0; (x < w); ++x) {
        if (((global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetRgb(expectedImage, x, y) & 16777215)
          != (global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetRgb(actualImage, x,
          y) & 16777215))) {
          errMsg
            = global::DripSharp.Runtime.JavaCompat.JavaStringFormat(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
            "(%d,%d) %06X != %06X"), x, y,
            (global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetRgb(expectedImage, x, y) & 16777215),
            (global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetRgb(actualImage, x, y) & 16777215));
        }
        global::DripSharp.Testing.JavaAssertions.Equal((global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetRgb(expectedImage,
          x, y) & 16777215), (global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetRgb(actualImage, x,
          y) & 16777215), global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", errMsg));
      }
    }
  }

  internal static void checkIdentRaw(global::DripSharp.PdfCarton.Drawing.Bitmap expectedImage,
    global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDImageXObject actualImage) {
    global::DripSharp.PdfCarton.Drawing.Raster expectedRaster
      = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetRaster(expectedImage);
    global::DripSharp.PdfCarton.Drawing.Raster actualRaster = actualImage.GetRawRaster();
    int w = expectedRaster.Width;
    int h = expectedRaster.Height;
    global::DripSharp.Testing.JavaAssertions.Equal(w, actualRaster.Width, null);
    global::DripSharp.Testing.JavaAssertions.Equal(h, actualRaster.Height, null);
    global::DripSharp.Testing.JavaAssertions.Equal(expectedRaster.GetDataBuffer().DataType,
      actualRaster.GetDataBuffer().DataType, null);
    int numDataElements = expectedRaster.NumberOfBands;
    int numDataElementsToCompare;
    if ((global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetAlphaRaster(expectedImage) != default!)) {
      numDataElementsToCompare = unchecked((numDataElements - 1));
      global::DripSharp.Testing.JavaAssertions.Equal(numDataElementsToCompare,
        actualRaster.NumberOfBands, null);
    } else {
      numDataElementsToCompare = numDataElements;
      global::DripSharp.Testing.JavaAssertions.Equal(numDataElements, actualRaster.NumberOfBands,
        null);
    }
    int[] expectedData = new int[numDataElements];
    int[] actualData = new int[numDataElements];
    for (int y = 0; (y < h); ++y) {
      for (int x = 0; (x < w); ++x) {
        expectedRaster.GetPixel(x, y, expectedData);
        actualRaster.GetPixel(x, y, actualData);
        for (int i = 0; (i < numDataElementsToCompare); i++) {
          int expectedValue = expectedData[i];
          int actualValue = actualData[i];
          if ((expectedValue != actualValue)) {
            string errMsg
              = global::DripSharp.Runtime.JavaCompat.JavaStringFormat(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
              "(%d,%d) Channel %d %04X != %04X"), x, y, i, expectedValue, actualValue);
            global::DripSharp.Testing.JavaAssertions.Equal(expectedValue, actualValue,
              global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", errMsg));
          }
        }
      }
    }
  }

  private void doBitmaskTransparencyTest(int imageType, string pdfFilename) {
    global::DripSharp.Runtime.JavaFile pdfFile; {
      global::DripSharp.PdfCarton.PdModel.PDDocument document__452_25
        = new global::DripSharp.PdfCarton.PdModel.PDDocument();
      global::System.Exception __dripsharpPrimary_452_25_0 = null!;
      try {
        int width = 257;
        int height = 256;
        global::DripSharp.PdfCarton.Drawing.Bitmap argbImage
          = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.CreateBitmap(width, height, imageType);
        global::DripSharp.PdfCarton.Drawing.Graphics2D g
          = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.CreateGraphics(argbImage);
        global::DripSharp.PdfCarton.Drawing.GraphicsConfiguration gc = g.GetDeviceConfiguration();
        argbImage = global::DripSharp.PdfCarton.Tests.Support.CreateCompatibleImage(width, height,
          global::DripSharp.PdfCarton.Drawing.Transparency.BITMASK);
        g.Dispose();
        g = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.CreateGraphics(argbImage);
        g.SetColor((global::DripSharp.PdfCarton.Drawing.RgbColor)global::SkiaSharp.SKColors.Red);
        g.FillRect(0, 0, width, height);
        g.Dispose();
        global::DripSharp.PdfCarton.Tests.JavaRandom random
          = new global::DripSharp.PdfCarton.Tests.JavaRandom();
        random.SetSeed((long)(12345));
        int startX = unchecked((global::DripSharp.Runtime.JavaCompat.IntegralDivide(width, 2)
          - global::DripSharp.Runtime.JavaCompat.IntegralDivide(width, 8)));
        int endX = unchecked((global::DripSharp.Runtime.JavaCompat.IntegralDivide(width, 2)
          + global::DripSharp.Runtime.JavaCompat.IntegralDivide(width, 8)));
        int startY = unchecked((global::DripSharp.Runtime.JavaCompat.IntegralDivide(height, 2)
          - global::DripSharp.Runtime.JavaCompat.IntegralDivide(height, 8)));
        int endY = unchecked((global::DripSharp.Runtime.JavaCompat.IntegralDivide(height, 2)
          + global::DripSharp.Runtime.JavaCompat.IntegralDivide(height, 8)));
        for (int x__476_22 = 0; (x__476_22 < width); ++x__476_22) {
          for (int y__478_26 = 0; (y__478_26 < height); ++y__478_26) {
            int alpha;
            if ((((x__476_22 >= startX) && (x__476_22 <= endX)) || ((y__478_26 >= startY)
              && (y__478_26 <= endY)))) {
              alpha = unchecked((128 + random.NextInt(128)));
              global::DripSharp.Testing.JavaAssertions.True((alpha >= 128), null);
              global::DripSharp.PdfCarton.Drawing.DrawingHelpers.SetRgb(argbImage, x__476_22, y__478_26,
                ((global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetRgb(argbImage, x__476_22,
                y__478_26) & 16777215) | (alpha << unchecked((int)(24)))));
              global::DripSharp.Testing.JavaAssertions.Equal(255,
                (global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetRgb(argbImage, x__476_22,
                y__478_26) >>> unchecked((int)(24))), null);
            } else {
              alpha = random.NextInt(128);
              global::DripSharp.Testing.JavaAssertions.True((alpha < 128), null);
              global::DripSharp.PdfCarton.Drawing.DrawingHelpers.SetRgb(argbImage, x__476_22, y__478_26,
                ((global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetRgb(argbImage, x__476_22,
                y__478_26) & 16777215) | (alpha << unchecked((int)(24)))));
              global::DripSharp.Testing.JavaAssertions.Equal(0,
                (global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetRgb(argbImage, x__476_22,
                y__478_26) >>> unchecked((int)(24))), null);
            }
          }
        }
        global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDImageXObject ximage
          = global::DripSharp.PdfCarton.PdModel.Graphics.Image.LosslessFactory.CreateFromImage(document__452_25,
          argbImage);
        global::DripSharp.PdfCarton.PdModel.Graphics.Image.ValidateXImage.Validate(ximage, 8, width,
          height, global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "png"),
          global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
          global::DripSharp.PdfCarton.PdModel.Graphics.Color.PDDeviceRGB.Instance.GetName()));
        global::DripSharp.PdfCarton.PdModel.Graphics.Image.ValidateXImage.CheckIdent(argbImage,
          ximage.GetImage());
        this.checkIdentRGB(argbImage, ximage.GetOpaqueImage((global::SkiaSharp.SKRectI)default!,
          1));
        global::DripSharp.Testing.JavaAssertions.NotNull(ximage.GetSoftMask(), null);
        global::DripSharp.PdfCarton.PdModel.Graphics.Image.ValidateXImage.Validate(ximage.GetSoftMask(),
          1, width, height, global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "png"),
          global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
          global::DripSharp.PdfCarton.PdModel.Graphics.Color.PDDeviceGray.Instance.GetName()));
        global::DripSharp.Testing.JavaAssertions.Equal(2,
          global::DripSharp.PdfCarton.PdModel.Graphics.Image.ValidateXImage.ColorCount(ximage.GetSoftMask().GetImage()),
          null);
        global::DripSharp.PdfCarton.Drawing.Bitmap maskImage
          = ximage.GetSoftMask().GetImage();
        global::DripSharp.Testing.JavaAssertions.NotEqual(0,
          global::DripSharp.Runtime.JavaCompat.IntegralRemainder(global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageWidth(maskImage),
          8), null);
        global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.PdfCarton.Drawing.Transparency.OPAQUE,
          global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetTransparency(maskImage), null);
        for (int x__511_22 = 0; (x__511_22 < width); ++x__511_22) {
          for (int y__513_26 = 0; (y__513_26 < height); ++y__513_26) {
            if ((((x__511_22 >= startX) && (x__511_22 <= endX)) || ((y__513_26 >= startY)
              && (y__513_26 <= endY)))) {
              global::DripSharp.Testing.JavaAssertions.Equal(16777215,
                (global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetRgb(maskImage, x__511_22,
                y__513_26) & 16777215), null);
            } else {
              global::DripSharp.Testing.JavaAssertions.Equal(0,
                (global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetRgb(maskImage, x__511_22,
                y__513_26) & 16777215), null);
            }
          }
        }
        global::DripSharp.PdfCarton.Drawing.Bitmap rectImage
          = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.CreateBitmap(width, height,
          global::DripSharp.PdfCarton.Drawing.DrawingHelpers.TYPE_INT_RGB);
        g = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.CreateGraphics(rectImage);
        g.SetColor((global::DripSharp.PdfCarton.Drawing.RgbColor)global::SkiaSharp.SKColors.Blue);
        g.FillRect(0, 0, width, height);
        g.Dispose();
        global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDImageXObject ximage2
          = global::DripSharp.PdfCarton.PdModel.Graphics.Image.LosslessFactory.CreateFromImage(document__452_25,
          rectImage);
        global::DripSharp.PdfCarton.PdModel.PDPage page
          = new global::DripSharp.PdfCarton.PdModel.PDPage();
        document__452_25.AddPage(page); {
          global::DripSharp.PdfCarton.PdModel.PDPageContentStream contentStream
            = new global::DripSharp.PdfCarton.PdModel.PDPageContentStream(document__452_25, page,
            global::DripSharp.PdfCarton.PdModel.PDPageContentStream.AppendMode.Append, false);
          global::System.Exception __dripsharpPrimary_537_38_0 = null!;
          try {
            contentStream.DrawImage(ximage2, (float)(150), (float)(300),
              (float)(ximage2.GetWidth()), (float)(ximage2.GetHeight()));
            contentStream.DrawImage(ximage, (float)(150), (float)(300), (float)(ximage.GetWidth()),
              (float)(ximage.GetHeight()));
          } catch (global::System.Exception __dripsharpCaught_537_38_0) {
            __dripsharpPrimary_537_38_0 = __dripsharpCaught_537_38_0;
            throw;
          } finally {
            global::DripSharp.Runtime.JavaCompat.CloseResource(contentStream,
              __dripsharpPrimary_537_38_0);
          }
        }
        pdfFile
          = global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.PdModel.Graphics.Image.LosslessFactoryTest.TESTRESULTSDIR,
          global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", pdfFilename));
        global::DripSharp.Runtime.JavaFileBridge.Call(document__452_25, "Save",
          new global::System.Type[] { typeof(global::System.IO.FileInfo) },
          new object[] { (global::DripSharp.Runtime.JavaFile)pdfFile });
      } catch (global::System.Exception __dripsharpCaught_452_25_0) {
        __dripsharpPrimary_452_25_0 = __dripsharpCaught_452_25_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(document__452_25,
          __dripsharpPrimary_452_25_0);
      }
    } {
      global::DripSharp.PdfCarton.PdModel.PDDocument document__545_25
        = global::DripSharp.Runtime.JavaFileBridge.Call<global::DripSharp.PdfCarton.PdModel.PDDocument>(typeof(global::DripSharp.PdfCarton.Loader),
        "LoadPDF", new global::System.Type[] { typeof(global::System.IO.FileInfo), typeof(string) },
        new object[] { (global::DripSharp.Runtime.JavaFile)pdfFile, (string)((string)default!) });
      global::System.Exception __dripsharpPrimary_545_25_0 = null!;
      try {
        new global::DripSharp.PdfCarton.Rendering.PDFRenderer(document__545_25).RenderImage(0);
      } catch (global::System.Exception __dripsharpCaught_545_25_0) {
        __dripsharpPrimary_545_25_0 = __dripsharpCaught_545_25_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(document__545_25,
          __dripsharpPrimary_545_25_0);
      }
    }
  }

  internal virtual void testCreateLosslessFromImageCMYK() {
    global::DripSharp.PdfCarton.PdModel.PDDocument document
      = new global::DripSharp.PdfCarton.PdModel.PDDocument();
    global::DripSharp.PdfCarton.Drawing.Bitmap image
      = global::DripSharp.PdfCarton.Tests.Support.ReadImage(global::DripSharp.PdfCarton.Tests.Support.ResourceUri(((object)(this)).GetType(),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "png.png")));
    global::DripSharp.PdfCarton.Drawing.ColorSpace targetCS; {
      global::System.IO.Stream @is
        = global::DripSharp.PdfCarton.Tests.Support.ResourceStream(((object)(this)).GetType(),
        global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
        "/org/apache/pdfbox/resources/icc/ISOcoated_v2_300_bas.icc"));
      global::System.Exception __dripsharpPrimary_561_26_0 = null!;
      try {
        targetCS
          = new global::DripSharp.PdfCarton.Drawing.IccColorSpace(global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetIccProfile(@is));
      } catch (global::System.Exception __dripsharpCaught_561_26_0) {
        __dripsharpPrimary_561_26_0 = __dripsharpCaught_561_26_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(@is, __dripsharpPrimary_561_26_0);
      }
    }
    global::DripSharp.PdfCarton.Drawing.ColorConvertOp op
      = new global::DripSharp.PdfCarton.Drawing.ColorConvertOp(global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetColorModel(image).ColorSpace,
      targetCS);
    global::DripSharp.PdfCarton.Drawing.Bitmap imageCMYK = op.Filter(image,
      (global::DripSharp.PdfCarton.Drawing.Bitmap)default!);
    global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDImageXObject ximage
      = global::DripSharp.PdfCarton.PdModel.Graphics.Image.LosslessFactory.CreateFromImage(document,
      imageCMYK);
    global::DripSharp.PdfCarton.PdModel.Graphics.Image.ValidateXImage.Validate(ximage, 8,
      global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageWidth(imageCMYK),
      global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageHeight(imageCMYK),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "png"),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "ICCBased"));
    global::DripSharp.PdfCarton.PdModel.Graphics.Image.ValidateXImage.doWritePDF(document, ximage,
      global::DripSharp.PdfCarton.PdModel.Graphics.Image.LosslessFactoryTest.TESTRESULTSDIR,
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "cmyk.pdf"));
  }

  internal virtual void testCreateLosslessFrom16Bit() {
    global::DripSharp.PdfCarton.PdModel.PDDocument document
      = new global::DripSharp.PdfCarton.PdModel.PDDocument();
    global::DripSharp.PdfCarton.Drawing.Bitmap image
      = global::DripSharp.PdfCarton.Tests.Support.ReadImage(global::DripSharp.PdfCarton.Tests.Support.ResourceUri(((object)(this)).GetType(),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "png.png")));
    global::DripSharp.PdfCarton.Drawing.ColorSpace targetCS
      = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetColorSpace(global::DripSharp.PdfCarton.Drawing.ColorSpace.CS_sRGB);
    int dataBufferType = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.DATA_BUFFER_TYPE_USHORT;
    global::DripSharp.PdfCarton.Drawing.ColorModel colorModel
      = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.ComponentColorModel(targetCS, false, false,
      global::DripSharp.PdfCarton.Drawing.Transparency.OPAQUE, dataBufferType);
    global::DripSharp.PdfCarton.Drawing.Raster targetRaster
      = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.CreateInterleavedRaster(dataBufferType,
      global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageWidth(image),
      global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageHeight(image),
      targetCS.NumberOfComponents, new global::DripSharp.PdfCarton.Drawing.PixelPoint(0, 0));
    global::DripSharp.PdfCarton.Drawing.Bitmap img16Bit
      = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.CreateImage(colorModel, targetRaster, false,
      new global::DripSharp.Runtime.JavaHashtable<object, object>());
    global::DripSharp.PdfCarton.Drawing.ColorConvertOp op
      = new global::DripSharp.PdfCarton.Drawing.ColorConvertOp(global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetColorModel(image).ColorSpace,
      targetCS);
    op.Filter(image, img16Bit);
    global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDImageXObject ximage
      = global::DripSharp.PdfCarton.PdModel.Graphics.Image.LosslessFactory.CreateFromImage(document,
      img16Bit);
    global::DripSharp.PdfCarton.PdModel.Graphics.Image.ValidateXImage.Validate(ximage, 16,
      global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageWidth(img16Bit),
      global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageHeight(img16Bit),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "png"),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      global::DripSharp.PdfCarton.PdModel.Graphics.Color.PDDeviceRGB.Instance.GetName()));
    global::DripSharp.PdfCarton.PdModel.Graphics.Image.ValidateXImage.CheckIdent(image,
      ximage.GetImage());
    global::DripSharp.PdfCarton.PdModel.Graphics.Image.ValidateXImage.doWritePDF(document, ximage,
      global::DripSharp.PdfCarton.PdModel.Graphics.Image.LosslessFactoryTest.TESTRESULTSDIR,
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "misc-16bit.pdf"));
  }

  internal virtual void testCreateLosslessFromImageINT_BGR() { {
      global::DripSharp.PdfCarton.PdModel.PDDocument document
        = new global::DripSharp.PdfCarton.PdModel.PDDocument();
      global::System.Exception __dripsharpPrimary_603_25_0 = null!;
      try {
        global::DripSharp.PdfCarton.Drawing.Bitmap image
          = global::DripSharp.PdfCarton.Tests.Support.ReadImage(global::DripSharp.PdfCarton.Tests.Support.ResourceUri(((object)(this)).GetType(),
          global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "png.png")));
        global::DripSharp.PdfCarton.Drawing.Bitmap imgBgr
          = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.CreateBitmap(global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageWidth(image),
          global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageHeight(image),
          global::DripSharp.PdfCarton.Drawing.DrawingHelpers.TYPE_INT_BGR);
        global::DripSharp.PdfCarton.Drawing.Graphics2D graphics
          = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.CreateGraphics(imgBgr);
        graphics.DrawImage(image, 0, 0, (object)default!);
        global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDImageXObject ximage
          = global::DripSharp.PdfCarton.PdModel.Graphics.Image.LosslessFactory.CreateFromImage(document,
          imgBgr);
        global::DripSharp.PdfCarton.PdModel.Graphics.Image.ValidateXImage.Validate(ximage, 8,
          global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageWidth(imgBgr),
          global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageHeight(imgBgr),
          global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "png"),
          global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
          global::DripSharp.PdfCarton.PdModel.Graphics.Color.PDDeviceRGB.Instance.GetName()));
        global::DripSharp.PdfCarton.PdModel.Graphics.Image.ValidateXImage.CheckIdent(image,
          ximage.GetImage());
      } catch (global::System.Exception __dripsharpCaught_603_25_0) {
        __dripsharpPrimary_603_25_0 = __dripsharpCaught_603_25_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(document, __dripsharpPrimary_603_25_0);
      }
    }
  }

  internal virtual void testCreateLosslessFromImageINT_RGB() { {
      global::DripSharp.PdfCarton.PdModel.PDDocument document
        = new global::DripSharp.PdfCarton.PdModel.PDDocument();
      global::System.Exception __dripsharpPrimary_620_25_0 = null!;
      try {
        global::DripSharp.PdfCarton.Drawing.Bitmap image
          = global::DripSharp.PdfCarton.Tests.Support.ReadImage(global::DripSharp.PdfCarton.Tests.Support.ResourceUri(((object)(this)).GetType(),
          global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "png.png")));
        global::DripSharp.PdfCarton.Drawing.Bitmap imgRgb
          = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.CreateBitmap(global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageWidth(image),
          global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageHeight(image),
          global::DripSharp.PdfCarton.Drawing.DrawingHelpers.TYPE_INT_RGB);
        global::DripSharp.PdfCarton.Drawing.Graphics2D graphics
          = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.CreateGraphics(imgRgb);
        graphics.DrawImage(image, 0, 0, (object)default!);
        global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDImageXObject ximage
          = global::DripSharp.PdfCarton.PdModel.Graphics.Image.LosslessFactory.CreateFromImage(document,
          imgRgb);
        global::DripSharp.PdfCarton.PdModel.Graphics.Image.ValidateXImage.Validate(ximage, 8,
          global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageWidth(imgRgb),
          global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageHeight(imgRgb),
          global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "png"),
          global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
          global::DripSharp.PdfCarton.PdModel.Graphics.Color.PDDeviceRGB.Instance.GetName()));
        global::DripSharp.PdfCarton.PdModel.Graphics.Image.ValidateXImage.CheckIdent(image,
          ximage.GetImage());
      } catch (global::System.Exception __dripsharpCaught_620_25_0) {
        __dripsharpPrimary_620_25_0 = __dripsharpCaught_620_25_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(document, __dripsharpPrimary_620_25_0);
      }
    }
  }

  internal virtual void testCreateLosslessFromImageBYTE_3BGR() { {
      global::DripSharp.PdfCarton.PdModel.PDDocument document
        = new global::DripSharp.PdfCarton.PdModel.PDDocument();
      global::System.Exception __dripsharpPrimary_637_25_0 = null!;
      try {
        global::DripSharp.PdfCarton.Drawing.Bitmap image
          = global::DripSharp.PdfCarton.Tests.Support.ReadImage(global::DripSharp.PdfCarton.Tests.Support.ResourceUri(((object)(this)).GetType(),
          global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "png.png")));
        global::DripSharp.PdfCarton.Drawing.Bitmap imgRgb
          = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.CreateBitmap(global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageWidth(image),
          global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageHeight(image),
          global::DripSharp.PdfCarton.Drawing.DrawingHelpers.TYPE_3BYTE_BGR);
        global::DripSharp.PdfCarton.Drawing.Graphics2D graphics
          = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.CreateGraphics(imgRgb);
        graphics.DrawImage(image, 0, 0, (object)default!);
        global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDImageXObject ximage
          = global::DripSharp.PdfCarton.PdModel.Graphics.Image.LosslessFactory.CreateFromImage(document,
          imgRgb);
        global::DripSharp.PdfCarton.PdModel.Graphics.Image.ValidateXImage.Validate(ximage, 8,
          global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageWidth(imgRgb),
          global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageHeight(imgRgb),
          global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "png"),
          global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
          global::DripSharp.PdfCarton.PdModel.Graphics.Color.PDDeviceRGB.Instance.GetName()));
        global::DripSharp.PdfCarton.PdModel.Graphics.Image.ValidateXImage.CheckIdent(image,
          ximage.GetImage());
      } catch (global::System.Exception __dripsharpCaught_637_25_0) {
        __dripsharpPrimary_637_25_0 = __dripsharpCaught_637_25_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(document, __dripsharpPrimary_637_25_0);
      }
    }
  }

  internal virtual void testCreateLosslessFrom16BitPNG() {
    global::DripSharp.PdfCarton.PdModel.PDDocument document
      = new global::DripSharp.PdfCarton.PdModel.PDDocument();
    global::DripSharp.PdfCarton.Drawing.Bitmap image
      = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.ReadImage(global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "target/imgs"), global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "PDFBOX-4184-16bit.png")));
    global::DripSharp.Testing.JavaAssertions.Equal(64,
      global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetColorModel(image).PixelSize, null);
    global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.PdfCarton.Drawing.Transparency.TRANSLUCENT,
      global::DripSharp.PdfCarton.Tests.Support.ColorModelTransparency(global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetColorModel(image)),
      null);
    global::DripSharp.Testing.JavaAssertions.Equal(4,
      global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetRaster(image).NumberOfBands, null);
    global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.PdfCarton.Drawing.DrawingHelpers.DATA_BUFFER_TYPE_USHORT,
      global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetRaster(image).GetDataBuffer().DataType,
      null);
    global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDImageXObject ximage
      = global::DripSharp.PdfCarton.PdModel.Graphics.Image.LosslessFactory.CreateFromImage(document,
      image);
    int w = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageWidth(image);
    int h = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageHeight(image);
    global::DripSharp.PdfCarton.PdModel.Graphics.Image.ValidateXImage.Validate(ximage, 16, w, h,
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "png"),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      global::DripSharp.PdfCarton.PdModel.Graphics.Color.PDDeviceRGB.Instance.GetName()));
    global::DripSharp.PdfCarton.PdModel.Graphics.Image.ValidateXImage.CheckIdent(image,
      ximage.GetImage());
    this.checkIdentRGB(image, ximage.GetOpaqueImage((global::SkiaSharp.SKRectI)default!, 1));
    global::DripSharp.PdfCarton.PdModel.Graphics.Image.LosslessFactoryTest.checkIdentRaw(image,
      ximage);
    global::DripSharp.Testing.JavaAssertions.NotNull(ximage.GetSoftMask(), null);
    global::DripSharp.PdfCarton.PdModel.Graphics.Image.ValidateXImage.Validate(ximage.GetSoftMask(),
      16, w, h, global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "png"),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      global::DripSharp.PdfCarton.PdModel.Graphics.Color.PDDeviceGray.Instance.GetName()));
    global::DripSharp.Testing.JavaAssertions.Equal(35,
      global::DripSharp.PdfCarton.PdModel.Graphics.Image.ValidateXImage.ColorCount(ximage.GetSoftMask().GetImage()),
      null);
    global::DripSharp.PdfCarton.PdModel.Graphics.Image.ValidateXImage.doWritePDF(document, ximage,
      global::DripSharp.PdfCarton.PdModel.Graphics.Image.LosslessFactoryTest.TESTRESULTSDIR,
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "png16bit.pdf"));
  }

  [Xunit.Fact]
  public void __Upstream_3932773588_65c5cd0397443493() {
    if (!__UpstreamBeforeAll)
    throw new global::System.InvalidOperationException("Upstream @BeforeAll initialization failed.");
    try {
      this.testCreateLosslessFrom16Bit();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_3140139189_48e483f893889969() {
    if (!__UpstreamBeforeAll)
    throw new global::System.InvalidOperationException("Upstream @BeforeAll initialization failed.");
    try {
      this.testCreateLosslessFrom16BitPNG();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_3754448596_d5c45c022190d4fb() {
    if (!__UpstreamBeforeAll)
    throw new global::System.InvalidOperationException("Upstream @BeforeAll initialization failed.");
    try {
      this.testCreateLosslessFromGovdocs032163();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_0294780054_e146743b4ad828cb() {
    if (!__UpstreamBeforeAll)
    throw new global::System.InvalidOperationException("Upstream @BeforeAll initialization failed.");
    try {
      this.testCreateLosslessFromImage4BYTE_ABGR();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_2354612097_0226ad34b297f38b() {
    if (!__UpstreamBeforeAll)
    throw new global::System.InvalidOperationException("Upstream @BeforeAll initialization failed.");
    try {
      this.testCreateLosslessFromImageBITMASK4BYTE_ABGR();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_0739617481_55d0337256a064a0() {
    if (!__UpstreamBeforeAll)
    throw new global::System.InvalidOperationException("Upstream @BeforeAll initialization failed.");
    try {
      this.testCreateLosslessFromImageBITMASK_INT_ARGB();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_2048332522_206d9bbc2da664a8() {
    if (!__UpstreamBeforeAll)
    throw new global::System.InvalidOperationException("Upstream @BeforeAll initialization failed.");
    try {
      this.testCreateLosslessFromImageBYTE_3BGR();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_1167432419_bf96615ecbf96cf2() {
    if (!__UpstreamBeforeAll)
    throw new global::System.InvalidOperationException("Upstream @BeforeAll initialization failed.");
    try {
      this.testCreateLosslessFromImageCMYK();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_2526354851_bc028f31cae2beb3() {
    if (!__UpstreamBeforeAll)
    throw new global::System.InvalidOperationException("Upstream @BeforeAll initialization failed.");
    try {
      this.testCreateLosslessFromImageINT_ARGB();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_3683726582_4e98f32e797506c1() {
    if (!__UpstreamBeforeAll)
    throw new global::System.InvalidOperationException("Upstream @BeforeAll initialization failed.");
    try {
      this.testCreateLosslessFromImageINT_BGR();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_3683741942_60caf46929579bac() {
    if (!__UpstreamBeforeAll)
    throw new global::System.InvalidOperationException("Upstream @BeforeAll initialization failed.");
    try {
      this.testCreateLosslessFromImageINT_RGB();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_0176220646_f9a944b75716b20a() {
    if (!__UpstreamBeforeAll)
    throw new global::System.InvalidOperationException("Upstream @BeforeAll initialization failed.");
    try {
      this.testCreateLosslessFromImageRGB();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_3067442450_3c58a0708254834d() {
    if (!__UpstreamBeforeAll)
    throw new global::System.InvalidOperationException("Upstream @BeforeAll initialization failed.");
    try {
      this.testCreateLosslessFromImageUSHORT_555_RGB();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_0281058538_a9f175f491264ad9() {
    if (!__UpstreamBeforeAll)
    throw new global::System.InvalidOperationException("Upstream @BeforeAll initialization failed.");
    try {
      this.testCreateLosslessFromTransparent1BitGIF();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_2471448198_2b52e34291b5d239() {
    if (!__UpstreamBeforeAll)
    throw new global::System.InvalidOperationException("Upstream @BeforeAll initialization failed.");
    try {
      this.testCreateLosslessFromTransparentGIF();
    } finally {
    }
  }

  private static readonly bool __UpstreamBeforeAll;

  private static bool __RunUpstreamBeforeAll() {
    setUp();
    return true;
  }

  static LosslessFactoryTest() {
    TESTRESULTSDIR
      = global::DripSharp.PdfCarton.Tests.Support.TestFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "target/test-output/graphics"));
    __UpstreamBeforeAll = __RunUpstreamBeforeAll();
  }
}
