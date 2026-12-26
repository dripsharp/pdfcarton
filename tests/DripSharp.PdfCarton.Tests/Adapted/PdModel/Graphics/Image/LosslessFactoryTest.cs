// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.PdModel.Graphics.Color;
using DripSharp.PdfCarton.Rendering;
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;
using SkiaSharp;

namespace DripSharp.PdfCarton.PdModel.Graphics.Image;

public class LosslessFactoryTest {
    static readonly JavaFile TESTRESULTSDIR;

    internal static void SetUp() {
        Support.Mkdirs(TESTRESULTSDIR);
    }

    internal virtual void TestCreateLosslessFromImageRGB() {
        var document = new PDDocument();
        var image = Support.ReadImage(
            Support.ResourceUri(((object)this).GetType(), Support.TestPath("pdfbox", "png.png"))
        );
        var ximage1 = LosslessFactory.CreateFromImage(document, image);
        ValidateXImage.Validate(
            ximage1,
            8,
            DrawingHelpers.GetImageWidth(image),
            DrawingHelpers.GetImageHeight(image),
            "png",
            Support.TestPath("pdfbox", PDDeviceRGB.Instance.Name)
        );
        ValidateXImage.CheckIdent(image, ximage1.Image);
        var grayImage = DrawingHelpers.CreateBitmap(
            DrawingHelpers.GetImageWidth(image),
            DrawingHelpers.GetImageHeight(image),
            DrawingHelpers.TYPE_BYTE_GRAY
        );
        var g = DrawingHelpers.CreateGraphics(grayImage);
        g.DrawImage(image, 0, 0, (object)null);
        g.Dispose();
        var ximage2 = LosslessFactory.CreateFromImage(document, grayImage);
        ValidateXImage.Validate(
            ximage2,
            8,
            DrawingHelpers.GetImageWidth(grayImage),
            DrawingHelpers.GetImageHeight(grayImage),
            "png",
            Support.TestPath("pdfbox", PDDeviceGray.Instance.Name)
        );
        ValidateXImage.CheckIdent(grayImage, ximage2.Image);
        var bitonalImage = DrawingHelpers.CreateBitmap(
            DrawingHelpers.GetImageWidth(image),
            DrawingHelpers.GetImageHeight(image),
            DrawingHelpers.TYPE_BYTE_BINARY
        );
        JavaAssertions.NotEqual(0, DrawingHelpers.GetImageWidth(bitonalImage) % 8, null);
        g = DrawingHelpers.CreateGraphics(bitonalImage);
        g.DrawImage(image, 0, 0, (object)null);
        g.Dispose();
        var ximage3 = LosslessFactory.CreateFromImage(document, bitonalImage);
        ValidateXImage.Validate(
            ximage3,
            1,
            DrawingHelpers.GetImageWidth(bitonalImage),
            DrawingHelpers.GetImageHeight(bitonalImage),
            "png",
            Support.TestPath("pdfbox", PDDeviceGray.Instance.Name)
        );
        ValidateXImage.CheckIdent(bitonalImage, ximage3.Image);
        var page = new PDPage();
        document.AddPage(page);
        var contentStream =
            new PDPageContentStream(document, page, PDPageContentStream.AppendMode.Append, false);
        contentStream.DrawImage(ximage1, 200, 300, ximage1.Width / 2, ximage1.Height / 2);
        contentStream.DrawImage(ximage2, 200, 450, ximage2.Width / 2, ximage2.Height / 2);
        contentStream.DrawImage(ximage3, 200, 600, ximage3.Width / 2, ximage3.Height / 2);
        contentStream.Dispose();
        var pdfFile =
            JavaCompat.NewJavaFile(TESTRESULTSDIR, Support.TestPath("pdfbox", "misc.pdf"));
        document.Save(pdfFile);
        document.Dispose();
        document = Loader.LoadPDF(pdfFile, (string)null);
        new PDFRenderer(document).RenderImage(0);
        document.Dispose();
    }

