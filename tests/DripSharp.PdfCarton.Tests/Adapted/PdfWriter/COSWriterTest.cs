// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.MultiPdf;
using DripSharp.PdfCarton.PdfWriter.Compress;
using DripSharp.PdfCarton.PdModel;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.PdfCarton.PdModel.Font;
using DripSharp.PdfCarton.PdModel.Interactive.Form;
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.PdfWriter;

public class COSWriterTest {
    internal virtual void TestPDFBox4321() {
        using (var doc = new PDDocument()) {
            var page = new PDPage();
            doc.AddPage(page);
            JavaAssertions.DoesNotThrow(
                () => {
                    doc.Save(new BufferedStream(new Anonymous_69_51(1024)));
                },
                null
            );
        }
    }

    sealed class Anonymous_69_51 : JavaByteArrayOutputStream {
        public Anonymous_69_51(int baseArgument0) : base(baseArgument0) { }

        public override void Dispose() {
            throw new IOException("Stream was closed");
        }
    }

    internal virtual void TestPDFBox5485() {
        var pdfFile = JavaCompat.NewJavaFile(
            Support.TestPath(
                "pdfbox",
                JavaCompat.PathOf(
                    "src",
                    "test",
                    "resources",
                    "input",
                    "PDFBOX-3110-poems-beads.pdf"
                )
            )
        );
        using (var pdfDocument = Loader.LoadPDF(pdfFile)) {
            var pageExtractor = new PageExtractor(pdfDocument, 2, 2);
            using (var pdfPages = pageExtractor.Extract()) {
                JavaAssertions.DoesNotThrow(
                    () => pdfPages.Save(new JavaByteArrayOutputStream()),
                    null
                );
            }
        }
    }

    internal virtual void TestPDFBox5945() {
        var input = Create();
        CheckTrailerSize(input);
        var output = Edit(input);
        CheckTrailerSize(output);
    }

    static void CheckTrailerSize(byte[] docData) {
        using (var pdDocument = Loader.LoadPDF(docData)) {
            var cosDocument = pdDocument.Document;
            var maxObjNumber = Support
                .MaxLong(
                    JavaCompat.MapToLong(
                        JavaCompat.Stream(JavaCompat.MapKeySet(cosDocument.XrefTable)),
                        (value0) => value0.Number
                    )
                )
                .Value;
            var sizeFromTrailer = cosDocument.Trailer.GetLong(COSName.Size);
            JavaAssertions.Equal(maxObjNumber + 1, sizeFromTrailer, null);
        }
    }

    static byte[] Create() {
        using (var pdDocument = new PDDocument()) {
            var acroForm = new PDAcroForm(pdDocument);
            pdDocument.DocumentCatalog.AcroForm = acroForm;
            PDFont font1 = new PDType1Font(Standard14Fonts.FontName.Helvetica);
            PDFont font2 = new PDType1Font(Standard14Fonts.FontName.ZapfDingbats);
            var resources = new PDResources();
            resources.Put(COSName.GetPDFName("Helv"), font1);
            resources.Put(COSName.GetPDFName("ZaDb"), font2);
            acroForm.DefaultResources = resources;
            var page = new PDPage(PDRectangle.A4);
            pdDocument.AddPage(page);
            var textField = new PDTextField(acroForm);
            textField.PartialName = "textFieldName";
            acroForm.Fields.Add(textField);
            var widget = textField.Widgets[0];
            widget.Page = page;
            page.Annotations.Add(widget);
            var rectangle = new PDRectangle(10, 200, 200, 15);
            widget.Rectangle = rectangle;
            var @out = new JavaByteArrayOutputStream();
            pdDocument.Save(@out, CompressParameters.NoCompression);
            return @out.ToArray();
        }
    }

    static byte[] Edit(byte[] input) {
        using (var pdDocument = Loader.LoadPDF(input)) {
            var textField = (PDTextField)pdDocument.DocumentCatalog.AcroForm.GetField("textFieldName");
            JavaAssertions.NotNull(textField, null);
            textField.IsMultiline = true;
            var @out = new JavaByteArrayOutputStream();
            pdDocument.SaveIncremental(@out);
            return @out.ToArray();
        }
    }

    internal virtual void TestPDFBox6036() {
        var emptyURL = JavaCompat.NewUri(
            Support.TestPath(
                "pdfbox",
                "https://issues.apache.org/jira/secure/attachment/13066015/empty.pdf"
            )
        );
        var roboURL = JavaCompat.NewUri(
            Support.TestPath(
                "pdfbox",
                "https://issues.apache.org/jira/secure/attachment/13066016/roboto-14.pdf"
            )
        );
        byte[] emptyPDF = null;
        byte[] roboPDF = null;
        using (var isEmpty = JavaCompat.OpenUrlStream(emptyURL))
        using (var isRobo = JavaCompat.OpenUrlStream(roboURL)) {
            emptyPDF = IOUtils.ToByteArray(isEmpty);
            roboPDF = IOUtils.ToByteArray(isRobo);
        }
        var baosCompressed = new JavaByteArrayOutputStream();
        using (var targetDoc = Loader.LoadPDF(emptyPDF))
        using (var doc2 = Loader.LoadPDF(roboPDF)) {
            var sourcePage = doc2.GetPage(0);
            targetDoc.ImportPage(sourcePage);
            targetDoc.Save(baosCompressed);
        }

        using (var targetDoc = Loader.LoadPDF(baosCompressed.ToArray())) {
            JavaAssertions.NotNull(targetDoc.DocumentCatalog.StructureTreeRoot, null);
            var res = targetDoc.GetPage(1).Resources;
            JavaAssertions.Equal(
                "BCDEEE+Roboto-Regular",
                res.GetFont(COSName.GetPDFName("F1")).Name,
                null
            );
            JavaAssertions.Equal(
                "BCDFEE+Roboto-Regular",
                res.GetFont(COSName.GetPDFName("F2")).Name,
                null
            );
        }
        var baosUncompressed = new JavaByteArrayOutputStream();
        using (var targetDoc = Loader.LoadPDF(emptyPDF))
        using (var doc2 = Loader.LoadPDF(roboPDF)) {
            var sourcePage = doc2.GetPage(0);
            targetDoc.ImportPage(sourcePage);
            targetDoc.Save(baosUncompressed, CompressParameters.NoCompression);
        }

        using (var targetDoc = Loader.LoadPDF(baosUncompressed.ToArray())) {
            JavaAssertions.NotNull(targetDoc.DocumentCatalog.StructureTreeRoot, null);
            var res = targetDoc.GetPage(1).Resources;
            JavaAssertions.Equal(
                "BCDEEE+Roboto-Regular",
                res.GetFont(COSName.GetPDFName("F1")).Name,
                null
            );
            JavaAssertions.Equal(
                "BCDFEE+Roboto-Regular",
                res.GetFont(COSName.GetPDFName("F2")).Name,
                null
            );
        }
    }

    [Xunit.Fact]
    public void __Upstream_1724576297_1c1656de78521df4() {
        try {
            TestPDFBox4321();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1724607239_7c2cd3532ade2d86() {
        try {
            TestPDFBox5485();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1724611920_80b19cb515c64c39() {
        try {
            TestPDFBox5945();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1724633032_6eb5068150657b3a() {
        try {
            TestPDFBox6036();
        } finally { }
    }
}
