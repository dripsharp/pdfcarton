// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.PdModel.Graphics.Color;
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;
using Xunit;

namespace DripSharp.PdfCarton.PdModel.Graphics.Image;

public class JPEGFactoryTest {
    static readonly JavaFile TESTRESULTSDIR;

    internal static void SetUp() {
        Support.Mkdirs(TESTRESULTSDIR);
    }

    [Fact]
    public void TestCreateFromStream() {
        using (var document = new PDDocument())
        using (var is1 = Support.ResourceStream(
            typeof(JPEGFactoryTest),
            Support.TestPath("pdfbox", "jpeg.jpg")
        ))
        using (var is2 = Support.ResourceStream(
            typeof(JPEGFactoryTest),
            Support.TestPath("pdfbox", "jpeg.jpg")
        )) {
            var ximage = JPEGFactory.CreateFromStream(document, is1);
            ValidateXImage.Validate(
                ximage,
                8,
                344,
                287,
                "jpg",
                Support.TestPath("pdfbox", PDDeviceRGB.Instance.Name)
            );
            ValidateXImage.DoWritePDF(
                document,
                ximage,
                TESTRESULTSDIR,
                Support.TestPath("pdfbox", "jpegrgbstream.pdf")
            );
            CheckJpegStream(TESTRESULTSDIR, Support.TestPath("pdfbox", "jpegrgbstream.pdf"), is2);
        }
    }

    [Fact]
    public void TestCreateFromStreamCMYK() {
        using (var is1 = Support.ResourceStream(
            typeof(JPEGFactoryTest),
            Support.TestPath("pdfbox", "jpegcmyk.jpg")
        ))
        using (var is2 = Support.ResourceStream(
            typeof(JPEGFactoryTest),
            Support.TestPath("pdfbox", "jpegcmyk.jpg")
        )) {
            var document = new PDDocument();
            var ximage = JPEGFactory.CreateFromStream(document, is1);
            ValidateXImage.Validate(
                ximage,
                8,
                343,
                287,
                "jpg",
                Support.TestPath("pdfbox", PDDeviceCMYK.Instance.Name)
            );
            ValidateXImage.DoWritePDF(
                document,
                ximage,
                TESTRESULTSDIR,
                Support.TestPath("pdfbox", "jpegcmykstream.pdf")
            );
            CheckJpegStream(TESTRESULTSDIR, Support.TestPath("pdfbox", "jpegcmykstream.pdf"), is2);
        }
    }

    [Fact]
    public void TestCreateFromStream256() {
        using (var is1 = Support.ResourceStream(
            typeof(JPEGFactoryTest),
            Support.TestPath("pdfbox", "jpeg256.jpg")
        ))
        using (var is2 = Support.ResourceStream(
            typeof(JPEGFactoryTest),
            Support.TestPath("pdfbox", "jpeg256.jpg")
        )) {
            var document = new PDDocument();
            var ximage = JPEGFactory.CreateFromStream(document, is1);
            ValidateXImage.Validate(
                ximage,
                8,
                344,
                287,
                "jpg",
                Support.TestPath("pdfbox", PDDeviceGray.Instance.Name)
            );
            ValidateXImage.DoWritePDF(
                document,
                ximage,
                TESTRESULTSDIR,
                Support.TestPath("pdfbox", "jpeg256stream.pdf")
            );
            CheckJpegStream(TESTRESULTSDIR, Support.TestPath("pdfbox", "jpeg256stream.pdf"), is2);
        }
    }

    [Fact]
    public void TestCreateFromImageRGB() {
        using (var @is = Support.ResourceStream(
            typeof(JPEGFactoryTest),
            Support.TestPath("pdfbox", "jpeg.jpg")
        )) {
            var document = new PDDocument();
            var image = DrawingHelpers.ReadImage(@is);
            JavaAssertions.Equal(3, DrawingHelpers.GetColorModel(image).NumberOfComponents, null);
            var ximage = JPEGFactory.CreateFromImage(document, image);
            ValidateXImage.Validate(
                ximage,
                8,
                344,
                287,
                "jpg",
                Support.TestPath("pdfbox", PDDeviceRGB.Instance.Name)
            );
            ValidateXImage.DoWritePDF(
                document,
                ximage,
                TESTRESULTSDIR,
                Support.TestPath("pdfbox", "jpegrgb.pdf")
            );
        }
    }