    internal virtual void TestCreateLosslessFromImageINT_ARGB() {
        var document = new PDDocument();
        var image = Support.ReadImage(
            Support.ResourceUri(((object)this).GetType(), Support.TestPath("pdfbox", "png.png"))
        );
        var w = DrawingHelpers.GetImageWidth(image);
        var h = DrawingHelpers.GetImageHeight(image);
        var argbImage = DrawingHelpers.CreateBitmap(w, h, DrawingHelpers.TYPE_INT_ARGB);
        var ag = DrawingHelpers.CreateGraphics(argbImage);
        ag.DrawImage(image, 0, 0, (object)null);
        ag.Dispose();
        for (int x = 0; x < DrawingHelpers.GetImageWidth(argbImage); ++x) {
            for (int y = 0; y < DrawingHelpers.GetImageHeight(argbImage); ++y) {
                DrawingHelpers.SetRgb(
                    argbImage,
                    x,
                    y,
                    (DrawingHelpers.GetRgb(argbImage, x, y) & 16777215) | (y / 10 * 10 << 24)
                );
            }
        }
        var ximage = LosslessFactory.CreateFromImage(document, argbImage);
        ValidateXImage.Validate(
            ximage,
            8,
            DrawingHelpers.GetImageWidth(argbImage),
            DrawingHelpers.GetImageHeight(argbImage),
            "png",
            Support.TestPath("pdfbox", PDDeviceRGB.Instance.Name)
        );
        ValidateXImage.CheckIdent(argbImage, ximage.Image);
        CheckIdentRGB(argbImage, ximage.GetOpaqueImage(default, 1));
        JavaAssertions.NotNull(ximage.SoftMask, null);
        ValidateXImage.Validate(
            ximage.SoftMask,
            8,
            DrawingHelpers.GetImageWidth(argbImage),
            DrawingHelpers.GetImageHeight(argbImage),
            "png",
            Support.TestPath("pdfbox", PDDeviceGray.Instance.Name)
        );
        JavaAssertions.True(
            ValidateXImage.ColorCount(ximage.SoftMask.Image)
                > DrawingHelpers.GetImageHeight(image) / 10,
            null
        );
        ValidateXImage.DoWritePDF(
            document,
            ximage,
            TESTRESULTSDIR,
            Support.TestPath("pdfbox", "intargb.pdf")
        );
    }

    internal virtual void TestCreateLosslessFromImageBITMASK_INT_ARGB() {
        DoBitmaskTransparencyTest(
            DrawingHelpers.TYPE_INT_ARGB,
            Support.TestPath("pdfbox", "bitmaskintargb.pdf")
        );
    }

    internal virtual void TestCreateLosslessFromImageBITMASK4BYTE_ABGR() {
        DoBitmaskTransparencyTest(
            DrawingHelpers.TYPE_4BYTE_ABGR,
            Support.TestPath("pdfbox", "bitmask4babgr.pdf")
        );
    }

    internal virtual void TestCreateLosslessFromImage4BYTE_ABGR() {
        var document = new PDDocument();
        var image = Support.ReadImage(
            Support.ResourceUri(((object)this).GetType(), Support.TestPath("pdfbox", "png.png"))
        );
        var w = DrawingHelpers.GetImageWidth(image);
        var h = DrawingHelpers.GetImageHeight(image);
        var argbImage = DrawingHelpers.CreateBitmap(w, h, DrawingHelpers.TYPE_4BYTE_ABGR);
        var ag = DrawingHelpers.CreateGraphics(argbImage);
        ag.DrawImage(image, 0, 0, (object)null);
        ag.Dispose();
        for (int x = 0; x < DrawingHelpers.GetImageWidth(argbImage); ++x) {
            for (int y = 0; y < DrawingHelpers.GetImageHeight(argbImage); ++y) {
                DrawingHelpers.SetRgb(
                    argbImage,
                    x,
                    y,
                    (DrawingHelpers.GetRgb(argbImage, x, y) & 16777215) | (y / 10 * 10 << 24)
                );
            }
        }
        argbImage = Support.Subimage(
            argbImage,
            1,
            1,
            DrawingHelpers.GetImageWidth(argbImage) - 2,
            DrawingHelpers.GetImageHeight(argbImage) - 2
        );
        w -= 2;
        h -= 2;
        var ximage = LosslessFactory.CreateFromImage(document, argbImage);
        ValidateXImage.Validate(
            ximage,
            8,
            w,
            h,
            "png",
            Support.TestPath("pdfbox", PDDeviceRGB.Instance.Name)
        );
        ValidateXImage.CheckIdent(argbImage, ximage.Image);
        CheckIdentRGB(argbImage, ximage.GetOpaqueImage(default, 1));
        JavaAssertions.NotNull(ximage.SoftMask, null);
        ValidateXImage.Validate(
            ximage.SoftMask,
            8,
            w,
            h,
            "png",
            Support.TestPath("pdfbox", PDDeviceGray.Instance.Name)
        );
        JavaAssertions.True(
            ValidateXImage.ColorCount(ximage.SoftMask.Image)
                > DrawingHelpers.GetImageHeight(image) / 10,
            null
        );
        ValidateXImage.DoWritePDF(
            document,
            ximage,
            TESTRESULTSDIR,
            Support.TestPath("pdfbox", "4babgr.pdf")
        );
    }

