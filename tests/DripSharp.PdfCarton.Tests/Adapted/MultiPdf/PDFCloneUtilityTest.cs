// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.PdModel;
using DripSharp.PdfCarton.PdModel.Graphics.OptionalContent;
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;
using SkiaSharp;

namespace DripSharp.PdfCarton.MultiPdf;

public class PDFCloneUtilityTest {
    internal virtual void TestClonePDFWithCosArrayStream() {
        using (var srcDoc = new PDDocument())
        using (var dstDoc = new PDDocument()) {
            var pdPage = new PDPage();
            srcDoc.AddPage(pdPage);
            new PDPageContentStream(
                srcDoc,
                pdPage,
                PDPageContentStream.AppendMode.Append,
                true
            ).Dispose();
            new PDPageContentStream(
                srcDoc,
                pdPage,
                PDPageContentStream.AppendMode.Append,
                true
            ).Dispose();
            var cloner = new PDFCloneUtility(dstDoc);
            JavaAssertions.Equal(dstDoc, cloner.Destination, null);
            var clonedPageDictionary = cloner.CloneForNewDocument(pdPage.COSObject);
            var clonedPage = new PDPage(clonedPageDictionary);
            var contentStreams = clonedPage.GetContentStreams();
            JavaAssertions.Equal(2, contentStreams.Count, null);
        }
    }

    internal virtual void TestClonePDFWithCosArrayStream2() {
        string TESTDIR = "target/test-output/clone/";
        string CLONESRC = "clone-src.pdf";
        string CLONEDST = "clone-dst.pdf";
        Support.Mkdirs(Support.TestFile(Support.TestPath("pdfbox", TESTDIR)));
        using (var srcDoc = new PDDocument()) {
            var pdPage = new PDPage();
            srcDoc.AddPage(pdPage);
            using (var pdPageContentStream1 = new PDPageContentStream(
                srcDoc,
                pdPage,
                PDPageContentStream.AppendMode.Append,
                false
            )) {
                pdPageContentStream1.SetNonStrokingColor((RgbColor)SKColors.Black);
                pdPageContentStream1.AddRect(100, 600, 300, 100);
                pdPageContentStream1.Fill();
            }

            using (var pdPageContentStream2 = new PDPageContentStream(
                srcDoc,
                pdPage,
                PDPageContentStream.AppendMode.Append,
                false
            )) {
                pdPageContentStream2.SetNonStrokingColor((RgbColor)SKColors.Red);
                pdPageContentStream2.AddRect(100, 500, 300, 100);
                pdPageContentStream2.Fill();
            }

            using (var pdPageContentStream3 = new PDPageContentStream(
                srcDoc,
                pdPage,
                PDPageContentStream.AppendMode.Append,
                false
            )) {
                pdPageContentStream3.SetNonStrokingColor((RgbColor)SKColors.Yellow);
                pdPageContentStream3.AddRect(100, 400, 300, 100);
                pdPageContentStream3.Fill();
            }
            srcDoc.Save(Support.TestPath("pdfbox", $"{TESTDIR}{CLONESRC}"));
            var merger = new PDFMergerUtility();
            using (var dstDoc = new PDDocument()) {
                merger.AppendDocument(dstDoc, srcDoc);
                dstDoc.Save(Support.TestPath("pdfbox", $"{TESTDIR}{CLONEDST}"));
            }
        }

        using (var doc = Loader.LoadPDF(
            Support.TestFile(Support.TestPath("pdfbox", $"{TESTDIR}{CLONESRC}"))
        )) {
            JavaAssertions.Equal(1, doc.NumberOfPages, null);
        }

        using (var doc = Loader.LoadPDF(
            Support.TestFile(Support.TestPath("pdfbox", $"{TESTDIR}{CLONESRC}")),
            (string)null
        )) {
            JavaAssertions.Equal(1, doc.NumberOfPages, null);
        }

        using (var doc = Loader.LoadPDF(
            Support.TestFile(Support.TestPath("pdfbox", $"{TESTDIR}{CLONEDST}"))
        )) {
            JavaAssertions.Equal(1, doc.NumberOfPages, null);
        }

        using (var doc = Loader.LoadPDF(
            Support.TestFile(Support.TestPath("pdfbox", $"{TESTDIR}{CLONEDST}")),
            (string)null
        )) {
            JavaAssertions.Equal(1, doc.NumberOfPages, null);
        }
    }

    internal virtual void TestDirectIndirect() {
        using (var doc1 = new PDDocument()) {
            doc1.AddPage(new PDPage());
            doc1.DocumentCatalog.OCProperties = new PDOptionalContentProperties();
            var baos = new JavaByteArrayOutputStream();
            doc1.Save(baos);
            using (var doc2 = Loader.LoadPDF(baos.ToArray())) {
                var merger = new PDFMergerUtility();
                JavaAssertions.InstanceOf<COSDictionary>(
                    doc1.DocumentCatalog.COSObject.GetItem(COSName.Ocproperties),
                    null
                );
                JavaAssertions.InstanceOf<COSObject>(
                    doc2.DocumentCatalog.COSObject.GetItem(COSName.Ocproperties),
                    null
                );
                merger.AppendDocument(doc2, doc1);
                JavaAssertions.Equal(2, doc2.NumberOfPages, null);
            }
        }
    }

    [Xunit.Fact]
    public void __Upstream_2475150079_4c619884d9c6175a() {
        try {
            TestClonePDFWithCosArrayStream();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3715208467_568a90fefd3031e2() {
        try {
            TestClonePDFWithCosArrayStream2();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0557656457_0d8f7c102aa8232e() {
        try {
            TestDirectIndirect();
        } finally { }
    }
}
