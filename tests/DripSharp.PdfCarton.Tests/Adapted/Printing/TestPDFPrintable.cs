// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
namespace DripSharp.PdfCarton.Printing;

public class TestPDFPrintable {
  private const int IMAGE_WIDTH = 100;

  private const int IMAGE_HEIGHT = 100;

  internal virtual void testShowPageBorderIsGrayWithoutRasterization() {
    this.testShowPageBorderIsGray(global::DripSharp.PdfCarton.Printing.PDFPrintable.RasterizeOff);
  }

  internal virtual void testShowPageBorderIsGrayWithRasterization() {
    this.testShowPageBorderIsGray(150.0F);
  }

  internal virtual void testPrinterGraphicsStateIsUnchangedAfterPrint() {
    this.assertPrinterGraphicsStateUnchanged(global::DripSharp.PdfCarton.Printing.PDFPrintable.RasterizeOff);
  }

  internal virtual void testPrinterGraphicsStateIsUnchangedAfterPrintWhenRasterizing() {
    this.assertPrinterGraphicsStateUnchanged(150.0F);
  }

  private void assertPrinterGraphicsStateUnchanged(float dpi) { {
      global::DripSharp.PdfCarton.PdModel.PDDocument doc
        = new global::DripSharp.PdfCarton.PdModel.PDDocument();
      global::System.Exception __dripsharpPrimary_102_25_0 = null!;
      try {
        doc.AddPage(new global::DripSharp.PdfCarton.PdModel.PDPage(new global::DripSharp.PdfCarton.PdModel.Common.PDRectangle((float)(global::DripSharp.PdfCarton.Printing.TestPDFPrintable.IMAGE_WIDTH),
          (float)(global::DripSharp.PdfCarton.Printing.TestPDFPrintable.IMAGE_HEIGHT))));
        global::DripSharp.PdfCarton.Printing.PDFPrintable printable
          = new global::DripSharp.PdfCarton.Printing.PDFPrintable(doc,
          global::DripSharp.PdfCarton.Printing.Scaling.ActualSize, true, dpi);
        global::DripSharp.PdfCarton.Drawing.Bitmap output
          = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.CreateBitmap(global::DripSharp.PdfCarton.Printing.TestPDFPrintable.IMAGE_WIDTH,
          global::DripSharp.PdfCarton.Printing.TestPDFPrintable.IMAGE_HEIGHT,
          global::DripSharp.PdfCarton.Drawing.DrawingHelpers.TYPE_INT_ARGB);
        global::DripSharp.PdfCarton.Drawing.Graphics2D g2d
          = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.CreateGraphics(output);
        g2d.Translate(7.0D, 11.0D);
        g2d.Scale(1.3D, 1.3D);
        global::DripSharp.PdfCarton.Drawing.RgbColor originalColor
          = (global::DripSharp.PdfCarton.Drawing.RgbColor)global::SkiaSharp.SKColors.Red;
        global::DripSharp.PdfCarton.Drawing.RgbColor originalBackground
          = (global::DripSharp.PdfCarton.Drawing.RgbColor)global::SkiaSharp.SKColors.Blue;
        global::DripSharp.PdfCarton.Drawing.IStroke originalStroke
          = new global::DripSharp.PdfCarton.Drawing.BasicStroke(3.7F);
        g2d.SetColor(originalColor);
        g2d.SetBackground(originalBackground);
        g2d.SetStroke(originalStroke);
        global::SkiaSharp.SKMatrix originalTransform = g2d.GetTransform();
        global::SkiaSharp.SKRect originalClipDeviceBounds
          = global::DripSharp.PdfCarton.Printing.TestPDFPrintable.deviceClipBounds(g2d);
        global::DripSharp.PdfCarton.Printing.PageFormat pf
          = global::DripSharp.PdfCarton.Printing.TestPDFPrintable.createPageFormat((double)(global::DripSharp.PdfCarton.Printing.TestPDFPrintable.IMAGE_WIDTH),
          (double)(global::DripSharp.PdfCarton.Printing.TestPDFPrintable.IMAGE_HEIGHT));
        int result = printable.Print(g2d, pf, 0);
        global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.PdfCarton.Printing.PrintConstants.PAGE_EXISTS,
          result, null);
        global::DripSharp.Testing.JavaAssertions.Equal(originalColor, g2d.GetColor(),
          global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
          "color should be unchanged after print()"));
        global::DripSharp.Testing.JavaAssertions.Equal(originalBackground, g2d.GetBackground(),
          global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
          "background should be unchanged after print()"));
        global::DripSharp.Testing.JavaAssertions.Equal(originalStroke, g2d.GetStroke(),
          global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
          "stroke should be unchanged after print()"));
        global::DripSharp.Testing.JavaAssertions.Equal(originalTransform, g2d.GetTransform(),
          global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
          "transform should be unchanged after print() (translate/scale inside print() must not leak)"));
        global::DripSharp.Testing.JavaAssertions.Equal(originalClipDeviceBounds,
          global::DripSharp.PdfCarton.Printing.TestPDFPrintable.deviceClipBounds(g2d),
          global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
          "clip should be unchanged after print()"));
        g2d.Dispose();
      } catch (global::System.Exception __dripsharpCaught_102_25_0) {
        __dripsharpPrimary_102_25_0 = __dripsharpCaught_102_25_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(doc, __dripsharpPrimary_102_25_0);
      }
    }
  }

  private static global::SkiaSharp.SKRect deviceClipBounds(global::DripSharp.PdfCarton.Drawing.Graphics2D g2d) {
    object clip = g2d.GetClip();
    if ((clip == default!)) {
      return default!;
    }
    return global::DripSharp.PdfCarton.Drawing.DrawingHelpers.TransformedShapeBounds(g2d.GetTransform(),
      clip);
  }

  internal virtual void testPrintReturnsNoSuchPageForInvalidIndex() { {
      global::DripSharp.PdfCarton.PdModel.PDDocument doc
        = new global::DripSharp.PdfCarton.PdModel.PDDocument();
      global::System.Exception __dripsharpPrimary_162_25_0 = null!;
      try {
        doc.AddPage(new global::DripSharp.PdfCarton.PdModel.PDPage());
        global::DripSharp.PdfCarton.Printing.PDFPrintable printable
          = new global::DripSharp.PdfCarton.Printing.PDFPrintable(doc);
        global::DripSharp.PdfCarton.Drawing.Bitmap output
          = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.CreateBitmap(global::DripSharp.PdfCarton.Printing.TestPDFPrintable.IMAGE_WIDTH,
          global::DripSharp.PdfCarton.Printing.TestPDFPrintable.IMAGE_HEIGHT,
          global::DripSharp.PdfCarton.Drawing.DrawingHelpers.TYPE_INT_ARGB);
        global::DripSharp.PdfCarton.Drawing.Graphics2D g2d
          = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.CreateGraphics(output);
        global::DripSharp.PdfCarton.Printing.PageFormat pf
          = global::DripSharp.PdfCarton.Printing.TestPDFPrintable.createPageFormat((double)(global::DripSharp.PdfCarton.Printing.TestPDFPrintable.IMAGE_WIDTH),
          (double)(global::DripSharp.PdfCarton.Printing.TestPDFPrintable.IMAGE_HEIGHT));
        global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.PdfCarton.Printing.PrintConstants.NO_SUCH_PAGE,
          printable.Print(g2d, pf, unchecked(-1)), null);
        global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.PdfCarton.Printing.PrintConstants.NO_SUCH_PAGE,
          printable.Print(g2d, pf, 1), null);
        global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.PdfCarton.Printing.PrintConstants.PAGE_EXISTS,
          printable.Print(g2d, pf, 0), null);
        g2d.Dispose();
      } catch (global::System.Exception __dripsharpCaught_162_25_0) {
        __dripsharpPrimary_162_25_0 = __dripsharpCaught_162_25_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(doc, __dripsharpPrimary_162_25_0);
      }
    }
  }

  private void testShowPageBorderIsGray(float dpi) { {
      global::DripSharp.PdfCarton.PdModel.PDDocument doc
        = new global::DripSharp.PdfCarton.PdModel.PDDocument();
      global::System.Exception __dripsharpPrimary_182_25_0 = null!;
      try {
        global::DripSharp.PdfCarton.PdModel.PDPage page
          = new global::DripSharp.PdfCarton.PdModel.PDPage(new global::DripSharp.PdfCarton.PdModel.Common.PDRectangle((float)(global::DripSharp.PdfCarton.Printing.TestPDFPrintable.IMAGE_WIDTH),
          (float)(global::DripSharp.PdfCarton.Printing.TestPDFPrintable.IMAGE_HEIGHT)));
        doc.AddPage(page);
        global::DripSharp.PdfCarton.Printing.PDFPrintable printable
          = new global::DripSharp.PdfCarton.Printing.PDFPrintable(doc,
          global::DripSharp.PdfCarton.Printing.Scaling.ActualSize, true, dpi);
        global::DripSharp.PdfCarton.Drawing.Bitmap output
          = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.CreateBitmap(global::DripSharp.PdfCarton.Printing.TestPDFPrintable.IMAGE_WIDTH,
          global::DripSharp.PdfCarton.Printing.TestPDFPrintable.IMAGE_HEIGHT,
          global::DripSharp.PdfCarton.Drawing.DrawingHelpers.TYPE_INT_ARGB);
        global::DripSharp.PdfCarton.Drawing.Graphics2D g2d
          = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.CreateGraphics(output);
        g2d.SetColor(global::DripSharp.PdfCarton.Drawing.RgbColor.White);
        g2d.FillRect(0, 0, global::DripSharp.PdfCarton.Printing.TestPDFPrintable.IMAGE_WIDTH,
          global::DripSharp.PdfCarton.Printing.TestPDFPrintable.IMAGE_HEIGHT);
        global::DripSharp.PdfCarton.Printing.PageFormat pf
          = global::DripSharp.PdfCarton.Printing.TestPDFPrintable.createPageFormat((double)(global::DripSharp.PdfCarton.Printing.TestPDFPrintable.IMAGE_WIDTH),
          (double)(global::DripSharp.PdfCarton.Printing.TestPDFPrintable.IMAGE_HEIGHT));
        int result = printable.Print(g2d, pf, 0);
        g2d.Dispose();
        global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.PdfCarton.Printing.PrintConstants.PAGE_EXISTS,
          result, null);
        global::DripSharp.PdfCarton.Printing.TestPDFPrintable.assertBorderPixelIsGray(output);
      } catch (global::System.Exception __dripsharpCaught_182_25_0) {
        __dripsharpPrimary_182_25_0 = __dripsharpCaught_182_25_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(doc, __dripsharpPrimary_182_25_0);
      }
    }
  }

  private static void assertBorderPixelIsGray(global::DripSharp.PdfCarton.Drawing.Bitmap image) {
    bool foundGray = false;
    int width = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageWidth(image);
    for (int x = 0; (x < width); x++) {
      if (global::DripSharp.PdfCarton.Printing.TestPDFPrintable.isGray(global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetRgb(image,
        x, 0))) {
        foundGray = true;
        break;
      }
    }
    if (!foundGray) {
      int height = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetImageHeight(image);
      for (int y = 0; (y < height); y++) {
        if (global::DripSharp.PdfCarton.Printing.TestPDFPrintable.isGray(global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetRgb(image,
          0, y))) {
          foundGray = true;
          break;
        }
      }
    }
    global::DripSharp.Testing.JavaAssertions.True(foundGray,
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      global::DripSharp.Runtime.JavaCompat.Concat("Expected a gray border pixel in the top-left corner. ",
      "If this fails, drawRect may be called on the wrong Graphics object.")));
  }

  private static bool isGray(int argb) {
    int a = ((argb >> unchecked((int)(24))) & 255);
    int r = ((argb >> unchecked((int)(16))) & 255);
    int g = ((argb >> unchecked((int)(8))) & 255);
    int b = (argb & 255);
    return (((((a > 0) && (r == g)) && (g == b)) && (r > 50)) && (r < 200));
  }

  private static global::DripSharp.PdfCarton.Printing.PageFormat createPageFormat(double width,
    double height) {
    global::DripSharp.PdfCarton.Printing.Paper paper = new global::DripSharp.PdfCarton.Printing.Paper();
    paper.SetSize(width, height);
    paper.SetImageableArea((double)(0), (double)(0), width, height);
    global::DripSharp.PdfCarton.Printing.PageFormat pf = new global::DripSharp.PdfCarton.Printing.PageFormat();
    pf.SetPaper(paper);
    return pf;
  }

  [Xunit.Fact]
  public void __Upstream_1059681925_3beff5472479a80c() {
    try {
      this.testPrintReturnsNoSuchPageForInvalidIndex();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_0847680804_6abdc0e884a4e94e() {
    try {
      this.testPrinterGraphicsStateIsUnchangedAfterPrint();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_2555083862_94a571ba2fae2543() {
    try {
      this.testPrinterGraphicsStateIsUnchangedAfterPrintWhenRasterizing();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_2308306666_aa2f12b1bad597ff() {
    try {
      this.testShowPageBorderIsGrayWithRasterization();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_1369685494_420bd09b6cfde1be() {
    try {
      this.testShowPageBorderIsGrayWithoutRasterization();
    } finally {
    }
  }
}
