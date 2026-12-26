// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.PdfParser;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.PdfCarton.Rendering;
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.PdfWriter;

public class ContentStreamWriterTest {
    static readonly JavaFile TESTDIRIN;

    static readonly JavaFile TESTDIROUT;

    internal static void SetUp() {
        Support.Mkdirs(TESTDIRIN);
        Support.Mkdirs(TESTDIROUT);
        var csRGB = DrawingHelpers.GetColorSpace(ColorSpace.CS_sRGB);
        csRGB.ToRgb(new float[] { 0, 0, 0 });
        var csXYZ = DrawingHelpers.GetColorSpace(ColorSpace.CS_CIEXYZ);
        csXYZ.ToRgb(new float[] { 0, 0, 0 });
    }

    internal virtual void TestPDFBox4750() {
        string filename = "PDFBOX-4750.pdf";
        var file = JavaCompat.NewJavaFile(
            Support.TestPath("pdfbox", "target/pdfs"),
            Support.TestPath("pdfbox", filename)
        );
        using (var doc = Loader.LoadPDF(file)) {
            var r = new PDFRenderer(doc);
            for (int i = 0; i < doc.NumberOfPages; ++i) {
                var bim1 = r.RenderImageWithDPI(i, 96);
                Support.WriteImage(
                    bim1,
                    "png",
                    JavaCompat.NewJavaFile(
                        TESTDIRIN,
                        Support.TestPath("pdfbox", $"{filename}-{i + 1}.png")
                    )
                );
                var page = doc.GetPage(i);
                var newContent = new PDStream(doc);
                using (var os = newContent.CreateOutputStream(COSName.FlateDecode)) {
                    var parser = new PDFStreamParser(page);
                    var tokenWriter = new ContentStreamWriter(os);
                    tokenWriter.WriteTokens(JavaCompat.CastObjects(parser.Parse()));
                }
                page.SetContents(newContent);
            }
            doc.Save(JavaCompat.NewJavaFile(TESTDIRIN, Support.TestPath("pdfbox", filename)));
        }
        if (!TestPDFToImage.DoTestFile(
            JavaCompat.NewJavaFile(TESTDIRIN, Support.TestPath("pdfbox", filename)),
            Support.TestPath("pdfbox", JavaCompat.FileGetAbsolutePath(TESTDIRIN)),
            Support.TestPath("pdfbox", JavaCompat.FileGetAbsolutePath(TESTDIROUT))
        )) {
            JavaAssertions.Fail("Assertion failed.");
        }
    }

    [Xunit.Fact]
    public void __Upstream_1724580233_1070300929464e2e() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestPDFBox4750();
        } finally { }
    }

    static readonly bool __UpstreamBeforeAll;

    static bool __RunUpstreamBeforeAll() {
        SetUp();
        return true;
    }

    static ContentStreamWriterTest() {
        TESTDIRIN =
            Support.TestFile(Support.TestPath("pdfbox", "target/test-output/contentstream/in"));
        TESTDIROUT =
            Support.TestFile(Support.TestPath("pdfbox", "target/test-output/contentstream/out"));
        __UpstreamBeforeAll = __RunUpstreamBeforeAll();
    }
}