    internal virtual void TestCreateLosslessFromImageUSHORT_555_RGB() {
        var document = new PDDocument();
        var image = Support.ReadImage(
            Support.ResourceUri(((object)this).GetType(), Support.TestPath("pdfbox", "png.png"))
        );
        var w = DrawingHelpers.GetImageWidth(image);
        var h = DrawingHelpers.GetImageHeight(image);
        var rgbImage = DrawingHelpers.CreateBitmap(w, h, DrawingHelpers.TYPE_INT_RGB);
        var ag = DrawingHelpers.CreateGraphics(rgbImage);
        ag.DrawImage(image, 0, 0, (object)null);
        ag.Dispose();
        for (int x = 0; x < DrawingHelpers.GetImageWidth(rgbImage); ++x) {
            for (int y = 0; y < DrawingHelpers.GetImageHeight(rgbImage); ++y) {
                DrawingHelpers.SetRgb(
                    rgbImage,
                    x,
                    y,
                    (DrawingHelpers.GetRgb(rgbImage, x, y) & 16777215) | (y / 10 * 10 << 24)
                );
            }
        }
        var ximage = LosslessFactory.CreateFromImage(document, rgbImage);
        ValidateXImage.Validate(
            ximage,
            8,
            w,
            h,
            "png",
            Support.TestPath("pdfbox", PDDeviceRGB.Instance.Name)
        );
        ValidateXImage.CheckIdent(rgbImage, ximage.Image);
        CheckIdentRGB(rgbImage, ximage.GetOpaqueImage(default, 1));
        JavaAssertions.Null(ximage.SoftMask, null);
        ValidateXImage.DoWritePDF(
            document,
            ximage,
            TESTRESULTSDIR,
            Support.TestPath("pdfbox", "ushort555rgb.pdf")
        );
    }

    internal virtual void TestCreateLosslessFromTransparentGIF() {
        var document = new PDDocument();
        var image = Support.ReadImage(
            Support.ResourceUri(((object)this).GetType(), Support.TestPath("pdfbox", "gif.gif"))
        );
        JavaAssertions.Equal(
            Transparency.BITMASK,
            Support.ColorModelTransparency(DrawingHelpers.GetColorModel(image)),
            null
        );
        var ximage = LosslessFactory.CreateFromImage(document, image);
        var w = DrawingHelpers.GetImageWidth(image);
        var h = DrawingHelpers.GetImageHeight(image);
        ValidateXImage.Validate(
            ximage,
            8,
            w,
            h,
            "png",
            Support.TestPath("pdfbox", PDDeviceRGB.Instance.Name)
        );
        ValidateXImage.CheckIdent(image, ximage.Image);
        CheckIdentRGB(image, ximage.GetOpaqueImage(default, 1));
        JavaAssertions.NotNull(ximage.SoftMask, null);
        ValidateXImage.Validate(
            ximage.SoftMask,
            1,
            w,
            h,
            "png",
            Support.TestPath("pdfbox", PDDeviceGray.Instance.Name)
        );
        JavaAssertions.Equal(2, ValidateXImage.ColorCount(ximage.SoftMask.Image), null);
        ValidateXImage.DoWritePDF(
            document,
            ximage,
            TESTRESULTSDIR,
            Support.TestPath("pdfbox", "gif.pdf")
        );
    }

