// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
namespace DripSharp.PdfCarton.Rendering;

public class TestQuality {
  private static readonly global::DripSharp.Runtime.JavaFile TARGET_PDF_DIR;

  internal virtual void TestPDFBox4831() {
    global::DripSharp.Runtime.JavaFile file
      = global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.Rendering.TestQuality.TARGET_PDF_DIR,
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", "PDFBOX-4831.pdf")); {
      global::DripSharp.PdfCarton.PdModel.PDDocument doc
        = global::DripSharp.Runtime.JavaFileBridge.Call<global::DripSharp.PdfCarton.PdModel.PDDocument>(typeof(global::DripSharp.PdfCarton.Loader),
        "LoadPDF", new global::System.Type[] { typeof(global::System.IO.FileInfo) },
        new object[] { (global::DripSharp.Runtime.JavaFile)file });
      global::System.Exception __dripsharpPrimary_48_25_0 = null!;
      try {
        global::DripSharp.PdfCarton.Rendering.PDFRenderer renderer
          = new global::DripSharp.PdfCarton.Rendering.PDFRenderer(doc);
        global::DripSharp.PdfCarton.Drawing.Bitmap renderedImage
          = renderer.RenderImageWithDPI(0, (float)(300));
        global::DripSharp.Testing.JavaAssertions.Equal(2,
          global::DripSharp.PdfCarton.PdModel.Graphics.Image.ValidateXImage.ColorCount(renderedImage),
          null);
        global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDImageXObject xObjectImage
          = (global::DripSharp.PdfCarton.PdModel.Graphics.Image.PDImageXObject)(doc.GetPage(0).GetResources().GetXObject(global::DripSharp.PdfCarton.Cos.COSName.GetPDFName(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
          "I0")))!);
        global::DripSharp.PdfCarton.Drawing.Bitmap extractedImage
          = xObjectImage.GetImage();
        global::DripSharp.PdfCarton.PdModel.Graphics.Image.ValidateXImage.CheckIdent(extractedImage,
          renderedImage);
      } catch (global::System.Exception __dripsharpCaught_48_25_0) {
        __dripsharpPrimary_48_25_0 = __dripsharpCaught_48_25_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(doc, __dripsharpPrimary_48_25_0);
      }
    }
  }

  [Xunit.Fact]
  public void __Upstream_1724581133_37f42bbbe17799db() {
    try {
      this.TestPDFBox4831();
    } finally {
    }
  }

  static TestQuality() {
    TARGET_PDF_DIR
      = global::DripSharp.PdfCarton.Tests.Support.TestFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "target/pdfs"));
  }
}
