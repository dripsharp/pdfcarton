// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
namespace DripSharp.PdfCarton.PdModel.Graphics.Image;

public class ValidateXImage {
  public static void Validate(global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDImageXObject ximage,
    int bpc, int width, int height, string format, string colorSpaceName) {
    global::DripSharp.Testing.JavaAssertions.NotNull(ximage, null);
    global::DripSharp.PdfCarton.Cos.COSStream cosStream = ximage.GetCOSObject();
    global::DripSharp.Testing.JavaAssertions.NotNull(cosStream, null);
    global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.PdfCarton.Cos.COSName.Xobject,
      cosStream.GetItem(global::DripSharp.PdfCarton.Cos.COSName.Type), null);
    global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.PdfCarton.Cos.COSName.Image,
      cosStream.GetItem(global::DripSharp.PdfCarton.Cos.COSName.Subtype), null);
    global::DripSharp.Testing.JavaAssertions.True((ximage.GetCOSObject().GetLength() > 0), null);
    global::DripSharp.Testing.JavaAssertions.Equal(bpc, ximage.GetBitsPerComponent(), null);
    global::DripSharp.Testing.JavaAssertions.Equal(width, ximage.GetWidth(), null);
    global::DripSharp.Testing.JavaAssertions.Equal(height, ximage.GetHeight(), null);
    global::DripSharp.Testing.JavaAssertions.Equal(format, ximage.GetSuffix(), null);
    global::DripSharp.Testing.JavaAssertions.Equal(colorSpaceName, ximage.GetColorSpace().GetName(),
      null);
    global::DripSharp.Testing.JavaAssertions.NotNull(ximage.GetImage(), null);
    global::DripSharp.Testing.JavaAssertions.Equal(ximage.GetWidth(),
      global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageWidth(ximage.GetImage()), null);
    global::DripSharp.Testing.JavaAssertions.Equal(ximage.GetHeight(),
      global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageHeight(ximage.GetImage()), null);
    global::DripSharp.PdfCarton.Drawing.Raster rawRaster = ximage.GetRawRaster();
    global::DripSharp.Testing.JavaAssertions.NotNull(rawRaster, null);
    global::DripSharp.Testing.JavaAssertions.Equal(rawRaster.Width, ximage.GetWidth(), null);
    global::DripSharp.Testing.JavaAssertions.Equal(rawRaster.Height, ximage.GetHeight(), null);
    if (global::DripSharp.Runtime.JavaCompat.Equals(colorSpaceName, "ICCBased")) {
      global::DripSharp.PdfCarton.Drawing.Bitmap rawImage = ximage.GetRawImage();
      global::DripSharp.Testing.JavaAssertions.NotNull(rawImage, null);
      global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageWidth(rawImage),
        ximage.GetWidth(), null);
      global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageHeight(rawImage),
        ximage.GetHeight(), null);
    }
    bool canEncode = true;
    bool writeOk;
    if ((global::DripSharp.Runtime.JavaCompat.Equals("jpg", format)
      && (global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageType(ximage.GetImage())
      == global::DripSharp.PdfCarton.Drawing.DrawingHelpers.TYPE_INT_ARGB))) {
      global::DripSharp.PdfCarton.Imaging.ImageWriter writer
        = (global::DripSharp.PdfCarton.Imaging.ImageIO.GetImageWritersBySuffix(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
        format))).Next()!;
      global::DripSharp.PdfCarton.Imaging.ImageWriter originatingProvider = writer;
      canEncode = true;
    }
    if (canEncode) {
      writeOk = global::DripSharp.PdfCarton.Tests.Support.WriteImage(ximage.GetImage(),
        global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", format),
        new global::DripSharp.PdfCarton.PdModel.Graphics.Image.ValidateXImage.NullOutputStream());
      global::DripSharp.Testing.JavaAssertions.True(writeOk, null);
    }
    writeOk
      = global::DripSharp.PdfCarton.Tests.Support.WriteImage(ximage.GetOpaqueImage((global::SkiaSharp.SKRectI)default!,
      1), global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", format),
      new global::DripSharp.PdfCarton.PdModel.Graphics.Image.ValidateXImage.NullOutputStream());
    global::DripSharp.Testing.JavaAssertions.True(writeOk, null);
  }

  internal class NullOutputStream : global::DripSharp.PdfCarton.IO.OutputStream {
    internal override void Write(int b) {}
  }

  public static int ColorCount(global::DripSharp.PdfCarton.Drawing.Bitmap bim) {
    global::System.Collections.Generic.ISet<int> colors
      = new global::System.Collections.Generic.HashSet<int>();
    int w = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageWidth(bim);
    int h = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageHeight(bim);
    for (int y = 0; (y < h); y++) {
      for (int x = 0; (x < w); x++) {
        colors.Add(global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetRgb(bim, x, y));
      }
    }
    return colors.Count;
  }

  internal static void doWritePDF(global::DripSharp.PdfCarton.PdModel.PDDocument document,
    global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDImageXObject ximage,
    global::DripSharp.Runtime.JavaFile testResultsDir, string filename) {
    global::DripSharp.Runtime.JavaFile pdfFile
      = global::DripSharp.Runtime.JavaCompat.NewJavaFile(testResultsDir,
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", filename));
    global::DripSharp.PdfCarton.PdModel.PDPage page
      = new global::DripSharp.PdfCarton.PdModel.PDPage();
    document.AddPage(page); {
      global::DripSharp.PdfCarton.PdModel.PDPageContentStream contentStream
        = new global::DripSharp.PdfCarton.PdModel.PDPageContentStream(document, page,
        global::DripSharp.PdfCarton.PdModel.PDPageContentStream.AppendMode.Append, false);
      global::System.Exception __dripsharpPrimary_142_34_0 = null!;
      try {
        contentStream.DrawImage(ximage, (float)(150), (float)(300));
        contentStream.DrawImage(ximage, (float)(200), (float)(350));
      } catch (global::System.Exception __dripsharpCaught_142_34_0) {
        __dripsharpPrimary_142_34_0 = __dripsharpCaught_142_34_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(contentStream,
          __dripsharpPrimary_142_34_0);
      }
    }
    global::DripSharp.Testing.JavaAssertions.Equal(1,
      global::DripSharp.PdfCarton.PdModel.Graphics.Image.ValidateXImage.count(document.GetPage(0).GetResources().GetXObjectNames()),
      null);
    global::DripSharp.Runtime.JavaFileBridge.Call(document, "Save",
      new global::System.Type[] { typeof(global::System.IO.FileInfo) },
      new object[] { (global::DripSharp.Runtime.JavaFile)pdfFile });
    document.Dispose();
    document
      = global::DripSharp.Runtime.JavaFileBridge.Call<global::DripSharp.PdfCarton.PdModel.PDDocument>(typeof(global::DripSharp.PdfCarton.Loader),
      "LoadPDF", new global::System.Type[] { typeof(global::System.IO.FileInfo) },
      new object[] { (global::DripSharp.Runtime.JavaFile)pdfFile });
    global::DripSharp.Testing.JavaAssertions.Equal(1,
      global::DripSharp.PdfCarton.PdModel.Graphics.Image.ValidateXImage.count(document.GetPage(0).GetResources().GetXObjectNames()),
      null);
    new global::DripSharp.PdfCarton.Rendering.PDFRenderer(document).RenderImage(0);
    document.Dispose();
  }

  private static int count(global::System.Collections.Generic.IEnumerable<global::DripSharp.PdfCarton.Cos.COSName> iterable) {
    int count = 0;
    foreach (global::DripSharp.PdfCarton.Cos.COSName name in iterable) {
      count++;
    }
    return count;
  }

  public static void CheckIdent(global::DripSharp.PdfCarton.Drawing.Bitmap expectedImage,
    global::DripSharp.PdfCarton.Drawing.Bitmap actualImage) {
    string errMsg = "";
    expectedImage
      = global::DripSharp.PdfCarton.PdModel.Graphics.Image.ValidateXImage.ConvertToSRGB(expectedImage);
    actualImage
      = global::DripSharp.PdfCarton.PdModel.Graphics.Image.ValidateXImage.ConvertToSRGB(actualImage);
    int w = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageWidth(expectedImage);
    int h = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageHeight(expectedImage);
    global::DripSharp.Testing.JavaAssertions.Equal(w,
      global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageWidth(actualImage), null);
    global::DripSharp.Testing.JavaAssertions.Equal(h,
      global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageHeight(actualImage), null);
    for (int y = 0; (y < h); ++y) {
      for (int x = 0; (x < w); ++x) {
        if ((global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetRgb(expectedImage, x, y)
          != global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetRgb(actualImage, x, y))) {
          errMsg
            = global::DripSharp.Runtime.JavaCompat.JavaStringFormat(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
            "(%d,%d) expected: <%08X> but was: <%08X>; "), x, y,
            global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetRgb(expectedImage, x, y),
            global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetRgb(actualImage, x, y));
        }
        global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetRgb(expectedImage,
          x, y), global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetRgb(actualImage, x, y),
          global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", errMsg));
      }
    }
  }

  public static global::DripSharp.PdfCarton.Drawing.Bitmap ConvertToSRGB(global::DripSharp.PdfCarton.Drawing.Bitmap image) {
    if (global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetColorModel(image).ColorSpace.IsSrgb) {
      return image;
    }
    if ((global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetRaster(image).GetDataBuffer().DataType
      == global::DripSharp.PdfCarton.Drawing.DrawingHelpers.DATA_BUFFER_TYPE_USHORT)) {
      int width = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageWidth(image);
      bool hasAlpha = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetColorModel(image).HasAlpha;
      global::DripSharp.PdfCarton.Tests.JavaDirectColorModel colorModel
        = new global::DripSharp.PdfCarton.Tests.JavaDirectColorModel(global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetColorModel(image).ColorSpace,
        32, 255, 65280, 16711680, -16777216, false,
        global::DripSharp.PdfCarton.Drawing.DrawingHelpers.DATA_BUFFER_TYPE_INT);
      global::DripSharp.PdfCarton.Drawing.Raster targetRaster
        = global::DripSharp.PdfCarton.Tests.Support.CreatePackedRaster(global::DripSharp.PdfCarton.Drawing.DrawingHelpers.DATA_BUFFER_TYPE_INT,
        global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageWidth(image),
        global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageHeight(image), colorModel.GetMasks(),
        new global::DripSharp.PdfCarton.Drawing.PixelPoint(0, 0));
      global::DripSharp.PdfCarton.Drawing.Bitmap image8Bit
        = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.CreateImage(colorModel, targetRaster, false,
        new global::DripSharp.Runtime.JavaHashtable<object, object>());
      global::DripSharp.PdfCarton.Drawing.Raster sourceRaster
        = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetRaster(image);
      int numShortPixelElements = (hasAlpha ? 3 : 4);
      short[] pixelShort = new short[unchecked((numShortPixelElements * width))];
      int[] pixelInt = new int[width];
      for (int y = 0; (y < global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageHeight(image));
        y++) {
        sourceRaster.GetDataElements(0, y, width, 1, pixelShort);
        int ptrShort = 0;
        for (int x = 0; (x < width); x++) {
          int r = (pixelShort[ptrShort++] & 65535);
          int g = (pixelShort[ptrShort++] & 65535);
          int b = (pixelShort[ptrShort++] & 65535);
          if (hasAlpha) {
            ptrShort++;
          }
          int r8bit
            = global::DripSharp.PdfCarton.PdModel.Graphics.Image.ValidateXImage.convert16To8Bit(r);
          int g8bit
            = global::DripSharp.PdfCarton.PdModel.Graphics.Image.ValidateXImage.convert16To8Bit(g);
          int b8bit
            = global::DripSharp.PdfCarton.PdModel.Graphics.Image.ValidateXImage.convert16To8Bit(b);
          int v = (((r8bit | (g8bit << unchecked((int)(8)))) | (b8bit << unchecked((int)(16)))) |
            -16777216);
          pixelInt[x] = v;
        }
        global::DripSharp.PdfCarton.Tests.Support.SetDataElements(targetRaster, 0, y, width, 1,
          pixelInt);
      }
      image = image8Bit;
    }
    global::DripSharp.PdfCarton.Drawing.Bitmap destination
      = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.CreateBitmap(global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageWidth(image),
      global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageHeight(image),
      global::DripSharp.PdfCarton.Drawing.DrawingHelpers.TYPE_INT_RGB);
    global::DripSharp.PdfCarton.Drawing.ColorConvertOp op
      = new global::DripSharp.PdfCarton.Drawing.ColorConvertOp(global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetColorSpace(global::DripSharp.PdfCarton.Drawing.ColorSpace.CS_sRGB));
    return op.Filter(image, destination);
  }

  private static int convert16To8Bit(int v) {
    float output = (v / (float)65535);
    return global::DripSharp.Runtime.JavaCompat.MathRoundFloat((output * 255));
  }
}
