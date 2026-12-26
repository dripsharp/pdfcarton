// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
namespace DripSharp.PdfCarton.PdModel.Interactive.Form;

public class TestFields {
  private const string PATH_OF_PDF
    = "src/test/resources/org/apache/pdfbox/pdmodel/interactive/form/AcroFormsBasicFields.pdf";

  internal virtual void TestFlags() { {
      global::DripSharp.PdfCarton.PdModel.PDDocument doc
        = new global::DripSharp.PdfCarton.PdModel.PDDocument();
      global::System.Exception __dripsharpPrimary_55_25_0 = null!;
      try {
        global::DripSharp.PdfCarton.PdModel.Interactive.Form.PDAcroForm form
          = new global::DripSharp.PdfCarton.PdModel.Interactive.Form.PDAcroForm(doc);
        global::DripSharp.PdfCarton.PdModel.Interactive.Form.PDTextField textBox
          = new global::DripSharp.PdfCarton.PdModel.Interactive.Form.PDTextField(form);
        global::DripSharp.Testing.JavaAssertions.False(textBox.IsComb, null);
        textBox.IsComb = true;
        global::DripSharp.Testing.JavaAssertions.True(textBox.IsComb, null);
        textBox.IsComb = false;
        global::DripSharp.Testing.JavaAssertions.False(textBox.IsComb, null);
        textBox.IsComb = true;
        textBox.DoNotScroll = true;
        global::DripSharp.Testing.JavaAssertions.True(textBox.IsComb, null);
        global::DripSharp.Testing.JavaAssertions.True(textBox.DoNotScroll, null);
        textBox.IsComb = false;
        textBox.DoNotScroll = false;
        global::DripSharp.Testing.JavaAssertions.False(textBox.IsComb, null);
        global::DripSharp.Testing.JavaAssertions.False(textBox.DoNotScroll, null);
        textBox.IsComb = false;
        global::DripSharp.Testing.JavaAssertions.False(textBox.IsComb, null);
        textBox.IsComb = false;
        global::DripSharp.Testing.JavaAssertions.False(textBox.IsComb, null);
        textBox.IsComb = true;
        global::DripSharp.Testing.JavaAssertions.True(textBox.IsComb, null);
        textBox.IsComb = true;
        global::DripSharp.Testing.JavaAssertions.True(textBox.IsComb, null);
      } catch (global::System.Exception __dripsharpCaught_55_25_0) {
        __dripsharpPrimary_55_25_0 = __dripsharpCaught_55_25_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(doc, __dripsharpPrimary_55_25_0);
      }
    }
  }

