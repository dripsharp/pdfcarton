// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.PdModel;
using DripSharp.PdfCarton.Tests;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.MultiPdf;

public class PageExtractorTest {
    void CloseDoc(PDDocument doc) {
        if (doc != null) {
            try {
                doc.Dispose();
            } catch (Exception e) when (e is not TypeInitializationException) { }
        }
    }

    internal virtual void TestExtract() {
        PDDocument sourcePdf = null;
        PDDocument result = null;
        try {
            sourcePdf = Loader.LoadPDF(
                Support.TestFile(Support.TestPath("pdfbox", "src/test/resources/input/cweb.pdf"))
            );
            var instance = new PageExtractor(sourcePdf);
            result = instance.Extract();
            JavaAssertions.Equal(sourcePdf.NumberOfPages, result.NumberOfPages, null);
            CloseDoc(result);
            instance = new PageExtractor(sourcePdf, 1, 1);
            result = instance.Extract();
            JavaAssertions.Equal(1, result.NumberOfPages, null);
            CloseDoc(result);
            instance = new PageExtractor(sourcePdf, 1, 5);
            result = instance.Extract();
            JavaAssertions.Equal(5, result.NumberOfPages, null);
            CloseDoc(result);
            instance = new PageExtractor(sourcePdf, 5, 10);
            result = instance.Extract();
            JavaAssertions.Equal(6, result.NumberOfPages, null);
            CloseDoc(result);
            instance = new PageExtractor(sourcePdf, 2, 1);
            result = instance.Extract();
            JavaAssertions.Equal(0, result.NumberOfPages, null);
            CloseDoc(result);
        } finally {
            CloseDoc(sourcePdf);
            CloseDoc(result);
        }
    }

    [Xunit.Fact]
    public void __Upstream_0449595279_9780e89c503afc55() {
        try {
            TestExtract();
        } finally { }
    }
}
