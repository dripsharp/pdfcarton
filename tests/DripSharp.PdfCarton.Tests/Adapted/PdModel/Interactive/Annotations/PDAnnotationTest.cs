// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
namespace DripSharp.PdfCarton.PdModel.Interactive.Annotations;

public class PDAnnotationTest {
  internal virtual void createDefaultWidgetAnnotation() {
    global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDAnnotation annotation
      = new global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDAnnotationWidget();
    global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.PdfCarton.Cos.COSName.Annot,
      annotation.GetCOSObject().GetItem(global::DripSharp.PdfCarton.Cos.COSName.Type), null);
    global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDAnnotationWidget.SubType,
      annotation.GetCOSObject().GetNameAsString(global::DripSharp.PdfCarton.Cos.COSName.Subtype),
      null);
  }

  internal virtual void createWidgetAnnotationFromField() {
    global::DripSharp.PdfCarton.PdModel.PDDocument document
      = new global::DripSharp.PdfCarton.PdModel.PDDocument();
    global::DripSharp.PdfCarton.PdModel.Interactive.Form.PDAcroForm acroForm
      = new global::DripSharp.PdfCarton.PdModel.Interactive.Form.PDAcroForm(document);
    global::DripSharp.PdfCarton.PdModel.Interactive.Form.PDTextField textField
      = new global::DripSharp.PdfCarton.PdModel.Interactive.Form.PDTextField(acroForm);
    global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDAnnotation annotation
      = global::DripSharp.Runtime.JavaCompat.ListGet(textField.GetWidgets(), 0);
    global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.PdfCarton.Cos.COSName.Annot,
      annotation.GetCOSObject().GetItem(global::DripSharp.PdfCarton.Cos.COSName.Type), null);
    global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDAnnotationWidget.SubType,
      annotation.GetCOSObject().GetNameAsString(global::DripSharp.PdfCarton.Cos.COSName.Subtype),
      null);
  }

  [Xunit.Fact]
  public void __Upstream_3022614616_0d50b8d6611245e9() {
    try {
      this.createDefaultWidgetAnnotation();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_0595189377_0324421b22c203ce() {
    try {
      this.createWidgetAnnotationFromField();
    } finally {
    }
  }
}
