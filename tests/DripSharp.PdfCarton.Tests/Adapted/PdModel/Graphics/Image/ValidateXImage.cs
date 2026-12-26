// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.Imaging;
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.Rendering;
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;
using SkiaSharp;

namespace DripSharp.PdfCarton.PdModel.Graphics.Image;

public class ValidateXImage {
    public static void Validate(
        PDImageXObject ximage,
        int bpc,
        int width,
        int height,
        string format,
        string colorSpaceName
    ) {
        JavaAssertions.NotNull(ximage, null);
        var cosStream = ximage.COSObject;
        JavaAssertions.NotNull(cosStream, null);
        JavaAssertions.Equal(COSName.Xobject, cosStream.GetItem(COSName.Type), null);
        JavaAssertions.Equal(COSName.Image, cosStream.GetItem(COSName.Subtype), null);
        JavaAssertions.True(ximage.COSObject.Length > 0, null);
        JavaAssertions.Equal(bpc, ximage.BitsPerComponent, null);
        JavaAssertions.Equal(width, ximage.Width, null);
        JavaAssertions.Equal(height, ximage.Height, null);
        JavaAssertions.Equal(format, ximage.Suffix, null);
        JavaAssertions.Equal(colorSpaceName, ximage.ColorSpace.Name, null);
        JavaAssertions.NotNull(ximage.Image, null);
        JavaAssertions.Equal(ximage.Width, DrawingHelpers.GetImageWidth(ximage.Image), null);
        JavaAssertions.Equal(ximage.Height, DrawingHelpers.GetImageHeight(ximage.Image), null);
        var rawRaster = ximage.RawRaster;
        JavaAssertions.NotNull(rawRaster, null);
        JavaAssertions.Equal(rawRaster.Width, ximage.Width, null);
        JavaAssertions.Equal(rawRaster.Height, ximage.Height, null);
        if (colorSpaceName == "ICCBased") {
            var rawImage = ximage.RawImage;
            JavaAssertions.NotNull(rawImage, null);
            JavaAssertions.Equal(DrawingHelpers.GetImageWidth(rawImage), ximage.Width, null);
            JavaAssertions.Equal(DrawingHelpers.GetImageHeight(rawImage), ximage.Height, null);
        }
        bool canEncode = true;
        bool writeOk;
        if ("jpg" == format && DrawingHelpers.GetImageType(ximage.Image) == DrawingHelpers.TYPE_INT_ARGB) {
            var writer = ImageIO.GetImageWritersBySuffix(Support.TestPath("pdfbox", format)).Next();
            var originatingProvider = writer;
            canEncode = true;
        }
        if (canEncode) {
            writeOk = Support.WriteImage(
                ximage.Image,
                Support.TestPath("pdfbox", format),
                new NullOutputStream()
            );
            JavaAssertions.True(writeOk, null);
        }
        writeOk = Support.WriteImage(
            ximage.GetOpaqueImage(default, 1),
            Support.TestPath("pdfbox", format),
            new NullOutputStream()
        );
        JavaAssertions.True(writeOk, null);
    }

    internal class NullOutputStream : OutputStream {
        internal override void Write(int b) { }
    }

    public static int ColorCount(Bitmap bim) {
        ISet<int> colors = new HashSet<int>();
        var w = DrawingHelpers.GetImageWidth(bim);
        var h = DrawingHelpers.GetImageHeight(bim);
        for (int y = 0; y < h; y++) {
            for (int x = 0; x < w; x++) {
                colors.Add(DrawingHelpers.GetRgb(bim, x, y));
            }
        }
        return colors.Count;
    }

    internal static void DoWritePDF(
        PDDocument document,
        PDImageXObject ximage,
        JavaFile testResultsDir,
        string filename
    ) {
        var pdfFile = JavaCompat.NewJavaFile(testResultsDir, Support.TestPath("pdfbox", filename));
        var page = new PDPage();
        document.AddPage(page);
        using (var contentStream = new PDPageContentStream(
            document,
            page,
            PDPageContentStream.AppendMode.Append,
            false
        )) {
            contentStream.DrawImage(ximage, 150, 300);
            contentStream.DrawImage(ximage, 200, 350);
        }
        JavaAssertions.Equal(1, Count(document.GetPage(0).Resources.XObjectNames), null);
        document.Save(pdfFile);
        document.Dispose();
        document = Loader.LoadPDF(pdfFile);
        JavaAssertions.Equal(1, Count(document.GetPage(0).Resources.XObjectNames), null);
        new PDFRenderer(document).RenderImage(0);
        document.Dispose();
    }