    [Fact]
    public void TestCreateFromImage256() {
        using (var @is = Support.ResourceStream(
            typeof(JPEGFactoryTest),
            Support.TestPath("pdfbox", "jpeg256.jpg")
        )) {
            var document = new PDDocument();
            var image = DrawingHelpers.ReadImage(@is);
            JavaAssertions.Equal(1, DrawingHelpers.GetColorModel(image).NumberOfComponents, null);
            var ximage = JPEGFactory.CreateFromImage(document, image);
            ValidateXImage.Validate(
                ximage,
                8,
                344,
                287,
                "jpg",
                Support.TestPath("pdfbox", PDDeviceGray.Instance.Name)
            );
            ValidateXImage.DoWritePDF(
                document,
                ximage,
                TESTRESULTSDIR,
                Support.TestPath("pdfbox", "jpeg256.pdf")
            );
        }
    }

    [Fact]
    public void TestCreateFromImageINT_ARGB() {
        if (JavaCompat.GetProperty(Support.TestPath("pdfbox", "java.runtime.name"))
                == "OpenJDK Runtime Environment"
            && (JavaCompat.GetProperty(Support.TestPath("pdfbox", "java.specification.version"))
                    == "1.6"
                || JavaCompat.GetProperty(Support.TestPath("pdfbox", "java.specification.version"))
                    == "1.7"
                || JavaCompat.GetProperty(Support.TestPath("pdfbox", "java.specification.version"))
                    == "1.8"
            )
        ) {
            return;
        }
        using (var @is = Support.ResourceStream(
            typeof(JPEGFactoryTest),
            Support.TestPath("pdfbox", "jpeg.jpg")
        )) {
            var document = new PDDocument();
            var image = DrawingHelpers.ReadImage(@is);
            var width = DrawingHelpers.GetImageWidth(image);
            var height = DrawingHelpers.GetImageHeight(image);
            var argbImage =
                DrawingHelpers.CreateBitmap(width, height, DrawingHelpers.TYPE_INT_ARGB);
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
            var ximage = JPEGFactory.CreateFromImage(document, argbImage);
            ValidateXImage.Validate(
                ximage,
                8,
                width,
                height,
                "jpg",
                Support.TestPath("pdfbox", PDDeviceRGB.Instance.Name)
            );
            JavaAssertions.NotNull(ximage.SoftMask, null);
            ValidateXImage.Validate(
                ximage.SoftMask,
                8,
                width,
                height,
                "jpg",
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
                Support.TestPath("pdfbox", "jpeg-intargb.pdf")
            );
        }
    }

    [Fact]
    public void TestCreateFromImage4BYTE_ABGR() {
        if (JavaCompat.GetProperty(Support.TestPath("pdfbox", "java.runtime.name"))
                == "OpenJDK Runtime Environment"
            && (JavaCompat.GetProperty(Support.TestPath("pdfbox", "java.specification.version"))
                    == "1.6"
                || JavaCompat.GetProperty(Support.TestPath("pdfbox", "java.specification.version"))
                    == "1.7"
                || JavaCompat.GetProperty(Support.TestPath("pdfbox", "java.specification.version"))
                    == "1.8"
            )
        ) {
            return;
        }
        using (var @is = Support.ResourceStream(
            typeof(JPEGFactoryTest),
            Support.TestPath("pdfbox", "jpeg.jpg")
        )) {
            var document = new PDDocument();
            var image = DrawingHelpers.ReadImage(@is);
            var width = DrawingHelpers.GetImageWidth(image);
            var height = DrawingHelpers.GetImageHeight(image);
            var argbImage =
                DrawingHelpers.CreateBitmap(width, height, DrawingHelpers.TYPE_4BYTE_ABGR);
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
            var ximage = JPEGFactory.CreateFromImage(document, argbImage);
            ValidateXImage.Validate(
                ximage,
                8,
                width,
                height,
                "jpg",
                Support.TestPath("pdfbox", PDDeviceRGB.Instance.Name)
            );
            JavaAssertions.NotNull(ximage.SoftMask, null);
            ValidateXImage.Validate(
                ximage.SoftMask,
                8,
                width,
                height,
                "jpg",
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
                Support.TestPath("pdfbox", "jpeg-4bargb.pdf")
            );
        }
    }