    internal virtual void TestCreateLosslessFromTransparent1BitGIF() {
        var document = new PDDocument();
        var image = Support.ReadImage(
            Support.ResourceUri(
                ((object)this).GetType(),
                Support.TestPath("pdfbox", "gif-1bit-transparent.gif")
            )
        );
        JavaAssertions.Equal(
            Transparency.BITMASK,
            Support.ColorModelTransparency(DrawingHelpers.GetColorModel(image)),
            null
        );
        JavaAssertions.Equal(
            DrawingHelpers.TYPE_BYTE_BINARY,
            DrawingHelpers.GetImageType(image),
            null
        );
        var ximage = LosslessFactory.CreateFromImage(document, image);
        var w = DrawingHelpers.GetImageWidth(image);
        var h = DrawingHelpers.GetImageHeight(image);
        ValidateXImage.Validate(
            ximage,
            8,
            w,
            h,
            "png",
            Support.TestPath("pdfbox", PDDeviceRGB.Instance.Name)
        );
        ValidateXImage.CheckIdent(image, ximage.Image);
        CheckIdentRGB(image, ximage.GetOpaqueImage(default, 1));
        JavaAssertions.NotNull(ximage.SoftMask, null);
        ValidateXImage.Validate(
            ximage.SoftMask,
            1,
            w,
            h,
            "png",
            Support.TestPath("pdfbox", PDDeviceGray.Instance.Name)
        );
        JavaAssertions.Equal(2, ValidateXImage.ColorCount(ximage.SoftMask.Image), null);
        ValidateXImage.DoWritePDF(
            document,
            ximage,
            TESTRESULTSDIR,
            Support.TestPath("pdfbox", "gif-1bit-transparent.pdf")
        );
    }

    internal virtual void TestCreateLosslessFromGovdocs032163() {
        var document = new PDDocument();
        var image = DrawingHelpers.ReadImage(
            JavaCompat.NewJavaFile(
                Support.TestPath("pdfbox", "target/imgs"),
                Support.TestPath("pdfbox", "PDFBOX-4184-032163.jpg")
            )
        );
        var ximage = LosslessFactory.CreateFromImage(document, image);
        ValidateXImage.Validate(
            ximage,
            8,
            DrawingHelpers.GetImageWidth(image),
            DrawingHelpers.GetImageHeight(image),
            "png",
            Support.TestPath("pdfbox", PDDeviceRGB.Instance.Name)
        );
        ValidateXImage.CheckIdent(image, ximage.Image);
        ValidateXImage.DoWritePDF(
            document,
            ximage,
            TESTRESULTSDIR,
            Support.TestPath("pdfbox", "PDFBOX-4184-032163.pdf")
        );
    }

    void CheckIdentRGB(Bitmap expectedImage, Bitmap actualImage) {
        string errMsg = "";
        var w = DrawingHelpers.GetImageWidth(expectedImage);
        var h = DrawingHelpers.GetImageHeight(expectedImage);
        JavaAssertions.Equal(w, DrawingHelpers.GetImageWidth(actualImage), null);
        JavaAssertions.Equal(h, DrawingHelpers.GetImageHeight(actualImage), null);
        for (int y = 0; y < h; ++y) {
            for (int x = 0; x < w; ++x) {
                if ((DrawingHelpers.GetRgb(expectedImage, x, y) & 16777215)
                    != (DrawingHelpers.GetRgb(actualImage, x, y) & 16777215)
                ) {
                    errMsg = JavaCompat.JavaStringFormat(
                        "(%d,%d) %06X != %06X",
                        x,
                        y,
                        DrawingHelpers.GetRgb(expectedImage, x, y) & 16777215,
                        DrawingHelpers.GetRgb(actualImage, x, y) & 16777215
                    );
                }
                JavaAssertions.Equal(
                    DrawingHelpers.GetRgb(expectedImage, x, y) & 16777215,
                    DrawingHelpers.GetRgb(actualImage, x, y) & 16777215,
                    Support.TestPath("pdfbox", errMsg)
                );
            }
        }
    }

