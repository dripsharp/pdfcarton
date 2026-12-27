// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.PdModel;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.PdfCarton.PdModel.Font;
using DripSharp.PdfCarton.PdModel.Graphics.Color;
using DripSharp.PdfCarton.PdModel.Graphics.Image;
using DripSharp.PdfCarton.PdModel.Interactive.Annotations;
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;
using Xunit;

namespace DripSharp.PdfCarton.Cos;

public class TestCOSIncrement {
    internal static void Init() {
        Support.Mkdirs(Support.TestFile(Support.TestPath("pdfbox", "target/test-output")));
    }

    [Fact]
    public void TestIncrementallyCreateDocument() {
        var documentData = new byte[0];
        using (var documentOutput = new JavaByteArrayOutputStream())
        using (var document = JavaAssertions.DoesNotThrow(
            () => new PDDocument(),
            Support.TestPath("pdfbox", "Creating the document failed.")
        )) {
            document.AddPage(new PDPage(new PDRectangle(100, 100)));
            document.Save(documentOutput);
            documentData = documentOutput.ToArray();
        }

        using (var documentOutput = new JavaByteArrayOutputStream())
        using (var document = LoadDocument(documentData)) {
            JavaAssertions.Equal(
                1,
                document.NumberOfPages,
                Support.TestPath("pdfbox", "Document should have contained 1 page.")
            );
            document.AddPage(new PDPage(new PDRectangle(200, 200)));
            document.AddPage(new PDPage(new PDRectangle(100, 100)));
            document.SaveIncremental(documentOutput);
            documentData = documentOutput.ToArray();
        }

        using (var documentOutput = new JavaByteArrayOutputStream())
        using (var document = LoadDocument(documentData)) {
            JavaAssertions.Equal(
                3,
                document.NumberOfPages,
                Support.TestPath("pdfbox", "Document should have contained 3 pages.")
            );
            document.RemovePage(document.GetPage(1));
            document.SaveIncremental(documentOutput);
            documentData = documentOutput.ToArray();
        }

        using (var documentOutput = new JavaByteArrayOutputStream())
        using (var document = LoadDocument(documentData)) {
            JavaAssertions.NotEqual(
                (float)200,
                document.GetPage(1).MediaBox.Width,
                Support.TestPath("pdfbox", "Page 2 removal failed.")
            );
            JavaAssertions.Equal(
                2,
                document.NumberOfPages,
                Support.TestPath("pdfbox", "Document should have contained 2 pages.")
            );
            JavaAssertions.False(
                document.GetPage(0).HasContents,
                Support.TestPath("pdfbox", "Page 1 should not have had contents.")
            );
            JavaAssertions.Null(
                document.GetPage(0).Resources,
                "Page 1 should not have contained resources"
            );
            JavaAssertions.False(
                document.GetPage(1).HasContents,
                Support.TestPath("pdfbox", "Page 2 should not have had contents.")
            );
            JavaAssertions.Null(
                document.GetPage(1).Resources,
                "Page 2 should not have contained resources"
            );
            using (var contentStream = new PDPageContentStream(document, document.GetPage(0))) {
                var imageResource = Support.ResourceUri(
                    typeof(TestCOSIncrement),
                    Support.TestPath("pdfbox", "simple.png")
                );
                JavaAssertions.NotNull(
                    imageResource,
                    Support.TestPath("pdfbox", "Image resource not found.")
                );
                var image = JavaAssertions.DoesNotThrow(
                    () => JavaCompat.NewJavaFile(imageResource),
                    "Image file could not be loaded"
                );
                contentStream.DrawImage(
                    PDImageXObject.CreateFromFileByExtension(image, document),
                    15,
                    20
                );
            }
            document.SaveIncremental(documentOutput);
            documentData = documentOutput.ToArray();
        }

        using (var documentOutput = new JavaByteArrayOutputStream())
        using (var document = LoadDocument(documentData)) {
            JavaAssertions.True(
                document.GetPage(0).HasContents,
                Support.TestPath("pdfbox", "Page 1 should have had contents.")
            );
            JavaAssertions.NotNull(
                document.GetPage(0).Resources,
                "Page 1 should have contained resources"
            );
            JavaAssertions.False(
                JavaCompat.Iterator(document.GetPage(0).Resources.FontNames).HasNext,
                "Page 1 should not have contained a font"
            );
            JavaAssertions.True(
                JavaCompat.Iterator(document.GetPage(0).Resources.XObjectNames).HasNext,
                "Page 1 should have contained an XObject"
            );
            JavaAssertions.False(
                document.GetPage(1).HasContents,
                Support.TestPath("pdfbox", "Page 2 should not have had contents.")
            );
            JavaAssertions.Null(
                document.GetPage(1).Resources,
                "Page 2 should not have contained resources"
            );
            using (var contentStream = new PDPageContentStream(document, document.GetPage(1))) {
                contentStream.BeginText();
                contentStream.SetFont(new PDType1Font(Standard14Fonts.FontName.Helvetica), 20);
                contentStream.NewLineAtOffset(20, 50);
                contentStream.ShowText("Page 2");
                contentStream.EndText();
            }
            document.SaveIncremental(documentOutput);
            documentData = documentOutput.ToArray();
        }

        using (var documentOutput = new JavaByteArrayOutputStream())
        using (var document = LoadDocument(documentData)) {
            JavaAssertions.True(
                document.GetPage(0).HasContents,
                Support.TestPath("pdfbox", "Page 1 should have had contents.")
            );
            JavaAssertions.NotNull(
                document.GetPage(0).Resources,
                "Page 1 should have contained resources"
            );
            JavaAssertions.NotNull(
                document.GetPage(1).Resources,
                "Page 2 should have contained resources"
            );
            JavaAssertions.True(
                document.GetPage(1).Annotations.Count == 0,
                Support.TestPath("pdfbox", "Page 2 should not have contained an annotation.")
            );
            JavaAssertions.True(
                document.GetPage(1).HasContents,
                Support.TestPath("pdfbox", "Page 2 should have had contents.")
            );
            JavaAssertions.True(
                JavaCompat.Iterator(document.GetPage(1).Resources.FontNames).HasNext,
                "Page 2 should have contained a font"
            );
            JavaAssertions.False(
                JavaCompat.Iterator(document.GetPage(1).Resources.XObjectNames).HasNext,
                "Page 1 should not have contained an XObject"
            );
            var textAnnotation = new PDAnnotationText();
            textAnnotation.Name = "text annotation";
            textAnnotation.Contents = "text annotation";
            textAnnotation.Open = true;
            textAnnotation.Color = new PDColor(new float[] { 1, 0, 0 }, PDDeviceRGB.Instance);
            textAnnotation.Rectangle = new PDRectangle(4, 5, 10, 10);
            textAnnotation.ConstructAppearances(document);
            document.GetPage(1).Annotations.Add(textAnnotation);
            document.SaveIncremental(documentOutput);
            documentData = documentOutput.ToArray();
        }

        using (var documentOutput = new JavaByteArrayOutputStream())
        using (var document = LoadDocument(documentData)) {
            JavaAssertions.Equal(
                1,
                document.GetPage(1).Annotations.Count,
                Support.TestPath("pdfbox", "Page 2 should have contained an annotation.")
            );
            document.SaveIncremental(documentOutput);
            documentData = documentOutput.ToArray();
        }

        using (var document = LoadDocument(documentData)) {
            JavaAssertions.Equal(
                2,
                document.NumberOfPages,
                Support.TestPath("pdfbox", "Document should have contained 2 pages.")
            );
            JavaAssertions.NotNull(
                document.GetPage(0).Resources,
                "Page 1 should have contained resources"
            );
            JavaAssertions.NotNull(
                document.GetPage(1).Resources,
                "Page 2 should have contained resources"
            );
            JavaAssertions.True(
                document.GetPage(0).HasContents,
                Support.TestPath("pdfbox", "Page 1 should have had contents.")
            );
            JavaAssertions.False(
                JavaCompat.Iterator(document.GetPage(0).Resources.FontNames).HasNext,
                "Page 1 should not have contained a font"
            );
            JavaAssertions.True(
                JavaCompat.Iterator(document.GetPage(0).Resources.XObjectNames).HasNext,
                "Page 1 should have contained an XObject"
            );
            JavaAssertions.True(
                document.GetPage(1).HasContents,
                Support.TestPath("pdfbox", "Page 2 should have had contents.")
            );
            JavaAssertions.Equal(
                1,
                document.GetPage(1).Annotations.Count,
                Support.TestPath("pdfbox", "Page 2 should have contained an annotation.")
            );
            JavaAssertions.True(
                JavaCompat.Iterator(document.GetPage(1).Resources.FontNames).HasNext,
                "Page 2 should have contained a font"
            );
        }
    }

