// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.PdModel.Graphics.Color;
using DripSharp.PdfCarton.PdModel.Interactive.PageNavigation;
using DripSharp.PdfCarton.Tests;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.PdModel;

public class TestPDDocumentCatalog {
    internal virtual void RetrievePageLabels() {
        using (var doc = Loader.LoadPDF(
            RandomAccessReadBuffer.CreateBufferFromStream(
                Support.ResourceStream(
                    typeof(TestPDDocumentCatalog),
                    Support.TestPath("pdfbox", "test_pagelabels.pdf")
                )
            )
        )) {
            var cat = doc.DocumentCatalog;
            var labels = cat.PageLabels.GetLabelsByPageIndices();
            JavaAssertions.Equal(12, labels.Length, null);
            JavaAssertions.Equal("A1", labels[0], null);
            JavaAssertions.Equal("A2", labels[1], null);
            JavaAssertions.Equal("A3", labels[2], null);
            JavaAssertions.Equal("i", labels[3], null);
            JavaAssertions.Equal("ii", labels[4], null);
            JavaAssertions.Equal("iii", labels[5], null);
            JavaAssertions.Equal("iv", labels[6], null);
            JavaAssertions.Equal("v", labels[7], null);
            JavaAssertions.Equal("vi", labels[8], null);
            JavaAssertions.Equal("vii", labels[9], null);
            JavaAssertions.Equal("Appendix I", labels[10], null);
            JavaAssertions.Equal("Appendix II", labels[11], null);
        }
    }

    internal virtual void RetrievePageLabelsOnMalformedPdf() {
        using (var doc = Loader.LoadPDF(
            RandomAccessReadBuffer.CreateBufferFromStream(
                Support.ResourceStream(
                    typeof(TestPDDocumentCatalog),
                    Support.TestPath("pdfbox", "badpagelabels.pdf")
                )
            )
        )) {
            var cat = doc.DocumentCatalog;
            JavaAssertions.DoesNotThrow(() => cat.PageLabels.GetLabelsByPageIndices(), null);
        }
    }

    internal virtual void RetrieveNumberOfPages() {
        using (var doc = Loader.LoadPDF(
            RandomAccessReadBuffer.CreateBufferFromStream(
                Support.ResourceStream(
                    typeof(TestPDDocumentCatalog),
                    Support.TestPath("pdfbox", "test.unc.pdf")
                )
            )
        )) {
            JavaAssertions.Equal(4, doc.NumberOfPages, null);
        }
    }

    internal virtual void HandleOutputIntents() {
        using (var colorProfile = Support.ResourceStream(
            typeof(TestPDDocumentCatalog),
            Support.TestPath("pdfbox", "sRGB.icc")
        ))
        using (var doc = Loader.LoadPDF(
            RandomAccessReadBuffer.CreateBufferFromStream(
                Support.ResourceStream(
                    typeof(TestPDDocumentCatalog),
                    Support.TestPath("pdfbox", "test.unc.pdf")
                )
            )
        )) {
            var catalog = doc.DocumentCatalog;
            var outputIntents = catalog.OutputIntents;
            JavaAssertions.True(outputIntents.Count == 0, null);
            var oi = new PDOutputIntent(doc, colorProfile);
            oi.Info = Support.TestPath("pdfbox", "sRGB IEC61966-2.1");
            oi.OutputCondition = Support.TestPath("pdfbox", "sRGB IEC61966-2.1");
            oi.OutputConditionIdentifier = Support.TestPath("pdfbox", "sRGB IEC61966-2.1");
            oi.RegistryName = Support.TestPath("pdfbox", "http://www.color.org");
            doc.DocumentCatalog.AddOutputIntent(oi);
            outputIntents = catalog.OutputIntents;
            JavaAssertions.Equal(1, outputIntents.Count, null);
            catalog.OutputIntents = outputIntents;
            outputIntents = catalog.OutputIntents;
            JavaAssertions.Equal(1, outputIntents.Count, null);
        }
    }

    internal virtual void HandleBooleanInOpenAction() {
        using (var doc = new PDDocument()) {
            doc.DocumentCatalog.COSObject.SetBoolean(COSName.OpenAction, false);
            JavaAssertions.Null(doc.DocumentCatalog.OpenAction, null);
        }
    }

    internal virtual void TestNullThreads() {
        using (var doc = new PDDocument()) {
            var documentCatalog = doc.DocumentCatalog;
            JavaAssertions.Equal(0, documentCatalog.Threads.Count, null);
            documentCatalog.Threads = new List<PDThread>();
            JavaAssertions.Equal(0, documentCatalog.Threads.Count, null);
            documentCatalog.Threads = (IList<PDThread>)null;
            JavaAssertions.Equal(0, documentCatalog.Threads.Count, null);
        }
    }

    [Xunit.Fact]
    public void __Upstream_1380617509_4c480be3457e13fb() {
        try {
            HandleBooleanInOpenAction();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1999055822_61992621ec4e5658() {
        try {
            HandleOutputIntents();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3045939656_8d2558d8a05080fc() {
        try {
            RetrieveNumberOfPages();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3558099146_bca7ccaa8ef588cd() {
        try {
            RetrievePageLabels();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0605263392_1e70b283f321a8a7() {
        try {
            RetrievePageLabelsOnMalformedPdf();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1809695792_4282be6e8af24a2e() {
        try {
            TestNullThreads();
        } finally { }
    }
}
