// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
namespace DripSharp.PdfCarton.PdModel;

public class TestPDPage {
  internal virtual void TestAddingPageAfterCreatingAnnotation() { {
      global::DripSharp.PdfCarton.PdModel.PDDocument document
        = new global::DripSharp.PdfCarton.PdModel.PDDocument();
      global::System.Exception __dripsharpPrimary_38_25_0 = null!;
      try {
        global::DripSharp.PdfCarton.PdModel.PDPage page
          = new global::DripSharp.PdfCarton.PdModel.PDPage(global::DripSharp.PdfCarton.PdModel.Common.PDRectangle.A4);
        global::DripSharp.PdfCarton.PdModel.Interactive.Form.PDAcroForm acroForm
          = new global::DripSharp.PdfCarton.PdModel.Interactive.Form.PDAcroForm(document);
        document.GetDocumentCatalog().SetAcroForm(acroForm);
        global::DripSharp.PdfCarton.PdModel.Interactive.Form.PDTextField textField
          = new global::DripSharp.PdfCarton.PdModel.Interactive.Form.PDTextField(acroForm);
        textField.SetPartialName(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
          "testField"));
        global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDAnnotationWidget widget
          = global::DripSharp.Runtime.JavaCompat.ListGet(textField.GetWidgets(), 0);
        widget.SetRectangle(new global::DripSharp.PdfCarton.PdModel.Common.PDRectangle((float)(100),
          (float)(700), (float)(200), (float)(20)));
        widget.SetPage(page);
        global::DripSharp.Runtime.JavaCompat.Add(page.GetAnnotations(), widget);
        global::DripSharp.Runtime.JavaCompat.Add(acroForm.GetFields(), textField);
        global::DripSharp.Testing.JavaAssertions.DoesNotThrow(() => document.AddPage(page), null);
        document.Save(new global::DripSharp.Runtime.JavaByteArrayOutputStream());
        document.Dispose();
      } catch (global::System.Exception __dripsharpCaught_38_25_0) {
        __dripsharpPrimary_38_25_0 = __dripsharpCaught_38_25_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(document, __dripsharpPrimary_38_25_0);
      }
    }
  }

  internal virtual void TestNullThreadBeads() { {
      global::DripSharp.PdfCarton.PdModel.PDDocument document
        = new global::DripSharp.PdfCarton.PdModel.PDDocument();
      global::System.Exception __dripsharpPrimary_66_25_0 = null!;
      try {
        global::DripSharp.PdfCarton.PdModel.PDPage page
          = new global::DripSharp.PdfCarton.PdModel.PDPage();
        global::DripSharp.Testing.JavaAssertions.Equal(0,
          global::DripSharp.Runtime.JavaCompat.CollectionCount(page.GetThreadBeads()), null);
        page.SetThreadBeads(new global::System.Collections.Generic.List<global::DripSharp.PdfCarton.PdModel.Interactive.PageNavigation.PDThreadBead>());
        global::DripSharp.Testing.JavaAssertions.Equal(0,
          global::DripSharp.Runtime.JavaCompat.CollectionCount(page.GetThreadBeads()), null);
        page.SetThreadBeads((global::System.Collections.Generic.IList<global::DripSharp.PdfCarton.PdModel.Interactive.PageNavigation.PDThreadBead>)default!);
        global::DripSharp.Testing.JavaAssertions.Equal(0,
          global::DripSharp.Runtime.JavaCompat.CollectionCount(page.GetThreadBeads()), null);
      } catch (global::System.Exception __dripsharpCaught_66_25_0) {
        __dripsharpPrimary_66_25_0 = __dripsharpCaught_66_25_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(document, __dripsharpPrimary_66_25_0);
      }
    }
  }

  [Xunit.Fact]
  public void __Upstream_2741754722_cce5ba33a3fb4bd3() {
    try {
      this.TestAddingPageAfterCreatingAnnotation();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_4286385834_fb3042ee298a6d3a() {
    try {
      this.TestNullThreadBeads();
    } finally {
    }
  }
}
