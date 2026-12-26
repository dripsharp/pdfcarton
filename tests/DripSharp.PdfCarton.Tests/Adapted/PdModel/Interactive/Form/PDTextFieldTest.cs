// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
namespace DripSharp.PdfCarton.PdModel.Interactive.Form;

public class PDTextFieldTest {
  private global::DripSharp.PdfCarton.PdModel.PDDocument document = null!;

  private global::DripSharp.PdfCarton.PdModel.Interactive.Form.PDAcroForm acroForm = null!;

  internal virtual void SetUp() {
    this.document = new global::DripSharp.PdfCarton.PdModel.PDDocument();
    this.acroForm
      = new global::DripSharp.PdfCarton.PdModel.Interactive.Form.PDAcroForm(this.document);
  }

  internal virtual void CreateDefaultTextField() {
    global::DripSharp.PdfCarton.PdModel.Interactive.Form.PDField textField
      = new global::DripSharp.PdfCarton.PdModel.Interactive.Form.PDTextField(this.acroForm);
    global::DripSharp.Testing.JavaAssertions.Equal(textField.GetFieldType(),
      textField.GetCOSObject().GetNameAsString(global::DripSharp.PdfCarton.Cos.COSName.Ft), null);
    global::DripSharp.Testing.JavaAssertions.Equal("Tx", textField.GetFieldType(), null);
  }

  internal virtual void CreateWidgetForGet() {
    global::DripSharp.PdfCarton.PdModel.Interactive.Form.PDTextField textField
      = new global::DripSharp.PdfCarton.PdModel.Interactive.Form.PDTextField(this.acroForm);
    global::DripSharp.Testing.JavaAssertions.Null(textField.GetCOSObject().GetItem(global::DripSharp.PdfCarton.Cos.COSName.Type),
      null);
    global::DripSharp.Testing.JavaAssertions.Null(textField.GetCOSObject().GetNameAsString(global::DripSharp.PdfCarton.Cos.COSName.Subtype),
      null);
    global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDAnnotationWidget widget
      = global::DripSharp.Runtime.JavaCompat.ListGet(textField.GetWidgets(), 0);
    global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.PdfCarton.Cos.COSName.Annot,
      textField.GetCOSObject().GetItem(global::DripSharp.PdfCarton.Cos.COSName.Type), null);
    global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDAnnotationWidget.SubType,
      textField.GetCOSObject().GetNameAsString(global::DripSharp.PdfCarton.Cos.COSName.Subtype),
      null);
    global::DripSharp.Testing.JavaAssertions.Equal(widget.GetCOSObject(), textField.GetCOSObject(),
      null);
  }

  [Xunit.Fact]
  public void __Upstream_1373097896_096aa6c73fe042b7() {
    this.SetUp();
    try {
      this.CreateDefaultTextField();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_0574834765_1dea948058135b7c() {
    this.SetUp();
    try {
      this.CreateWidgetForGet();
    } finally {
    }
  }
}
