// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.PdModel.Graphics.Image;

public class PDImageXObjectTest {
    internal virtual void TestCreateFromFileByExtension() {
        TestCompareCreatedFileByExtensionWithCreatedByCCITTFactory(
            Support.TestPath("pdfbox", "ccittg4.tif")
        );
        TestCompareCreatedFileByExtensionWithCreatedByJPEGFactory(
            Support.TestPath("pdfbox", "jpeg.jpg")
        );
        TestCompareCreatedFileByExtensionWithCreatedByJPEGFactory(
            Support.TestPath("pdfbox", "jpegcmyk.jpg")
        );
        TestCompareCreatedFileByExtensionWithCreatedByLosslessFactory(
            Support.TestPath("pdfbox", "gif.gif")
        );
        TestCompareCreatedFileByExtensionWithCreatedByLosslessFactory(
            Support.TestPath("pdfbox", "gif-1bit-transparent.gif")
        );
        TestCompareCreatedFileByExtensionWithCreatedByLosslessFactory(
            Support.TestPath("pdfbox", "png_indexed_8bit_alpha.png")
        );
        TestCompareCreatedFileByExtensionWithCreatedByLosslessFactory(
            Support.TestPath("pdfbox", "png.png")
        );
        TestCompareCreatedFileByExtensionWithCreatedByLosslessFactory(
            Support.TestPath("pdfbox", "lzw.tif")
        );
    }

    internal virtual void TestCreateFromFile() {
        TestCompareCreatedFileWithCreatedByCCITTFactory(Support.TestPath("pdfbox", "ccittg4.tif"));
        TestCompareCreatedFileWithCreatedByJPEGFactory(Support.TestPath("pdfbox", "jpeg.jpg"));
        TestCompareCreatedFileWithCreatedByJPEGFactory(Support.TestPath("pdfbox", "jpegcmyk.jpg"));
        TestCompareCreatedFileWithCreatedByLosslessFactory(Support.TestPath("pdfbox", "gif.gif"));
        TestCompareCreatedFileWithCreatedByLosslessFactory(
            Support.TestPath("pdfbox", "gif-1bit-transparent.gif")
        );
        TestCompareCreatedFileWithCreatedByLosslessFactory(
            Support.TestPath("pdfbox", "png_indexed_8bit_alpha.png")
        );
        TestCompareCreatedFileWithCreatedByLosslessFactory(Support.TestPath("pdfbox", "png.png"));
        TestCompareCreatedFileWithCreatedByLosslessFactory(Support.TestPath("pdfbox", "lzw.tif"));
    }

    internal virtual void TestCreateFromFileByContent() {
        TestCompareCreateByContentWithCreatedByCCITTFactory(
            Support.TestPath("pdfbox", "ccittg4.tif")
        );
        TestCompareCreatedByContentWithCreatedByJPEGFactory(Support.TestPath("pdfbox", "jpeg.jpg"));
        TestCompareCreatedByContentWithCreatedByJPEGFactory(
            Support.TestPath("pdfbox", "jpegcmyk.jpg")
        );
        TestCompareCreatedByContentWithCreatedByLosslessFactory(
            Support.TestPath("pdfbox", "gif.gif")
        );
        TestCompareCreatedByContentWithCreatedByLosslessFactory(
            Support.TestPath("pdfbox", "gif-1bit-transparent.gif")
        );
        TestCompareCreatedByContentWithCreatedByLosslessFactory(
            Support.TestPath("pdfbox", "png_indexed_8bit_alpha.png")
        );
        TestCompareCreatedByContentWithCreatedByLosslessFactory(
            Support.TestPath("pdfbox", "png.png")
        );
        TestCompareCreatedByContentWithCreatedByLosslessFactory(
            Support.TestPath("pdfbox", "lzw.tif")
        );
    }

    internal virtual void TestCreateFromByteArray() {
        TestCompareCreatedFromByteArrayWithCreatedByCCITTFactory(
            Support.TestPath("pdfbox", "ccittg4.tif")
        );
        TestCompareCreatedFromByteArrayWithCreatedByJPEGFactory(
            Support.TestPath("pdfbox", "jpeg.jpg")
        );
        TestCompareCreatedFromByteArrayWithCreatedByJPEGFactory(
            Support.TestPath("pdfbox", "jpegcmyk.jpg")
        );
        TestCompareCreatedFromByteArrayWithCreatedByLosslessFactory(
            Support.TestPath("pdfbox", "gif.gif")
        );
        TestCompareCreatedFromByteArrayWithCreatedByLosslessFactory(
            Support.TestPath("pdfbox", "gif-1bit-transparent.gif")
        );
        TestCompareCreatedFromByteArrayWithCreatedByLosslessFactory(
            Support.TestPath("pdfbox", "png_indexed_8bit_alpha.png")
        );
        TestCompareCreatedFromByteArrayWithCreatedByLosslessFactory(
            Support.TestPath("pdfbox", "png.png")
        );
        TestCompareCreatedFromByteArrayWithCreatedByLosslessFactory(
            Support.TestPath("pdfbox", "lzw.tif")
        );
    }

