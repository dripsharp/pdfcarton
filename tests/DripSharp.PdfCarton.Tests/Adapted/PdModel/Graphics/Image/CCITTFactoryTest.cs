// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.Imaging;
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.PdfCarton.PdModel.Graphics.Color;
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;
using SkiaSharp;
using Xunit;

namespace DripSharp.PdfCarton.PdModel.Graphics.Image;

public class CCITTFactoryTest {
    static readonly JavaFile TESTRESULTSDIR;

    internal static void SetUp() {
        Support.Mkdirs(TESTRESULTSDIR);
    }

    [Fact]
    public void TestCreateFromRandomAccessSingle() {
        string tiffG3Path = "src/test/resources/org/apache/pdfbox/pdmodel/graphics/image/ccittg3.tif";
        string tiffG4Path = "src/test/resources/org/apache/pdfbox/pdmodel/graphics/image/ccittg4.tif";
        using (var document = new PDDocument()) {
            var ximage3 = CCITTFactory.CreateFromFile(
                document,
                Support.TestFile(Support.TestPath("pdfbox", tiffG3Path))
            );
            ValidateXImage.Validate(
                ximage3,
                1,
                344,
                287,
                "tiff",
                Support.TestPath("pdfbox", PDDeviceGray.Instance.Name)
            );
            var bim3 =
                DrawingHelpers.ReadImage(Support.TestFile(Support.TestPath("pdfbox", tiffG3Path)));
            ValidateXImage.CheckIdent(bim3, ximage3.GetOpaqueImage(default, 1));
            var page = new PDPage(PDRectangle.A4);
            document.AddPage(page);
            using (var contentStream = new PDPageContentStream(
                document,
                page,
                PDPageContentStream.AppendMode.Append,
                false
            )) {
                contentStream.DrawImage(ximage3, 0, 0, ximage3.Width, ximage3.Height);
            }
            var ximage4 = CCITTFactory.CreateFromFile(
                document,
                Support.TestFile(Support.TestPath("pdfbox", tiffG4Path))
            );
            ValidateXImage.Validate(
                ximage4,
                1,
                344,
                287,
                "tiff",
                Support.TestPath("pdfbox", PDDeviceGray.Instance.Name)
            );
            var bim4 =
                DrawingHelpers.ReadImage(Support.TestFile(Support.TestPath("pdfbox", tiffG3Path)));
            ValidateXImage.CheckIdent(bim4, ximage4.GetOpaqueImage(default, 1));
            page = new PDPage(PDRectangle.A4);
            document.AddPage(page);
            using (var contentStream = new PDPageContentStream(
                document,
                page,
                PDPageContentStream.AppendMode.Append,
                false
            )) {
                contentStream.DrawImage(ximage4, 0, 0);
            }
            document.Save(
                Support.TestPath(
                    "pdfbox",
                    $"{JavaCompat.StringValueOf(TESTRESULTSDIR)}/singletiff.pdf"
                )
            );
        }

        using (var document = Loader.LoadPDF(
            JavaCompat.NewJavaFile(TESTRESULTSDIR, Support.TestPath("pdfbox", "singletiff.pdf"))
        )) {
            JavaAssertions.Equal(2, document.NumberOfPages, null);
        }
    }

    [Fact]
    public void TestCreateFromRandomAccessMulti() {
        string tiffPath = "src/test/resources/org/apache/pdfbox/pdmodel/graphics/image/ccittg4multi.tif";
        using (var @is = ImageIO.CreateImageInputStream(
            Support.TestFile(Support.TestPath("pdfbox", tiffPath))
        )) {
            var imageReader = Support.GetImageReaders(@is).Next();
            imageReader.SetInput(@is);
            var countTiffImages = Support.ImageCount(imageReader);
            JavaAssertions.True(countTiffImages > 1, null);
            using (var document = new PDDocument()) {
                int pdfPageNum = 0;
                while (true) {
                    var ximage = CCITTFactory.CreateFromFile(
                        document,
                        Support.TestFile(Support.TestPath("pdfbox", tiffPath)),
                        pdfPageNum
                    );
                    if (ximage == null) {
                        break;
                    }
                    var bim = imageReader.Read(pdfPageNum, null);
                    ValidateXImage.Validate(
                        ximage,
                        1,
                        DrawingHelpers.GetImageWidth(bim),
                        DrawingHelpers.GetImageHeight(bim),
                        "tiff",
                        Support.TestPath("pdfbox", PDDeviceGray.Instance.Name)
                    );
                    ValidateXImage.CheckIdent(bim, ximage.GetOpaqueImage(default, 1));
                    var page = new PDPage(PDRectangle.A4);
                    var fX = ximage.Width / page.MediaBox.Width;
                    var fY = ximage.Height / page.MediaBox.Height;
                    var factor = Math.Max(fX, fY);
                    document.AddPage(page);
                    using (var contentStream = new PDPageContentStream(
                        document,
                        page,
                        PDPageContentStream.AppendMode.Append,
                        false
                    )) {
                        contentStream.DrawImage(
                            ximage,
                            0,
                            0,
                            ximage.Width / factor,
                            ximage.Height / factor
                        );
                    }
                    ++pdfPageNum;
                }
                JavaAssertions.Equal(countTiffImages, pdfPageNum, null);
                document.Save(
                    Support.TestPath(
                        "pdfbox",
                        $"{JavaCompat.StringValueOf(TESTRESULTSDIR)}/multitiff.pdf"
                    )
                );
            }

            using (var document = Loader.LoadPDF(
                JavaCompat.NewJavaFile(
                    TESTRESULTSDIR,
                    Support.TestPath("pdfbox", "multitiff.pdf")
                ),
                (string)null
            )) {
                JavaAssertions.Equal(countTiffImages, document.NumberOfPages, null);
            }
            imageReader.Dispose();
        }
    }

