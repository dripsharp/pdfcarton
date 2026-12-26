// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Interactive.Annotations;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.PdModel.Interactive.Form;

public class PDTextFieldTest {
    PDDocument document = null;

    PDAcroForm acroForm = null;

    internal virtual void SetUp() {
        this.document = new PDDocument();
        this.acroForm = new PDAcroForm(this.document);
    }

    internal virtual void CreateDefaultTextField() {
        PDField textField = new PDTextField(this.acroForm);
        JavaAssertions.Equal(
            textField.FieldType,
            textField.COSObject.GetNameAsString(COSName.Ft),
            null
        );
        JavaAssertions.Equal("Tx", textField.FieldType, null);
    }

    internal virtual void CreateWidgetForGet() {
        var textField = new PDTextField(this.acroForm);
        JavaAssertions.Null(textField.COSObject.GetItem(COSName.Type), null);
        JavaAssertions.Null(textField.COSObject.GetNameAsString(COSName.Subtype), null);
        var widget = textField.Widgets[0];
        JavaAssertions.Equal(COSName.Annot, textField.COSObject.GetItem(COSName.Type), null);
        JavaAssertions.Equal(
            PDAnnotationWidget.SubType,
            textField.COSObject.GetNameAsString(COSName.Subtype),
            null
        );
        JavaAssertions.Equal(widget.COSObject, textField.COSObject, null);
    }

    [Xunit.Fact]
    public void __Upstream_1373097896_096aa6c73fe042b7() {
        SetUp();
        try {
            CreateDefaultTextField();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0574834765_1dea948058135b7c() {
        SetUp();
        try {
            CreateWidgetForGet();
        } finally { }
    }
}
