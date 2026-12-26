// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Graphics.Image;
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.Rendering;

public class TestQuality {
    static readonly JavaFile TARGET_PDF_DIR =
        Support.TestFile(Support.TestPath("pdfbox", "target/pdfs"));

    internal virtual void TestPDFBox4831() {
        var file =
            JavaCompat.NewJavaFile(TARGET_PDF_DIR, Support.TestPath("pdfbox", "PDFBOX-4831.pdf"));
        using (var doc = Loader.LoadPDF(file)) {
            var renderer = new PDFRenderer(doc);
            var renderedImage = renderer.RenderImageWithDPI(0, 300);
            JavaAssertions.Equal(2, ValidateXImage.ColorCount(renderedImage), null);
            var xObjectImage =
                (PDImageXObject)doc.GetPage(0).Resources.GetXObject(COSName.GetPDFName("I0"));
            var extractedImage = xObjectImage.Image;
            ValidateXImage.CheckIdent(extractedImage, renderedImage);
        }
    }

    [Xunit.Fact]
    public void __Upstream_1724581133_37f42bbbe17799db() {
        try {
            TestPDFBox4831();
        } finally { }
    }
}