    [Fact]
    public void TestCreateFromBufferedImage() {
        string tiffG4Path = "src/test/resources/org/apache/pdfbox/pdmodel/graphics/image/ccittg4.tif";
        using (var document = new PDDocument()) {
            var bim =
                DrawingHelpers.ReadImage(Support.TestFile(Support.TestPath("pdfbox", tiffG4Path)));
            var ximage3 = CCITTFactory.CreateFromImage(document, bim);
            ValidateXImage.Validate(
                ximage3,
                1,
                344,
                287,
                "tiff",
                Support.TestPath("pdfbox", PDDeviceGray.Instance.Name)
            );
            ValidateXImage.CheckIdent(bim, ximage3.GetOpaqueImage(default, 1));
            var page = new PDPage(PDRectangle.A4);
            document.AddPage(page);
            using (var contentStream = new PDPageContentStream(
                document,
                page,
                PDPageContentStream.AppendMode.Append,
                false
            )) {
                contentStream.DrawImage(ximage3, 0, 0, ximage3.Width, ximage3.Height);
            }
            document.Save(
                Support.TestPath(
                    "pdfbox",
                    $"{JavaCompat.StringValueOf(TESTRESULTSDIR)}/singletifffrombi.pdf"
                )
            );
        }

        using (var document = Loader.LoadPDF(
            JavaCompat.NewJavaFile(
                TESTRESULTSDIR,
                Support.TestPath("pdfbox", "singletifffrombi.pdf")
            )
        )) {
            JavaAssertions.Equal(1, document.NumberOfPages, null);
        }
    }

    [Fact]
    public void TestCreateFromBufferedChessImage() {
        using (var document = new PDDocument()) {
            var bim = DrawingHelpers.CreateBitmap(343, 287, DrawingHelpers.TYPE_BYTE_BINARY);
            JavaAssertions.NotEqual(
                DrawingHelpers.GetImageWidth(bim) / 8 * 8,
                DrawingHelpers.GetImageWidth(bim),
                null
            );
            int col = 0;
            for (int x = 0; x < DrawingHelpers.GetImageWidth(bim); ++x) {
                for (int y = 0; y < DrawingHelpers.GetImageHeight(bim); ++y) {
                    DrawingHelpers.SetRgb(bim, x, y, col & 16777215);
                    col = ~col;
                }
            }
            var ximage3 = CCITTFactory.CreateFromImage(document, bim);
            ValidateXImage.Validate(
                ximage3,
                1,
                343,
                287,
                "tiff",
                Support.TestPath("pdfbox", PDDeviceGray.Instance.Name)
            );
            ValidateXImage.CheckIdent(bim, ximage3.GetOpaqueImage(default, 1));
            var page = new PDPage(PDRectangle.A4);
            document.AddPage(page);
            using (var contentStream = new PDPageContentStream(
                document,
                page,
                PDPageContentStream.AppendMode.Append,
                false
            )) {
                contentStream.DrawImage(ximage3, 0, 0, ximage3.Width, ximage3.Height);
            }
            document.Save(
                Support.TestPath(
                    "pdfbox",
                    $"{JavaCompat.StringValueOf(TESTRESULTSDIR)}/singletifffromchessbi.pdf"
                )
            );
        }

        using (var document = Loader.LoadPDF(
            JavaCompat.NewJavaFile(
                TESTRESULTSDIR,
                Support.TestPath("pdfbox", "singletifffromchessbi.pdf")
            )
        )) {
            JavaAssertions.Equal(1, document.NumberOfPages, null);
        }
    }

