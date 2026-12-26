// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.PdModel;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.PdfCarton.Tests;
using DripSharp.Testing;
using SkiaSharp;
using Xunit;

namespace DripSharp.PdfCarton.Printing;

public class TestPDFPrintable {
    const int IMAGE_WIDTH = 100;

    const int IMAGE_HEIGHT = 100;

    [Fact]
    public void TestShowPageBorderIsGrayWithoutRasterization() {
        TestShowPageBorderIsGray(PDFPrintable.RasterizeOff);
    }

    [Fact]
    public void TestShowPageBorderIsGrayWithRasterization() {
        TestShowPageBorderIsGray(150.0F);
    }

    [Fact]
    public void TestPrinterGraphicsStateIsUnchangedAfterPrint() {
        AssertPrinterGraphicsStateUnchanged(PDFPrintable.RasterizeOff);
    }

    [Fact]
    public void TestPrinterGraphicsStateIsUnchangedAfterPrintWhenRasterizing() {
        AssertPrinterGraphicsStateUnchanged(150.0F);
    }

    void AssertPrinterGraphicsStateUnchanged(float dpi) {
        using (var doc = new PDDocument()) {
            doc.AddPage(new PDPage(new PDRectangle(IMAGE_WIDTH, IMAGE_HEIGHT)));
            var printable = new PDFPrintable(doc, Scaling.ActualSize, true, dpi);
            var output = DrawingHelpers.CreateBitmap(
                IMAGE_WIDTH,
                IMAGE_HEIGHT,
                DrawingHelpers.TYPE_INT_ARGB
            );
            var g2d = DrawingHelpers.CreateGraphics(output);
            g2d.Translate(7.0D, 11.0D);
            g2d.Scale(1.3D, 1.3D);
            var originalColor = (RgbColor)SKColors.Red;
            var originalBackground = (RgbColor)SKColors.Blue;
            IStroke originalStroke = new BasicStroke(3.7F);
            g2d.Color = originalColor;
            g2d.Background = originalBackground;
            g2d.Stroke = originalStroke;
            var originalTransform = g2d.Transform;
            var originalClipDeviceBounds = DeviceClipBounds(g2d);
            var pf = CreatePageFormat(IMAGE_WIDTH, IMAGE_HEIGHT);
            var result = printable.Print(g2d, pf, 0);
            JavaAssertions.Equal(PrintConstants.PAGE_EXISTS, result, null);
            JavaAssertions.Equal(
                originalColor,
                g2d.Color,
                "color should be unchanged after print()"
            );
            JavaAssertions.Equal(
                originalBackground,
                g2d.Background,
                "background should be unchanged after print()"
            );
            JavaAssertions.Equal(
                originalStroke,
                g2d.Stroke,
                "stroke should be unchanged after print()"
            );
            JavaAssertions.Equal(
                originalTransform,
                g2d.Transform,
                Support.TestPath(
                    "pdfbox",
                    "transform should be unchanged after print() (translate/scale inside print() must not leak)"
                )
            );
            JavaAssertions.Equal(
                originalClipDeviceBounds,
                DeviceClipBounds(g2d),
                "clip should be unchanged after print()"
            );
            g2d.Dispose();
        }
    }

    static SKRect DeviceClipBounds(Graphics2D g2d) {
        var clip = g2d.Clip;
        if (clip == null) {
            return default;
        }
        return DrawingHelpers.TransformedShapeBounds(g2d.Transform, clip);
    }

    [Fact]
    public void TestPrintReturnsNoSuchPageForInvalidIndex() {
        using (var doc = new PDDocument()) {
            doc.AddPage(new PDPage());
            var printable = new PDFPrintable(doc);
            var output = DrawingHelpers.CreateBitmap(
                IMAGE_WIDTH,
                IMAGE_HEIGHT,
                DrawingHelpers.TYPE_INT_ARGB
            );
            var g2d = DrawingHelpers.CreateGraphics(output);
            var pf = CreatePageFormat(IMAGE_WIDTH, IMAGE_HEIGHT);
            JavaAssertions.Equal(PrintConstants.NO_SUCH_PAGE, printable.Print(g2d, pf, -1), null);
            JavaAssertions.Equal(PrintConstants.NO_SUCH_PAGE, printable.Print(g2d, pf, 1), null);
            JavaAssertions.Equal(PrintConstants.PAGE_EXISTS, printable.Print(g2d, pf, 0), null);
            g2d.Dispose();
        }
    }

    void TestShowPageBorderIsGray(float dpi) {
        using (var doc = new PDDocument()) {
            var page = new PDPage(new PDRectangle(IMAGE_WIDTH, IMAGE_HEIGHT));
            doc.AddPage(page);
            var printable = new PDFPrintable(doc, Scaling.ActualSize, true, dpi);
            var output = DrawingHelpers.CreateBitmap(
                IMAGE_WIDTH,
                IMAGE_HEIGHT,
                DrawingHelpers.TYPE_INT_ARGB
            );
            var g2d = DrawingHelpers.CreateGraphics(output);
            g2d.Color = RgbColor.White;
            g2d.FillRect(0, 0, IMAGE_WIDTH, IMAGE_HEIGHT);
            var pf = CreatePageFormat(IMAGE_WIDTH, IMAGE_HEIGHT);
            var result = printable.Print(g2d, pf, 0);
            g2d.Dispose();
            JavaAssertions.Equal(PrintConstants.PAGE_EXISTS, result, null);
            AssertBorderPixelIsGray(output);
        }
    }

    static void AssertBorderPixelIsGray(Bitmap image) {
        bool foundGray = false;
        var width = DrawingHelpers.GetImageWidth(image);
        for (int x = 0; x < width; x++) {
            if (IsGray(DrawingHelpers.GetRgb(image, x, 0))) {
                foundGray = true;
                break;
            }
        }
        if (!foundGray) {
            var height = DrawingHelpers.GetImageHeight(image);
            for (int y = 0; y < height; y++) {
                if (IsGray(DrawingHelpers.GetRgb(image, 0, y))) {
                    foundGray = true;
                    break;
                }
            }
        }
        JavaAssertions.True(
            foundGray,
            Support.TestPath(
                "pdfbox",
                "Expected a gray border pixel in the top-left corner. If this fails, drawRect may be called on the wrong Graphics object."
            )
        );
    }

    static bool IsGray(int argb) {
        var a = (argb >> 24) & 255;
        var r = (argb >> 16) & 255;
        var g = (argb >> 8) & 255;
        var b = argb & 255;
        return a > 0 && r == g && g == b && r > 50 && r < 200;
    }

    static PageFormat CreatePageFormat(double width, double height) {
        var paper = new Paper();
        paper.SetSize(width, height);
        paper.SetImageableArea(0, 0, width, height);
        var pf = new PageFormat();
        pf.Paper = paper;
        return pf;
    }
}