    internal virtual void TestCreateFromByteArrayWithCustomFactory() {
        TestCompareCreatedFromByteArrayWithCreatedByCustomFactory(
            Support.TestPath("pdfbox", "gif.gif")
        );
        TestCompareCreatedFromByteArrayWithCreatedByCustomFactory(
            Support.TestPath("pdfbox", "gif-1bit-transparent.gif")
        );
        TestCompareCreatedFromByteArrayWithCreatedByCustomFactory(
            Support.TestPath("pdfbox", "lzw.tif")
        );
    }

    void TestCompareCreatedFileByExtensionWithCreatedByLosslessFactory(string filename) {
        using (var doc = new PDDocument())
        using (var @is = Support.ResourceStream(
            typeof(PDImageXObjectTest),
            Support.TestPath("pdfbox", filename)
        )) {
            var file = JavaCompat.NewJavaFile(
                Support.ResourceUri(
                    typeof(PDImageXObjectTest),
                    Support.TestPath("pdfbox", filename)
                )
            );
            var image = PDImageXObject.CreateFromFileByExtension(file, doc);
            var bim = DrawingHelpers.ReadImage(@is);
            var expectedImage = LosslessFactory.CreateFromImage(doc, bim);
            JavaAssertions.Equal(expectedImage.Suffix, image.Suffix, null);
            CheckIdentARGB(image.Image, expectedImage.Image);
        }
    }

    void TestCompareCreatedFileByExtensionWithCreatedByCCITTFactory(string filename) {
        using (var doc = new PDDocument()) {
            var file = JavaCompat.NewJavaFile(
                Support.ResourceUri(
                    typeof(PDImageXObjectTest),
                    Support.TestPath("pdfbox", filename)
                )
            );
            var image = PDImageXObject.CreateFromFileByExtension(file, doc);
            var expectedImage = CCITTFactory.CreateFromFile(doc, file);
            JavaAssertions.Equal(expectedImage.Suffix, image.Suffix, null);
            CheckIdentARGB(image.Image, expectedImage.Image);
        }
    }

    void TestCompareCreatedFileByExtensionWithCreatedByJPEGFactory(string filename) {
        var file = JavaCompat.NewJavaFile(
            Support.ResourceUri(typeof(PDImageXObjectTest), Support.TestPath("pdfbox", filename))
        );
        using (var doc = new PDDocument())
        using (var @is = JavaCompat.OpenFileInput(file)) {
            var image = PDImageXObject.CreateFromFileByExtension(file, doc);
            var expectedImage = JPEGFactory.CreateFromStream(doc, @is);
            JavaAssertions.Equal(expectedImage.Suffix, image.Suffix, null);
            CheckIdentARGB(image.Image, expectedImage.Image);
        }
    }

    void TestCompareCreatedFileWithCreatedByLosslessFactory(string filename) {
        using (var doc = new PDDocument())
        using (var @is = Support.ResourceStream(
            typeof(PDImageXObjectTest),
            Support.TestPath("pdfbox", filename)
        )) {
            var file = JavaCompat.NewJavaFile(
                Support.ResourceUri(
                    typeof(PDImageXObjectTest),
                    Support.TestPath("pdfbox", filename)
                )
            );
            var image = PDImageXObject.CreateFromFile(
                Support.TestPath("pdfbox", JavaCompat.FileGetAbsolutePath(file)),
                doc
            );
            var bim = DrawingHelpers.ReadImage(@is);
            var expectedImage = LosslessFactory.CreateFromImage(doc, bim);
            JavaAssertions.Equal(expectedImage.Suffix, image.Suffix, null);
            CheckIdentARGB(image.Image, expectedImage.Image);
        }
    }

    void TestCompareCreatedFileWithCreatedByCCITTFactory(string filename) {
        using (var doc = new PDDocument()) {
            var file = JavaCompat.NewJavaFile(
                Support.ResourceUri(
                    typeof(PDImageXObjectTest),
                    Support.TestPath("pdfbox", filename)
                )
            );
            var image = PDImageXObject.CreateFromFile(
                Support.TestPath("pdfbox", JavaCompat.FileGetAbsolutePath(file)),
                doc
            );
            var expectedImage = CCITTFactory.CreateFromFile(doc, file);
            JavaAssertions.Equal(expectedImage.Suffix, image.Suffix, null);
            CheckIdentARGB(image.Image, expectedImage.Image);
        }
    }