    [Fact]
    public void TestConcurrentModification() {
        var pdfLocation = JavaCompat.NewUri(
            Support.TestPath(
                "pdfbox",
                "https://issues.apache.org/jira/secure/attachment/12891316/YTW2VWJQTDAE67PGJT6GS7QSKW3GNUQR.pdf"
            )
        );

        using (var document = Loader.LoadPDF(
            RandomAccessReadBuffer.CreateBufferFromStream(JavaCompat.OpenUrlStream(pdfLocation))
        )) {
            document.IsAllSecurityToBeRemoved = true;
            JavaAssertions.DoesNotThrow(() => document.Save(new JavaByteArrayOutputStream()), null);
        }
    }

    PDDocument LoadDocument(byte[] documentData) {
        return JavaAssertions.DoesNotThrow(
            () => Loader.LoadPDF(documentData),
            Support.TestPath("pdfbox", "Loading the document failed.")
        );
    }

    [Fact]
    public void TestSubsetting() {
        var baos = new JavaByteArrayOutputStream();
        using (var document = new PDDocument()) {
            var page = new PDPage(PDRectangle.A4);
            document.AddPage(page);
            document.Save(baos);
        }

        using (var document = Loader.LoadPDF(baos.ToArray()))
        using (var os = JavaCompat.OpenFileOutput(
            Support.TestPath("pdfbox", "target/test-output/PDFBOX-5627.pdf")
        )) {
            var page = document.GetPage(0);
            PDFont font = PDType0Font.Load(
                document,
                Support.ResourceStream(
                    typeof(TestCOSIncrement),
                    Support.TestPath(
                        "pdfbox",
                        "/org/apache/pdfbox/resources/ttf/LiberationSans-Regular.ttf"
                    )
                )
            );
            using (var contentStream = new PDPageContentStream(document, page)) {
                contentStream.BeginText();
                contentStream.SetFont(font, 12);
                contentStream.NewLineAtOffset(75, 750);
                contentStream.ShowText("Apache PDFBox");
                contentStream.EndText();
            }
            var catalog = document.DocumentCatalog.COSObject;
            ((ICOSUpdateInfo)catalog).IsNeedToBeUpdated = true;
            var pages = catalog.GetCOSDictionary(COSName.Pages);
            ((ICOSUpdateInfo)pages).IsNeedToBeUpdated = true;
            ((ICOSUpdateInfo)page.COSObject).IsNeedToBeUpdated = true;
            document.SaveIncremental(os);
        }

        using (var document = Loader.LoadPDF(
            Support.TestFile(Support.TestPath("pdfbox", "target/test-output/PDFBOX-5627.pdf"))
        )) {
            var page = document.GetPage(0);
            var fontName = JavaCompat.Iterator(page.Resources.FontNames).Next();
            var font = page.Resources.GetFont(fontName);
            JavaAssertions.True(font.IsEmbedded, null);
        }
    }

    static TestCOSIncrement() {
        Init();
    }
}