  internal virtual void TestAcroFormsBasicFields() { {
      global::DripSharp.PdfCarton.PdModel.PDDocument doc
        = global::DripSharp.PdfCarton.Loader.LoadPDF(global::DripSharp.PdfCarton.Tests.Support.TestFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
          global::DripSharp.PdfCarton.PdModel.Interactive.Form.TestFields.PATH_OF_PDF)));
      global::System.Exception __dripsharpPrimary_103_25_0 = null!;
      try {
        global::DripSharp.PdfCarton.PdModel.Interactive.Form.PDAcroForm form
          = doc.DocumentCatalog.AcroForm;
        global::DripSharp.Testing.JavaAssertions.NotNull(form, null);
        global::DripSharp.PdfCarton.PdModel.Interactive.Form.PDTextField textField
          = (global::DripSharp.PdfCarton.PdModel.Interactive.Form.PDTextField)(form.GetField(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
          "TextField"))!);
        global::DripSharp.Testing.JavaAssertions.Null(textField.COSObject.GetItem(global::DripSharp.PdfCarton.Cos.COSName.V),
          null);
        textField.SetValue(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
          "field value"));
        global::DripSharp.Testing.JavaAssertions.NotNull(textField.COSObject.GetItem(global::DripSharp.PdfCarton.Cos.COSName.V),
          null);
        global::DripSharp.Testing.JavaAssertions.Equal("field value", textField.Value, null);
        global::DripSharp.Testing.JavaAssertions.NotNull(textField.COSObject.GetItem(global::DripSharp.PdfCarton.Cos.COSName.V),
          null);
        textField.SetValue((string)default!);
        global::DripSharp.Testing.JavaAssertions.Null(textField.COSObject.GetItem(global::DripSharp.PdfCarton.Cos.COSName.V),
          null);
        textField
          = (global::DripSharp.PdfCarton.PdModel.Interactive.Form.PDTextField)(form.GetField(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
          "TextField-DefaultValue"))!);
        global::DripSharp.Testing.JavaAssertions.NotNull(textField, null);
        global::DripSharp.Testing.JavaAssertions.Equal("DefaultValue", textField.DefaultValue,
          null);
        global::DripSharp.Testing.JavaAssertions.Equal(textField.DefaultValue,
          ((global::DripSharp.PdfCarton.Cos.COSString)(textField.COSObject.GetDictionaryObject(global::DripSharp.PdfCarton.Cos.COSName.Dv)!)).String,
          null);
        global::DripSharp.Testing.JavaAssertions.Equal("/Helv 12 Tf 0 g",
          textField.DefaultAppearance, null);
        textField
          = (global::DripSharp.PdfCarton.PdModel.Interactive.Form.PDTextField)(form.GetField(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
          "RichTextField-DefaultValue"))!);
        global::DripSharp.Testing.JavaAssertions.NotNull(textField, null);
        global::DripSharp.Testing.JavaAssertions.Equal("DefaultValue", textField.DefaultValue,
          null);
        global::DripSharp.Testing.JavaAssertions.Equal(textField.DefaultValue,
          ((global::DripSharp.PdfCarton.Cos.COSString)(textField.COSObject.GetDictionaryObject(global::DripSharp.PdfCarton.Cos.COSName.Dv)!)).String,
          null);
        global::DripSharp.Testing.JavaAssertions.Equal("DefaultValue", textField.Value, null);
        global::DripSharp.Testing.JavaAssertions.Equal("/Helv 12 Tf 0 g",
          textField.DefaultAppearance, null);
        global::DripSharp.Testing.JavaAssertions.Equal("font: Helvetica,sans-serif 12.0pt; text-align:left; color:#000000 ",
          textField.DefaultStyleString, null);
        global::DripSharp.Testing.JavaAssertions.Equal(338, textField.RichTextValue.Length,
          null);
        textField
          = (global::DripSharp.PdfCarton.PdModel.Interactive.Form.PDTextField)(form.GetField(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
          "LongRichTextField"))!);
        global::DripSharp.Testing.JavaAssertions.NotNull(textField, null);
        global::DripSharp.Testing.JavaAssertions.Equal("org.apache.pdfbox.cos.COSStream",
          global::DripSharp.Runtime.JavaCompat.ClassName(((object)(textField.COSObject.GetDictionaryObject(global::DripSharp.PdfCarton.Cos.COSName.V))).GetType(),
          "DripSharp.PdfCarton", "org.apache.pdfbox"), null);
        global::DripSharp.Testing.JavaAssertions.Equal(145396, textField.Value.Length, null);
      } catch (global::System.Exception __dripsharpCaught_103_25_0) {
        __dripsharpPrimary_103_25_0 = __dripsharpCaught_103_25_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(doc, __dripsharpPrimary_103_25_0);
      }
    }
  }

  internal virtual void TestWidgetMissingRect() { {
      global::DripSharp.PdfCarton.PdModel.PDDocument doc
        = global::DripSharp.PdfCarton.Loader.LoadPDF(global::DripSharp.PdfCarton.Tests.Support.TestFile(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
          global::DripSharp.PdfCarton.PdModel.Interactive.Form.TestFields.PATH_OF_PDF)));
      global::System.Exception __dripsharpPrimary_162_25_0 = null!;
      try {
        global::DripSharp.PdfCarton.PdModel.Interactive.Form.PDAcroForm form
          = doc.DocumentCatalog.AcroForm;
        global::DripSharp.PdfCarton.PdModel.Interactive.Form.PDTextField textField
          = (global::DripSharp.PdfCarton.PdModel.Interactive.Form.PDTextField)(form.GetField(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
          "TextField-DefaultValue"))!);
        global::DripSharp.PdfCarton.PdModel.Interactive.Annotations.PDAnnotationWidget widget
          = global::DripSharp.Runtime.JavaCompat.ListGet(textField.Widgets, 0);
        global::DripSharp.Testing.JavaAssertions.NotNull(widget.COSObject.GetDictionaryObject(global::DripSharp.PdfCarton.Cos.COSName.Ap),
          null);
        widget.COSObject.RemoveItem(global::DripSharp.PdfCarton.Cos.COSName.Rect);
        textField.SetValue(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
          "field value"));
        global::DripSharp.Testing.JavaAssertions.Null(widget.COSObject.GetDictionaryObject(global::DripSharp.PdfCarton.Cos.COSName.Ap),
          null);
      } catch (global::System.Exception __dripsharpCaught_162_25_0) {
        __dripsharpPrimary_162_25_0 = __dripsharpCaught_162_25_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(doc, __dripsharpPrimary_162_25_0);
      }
    }
  }

  [Xunit.Fact]
  public void __Upstream_1274583177_6da02cb439b855f7() {
    try {
      this.TestAcroFormsBasicFields();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_0944030997_4316b1edd312dc0f() {
    try {
      this.TestFlags();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_1078040852_9ab18f502d3073be() {
    try {
      this.TestWidgetMissingRect();
    } finally {
    }
  }
}
