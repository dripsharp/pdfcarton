// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Interactive.Form;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.PdModel.Interactive.Annotations;

public class PDAnnotationTest {
    internal virtual void CreateDefaultWidgetAnnotation() {
        PDAnnotation annotation = new PDAnnotationWidget();
        JavaAssertions.Equal(COSName.Annot, annotation.COSObject.GetItem(COSName.Type), null);
        JavaAssertions.Equal(
            PDAnnotationWidget.SubType,
            annotation.COSObject.GetNameAsString(COSName.Subtype),
            null
        );
    }

    internal virtual void CreateWidgetAnnotationFromField() {
        var document = new PDDocument();
        var acroForm = new PDAcroForm(document);
        var textField = new PDTextField(acroForm);
        PDAnnotation annotation = textField.Widgets[0];
        JavaAssertions.Equal(COSName.Annot, annotation.COSObject.GetItem(COSName.Type), null);
        JavaAssertions.Equal(
            PDAnnotationWidget.SubType,
            annotation.COSObject.GetNameAsString(COSName.Subtype),
            null
        );
    }

    [Xunit.Fact]
    public void __Upstream_3022614616_0d50b8d6611245e9() {
        try {
            CreateDefaultWidgetAnnotation();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0595189377_0324421b22c203ce() {
        try {
            CreateWidgetAnnotationFromField();
        } finally { }
    }
}
