// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
namespace DripSharp.PdfCarton.PdModel.Graphics.Image;

public class JPEGFactoryTest {
  private static readonly global::DripSharp.Runtime.JavaFile TESTRESULTSDIR;

  internal static void setUp() {
    global::DripSharp.PdfCarton.Tests.Support.Mkdirs(global::DripSharp.PdfCarton.PdModel.Graphics.Image.JPEGFactoryTest.TESTRESULTSDIR);
  }

  internal virtual void testCreateFromStream() { {
      global::DripSharp.PdfCarton.PdModel.PDDocument document
        = new global::DripSharp.PdfCarton.PdModel.PDDocument();
      global::System.Exception __dripsharpPrimary_77_25_0 = null!;
      try {
        global::System.IO.Stream is1
          = global::DripSharp.PdfCarton.Tests.Support.ResourceStream(typeof(global::DripSharp.PdfCarton.PdModel.Graphics.Image.JPEGFactoryTest),
          global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "jpeg.jpg"));
        global::System.Exception __dripsharpPrimary_78_26_0 = null!;
        try {
          global::System.IO.Stream is2
            = global::DripSharp.PdfCarton.Tests.Support.ResourceStream(typeof(global::DripSharp.PdfCarton.PdModel.Graphics.Image.JPEGFactoryTest),
            global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "jpeg.jpg"));
          global::System.Exception __dripsharpPrimary_79_26_0 = null!;
          try {
            global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDImageXObject ximage
              = global::DripSharp.PdfCarton.PdModel.Graphics.Image.JPEGFactory.CreateFromStream(document,
              is1);
            global::DripSharp.PdfCarton.PdModel.Graphics.Image.ValidateXImage.Validate(ximage, 8,
              344, 287, global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "jpg"),
              global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
              global::DripSharp.PdfCarton.PdModel.Graphics.Color.PDDeviceRGB.Instance.GetName()));
            global::DripSharp.PdfCarton.PdModel.Graphics.Image.ValidateXImage.doWritePDF(document,
              ximage,
              global::DripSharp.PdfCarton.PdModel.Graphics.Image.JPEGFactoryTest.TESTRESULTSDIR,
              global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "jpegrgbstream.pdf"));
            this.checkJpegStream(global::DripSharp.PdfCarton.PdModel.Graphics.Image.JPEGFactoryTest.TESTRESULTSDIR,
              global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "jpegrgbstream.pdf"),
              is2);
          } catch (global::System.Exception __dripsharpCaught_79_26_0) {
            __dripsharpPrimary_79_26_0 = __dripsharpCaught_79_26_0;
            throw;
          } finally {
            global::DripSharp.Runtime.JavaCompat.CloseResource(is2, __dripsharpPrimary_79_26_0);
          }
        } catch (global::System.Exception __dripsharpCaught_78_26_0) {
          __dripsharpPrimary_78_26_0 = __dripsharpCaught_78_26_0;
          throw;
        } finally {
          global::DripSharp.Runtime.JavaCompat.CloseResource(is1, __dripsharpPrimary_78_26_0);
        }
      } catch (global::System.Exception __dripsharpCaught_77_25_0) {
        __dripsharpPrimary_77_25_0 = __dripsharpCaught_77_25_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(document, __dripsharpPrimary_77_25_0);
      }
    }
  }

  internal virtual void testCreateFromStreamCMYK() { {
      global::System.IO.Stream is1
        = global::DripSharp.PdfCarton.Tests.Support.ResourceStream(typeof(global::DripSharp.PdfCarton.PdModel.Graphics.Image.JPEGFactoryTest),
        global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "jpegcmyk.jpg"));
      global::System.Exception __dripsharpPrimary_96_26_0 = null!;
      try {
        global::System.IO.Stream is2
          = global::DripSharp.PdfCarton.Tests.Support.ResourceStream(typeof(global::DripSharp.PdfCarton.PdModel.Graphics.Image.JPEGFactoryTest),
          global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "jpegcmyk.jpg"));
        global::System.Exception __dripsharpPrimary_97_26_0 = null!;
        try {
          global::DripSharp.PdfCarton.PdModel.PDDocument document
            = new global::DripSharp.PdfCarton.PdModel.PDDocument();
          global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDImageXObject ximage
            = global::DripSharp.PdfCarton.PdModel.Graphics.Image.JPEGFactory.CreateFromStream(document,
            is1);
          global::DripSharp.PdfCarton.PdModel.Graphics.Image.ValidateXImage.Validate(ximage, 8, 343,
            287, global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "jpg"),
            global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
            global::DripSharp.PdfCarton.PdModel.Graphics.Color.PDDeviceCMYK.Instance.GetName()));
          global::DripSharp.PdfCarton.PdModel.Graphics.Image.ValidateXImage.doWritePDF(document,
            ximage,
            global::DripSharp.PdfCarton.PdModel.Graphics.Image.JPEGFactoryTest.TESTRESULTSDIR,
            global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "jpegcmykstream.pdf"));
          this.checkJpegStream(global::DripSharp.PdfCarton.PdModel.Graphics.Image.JPEGFactoryTest.TESTRESULTSDIR,
            global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "jpegcmykstream.pdf"),
            is2);
        } catch (global::System.Exception __dripsharpCaught_97_26_0) {
          __dripsharpPrimary_97_26_0 = __dripsharpCaught_97_26_0;
          throw;
        } finally {
          global::DripSharp.Runtime.JavaCompat.CloseResource(is2, __dripsharpPrimary_97_26_0);
        }
      } catch (global::System.Exception __dripsharpCaught_96_26_0) {
        __dripsharpPrimary_96_26_0 = __dripsharpCaught_96_26_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(is1, __dripsharpPrimary_96_26_0);
      }
    }
  }

  internal virtual void testCreateFromStream256() { {
      global::System.IO.Stream is1
        = global::DripSharp.PdfCarton.Tests.Support.ResourceStream(typeof(global::DripSharp.PdfCarton.PdModel.Graphics.Image.JPEGFactoryTest),
        global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "jpeg256.jpg"));
      global::System.Exception __dripsharpPrimary_115_26_0 = null!;
      try {
        global::System.IO.Stream is2
          = global::DripSharp.PdfCarton.Tests.Support.ResourceStream(typeof(global::DripSharp.PdfCarton.PdModel.Graphics.Image.JPEGFactoryTest),
          global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "jpeg256.jpg"));
        global::System.Exception __dripsharpPrimary_116_26_0 = null!;
        try {
          global::DripSharp.PdfCarton.PdModel.PDDocument document
            = new global::DripSharp.PdfCarton.PdModel.PDDocument();
          global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDImageXObject ximage
            = global::DripSharp.PdfCarton.PdModel.Graphics.Image.JPEGFactory.CreateFromStream(document,
            is1);
          global::DripSharp.PdfCarton.PdModel.Graphics.Image.ValidateXImage.Validate(ximage, 8, 344,
            287, global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "jpg"),
            global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
            global::DripSharp.PdfCarton.PdModel.Graphics.Color.PDDeviceGray.Instance.GetName()));
          global::DripSharp.PdfCarton.PdModel.Graphics.Image.ValidateXImage.doWritePDF(document,
            ximage,
            global::DripSharp.PdfCarton.PdModel.Graphics.Image.JPEGFactoryTest.TESTRESULTSDIR,
            global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "jpeg256stream.pdf"));
          this.checkJpegStream(global::DripSharp.PdfCarton.PdModel.Graphics.Image.JPEGFactoryTest.TESTRESULTSDIR,
            global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "jpeg256stream.pdf"), is2);
        } catch (global::System.Exception __dripsharpCaught_116_26_0) {
          __dripsharpPrimary_116_26_0 = __dripsharpCaught_116_26_0;
          throw;
        } finally {
          global::DripSharp.Runtime.JavaCompat.CloseResource(is2, __dripsharpPrimary_116_26_0);
        }
      } catch (global::System.Exception __dripsharpCaught_115_26_0) {
        __dripsharpPrimary_115_26_0 = __dripsharpCaught_115_26_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(is1, __dripsharpPrimary_115_26_0);
      }
    }
  }

  internal virtual void testCreateFromImageRGB() { {
      global::System.IO.Stream @is
        = global::DripSharp.PdfCarton.Tests.Support.ResourceStream(typeof(global::DripSharp.PdfCarton.PdModel.Graphics.Image.JPEGFactoryTest),
        global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "jpeg.jpg"));
      global::System.Exception __dripsharpPrimary_134_26_0 = null!;
      try {
        global::DripSharp.PdfCarton.PdModel.PDDocument document
          = new global::DripSharp.PdfCarton.PdModel.PDDocument();
        global::DripSharp.PdfCarton.Drawing.Bitmap image
          = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.ReadImage(@is);
        global::DripSharp.Testing.JavaAssertions.Equal(3,
          global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetColorModel(image).NumberOfComponents,
          null);
        global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDImageXObject ximage
          = global::DripSharp.PdfCarton.PdModel.Graphics.Image.JPEGFactory.CreateFromImage(document,
          image);
        global::DripSharp.PdfCarton.PdModel.Graphics.Image.ValidateXImage.Validate(ximage, 8, 344,
          287, global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "jpg"),
          global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
          global::DripSharp.PdfCarton.PdModel.Graphics.Color.PDDeviceRGB.Instance.GetName()));
        global::DripSharp.PdfCarton.PdModel.Graphics.Image.ValidateXImage.doWritePDF(document,
          ximage, global::DripSharp.PdfCarton.PdModel.Graphics.Image.JPEGFactoryTest.TESTRESULTSDIR,
          global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "jpegrgb.pdf"));
      } catch (global::System.Exception __dripsharpCaught_134_26_0) {
        __dripsharpPrimary_134_26_0 = __dripsharpCaught_134_26_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(@is, __dripsharpPrimary_134_26_0);
      }
    }
  }

  internal virtual void testCreateFromImage256() { {
      global::System.IO.Stream @is
        = global::DripSharp.PdfCarton.Tests.Support.ResourceStream(typeof(global::DripSharp.PdfCarton.PdModel.Graphics.Image.JPEGFactoryTest),
        global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "jpeg256.jpg"));
      global::System.Exception __dripsharpPrimary_153_26_0 = null!;
      try {
        global::DripSharp.PdfCarton.PdModel.PDDocument document
          = new global::DripSharp.PdfCarton.PdModel.PDDocument();
        global::DripSharp.PdfCarton.Drawing.Bitmap image
          = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.ReadImage(@is);
        global::DripSharp.Testing.JavaAssertions.Equal(1,
          global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetColorModel(image).NumberOfComponents,
          null);
        global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDImageXObject ximage
          = global::DripSharp.PdfCarton.PdModel.Graphics.Image.JPEGFactory.CreateFromImage(document,
          image);
        global::DripSharp.PdfCarton.PdModel.Graphics.Image.ValidateXImage.Validate(ximage, 8, 344,
          287, global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "jpg"),
          global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
          global::DripSharp.PdfCarton.PdModel.Graphics.Color.PDDeviceGray.Instance.GetName()));
        global::DripSharp.PdfCarton.PdModel.Graphics.Image.ValidateXImage.doWritePDF(document,
          ximage, global::DripSharp.PdfCarton.PdModel.Graphics.Image.JPEGFactoryTest.TESTRESULTSDIR,
          global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "jpeg256.pdf"));
      } catch (global::System.Exception __dripsharpCaught_153_26_0) {
        __dripsharpPrimary_153_26_0 = __dripsharpCaught_153_26_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(@is, __dripsharpPrimary_153_26_0);
      }
    }
  }

  internal virtual void testCreateFromImageINT_ARGB() {
    if ((global::DripSharp.Runtime.JavaCompat.Equals(global::DripSharp.Runtime.JavaCompat.GetProperty(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "java.runtime.name")), "OpenJDK Runtime Environment")
      && ((global::DripSharp.Runtime.JavaCompat.Equals(global::DripSharp.Runtime.JavaCompat.GetProperty(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "java.specification.version")), "1.6")
      || global::DripSharp.Runtime.JavaCompat.Equals(global::DripSharp.Runtime.JavaCompat.GetProperty(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "java.specification.version")), "1.7"))
      || global::DripSharp.Runtime.JavaCompat.Equals(global::DripSharp.Runtime.JavaCompat.GetProperty(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "java.specification.version")), "1.8")))) {
      return;
    } {
      global::System.IO.Stream @is
        = global::DripSharp.PdfCarton.Tests.Support.ResourceStream(typeof(global::DripSharp.PdfCarton.PdModel.Graphics.Image.JPEGFactoryTest),
        global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "jpeg.jpg"));
      global::System.Exception __dripsharpPrimary_181_26_0 = null!;
      try {
        global::DripSharp.PdfCarton.PdModel.PDDocument document
          = new global::DripSharp.PdfCarton.PdModel.PDDocument();
        global::DripSharp.PdfCarton.Drawing.Bitmap image
          = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.ReadImage(@is);
        int width = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageWidth(image);
        int height = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageHeight(image);
        global::DripSharp.PdfCarton.Drawing.Bitmap argbImage
          = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.CreateBitmap(width, height,
          global::DripSharp.PdfCarton.Drawing.DrawingHelpers.TYPE_INT_ARGB);
        global::DripSharp.PdfCarton.Drawing.Graphics2D ag
          = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.CreateGraphics(argbImage);
        ag.DrawImage(image, 0, 0, (object)default!);
        ag.Dispose();
        for (int x = 0;
          (x < global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageWidth(argbImage)); ++x) {
          for (int y = 0;
            (y < global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageHeight(argbImage)); ++y) {
            global::DripSharp.PdfCarton.Drawing.DrawingHelpers.SetRgb(argbImage, x, y,
              ((global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetRgb(argbImage, x,
              y) & 16777215) | (unchecked((global::DripSharp.Runtime.JavaCompat.IntegralDivide(y,
              10) * 10)) << unchecked((int)(24)))));
          }
        }
        global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDImageXObject ximage
          = global::DripSharp.PdfCarton.PdModel.Graphics.Image.JPEGFactory.CreateFromImage(document,
          argbImage);
        global::DripSharp.PdfCarton.PdModel.Graphics.Image.ValidateXImage.Validate(ximage, 8, width,
          height, global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "jpg"),
          global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
          global::DripSharp.PdfCarton.PdModel.Graphics.Color.PDDeviceRGB.Instance.GetName()));
        global::DripSharp.Testing.JavaAssertions.NotNull(ximage.GetSoftMask(), null);
        global::DripSharp.PdfCarton.PdModel.Graphics.Image.ValidateXImage.Validate(ximage.GetSoftMask(),
          8, width, height, global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "jpg"),
          global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
          global::DripSharp.PdfCarton.PdModel.Graphics.Color.PDDeviceGray.Instance.GetName()));
        global::DripSharp.Testing.JavaAssertions.True((global::DripSharp.PdfCarton.PdModel.Graphics.Image.ValidateXImage.ColorCount(ximage.GetSoftMask().GetImage()) > global::DripSharp.Runtime.JavaCompat.IntegralDivide(global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageHeight(image),
          10)), null);
        global::DripSharp.PdfCarton.PdModel.Graphics.Image.ValidateXImage.doWritePDF(document,
          ximage, global::DripSharp.PdfCarton.PdModel.Graphics.Image.JPEGFactoryTest.TESTRESULTSDIR,
          global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "jpeg-intargb.pdf"));
      } catch (global::System.Exception __dripsharpCaught_181_26_0) {
        __dripsharpPrimary_181_26_0 = __dripsharpCaught_181_26_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(@is, __dripsharpPrimary_181_26_0);
      }
    }
  }

  internal virtual void testCreateFromImage4BYTE_ABGR() {
    if ((global::DripSharp.Runtime.JavaCompat.Equals(global::DripSharp.Runtime.JavaCompat.GetProperty(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "java.runtime.name")), "OpenJDK Runtime Environment")
      && ((global::DripSharp.Runtime.JavaCompat.Equals(global::DripSharp.Runtime.JavaCompat.GetProperty(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "java.specification.version")), "1.6")
      || global::DripSharp.Runtime.JavaCompat.Equals(global::DripSharp.Runtime.JavaCompat.GetProperty(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "java.specification.version")), "1.7"))
      || global::DripSharp.Runtime.JavaCompat.Equals(global::DripSharp.Runtime.JavaCompat.GetProperty(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "java.specification.version")), "1.8")))) {
      return;
    } {
      global::System.IO.Stream @is
        = global::DripSharp.PdfCarton.Tests.Support.ResourceStream(typeof(global::DripSharp.PdfCarton.PdModel.Graphics.Image.JPEGFactoryTest),
        global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "jpeg.jpg"));
      global::System.Exception __dripsharpPrimary_228_26_0 = null!;
      try {
        global::DripSharp.PdfCarton.PdModel.PDDocument document
          = new global::DripSharp.PdfCarton.PdModel.PDDocument();
        global::DripSharp.PdfCarton.Drawing.Bitmap image
          = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.ReadImage(@is);
        int width = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageWidth(image);
        int height = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageHeight(image);
        global::DripSharp.PdfCarton.Drawing.Bitmap argbImage
          = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.CreateBitmap(width, height,
          global::DripSharp.PdfCarton.Drawing.DrawingHelpers.TYPE_4BYTE_ABGR);
        global::DripSharp.PdfCarton.Drawing.Graphics2D ag
          = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.CreateGraphics(argbImage);
        ag.DrawImage(image, 0, 0, (object)default!);
        ag.Dispose();
        for (int x = 0;
          (x < global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageWidth(argbImage)); ++x) {
          for (int y = 0;
            (y < global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageHeight(argbImage)); ++y) {
            global::DripSharp.PdfCarton.Drawing.DrawingHelpers.SetRgb(argbImage, x, y,
              ((global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetRgb(argbImage, x,
              y) & 16777215) | (unchecked((global::DripSharp.Runtime.JavaCompat.IntegralDivide(y,
              10) * 10)) << unchecked((int)(24)))));
          }
        }
        global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDImageXObject ximage
          = global::DripSharp.PdfCarton.PdModel.Graphics.Image.JPEGFactory.CreateFromImage(document,
          argbImage);
        global::DripSharp.PdfCarton.PdModel.Graphics.Image.ValidateXImage.Validate(ximage, 8, width,
          height, global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "jpg"),
          global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
          global::DripSharp.PdfCarton.PdModel.Graphics.Color.PDDeviceRGB.Instance.GetName()));
        global::DripSharp.Testing.JavaAssertions.NotNull(ximage.GetSoftMask(), null);
        global::DripSharp.PdfCarton.PdModel.Graphics.Image.ValidateXImage.Validate(ximage.GetSoftMask(),
          8, width, height, global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "jpg"),
          global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
          global::DripSharp.PdfCarton.PdModel.Graphics.Color.PDDeviceGray.Instance.GetName()));
        global::DripSharp.Testing.JavaAssertions.True((global::DripSharp.PdfCarton.PdModel.Graphics.Image.ValidateXImage.ColorCount(ximage.GetSoftMask().GetImage()) > global::DripSharp.Runtime.JavaCompat.IntegralDivide(global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageHeight(image),
          10)), null);
        global::DripSharp.PdfCarton.PdModel.Graphics.Image.ValidateXImage.doWritePDF(document,
          ximage, global::DripSharp.PdfCarton.PdModel.Graphics.Image.JPEGFactoryTest.TESTRESULTSDIR,
          global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "jpeg-4bargb.pdf"));
      } catch (global::System.Exception __dripsharpCaught_228_26_0) {
        __dripsharpPrimary_228_26_0 = __dripsharpCaught_228_26_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(@is, __dripsharpPrimary_228_26_0);
      }
    }
  }

  internal virtual void testCreateFromImageUSHORT_555_RGB() {
    if ((global::DripSharp.Runtime.JavaCompat.Equals(global::DripSharp.Runtime.JavaCompat.GetProperty(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "java.runtime.name")), "OpenJDK Runtime Environment")
      && ((global::DripSharp.Runtime.JavaCompat.Equals(global::DripSharp.Runtime.JavaCompat.GetProperty(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "java.specification.version")), "1.6")
      || global::DripSharp.Runtime.JavaCompat.Equals(global::DripSharp.Runtime.JavaCompat.GetProperty(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "java.specification.version")), "1.7"))
      || global::DripSharp.Runtime.JavaCompat.Equals(global::DripSharp.Runtime.JavaCompat.GetProperty(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "java.specification.version")), "1.8")))) {
      return;
    } {
      global::System.IO.Stream @is
        = global::DripSharp.PdfCarton.Tests.Support.ResourceStream(typeof(global::DripSharp.PdfCarton.PdModel.Graphics.Image.JPEGFactoryTest),
        global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "jpeg.jpg"));
      global::System.Exception __dripsharpPrimary_276_26_0 = null!;
      try {
        global::DripSharp.PdfCarton.PdModel.PDDocument document
          = new global::DripSharp.PdfCarton.PdModel.PDDocument();
        global::DripSharp.PdfCarton.Drawing.Bitmap image
          = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.ReadImage(@is);
        int width = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageWidth(image);
        int height = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageHeight(image);
        global::DripSharp.PdfCarton.Drawing.Bitmap rgbImage
          = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.CreateBitmap(width, height,
          global::DripSharp.PdfCarton.Drawing.DrawingHelpers.TYPE_INT_RGB);
        global::DripSharp.PdfCarton.Drawing.Graphics2D ag
          = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.CreateGraphics(rgbImage);
        ag.DrawImage(image, 0, 0, (object)default!);
        ag.Dispose();
        for (int x = 0; (x < global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageWidth(rgbImage));
          ++x) {
          for (int y = 0;
            (y < global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageHeight(rgbImage)); ++y) {
            global::DripSharp.PdfCarton.Drawing.DrawingHelpers.SetRgb(rgbImage, x, y,
              ((global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetRgb(rgbImage, x,
              y) & 16777215) | (unchecked((global::DripSharp.Runtime.JavaCompat.IntegralDivide(y,
              10) * 10)) << unchecked((int)(24)))));
          }
        }
        global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDImageXObject ximage
          = global::DripSharp.PdfCarton.PdModel.Graphics.Image.JPEGFactory.CreateFromImage(document,
          rgbImage);
        global::DripSharp.PdfCarton.PdModel.Graphics.Image.ValidateXImage.Validate(ximage, 8, width,
          height, global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "jpg"),
          global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
          global::DripSharp.PdfCarton.PdModel.Graphics.Color.PDDeviceRGB.Instance.GetName()));
        global::DripSharp.Testing.JavaAssertions.Null(ximage.GetSoftMask(), null);
        global::DripSharp.PdfCarton.PdModel.Graphics.Image.ValidateXImage.doWritePDF(document,
          ximage, global::DripSharp.PdfCarton.PdModel.Graphics.Image.JPEGFactoryTest.TESTRESULTSDIR,
          global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "jpeg-ushort555rgb.pdf"));
      } catch (global::System.Exception __dripsharpCaught_276_26_0) {
        __dripsharpPrimary_276_26_0 = __dripsharpCaught_276_26_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(@is, __dripsharpPrimary_276_26_0);
      }
    }
  }

  internal virtual void testPDFBox5137() {
    byte[] ba
      = global::DripSharp.Runtime.JavaCompat.ReadAllBytes(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      global::DripSharp.Runtime.JavaCompat.PathOf(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "target/imgs"), "PDFBOX-5196-lotus.jpg")));
    global::DripSharp.PdfCarton.PdModel.PDDocument document
      = new global::DripSharp.PdfCarton.PdModel.PDDocument();
    global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDImageXObject ximage
      = global::DripSharp.PdfCarton.PdModel.Graphics.Image.JPEGFactory.CreateFromByteArray(document,
      ba);
    global::DripSharp.PdfCarton.PdModel.Graphics.Image.ValidateXImage.Validate(ximage, 8, 500, 500,
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "jpg"),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      global::DripSharp.PdfCarton.PdModel.Graphics.Color.PDDeviceRGB.Instance.GetName()));
    global::DripSharp.PdfCarton.PdModel.Graphics.Image.ValidateXImage.doWritePDF(document, ximage,
      global::DripSharp.PdfCarton.PdModel.Graphics.Image.JPEGFactoryTest.TESTRESULTSDIR,
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "PDFBOX-5196-lotus.pdf"));
    this.checkJpegStream(global::DripSharp.PdfCarton.PdModel.Graphics.Image.JPEGFactoryTest.TESTRESULTSDIR,
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "PDFBOX-5196-lotus.pdf"),
      global::DripSharp.Runtime.JavaCompat.NewMemoryStream(ba));
  }

  private void checkJpegStream(global::DripSharp.Runtime.JavaFile testResultsDir, string filename,
    global::System.IO.Stream expected) { {
      global::DripSharp.PdfCarton.PdModel.PDDocument doc
        = global::DripSharp.Runtime.JavaFileBridge.Call<global::DripSharp.PdfCarton.PdModel.PDDocument>(typeof(global::DripSharp.PdfCarton.Loader),
        "LoadPDF", new global::System.Type[] { typeof(global::System.IO.FileInfo) },
        new object[] { (global::DripSharp.Runtime.JavaFile)global::DripSharp.Runtime.JavaCompat.NewJavaFile(testResultsDir,
          global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", filename)) });
      global::System.Exception __dripsharpPrimary_331_25_0 = null!;
      try {
        global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDImageXObject img
          = (global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDImageXObject)(doc.GetPage(0).GetResources().GetXObject(global::DripSharp.PdfCarton.Cos.COSName.GetPDFName(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
          "Im1")))!); {
          global::System.IO.Stream dctStream
            = img.CreateInputStream(global::DripSharp.Runtime.JavaCompat.AsList<string>(global::DripSharp.PdfCarton.Cos.COSName.DctDecode.GetName()));
          global::System.Exception __dripsharpPrimary_335_30_0 = null!;
          try {
            global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.PdfCarton.IO.IOUtils.ToByteArray(expected),
              global::DripSharp.PdfCarton.IO.IOUtils.ToByteArray(dctStream), null);
          } catch (global::System.Exception __dripsharpCaught_335_30_0) {
            __dripsharpPrimary_335_30_0 = __dripsharpCaught_335_30_0;
            throw;
          } finally {
            global::DripSharp.Runtime.JavaCompat.CloseResource(dctStream,
              __dripsharpPrimary_335_30_0);
          }
        }
      } catch (global::System.Exception __dripsharpCaught_331_25_0) {
        __dripsharpPrimary_331_25_0 = __dripsharpCaught_331_25_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(doc, __dripsharpPrimary_331_25_0);
      }
    }
  }

  [Xunit.Fact]
  public void __Upstream_3431998512_9da159e757dc9d14() {
    if (!__UpstreamBeforeAll)
    throw new global::System.InvalidOperationException("Upstream @BeforeAll initialization failed.");
    try {
      this.testCreateFromImage256();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_2423293810_3a7c00d665490343() {
    if (!__UpstreamBeforeAll)
    throw new global::System.InvalidOperationException("Upstream @BeforeAll initialization failed.");
    try {
      this.testCreateFromImage4BYTE_ABGR();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_0101756799_9921befac2c52a89() {
    if (!__UpstreamBeforeAll)
    throw new global::System.InvalidOperationException("Upstream @BeforeAll initialization failed.");
    try {
      this.testCreateFromImageINT_ARGB();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_3432029834_e4e641c2d77d76d1() {
    if (!__UpstreamBeforeAll)
    throw new global::System.InvalidOperationException("Upstream @BeforeAll initialization failed.");
    try {
      this.testCreateFromImageRGB();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_0997929454_83493c0db66d63e4() {
    if (!__UpstreamBeforeAll)
    throw new global::System.InvalidOperationException("Upstream @BeforeAll initialization failed.");
    try {
      this.testCreateFromImageUSHORT_555_RGB();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_0792920728_a63b87bc554ad620() {
    if (!__UpstreamBeforeAll)
    throw new global::System.InvalidOperationException("Upstream @BeforeAll initialization failed.");
    try {
      this.testCreateFromStream();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_3876296891_8f8a34bbc9884d48() {
    if (!__UpstreamBeforeAll)
    throw new global::System.InvalidOperationException("Upstream @BeforeAll initialization failed.");
    try {
      this.testCreateFromStream256();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_4201617300_8a7874bc4f9ea797() {
    if (!__UpstreamBeforeAll)
    throw new global::System.InvalidOperationException("Upstream @BeforeAll initialization failed.");
    try {
      this.testCreateFromStreamCMYK();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_1724604203_e62c7c3ef80b73a6() {
    if (!__UpstreamBeforeAll)
    throw new global::System.InvalidOperationException("Upstream @BeforeAll initialization failed.");
    try {
      this.testPDFBox5137();
    } finally {
    }
  }

  private static readonly bool __UpstreamBeforeAll;

  private static bool __RunUpstreamBeforeAll() {
    setUp();
    return true;
  }

  static JPEGFactoryTest() {
    TESTRESULTSDIR
      = global::DripSharp.PdfCarton.Tests.Support.TestFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "target/test-output/graphics"));
    __UpstreamBeforeAll = __RunUpstreamBeforeAll();
  }
}
