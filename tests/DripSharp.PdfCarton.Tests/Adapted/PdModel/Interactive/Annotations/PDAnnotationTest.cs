// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Interactive.Form;
using DripSharp.Testing;
using Xunit;

namespace DripSharp.PdfCarton.PdModel.Interactive.Annotations;

public class PDAnnotationTest {
    [Fact]
    public void CreateDefaultWidgetAnnotation() {
        PDAnnotation annotation = new PDAnnotationWidget();
        JavaAssertions.Equal(COSName.Annot, annotation.COSObject.GetItem(COSName.Type), null);
        JavaAssertions.Equal(
            PDAnnotationWidget.SubType,
            annotation.COSObject.GetNameAsString(COSName.Subtype),
            null
        );
    }

    [Fact]
    public void CreateWidgetAnnotationFromField() {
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
}