    void TestCompareCreatedFileWithCreatedByJPEGFactory(string filename) {
        var file = JavaCompat.NewJavaFile(
            Support.ResourceUri(typeof(PDImageXObjectTest), Support.TestPath("pdfbox", filename))
        );
        using (var doc = new PDDocument())
        using (var @is = JavaCompat.OpenFileInput(file)) {
            var image = PDImageXObject.CreateFromFile(
                Support.TestPath("pdfbox", JavaCompat.FileGetAbsolutePath(file)),
                doc
            );
            var expectedImage = JPEGFactory.CreateFromStream(doc, @is);
            JavaAssertions.Equal(expectedImage.Suffix, image.Suffix, null);
            CheckIdentARGB(image.Image, expectedImage.Image);
        }
    }

    void TestCompareCreatedByContentWithCreatedByLosslessFactory(string filename) {
        using (var doc = new PDDocument())
        using (var @is = Support.ResourceStream(
            typeof(PDImageXObjectTest),
            Support.TestPath("pdfbox", filename)
        )) {
            var file = JavaCompat.NewJavaFile(
                Support.ResourceUri(
                    typeof(PDImageXObjectTest),
                    Support.TestPath("pdfbox", filename)
                )
            );
            var image = PDImageXObject.CreateFromFileByContent(file, doc);
            var bim = DrawingHelpers.ReadImage(@is);
            var expectedImage = LosslessFactory.CreateFromImage(doc, bim);
            JavaAssertions.Equal(expectedImage.Suffix, image.Suffix, null);
            CheckIdentARGB(image.Image, expectedImage.Image);
        }
    }

    void TestCompareCreateByContentWithCreatedByCCITTFactory(string filename) {
        using (var doc = new PDDocument()) {
            var file = JavaCompat.NewJavaFile(
                Support.ResourceUri(
                    typeof(PDImageXObjectTest),
                    Support.TestPath("pdfbox", filename)
                )
            );
            var image = PDImageXObject.CreateFromFileByContent(file, doc);
            var expectedImage = CCITTFactory.CreateFromFile(doc, file);
            JavaAssertions.Equal(expectedImage.Suffix, image.Suffix, null);
            CheckIdentARGB(image.Image, expectedImage.Image);
        }
    }

    void TestCompareCreatedByContentWithCreatedByJPEGFactory(string filename) {
        var file = JavaCompat.NewJavaFile(
            Support.ResourceUri(typeof(PDImageXObjectTest), Support.TestPath("pdfbox", filename))
        );
        using (var doc = new PDDocument())
        using (var @is = JavaCompat.OpenFileInput(file)) {
            var image = PDImageXObject.CreateFromFileByContent(file, doc);
            var expectedImage = JPEGFactory.CreateFromStream(doc, @is);
            JavaAssertions.Equal(expectedImage.Suffix, image.Suffix, null);
            CheckIdentARGB(image.Image, expectedImage.Image);
        }
    }

    void TestCompareCreatedFromByteArrayWithCreatedByLosslessFactory(string filename) {
        var file = JavaCompat.NewJavaFile(
            Support.ResourceUri(typeof(PDImageXObjectTest), Support.TestPath("pdfbox", filename))
        );
        using (var doc = new PDDocument())
        using (var is1 = Support.ResourceStream(
            typeof(PDImageXObjectTest),
            Support.TestPath("pdfbox", filename)
        ))
        using (var is2 = JavaCompat.OpenFileInput(file)) {
            var byteArray = IOUtils.ToByteArray(is2);
            var image = PDImageXObject.CreateFromByteArray(doc, byteArray, (string)null);
            var bim = DrawingHelpers.ReadImage(is1);
            var expectedImage = LosslessFactory.CreateFromImage(doc, bim);
            JavaAssertions.Equal(expectedImage.Suffix, image.Suffix, null);
            CheckIdentARGB(image.Image, expectedImage.Image);
        }
    }

    void TestCompareCreatedFromByteArrayWithCreatedByCCITTFactory(string filename) {
        var file = JavaCompat.NewJavaFile(
            Support.ResourceUri(typeof(PDImageXObjectTest), Support.TestPath("pdfbox", filename))
        );
        using (var doc = new PDDocument())
        using (var @is = JavaCompat.OpenFileInput(file)) {
            var byteArray = IOUtils.ToByteArray(@is);
            var image = PDImageXObject.CreateFromByteArray(doc, byteArray, (string)null);
            var expectedImage = CCITTFactory.CreateFromFile(doc, file);
            JavaAssertions.Equal(expectedImage.Suffix, image.Suffix, null);
            CheckIdentARGB(image.Image, expectedImage.Image);
        }
    }