    internal static void CheckIdentRaw(Bitmap expectedImage, PDImageXObject actualImage) {
        var expectedRaster = DrawingHelpers.GetRaster(expectedImage);
        var actualRaster = actualImage.RawRaster;
        var w = expectedRaster.Width;
        var h = expectedRaster.Height;
        JavaAssertions.Equal(w, actualRaster.Width, null);
        JavaAssertions.Equal(h, actualRaster.Height, null);
        JavaAssertions.Equal(
            expectedRaster.DataBuffer.DataType,
            actualRaster.DataBuffer.DataType,
            null
        );
        var numDataElements = expectedRaster.NumberOfBands;
        int numDataElementsToCompare;
        if (DrawingHelpers.GetAlphaRaster(expectedImage) != null) {
            numDataElementsToCompare = numDataElements - 1;
            JavaAssertions.Equal(numDataElementsToCompare, actualRaster.NumberOfBands, null);
        } else {
            numDataElementsToCompare = numDataElements;
            JavaAssertions.Equal(numDataElements, actualRaster.NumberOfBands, null);
        }
        var expectedData = new int[numDataElements];
        var actualData = new int[numDataElements];
        for (int y = 0; y < h; ++y) {
            for (int x = 0; x < w; ++x) {
                expectedRaster.GetPixel(x, y, expectedData);
                actualRaster.GetPixel(x, y, actualData);
                for (int i = 0; i < numDataElementsToCompare; i++) {
                    var expectedValue = expectedData[i];
                    var actualValue = actualData[i];
                    if (expectedValue != actualValue) {
                        var errMsg = JavaCompat.JavaStringFormat(
                            "(%d,%d) Channel %d %04X != %04X",
                            x,
                            y,
                            i,
                            expectedValue,
                            actualValue
                        );
                        JavaAssertions.Equal(
                            expectedValue,
                            actualValue,
                            Support.TestPath("pdfbox", errMsg)
                        );
                    }
                }
            }
        }
    }

    void DoBitmaskTransparencyTest(int imageType, string pdfFilename) {
        JavaFile pdfFile;
        using (var document = new PDDocument()) {
            int width = 257;
            int height = 256;
            var argbImage = DrawingHelpers.CreateBitmap(width, height, imageType);
            var g = DrawingHelpers.CreateGraphics(argbImage);
            var gc = g.DeviceConfiguration;
            argbImage = Support.CreateCompatibleImage(width, height, Transparency.BITMASK);
            g.Dispose();
            g = DrawingHelpers.CreateGraphics(argbImage);
            g.Color = (RgbColor)SKColors.Red;
            g.FillRect(0, 0, width, height);
            g.Dispose();
            var random = new Tests.JavaRandom();
            random.SetSeed(12345);
            var startX = width / 2 - width / 8;
            var endX = width / 2 + width / 8;
            var startY = height / 2 - height / 8;
            var endY = height / 2 + height / 8;
            for (int x = 0; x < width; ++x) {
                for (int y = 0; y < height; ++y) {
                    int alpha;
                    if ((x >= startX && x <= endX) || (y >= startY && y <= endY)) {
                        alpha = 128 + random.NextInt(128);
                        JavaAssertions.True(alpha >= 128, null);
                        DrawingHelpers.SetRgb(
                            argbImage,
                            x,
                            y,
                            (DrawingHelpers.GetRgb(argbImage, x, y) & 16777215) | (alpha << 24)
                        );
                        JavaAssertions.Equal(
                            255,
                            DrawingHelpers.GetRgb(argbImage, x, y) >>> 24,
                            null
                        );
                    } else {
                        alpha = random.NextInt(128);
                        JavaAssertions.True(alpha < 128, null);
                        DrawingHelpers.SetRgb(
                            argbImage,
                            x,
                            y,
                            (DrawingHelpers.GetRgb(argbImage, x, y) & 16777215) | (alpha << 24)
                        );
                        JavaAssertions.Equal(
                            0,
                            DrawingHelpers.GetRgb(argbImage, x, y) >>> 24,
                            null
                        );
                    }
                }
            }
            var ximage = LosslessFactory.CreateFromImage(document, argbImage);
            ValidateXImage.Validate(
                ximage,
                8,
                width,
                height,
                "png",
                Support.TestPath("pdfbox", PDDeviceRGB.Instance.Name)
            );
            ValidateXImage.CheckIdent(argbImage, ximage.Image);
            CheckIdentRGB(argbImage, ximage.GetOpaqueImage(default, 1));
            JavaAssertions.NotNull(ximage.SoftMask, null);
            ValidateXImage.Validate(
                ximage.SoftMask,
                1,
                width,
                height,
                "png",
                Support.TestPath("pdfbox", PDDeviceGray.Instance.Name)
            );
            JavaAssertions.Equal(2, ValidateXImage.ColorCount(ximage.SoftMask.Image), null);
            var maskImage = ximage.SoftMask.Image;
            JavaAssertions.NotEqual(0, DrawingHelpers.GetImageWidth(maskImage) % 8, null);
            JavaAssertions.Equal(
                Transparency.OPAQUE,
                DrawingHelpers.GetTransparency(maskImage),
                null
            );
            for (int x = 0; x < width; ++x) {
                for (int y = 0; y < height; ++y) {
                    if ((x >= startX && x <= endX) || (y >= startY && y <= endY)) {
                        JavaAssertions.Equal(
                            16777215,
                            DrawingHelpers.GetRgb(maskImage, x, y) & 16777215,
                            null
                        );
                    } else {
                        JavaAssertions.Equal(
                            0,
                            DrawingHelpers.GetRgb(maskImage, x, y) & 16777215,
                            null
                        );
                    }
                }
            }
            var rectImage = DrawingHelpers.CreateBitmap(width, height, DrawingHelpers.TYPE_INT_RGB);
            g = DrawingHelpers.CreateGraphics(rectImage);
            g.Color = (RgbColor)SKColors.Blue;
            g.FillRect(0, 0, width, height);
            g.Dispose();
            var ximage2 = LosslessFactory.CreateFromImage(document, rectImage);
            var page = new PDPage();
            document.AddPage(page);
            using (var contentStream = new PDPageContentStream(
                document,
                page,
                PDPageContentStream.AppendMode.Append,
                false
            )) {
                contentStream.DrawImage(ximage2, 150, 300, ximage2.Width, ximage2.Height);
                contentStream.DrawImage(ximage, 150, 300, ximage.Width, ximage.Height);
            }
            pdfFile =
                JavaCompat.NewJavaFile(TESTRESULTSDIR, Support.TestPath("pdfbox", pdfFilename));
            document.Save(pdfFile);
        }

        using (var document = Loader.LoadPDF(pdfFile, (string)null)) {
            new PDFRenderer(document).RenderImage(0);
        }
    }