    [Fact]
    public void TestCreateFromImageUSHORT_555_RGB() {
        if (JavaCompat.GetProperty(Support.TestPath("pdfbox", "java.runtime.name"))
                == "OpenJDK Runtime Environment"
            && (JavaCompat.GetProperty(Support.TestPath("pdfbox", "java.specification.version"))
                    == "1.6"
                || JavaCompat.GetProperty(Support.TestPath("pdfbox", "java.specification.version"))
                    == "1.7"
                || JavaCompat.GetProperty(Support.TestPath("pdfbox", "java.specification.version"))
                    == "1.8"
            )
        ) {
            return;
        }
        using (var @is = Support.ResourceStream(
            typeof(JPEGFactoryTest),
            Support.TestPath("pdfbox", "jpeg.jpg")
        )) {
            var document = new PDDocument();
            var image = DrawingHelpers.ReadImage(@is);
            var width = DrawingHelpers.GetImageWidth(image);
            var height = DrawingHelpers.GetImageHeight(image);
            var rgbImage = DrawingHelpers.CreateBitmap(width, height, DrawingHelpers.TYPE_INT_RGB);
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
            var ximage = JPEGFactory.CreateFromImage(document, rgbImage);
            ValidateXImage.Validate(
                ximage,
                8,
                width,
                height,
                "jpg",
                Support.TestPath("pdfbox", PDDeviceRGB.Instance.Name)
            );
            JavaAssertions.Null(ximage.SoftMask, null);
            ValidateXImage.DoWritePDF(
                document,
                ximage,
                TESTRESULTSDIR,
                Support.TestPath("pdfbox", "jpeg-ushort555rgb.pdf")
            );
        }
    }

    [Fact]
    public void TestPDFBox5137() {
        var ba = JavaCompat.ReadAllBytes(
            Support.TestPath(
                "pdfbox",
                JavaCompat.PathOf(
                    Support.TestPath("pdfbox", "target/imgs"),
                    "PDFBOX-5196-lotus.jpg"
                )
            )
        );
        var document = new PDDocument();
        var ximage = JPEGFactory.CreateFromByteArray(document, ba);
        ValidateXImage.Validate(
            ximage,
            8,
            500,
            500,
            "jpg",
            Support.TestPath("pdfbox", PDDeviceRGB.Instance.Name)
        );
        ValidateXImage.DoWritePDF(
            document,
            ximage,
            TESTRESULTSDIR,
            Support.TestPath("pdfbox", "PDFBOX-5196-lotus.pdf")
        );
        CheckJpegStream(
            TESTRESULTSDIR,
            Support.TestPath("pdfbox", "PDFBOX-5196-lotus.pdf"),
            JavaCompat.NewMemoryStream(ba)
        );
    }

    void CheckJpegStream(JavaFile testResultsDir, string filename, Stream expected) {
        using (var doc = Loader.LoadPDF(
            JavaCompat.NewJavaFile(testResultsDir, Support.TestPath("pdfbox", filename))
        )) {
            var img =
                (PDImageXObject)doc.GetPage(0).Resources.GetXObject(COSName.GetPDFName("Im1"));
            using (var dctStream = img.CreateInputStream(JavaCompat.AsList(COSName.DctDecode.Value))) {
                JavaAssertions.Equal(
                    IOUtils.ToByteArray(expected),
                    IOUtils.ToByteArray(dctStream),
                    null
                );
            }
        }
    }

    static JPEGFactoryTest() {
        TESTRESULTSDIR =
            Support.TestFile(Support.TestPath("pdfbox", "target/test-output/graphics"));
        SetUp();
    }
}