    static int Count(IEnumerable<COSName> iterable) {
        int count = 0;
        foreach (var name in iterable) {
            count++;
        }
        return count;
    }

    public static void CheckIdent(Bitmap expectedImage, Bitmap actualImage) {
        string errMsg = "";
        expectedImage = ConvertToSRGB(expectedImage);
        actualImage = ConvertToSRGB(actualImage);
        var w = DrawingHelpers.GetImageWidth(expectedImage);
        var h = DrawingHelpers.GetImageHeight(expectedImage);
        JavaAssertions.Equal(w, DrawingHelpers.GetImageWidth(actualImage), null);
        JavaAssertions.Equal(h, DrawingHelpers.GetImageHeight(actualImage), null);
        for (int y = 0; y < h; ++y) {
            for (int x = 0; x < w; ++x) {
                if (DrawingHelpers.GetRgb(expectedImage, x, y) != DrawingHelpers.GetRgb(actualImage, x, y)) {
                    errMsg = JavaCompat.JavaStringFormat(
                        Support.TestPath("pdfbox", "(%d,%d) expected: <%08X> but was: <%08X>; "),
                        x,
                        y,
                        DrawingHelpers.GetRgb(expectedImage, x, y),
                        DrawingHelpers.GetRgb(actualImage, x, y)
                    );
                }
                JavaAssertions.Equal(
                    DrawingHelpers.GetRgb(expectedImage, x, y),
                    DrawingHelpers.GetRgb(actualImage, x, y),
                    Support.TestPath("pdfbox", errMsg)
                );
            }
        }
    }

    public static Bitmap ConvertToSRGB(Bitmap image) {
        if (DrawingHelpers.GetColorModel(image).ColorSpace.IsSrgb) {
            return image;
        }
        if (DrawingHelpers.GetRaster(image).DataBuffer.DataType == DrawingHelpers.DATA_BUFFER_TYPE_USHORT) {
            var width = DrawingHelpers.GetImageWidth(image);
            var hasAlpha = DrawingHelpers.GetColorModel(image).HasAlpha;
            var colorModel = new JavaDirectColorModel(
                DrawingHelpers.GetColorModel(image).ColorSpace,
                32,
                255,
                65280,
                16711680,
                -16777216,
                false,
                DrawingHelpers.DATA_BUFFER_TYPE_INT
            );
            var targetRaster = Support.CreatePackedRaster(
                DrawingHelpers.DATA_BUFFER_TYPE_INT,
                DrawingHelpers.GetImageWidth(image),
                DrawingHelpers.GetImageHeight(image),
                colorModel.GetMasks(),
                new PixelPoint(0, 0)
            );
            var image8Bit = DrawingHelpers.CreateImage(
                colorModel,
                targetRaster,
                false,
                new JavaHashtable<object, object>()
            );
            var sourceRaster = DrawingHelpers.GetRaster(image);
            int numShortPixelElements = hasAlpha ? 3 : 4;
            var pixelShort = new short[(numShortPixelElements * width)];
            var pixelInt = new int[width];
            for (int y = 0; y < DrawingHelpers.GetImageHeight(image); y++) {
                sourceRaster.GetDataElements(0, y, width, 1, pixelShort);
                int ptrShort = 0;
                for (int x = 0; x < width; x++) {
                    var r = pixelShort[ptrShort++] & 65535;
                    var g = pixelShort[ptrShort++] & 65535;
                    var b = pixelShort[ptrShort++] & 65535;
                    if (hasAlpha) {
                        ptrShort++;
                    }
                    var r8bit = Convert16To8Bit(r);
                    var g8bit = Convert16To8Bit(g);
                    var b8bit = Convert16To8Bit(b);
                    var v = ((r8bit | (g8bit << 8)) | (b8bit << 16)) | -16777216;
                    pixelInt[x] = v;
                }
                Support.SetDataElements(targetRaster, 0, y, width, 1, pixelInt);
            }
            image = image8Bit;
        }
        var destination = DrawingHelpers.CreateBitmap(
            DrawingHelpers.GetImageWidth(image),
            DrawingHelpers.GetImageHeight(image),
            DrawingHelpers.TYPE_INT_RGB
        );
        var op = new ColorConvertOp(DrawingHelpers.GetColorSpace(ColorSpace.CS_sRGB));
        return op.Filter(image, destination);
    }

    static int Convert16To8Bit(int v) {
        var output = v / (float)65535;
        return JavaCompat.MathRoundFloat(output * 255);
    }
}