    [Fact]
    public void TestCreateFromFileLock() {
        string tiffG3Path = "src/test/resources/org/apache/pdfbox/pdmodel/graphics/image/ccittg3.tif";
        var copiedTiffFile =
            JavaCompat.NewJavaFile(TESTRESULTSDIR, Support.TestPath("pdfbox", "ccittg3.tif"));
        JavaCompat.Copy(
            JavaCompat.FileToPath(Support.TestFile(Support.TestPath("pdfbox", tiffG3Path))),
            JavaCompat.FileToPath(copiedTiffFile),
            new object()
        );

        using (var document = new PDDocument()) {
            CCITTFactory.CreateFromFile(document, copiedTiffFile);
            JavaAssertions.True(JavaCompat.FileDelete(copiedTiffFile), null);
        }
    }

    [Fact]
    public void TestCreateFromFileNumberLock() {
        string tiffG3Path = "src/test/resources/org/apache/pdfbox/pdmodel/graphics/image/ccittg3.tif";
        var copiedTiffFile =
            JavaCompat.NewJavaFile(TESTRESULTSDIR, Support.TestPath("pdfbox", "ccittg3n.tif"));
        JavaCompat.Copy(
            JavaCompat.FileToPath(Support.TestFile(Support.TestPath("pdfbox", tiffG3Path))),
            JavaCompat.FileToPath(copiedTiffFile),
            new object()
        );

        using (var document = new PDDocument()) {
            CCITTFactory.CreateFromFile(document, copiedTiffFile, 0);
            JavaAssertions.True(JavaCompat.FileDelete(copiedTiffFile), null);
        }
    }

    [Fact]
    public void TestByteShortPaddedWithGarbage() {
        using (var document = new PDDocument()) {
            string basePath =
                "src/test/resources/org/apache/pdfbox/pdmodel/graphics/image/ccittg3-garbage-padded-fields";
            foreach (var ext in JavaCompat.AsList(".tif", "-bigendian.tif")) {
                var tiffPath = $"{basePath}{ext}";
                var ximage3 = CCITTFactory.CreateFromFile(
                    document,
                    Support.TestFile(Support.TestPath("pdfbox", tiffPath))
                );
                ValidateXImage.Validate(
                    ximage3,
                    1,
                    344,
                    287,
                    "tiff",
                    Support.TestPath("pdfbox", PDDeviceGray.Instance.Name)
                );
            }
        }
    }

    [Fact]
    public void TestFillOrder2() {
        byte[] ba;
        using (var @is = JavaCompat.OpenUrlStream(
            JavaCompat.NewUri(
                Support.TestPath(
                    "pdfbox",
                    "https://issues.apache.org/jira/secure/attachment/12558110/Wing.tif"
                )
            )
        )) {
            ba = IOUtils.ToByteArray(@is);
        }

        using (var document = new PDDocument()) {
            var ximg = CCITTFactory.CreateFromByteArray(document, ba);
            ValidateXImage.Validate(
                ximg,
                1,
                4575,
                2232,
                "tiff",
                Support.TestPath("pdfbox", PDDeviceGray.Instance.Name)
            );
            var bim = DrawingHelpers.ReadImage(JavaCompat.NewMemoryStream(ba));
            ValidateXImage.CheckIdent(bim, ximg.GetOpaqueImage(default, 1));
            var page = new PDPage(PDRectangle.A4);
            document.AddPage(page);
            using (var contentStream = new PDPageContentStream(
                document,
                page,
                PDPageContentStream.AppendMode.Append,
                false
            )) {
                contentStream.DrawImage(ximg, 0, 0, ximg.Width / 8, ximg.Height / 8);
            }
            document.Save(
                Support.TestPath("pdfbox", $"{JavaCompat.StringValueOf(TESTRESULTSDIR)}/Wing.pdf")
            );
        }

        using (var document = Loader.LoadPDF(
            JavaCompat.NewJavaFile(TESTRESULTSDIR, Support.TestPath("pdfbox", "Wing.pdf"))
        )) {
            JavaAssertions.Equal(1, document.NumberOfPages, null);
        }
    }

    static CCITTFactoryTest() {
        TESTRESULTSDIR =
            Support.TestFile(Support.TestPath("pdfbox", "target/test-output/graphics"));
        SetUp();
    }
}