    internal virtual void TestCreateLosslessFromImageCMYK() {
        var document = new PDDocument();
        var image = Support.ReadImage(
            Support.ResourceUri(((object)this).GetType(), Support.TestPath("pdfbox", "png.png"))
        );
        ColorSpace targetCS;
        using (var @is = Support.ResourceStream(
            ((object)this).GetType(),
            Support.TestPath(
                "pdfbox",
                "/org/apache/pdfbox/resources/icc/ISOcoated_v2_300_bas.icc"
            )
        )) {
            targetCS = new IccColorSpace(DrawingHelpers.GetIccProfile(@is));
        }
        var op = new ColorConvertOp(DrawingHelpers.GetColorModel(image).ColorSpace, targetCS);
        var imageCMYK = op.Filter(image, (Bitmap)null);
        var ximage = LosslessFactory.CreateFromImage(document, imageCMYK);
        ValidateXImage.Validate(
            ximage,
            8,
            DrawingHelpers.GetImageWidth(imageCMYK),
            DrawingHelpers.GetImageHeight(imageCMYK),
            "png",
            "ICCBased"
        );
        ValidateXImage.DoWritePDF(
            document,
            ximage,
            TESTRESULTSDIR,
            Support.TestPath("pdfbox", "cmyk.pdf")
        );
    }

