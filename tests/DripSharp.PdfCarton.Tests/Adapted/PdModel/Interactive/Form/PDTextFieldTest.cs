// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Interactive.Annotations;
using DripSharp.Testing;
using Xunit;

namespace DripSharp.PdfCarton.PdModel.Interactive.Form;

public class PDTextFieldTest {
    PDDocument document = null;

    PDAcroForm acroForm = null;

    public PDTextFieldTest() {
        SetUp();
    }

    internal virtual void SetUp() {
        this.document = new PDDocument();
        this.acroForm = new PDAcroForm(this.document);
    }

    [Fact]
    public void CreateDefaultTextField() {
        PDField textField = new PDTextField(this.acroForm);
        JavaAssertions.Equal(
            textField.FieldType,
            textField.COSObject.GetNameAsString(COSName.Ft),
            null
        );
        JavaAssertions.Equal("Tx", textField.FieldType, null);
    }

    [Fact]
    public void CreateWidgetForGet() {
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
}
