// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.PdModel.Interactive.Form;

public class TestFields {
    const string PATH_OF_PDF =
        "src/test/resources/org/apache/pdfbox/pdmodel/interactive/form/AcroFormsBasicFields.pdf";

    internal virtual void TestFlags() {
        using (var doc = new PDDocument()) {
            var form = new PDAcroForm(doc);
            var textBox = new PDTextField(form);
            JavaAssertions.False(textBox.IsComb, null);
            textBox.IsComb = true;
            JavaAssertions.True(textBox.IsComb, null);
            textBox.IsComb = false;
            JavaAssertions.False(textBox.IsComb, null);
            textBox.IsComb = true;
            textBox.DoNotScroll = true;
            JavaAssertions.True(textBox.IsComb, null);
            JavaAssertions.True(textBox.DoNotScroll, null);
            textBox.IsComb = false;
            textBox.DoNotScroll = false;
            JavaAssertions.False(textBox.IsComb, null);
            JavaAssertions.False(textBox.DoNotScroll, null);
            textBox.IsComb = false;
            JavaAssertions.False(textBox.IsComb, null);
            textBox.IsComb = false;
            JavaAssertions.False(textBox.IsComb, null);
            textBox.IsComb = true;
            JavaAssertions.True(textBox.IsComb, null);
            textBox.IsComb = true;
            JavaAssertions.True(textBox.IsComb, null);
        }
    }

    internal virtual void TestAcroFormsBasicFields() {
        using (var doc = Loader.LoadPDF(Support.TestFile(Support.TestPath("pdfbox", PATH_OF_PDF)))) {
            var form = doc.DocumentCatalog.AcroForm;
            JavaAssertions.NotNull(form, null);
            var textField = (PDTextField)form.GetField("TextField");
            JavaAssertions.Null(textField.COSObject.GetItem(COSName.V), null);
            textField.SetValue("field value");
            JavaAssertions.NotNull(textField.COSObject.GetItem(COSName.V), null);
            JavaAssertions.Equal("field value", textField.Value, null);
            JavaAssertions.NotNull(textField.COSObject.GetItem(COSName.V), null);
            textField.SetValue((string)null);
            JavaAssertions.Null(textField.COSObject.GetItem(COSName.V), null);
            textField = (PDTextField)form.GetField("TextField-DefaultValue");
            JavaAssertions.NotNull(textField, null);
            JavaAssertions.Equal("DefaultValue", textField.DefaultValue, null);
            JavaAssertions.Equal(
                textField.DefaultValue,
                ((COSString)textField.COSObject.GetDictionaryObject(COSName.Dv)).String,
                null
            );
            JavaAssertions.Equal("/Helv 12 Tf 0 g", textField.DefaultAppearance, null);
            textField = (PDTextField)form.GetField("RichTextField-DefaultValue");
            JavaAssertions.NotNull(textField, null);
            JavaAssertions.Equal("DefaultValue", textField.DefaultValue, null);
            JavaAssertions.Equal(
                textField.DefaultValue,
                ((COSString)textField.COSObject.GetDictionaryObject(COSName.Dv)).String,
                null
            );
            JavaAssertions.Equal("DefaultValue", textField.Value, null);
            JavaAssertions.Equal("/Helv 12 Tf 0 g", textField.DefaultAppearance, null);
            JavaAssertions.Equal(
                "font: Helvetica,sans-serif 12.0pt; text-align:left; color:#000000 ",
                textField.DefaultStyleString,
                null
            );
            JavaAssertions.Equal(338, textField.RichTextValue.Length, null);
            textField = (PDTextField)form.GetField("LongRichTextField");
            JavaAssertions.NotNull(textField, null);
            JavaAssertions.Equal(
                "org.apache.pdfbox.cos.COSStream",
                JavaCompat.ClassName(
                    ((object)textField.COSObject.GetDictionaryObject(COSName.V)).GetType(),
                    "DripSharp.PdfCarton",
                    "org.apache.pdfbox"
                ),
                null
            );
            JavaAssertions.Equal(145396, textField.Value.Length, null);
        }
    }

    internal virtual void TestWidgetMissingRect() {
        using (var doc = Loader.LoadPDF(Support.TestFile(Support.TestPath("pdfbox", PATH_OF_PDF)))) {
            var form = doc.DocumentCatalog.AcroForm;
            var textField = (PDTextField)form.GetField("TextField-DefaultValue");
            var widget = textField.Widgets[0];
            JavaAssertions.NotNull(widget.COSObject.GetDictionaryObject(COSName.Ap), null);
            widget.COSObject.RemoveItem(COSName.Rect);
            textField.SetValue("field value");
            JavaAssertions.Null(widget.COSObject.GetDictionaryObject(COSName.Ap), null);
        }
    }

    [Xunit.Fact]
    public void __Upstream_1274583177_6da02cb439b855f7() {
        try {
            TestAcroFormsBasicFields();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0944030997_4316b1edd312dc0f() {
        try {
            TestFlags();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1078040852_9ab18f502d3073be() {
        try {
            TestWidgetMissingRect();
        } finally { }
    }
}