    internal virtual void TestCreateLosslessFrom16Bit() {
        var document = new PDDocument();
        var image = Support.ReadImage(
            Support.ResourceUri(((object)this).GetType(), Support.TestPath("pdfbox", "png.png"))
        );
        var targetCS = DrawingHelpers.GetColorSpace(ColorSpace.CS_sRGB);
        int dataBufferType = DrawingHelpers.DATA_BUFFER_TYPE_USHORT;
        var colorModel = DrawingHelpers.ComponentColorModel(
            targetCS,
            false,
            false,
            Transparency.OPAQUE,
            dataBufferType
        );
        var targetRaster = DrawingHelpers.CreateInterleavedRaster(
            dataBufferType,
            DrawingHelpers.GetImageWidth(image),
            DrawingHelpers.GetImageHeight(image),
            targetCS.NumberOfComponents,
            new PixelPoint(0, 0)
        );
        var img16Bit = DrawingHelpers.CreateImage(
            colorModel,
            targetRaster,
            false,
            new JavaHashtable<object, object>()
        );
        var op = new ColorConvertOp(DrawingHelpers.GetColorModel(image).ColorSpace, targetCS);
        op.Filter(image, img16Bit);
        var ximage = LosslessFactory.CreateFromImage(document, img16Bit);
        ValidateXImage.Validate(
            ximage,
            16,
            DrawingHelpers.GetImageWidth(img16Bit),
            DrawingHelpers.GetImageHeight(img16Bit),
            "png",
            Support.TestPath("pdfbox", PDDeviceRGB.Instance.Name)
        );
        ValidateXImage.CheckIdent(image, ximage.Image);
        ValidateXImage.DoWritePDF(
            document,
            ximage,
            TESTRESULTSDIR,
            Support.TestPath("pdfbox", "misc-16bit.pdf")
        );
    }

    internal virtual void TestCreateLosslessFromImageINT_BGR() {
        using (var document = new PDDocument()) {
            var image = Support.ReadImage(
                Support.ResourceUri(((object)this).GetType(), Support.TestPath("pdfbox", "png.png"))
            );
            var imgBgr = DrawingHelpers.CreateBitmap(
                DrawingHelpers.GetImageWidth(image),
                DrawingHelpers.GetImageHeight(image),
                DrawingHelpers.TYPE_INT_BGR
            );
            var graphics = DrawingHelpers.CreateGraphics(imgBgr);
            graphics.DrawImage(image, 0, 0, (object)null);
            var ximage = LosslessFactory.CreateFromImage(document, imgBgr);
            ValidateXImage.Validate(
                ximage,
                8,
                DrawingHelpers.GetImageWidth(imgBgr),
                DrawingHelpers.GetImageHeight(imgBgr),
                "png",
                Support.TestPath("pdfbox", PDDeviceRGB.Instance.Name)
            );
            ValidateXImage.CheckIdent(image, ximage.Image);
        }
    }

    internal virtual void TestCreateLosslessFromImageINT_RGB() {
        using (var document = new PDDocument()) {
            var image = Support.ReadImage(
                Support.ResourceUri(((object)this).GetType(), Support.TestPath("pdfbox", "png.png"))
            );
            var imgRgb = DrawingHelpers.CreateBitmap(
                DrawingHelpers.GetImageWidth(image),
                DrawingHelpers.GetImageHeight(image),
                DrawingHelpers.TYPE_INT_RGB
            );
            var graphics = DrawingHelpers.CreateGraphics(imgRgb);
            graphics.DrawImage(image, 0, 0, (object)null);
            var ximage = LosslessFactory.CreateFromImage(document, imgRgb);
            ValidateXImage.Validate(
                ximage,
                8,
                DrawingHelpers.GetImageWidth(imgRgb),
                DrawingHelpers.GetImageHeight(imgRgb),
                "png",
                Support.TestPath("pdfbox", PDDeviceRGB.Instance.Name)
            );
            ValidateXImage.CheckIdent(image, ximage.Image);
        }
    }

    internal virtual void TestCreateLosslessFromImageBYTE_3BGR() {
        using (var document = new PDDocument()) {
            var image = Support.ReadImage(
                Support.ResourceUri(((object)this).GetType(), Support.TestPath("pdfbox", "png.png"))
            );
            var imgRgb = DrawingHelpers.CreateBitmap(
                DrawingHelpers.GetImageWidth(image),
                DrawingHelpers.GetImageHeight(image),
                DrawingHelpers.TYPE_3BYTE_BGR
            );
            var graphics = DrawingHelpers.CreateGraphics(imgRgb);
            graphics.DrawImage(image, 0, 0, (object)null);
            var ximage = LosslessFactory.CreateFromImage(document, imgRgb);
            ValidateXImage.Validate(
                ximage,
                8,
                DrawingHelpers.GetImageWidth(imgRgb),
                DrawingHelpers.GetImageHeight(imgRgb),
                "png",
                Support.TestPath("pdfbox", PDDeviceRGB.Instance.Name)
            );
            ValidateXImage.CheckIdent(image, ximage.Image);
        }
    }

