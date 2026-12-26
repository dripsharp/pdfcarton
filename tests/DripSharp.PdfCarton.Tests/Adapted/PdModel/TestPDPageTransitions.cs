// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
namespace DripSharp.PdfCarton.PdModel;

public class TestPDPageTransitions {
  internal virtual void readTransitions() { {
      global::DripSharp.PdfCarton.PdModel.PDDocument doc
        = global::DripSharp.Runtime.JavaFileBridge.Call<global::DripSharp.PdfCarton.PdModel.PDDocument>(typeof(global::DripSharp.PdfCarton.Loader),
        "LoadPDF", new global::System.Type[] { typeof(global::System.IO.FileInfo) },
        new object[] { (global::DripSharp.Runtime.JavaFile)global::DripSharp.Runtime.JavaCompat.NewJavaFile(global::DripSharp.PdfCarton.Tests.Support.ResourceUri(((object)(this)).GetType(),
          global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
          "/org/apache/pdfbox/pdmodel/interactive/pagenavigation/transitions_test.pdf"))) });
      global::System.Exception __dripsharpPrimary_43_25_0 = null!;
      try {
        global::DripSharp.PdfCarton.PdModel.Interactive.PageNavigation.PDTransition firstTransition
          = doc.GetPages().Get(0).GetTransition();
        global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.Runtime.JavaCompat.EnumName(global::DripSharp.PdfCarton.PdModel.Interactive.PageNavigation.PDTransitionStyle.Glitter),
          firstTransition.GetStyle(), null);
        global::DripSharp.Testing.JavaAssertions.Equal((float)(2), firstTransition.GetDuration(),
          null, (float)(0));
        global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.PdfCarton.PdModel.Interactive.PageNavigation.PDTransitionDirection.TopLeftToBottomRight.GetCOSBase(),
          firstTransition.GetDirection(), null);
      } catch (global::System.Exception __dripsharpCaught_43_25_0) {
        __dripsharpPrimary_43_25_0 = __dripsharpCaught_43_25_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(doc, __dripsharpPrimary_43_25_0);
      }
    }
  }

  internal virtual void saveAndReadTransitions() {
    global::DripSharp.Runtime.JavaByteArrayOutputStream baos
      = new global::DripSharp.Runtime.JavaByteArrayOutputStream(); {
      global::DripSharp.PdfCarton.PdModel.PDDocument document
        = new global::DripSharp.PdfCarton.PdModel.PDDocument();
      global::System.Exception __dripsharpPrimary_60_25_0 = null!;
      try {
        global::DripSharp.PdfCarton.PdModel.PDPage page__62_20
          = new global::DripSharp.PdfCarton.PdModel.PDPage();
        document.AddPage(page__62_20);
        global::DripSharp.PdfCarton.PdModel.Interactive.PageNavigation.PDTransition transition
          = new global::DripSharp.PdfCarton.PdModel.Interactive.PageNavigation.PDTransition(global::DripSharp.PdfCarton.PdModel.Interactive.PageNavigation.PDTransitionStyle.Fly);
        transition.SetDirection(global::DripSharp.PdfCarton.PdModel.Interactive.PageNavigation.PDTransitionDirection.None);
        transition.SetFlyScale(0.5F);
        page__62_20.SetTransition(transition, (float)(2));
        document.Save(baos);
      } catch (global::System.Exception __dripsharpCaught_60_25_0) {
        __dripsharpPrimary_60_25_0 = __dripsharpCaught_60_25_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(document, __dripsharpPrimary_60_25_0);
      }
    } {
      global::DripSharp.PdfCarton.PdModel.PDDocument doc
        = global::DripSharp.PdfCarton.Loader.LoadPDF(baos.ToArray());
      global::System.Exception __dripsharpPrimary_72_25_0 = null!;
      try {
        global::DripSharp.PdfCarton.PdModel.PDPage page__74_20 = doc.GetPages().Get(0);
        global::DripSharp.PdfCarton.PdModel.Interactive.PageNavigation.PDTransition loadedTransition
          = page__74_20.GetTransition();
        global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.Runtime.JavaCompat.EnumName(global::DripSharp.PdfCarton.PdModel.Interactive.PageNavigation.PDTransitionStyle.Fly),
          loadedTransition.GetStyle(), null);
        global::DripSharp.Testing.JavaAssertions.Equal((float)(2),
          page__74_20.GetCOSObject().GetFloat(global::DripSharp.PdfCarton.Cos.COSName.Dur), null,
          (float)(0));
        global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.PdfCarton.PdModel.Interactive.PageNavigation.PDTransitionDirection.None.GetCOSBase(),
          loadedTransition.GetDirection(), null);
      } catch (global::System.Exception __dripsharpCaught_72_25_0) {
        __dripsharpPrimary_72_25_0 = __dripsharpCaught_72_25_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(doc, __dripsharpPrimary_72_25_0);
      }
    }
  }

  [Xunit.Fact]
  public void __Upstream_4074492488_a6edddd81a220e22() {
    try {
      this.readTransitions();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_2202681294_bb094c1b29fe5af9() {
    try {
      this.saveAndReadTransitions();
    } finally {
    }
  }
}