    void TestCompareCreatedFromByteArrayWithCreatedByJPEGFactory(string filename) {
        var file = JavaCompat.NewJavaFile(
            Support.ResourceUri(typeof(PDImageXObjectTest), Support.TestPath("pdfbox", filename))
        );
        using (var doc = new PDDocument())
        using (var is1 = JavaCompat.OpenFileInput(file))
        using (var is2 = JavaCompat.OpenFileInput(file)) {
            var byteArray = IOUtils.ToByteArray(is1);
            var image = PDImageXObject.CreateFromByteArray(doc, byteArray, (string)null);
            var expectedImage = JPEGFactory.CreateFromStream(doc, is2);
            JavaAssertions.Equal(expectedImage.Suffix, image.Suffix, null);
            CheckIdentARGB(image.Image, expectedImage.Image);
        }
    }

    void TestCompareCreatedFromByteArrayWithCreatedByCustomFactory(string filename) {
        var file = JavaCompat.NewJavaFile(
            Support.ResourceUri(typeof(PDImageXObjectTest), Support.TestPath("pdfbox", filename))
        );
        using (var doc = new PDDocument())
        using (var @is = JavaCompat.OpenFileInput(file)) {
            var byteArray = IOUtils.ToByteArray(@is);
            CustomFactory customFactory = AlphaFlattenedJPEGFactory;
            var image = PDImageXObject.CreateFromByteArray(
                doc,
                byteArray,
                Support.TestPath("pdfbox", filename),
                customFactory
            );
            var expectedImage = AlphaFlattenedJPEGFactory(doc, byteArray);
            JavaAssertions.Equal(expectedImage.Suffix, image.Suffix, null);
            CheckIdentARGB(image.Image, expectedImage.Image);
        }
    }

    void CheckIdentARGB(Bitmap expectedImage, Bitmap actualImage) {
        string errMsg = "";
        var w = DrawingHelpers.GetImageWidth(expectedImage);
        var h = DrawingHelpers.GetImageHeight(expectedImage);
        JavaAssertions.Equal(w, DrawingHelpers.GetImageWidth(actualImage), null);
        JavaAssertions.Equal(h, DrawingHelpers.GetImageHeight(actualImage), null);
        for (int y = 0; y < h; ++y) {
            for (int x = 0; x < w; ++x) {
                if (DrawingHelpers.GetRgb(expectedImage, x, y) != DrawingHelpers.GetRgb(actualImage, x, y)) {
                    errMsg = JavaCompat.JavaStringFormat(
                        "(%d,%d) %06X != %06X",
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

    PDImageXObject AlphaFlattenedJPEGFactory(PDDocument document, byte[] byteArray) {
        var bais = JavaCompat.NewMemoryStream(byteArray);
        var bim = DrawingHelpers.ReadImage(bais);
        if (Support.IsAlphaPremultiplied(bim)) {
            var colorModel = DrawingHelpers.GetColorModel(bim);
            var raster = Support.CopyImageData(bim, (Raster)null);
            bim = DrawingHelpers.CreateImage(
                colorModel,
                raster,
                false,
                (JavaHashtable<object, object>)null
            );
        }
        var flattened = DrawingHelpers.CreateBitmap(
            DrawingHelpers.GetImageWidth(bim),
            DrawingHelpers.GetImageHeight(bim),
            DrawingHelpers.TYPE_INT_RGB
        );
        var g = DrawingHelpers.CreateGraphics(flattened);
        g.Composite = AlphaComposite.GetInstance(AlphaComposite.SRC_OVER, 1f);
        g.Color = RgbColor.White;
        g.FillRect(
            0,
            0,
            DrawingHelpers.GetImageWidth(flattened),
            DrawingHelpers.GetImageHeight(flattened)
        );
        g.DrawImage(bim, 0, 0, (object)null);
        g.Dispose();
        return JPEGFactory.CreateFromImage(document, flattened);
    }

    [Xunit.Fact]
    public void __Upstream_2113068057_a7a5fa15a4429c2c() {
        try {
            TestCreateFromByteArray();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0136517146_c9f83d829632aab8() {
        try {
            TestCreateFromByteArrayWithCustomFactory();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0572493460_b323f1a5fc8526da() {
        try {
            TestCreateFromFile();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3069720558_4bda8b8f5f50d7fe() {
        try {
            TestCreateFromFileByContent();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3448444532_463c31aa5f3b341b() {
        try {
            TestCreateFromFileByExtension();
        } finally { }
    }
}