    internal virtual void TestCreateLosslessFrom16BitPNG() {
        var document = new PDDocument();
        var image = DrawingHelpers.ReadImage(
            JavaCompat.NewJavaFile(
                Support.TestPath("pdfbox", "target/imgs"),
                Support.TestPath("pdfbox", "PDFBOX-4184-16bit.png")
            )
        );
        JavaAssertions.Equal(64, DrawingHelpers.GetColorModel(image).PixelSize, null);
        JavaAssertions.Equal(
            Transparency.TRANSLUCENT,
            Support.ColorModelTransparency(DrawingHelpers.GetColorModel(image)),
            null
        );
        JavaAssertions.Equal(4, DrawingHelpers.GetRaster(image).NumberOfBands, null);
        JavaAssertions.Equal(
            DrawingHelpers.DATA_BUFFER_TYPE_USHORT,
            DrawingHelpers.GetRaster(image).DataBuffer.DataType,
            null
        );
        var ximage = LosslessFactory.CreateFromImage(document, image);
        var w = DrawingHelpers.GetImageWidth(image);
        var h = DrawingHelpers.GetImageHeight(image);
        ValidateXImage.Validate(
            ximage,
            16,
            w,
            h,
            "png",
            Support.TestPath("pdfbox", PDDeviceRGB.Instance.Name)
        );
        ValidateXImage.CheckIdent(image, ximage.Image);
        CheckIdentRGB(image, ximage.GetOpaqueImage(default, 1));
        CheckIdentRaw(image, ximage);
        JavaAssertions.NotNull(ximage.SoftMask, null);
        ValidateXImage.Validate(
            ximage.SoftMask,
            16,
            w,
            h,
            "png",
            Support.TestPath("pdfbox", PDDeviceGray.Instance.Name)
        );
        JavaAssertions.Equal(35, ValidateXImage.ColorCount(ximage.SoftMask.Image), null);
        ValidateXImage.DoWritePDF(
            document,
            ximage,
            TESTRESULTSDIR,
            Support.TestPath("pdfbox", "png16bit.pdf")
        );
    }

    [Xunit.Fact]
    public void __Upstream_3932773588_65c5cd0397443493() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestCreateLosslessFrom16Bit();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3140139189_48e483f893889969() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestCreateLosslessFrom16BitPNG();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3754448596_d5c45c022190d4fb() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestCreateLosslessFromGovdocs032163();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0294780054_e146743b4ad828cb() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestCreateLosslessFromImage4BYTE_ABGR();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2354612097_0226ad34b297f38b() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestCreateLosslessFromImageBITMASK4BYTE_ABGR();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0739617481_55d0337256a064a0() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestCreateLosslessFromImageBITMASK_INT_ARGB();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2048332522_206d9bbc2da664a8() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestCreateLosslessFromImageBYTE_3BGR();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1167432419_bf96615ecbf96cf2() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestCreateLosslessFromImageCMYK();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2526354851_bc028f31cae2beb3() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestCreateLosslessFromImageINT_ARGB();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3683726582_4e98f32e797506c1() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestCreateLosslessFromImageINT_BGR();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3683741942_60caf46929579bac() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestCreateLosslessFromImageINT_RGB();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0176220646_f9a944b75716b20a() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestCreateLosslessFromImageRGB();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3067442450_3c58a0708254834d() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestCreateLosslessFromImageUSHORT_555_RGB();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0281058538_a9f175f491264ad9() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestCreateLosslessFromTransparent1BitGIF();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2471448198_2b52e34291b5d239() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestCreateLosslessFromTransparentGIF();
        } finally { }
    }

    static readonly bool __UpstreamBeforeAll;

    static bool __RunUpstreamBeforeAll() {
        SetUp();
        return true;
    }

    static LosslessFactoryTest() {
        TESTRESULTSDIR =
            Support.TestFile(Support.TestPath("pdfbox", "target/test-output/graphics"));
        __UpstreamBeforeAll = __RunUpstreamBeforeAll();
    }
}
