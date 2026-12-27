// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;
using Xunit;

namespace DripSharp.PdfCarton.PdModel.Interactive.Form;

public class PDButtonTest : System.IDisposable {
    static readonly JavaFile IN_DIR = Support.TestFile(
        Support.TestPath("pdfbox", "src/test/resources/org/apache/pdfbox/pdmodel/interactive/form")
    );

    const string NAME_OF_PDF = "AcroFormsBasicFields.pdf";

    static readonly JavaFile TARGET_PDF_DIR =
        Support.TestFile(Support.TestPath("pdfbox", "target/pdfs"));

    PDDocument document = null;

    PDAcroForm acroForm = null;

    PDDocument acrobatDocument = null;

    PDAcroForm acrobatAcroForm = null;

    public PDButtonTest() {
        SetUp();
    }

    public void Dispose() {
        TearDown();
    }

    internal virtual void SetUp() {
        this.document = new PDDocument();
        this.acroForm = new PDAcroForm(this.document);
        this.acrobatDocument =
            Loader.LoadPDF(JavaCompat.NewJavaFile(IN_DIR, Support.TestPath("pdfbox", NAME_OF_PDF)));
        this.acrobatAcroForm = this.acrobatDocument.DocumentCatalog.AcroForm;
    }

    [Fact]
    public void CreateCheckBox() {
        PDButton buttonField = new PDCheckBox(this.acroForm);
        JavaAssertions.Equal(
            buttonField.FieldType,
            buttonField.COSObject.GetNameAsString(COSName.Ft),
            null
        );
        JavaAssertions.Equal("Btn", buttonField.FieldType, null);
        JavaAssertions.False(buttonField.IsPushButton, null);
        JavaAssertions.False(buttonField.IsRadioButton, null);
    }

    [Fact]
    public void CreatePushButton() {
        PDButton buttonField = new PDPushButton(this.acroForm);
        JavaAssertions.Equal(
            buttonField.FieldType,
            buttonField.COSObject.GetNameAsString(COSName.Ft),
            null
        );
        JavaAssertions.Equal("Btn", buttonField.FieldType, null);
        JavaAssertions.True(buttonField.IsPushButton, null);
        JavaAssertions.False(buttonField.IsRadioButton, null);
    }

    [Fact]
    public void CreateRadioButton() {
        PDButton buttonField = new PDRadioButton(this.acroForm);
        JavaAssertions.Equal(
            buttonField.FieldType,
            buttonField.COSObject.GetNameAsString(COSName.Ft),
            null
        );
        JavaAssertions.Equal("Btn", buttonField.FieldType, null);
        JavaAssertions.True(buttonField.IsRadioButton, null);
        JavaAssertions.False(buttonField.IsPushButton, null);
    }

    [Fact]
    public void TestRadioButtonWithOptions() {
        var file =
            JavaCompat.NewJavaFile(TARGET_PDF_DIR, Support.TestPath("pdfbox", "PDFBOX-3656.pdf"));
        using (var pdfDocument = Loader.LoadPDF(file)) {
            var radioButton = (PDRadioButton)
                pdfDocument.DocumentCatalog.AcroForm.GetField(
                    Support.TestPath("pdfbox", "Checking/Savings")
                );
            radioButton.SetValue("Off");
            JavaCompat.ForEach(
                radioButton.Widgets,
                (widget) => JavaAssertions.Equal(
                    COSName.Off,
                    widget.COSObject.GetItem(COSName.As),
                    "The widget should be set to Off"
                )
            );
        }
    }

    [Fact]
    public void TestOptionsAndNamesNotNumbers() {
        var file =
            JavaCompat.NewJavaFile(TARGET_PDF_DIR, Support.TestPath("pdfbox", "PDFBOX-3682.pdf"));
        using (var pdfDocument = Loader.LoadPDF(file)) {
            pdfDocument.DocumentCatalog.AcroForm.GetField("RadioButton").SetValue("c");
            var radioButton = (PDRadioButton)pdfDocument.DocumentCatalog.AcroForm.GetField("RadioButton");
            radioButton.SetValue("c");
            JavaAssertions.NotEqual("2", radioButton.ValueAsString, "This shall no longer be 2");
            JavaAssertions.NotEqual(
                "2",
                radioButton.Widgets[2].COSObject.GetNameAsString(COSName.As),
                "This shall no longer be 2"
            );
            JavaAssertions.Equal("c", radioButton.ValueAsString, "This shall be c");
            JavaAssertions.Equal(
                "c",
                radioButton.Widgets[2].COSObject.GetNameAsString(COSName.As),
                "This shall be c"
            );
        }
    }

    [Fact]
    public void RetrieveAcrobatCheckBoxProperties() {
        var checkbox = (PDCheckBox)this.acrobatAcroForm.GetField("Checkbox");
        JavaAssertions.NotNull(checkbox, null);
        JavaAssertions.Equal("Yes", checkbox.OnValue, null);
        JavaAssertions.Equal(1, checkbox.GetOnValues().Count, null);
        JavaAssertions.True(checkbox.GetOnValues().Contains("Yes"), null);
    }

    [Fact]
    public void TestAcrobatCheckBoxProperties() {
        var checkbox = (PDCheckBox)this.acrobatAcroForm.GetField("Checkbox");
        JavaAssertions.Equal("Off", checkbox.Value, null);
        JavaAssertions.Equal(false, checkbox.IsChecked, null);
        checkbox.Check();
        JavaAssertions.Equal(checkbox.Value, checkbox.OnValue, null);
        JavaAssertions.Equal(true, checkbox.IsChecked, null);
        checkbox.SetValue("Yes");
        JavaAssertions.Equal(checkbox.Value, checkbox.OnValue, null);
        JavaAssertions.Equal(true, checkbox.IsChecked, null);
        JavaAssertions.Equal(COSName.Yes, checkbox.COSObject.GetDictionaryObject(COSName.As), null);
        checkbox.SetValue("Off");
        JavaAssertions.Equal(COSName.Off.Value, checkbox.Value, null);
        JavaAssertions.Equal(false, checkbox.IsChecked, null);
        JavaAssertions.Equal(COSName.Off, checkbox.COSObject.GetDictionaryObject(COSName.As), null);
        checkbox = (PDCheckBox)this.acrobatAcroForm.GetField("Checkbox-DefaultValue");
        JavaAssertions.Equal(checkbox.DefaultValue, checkbox.OnValue, null);
        checkbox.DefaultValue = "Off";
        JavaAssertions.Equal(COSName.Off.Value, checkbox.DefaultValue, null);
    }

    [Fact]
    public void SetValueForAbstractedAcrobatCheckBox() {
        var checkbox = this.acrobatAcroForm.GetField("Checkbox");
        checkbox.SetValue("Yes");
        JavaAssertions.Equal(checkbox.ValueAsString, ((PDCheckBox)checkbox).OnValue, null);
        JavaAssertions.Equal(true, ((PDCheckBox)checkbox).IsChecked, null);
        JavaAssertions.Equal(COSName.Yes, checkbox.COSObject.GetDictionaryObject(COSName.As), null);
        checkbox.SetValue("Off");
        JavaAssertions.Equal(COSName.Off.Value, checkbox.ValueAsString, null);
        JavaAssertions.Equal(false, ((PDCheckBox)checkbox).IsChecked, null);
        JavaAssertions.Equal(COSName.Off, checkbox.COSObject.GetDictionaryObject(COSName.As), null);
    }

    [Fact]
    public void TestAcrobatCheckBoxGroupProperties() {
        var checkbox = (PDCheckBox)this.acrobatAcroForm.GetField("CheckboxGroup");
        JavaAssertions.Equal("Off", checkbox.Value, null);
        JavaAssertions.Equal(false, checkbox.IsChecked, null);
        checkbox.Check();
        JavaAssertions.Equal(checkbox.Value, checkbox.OnValue, null);
        JavaAssertions.Equal(true, checkbox.IsChecked, null);
        JavaAssertions.Equal(3, checkbox.GetOnValues().Count, null);
        JavaAssertions.True(checkbox.GetOnValues().Contains("Option1"), null);
        JavaAssertions.True(checkbox.GetOnValues().Contains("Option2"), null);
        JavaAssertions.True(checkbox.GetOnValues().Contains("Option3"), null);
        checkbox.SetValue("Option1");
        JavaAssertions.Equal("Option1", checkbox.Value, null);
        JavaAssertions.Equal("Option1", checkbox.ValueAsString, null);
        JavaAssertions.Equal("Option1", checkbox.Widgets[0].AppearanceState.Value, null);
        JavaAssertions.Equal("Off", checkbox.Widgets[1].AppearanceState.Value, null);
        JavaAssertions.Equal("Off", checkbox.Widgets[2].AppearanceState.Value, null);
        JavaAssertions.Equal("Off", checkbox.Widgets[3].AppearanceState.Value, null);
        checkbox.SetValue("Option3");
        JavaAssertions.Equal("Option3", checkbox.Value, null);
        JavaAssertions.Equal("Option3", checkbox.ValueAsString, null);
        JavaAssertions.Equal("Off", checkbox.Widgets[0].AppearanceState.Value, null);
        JavaAssertions.Equal("Off", checkbox.Widgets[1].AppearanceState.Value, null);
        JavaAssertions.Equal("Option3", checkbox.Widgets[2].AppearanceState.Value, null);
        JavaAssertions.Equal("Option3", checkbox.Widgets[3].AppearanceState.Value, null);
    }

    [Fact]
    public void SetValueForAbstractedCheckBoxGroup() {
        var checkbox = this.acrobatAcroForm.GetField("CheckboxGroup");
        checkbox.SetValue("Option1");
        JavaAssertions.Equal("Option1", checkbox.ValueAsString, null);
        JavaAssertions.Equal("Option1", checkbox.Widgets[0].AppearanceState.Value, null);
        JavaAssertions.Equal("Off", checkbox.Widgets[1].AppearanceState.Value, null);
        JavaAssertions.Equal("Off", checkbox.Widgets[2].AppearanceState.Value, null);
        JavaAssertions.Equal("Off", checkbox.Widgets[3].AppearanceState.Value, null);
        checkbox.SetValue("Option3");
        JavaAssertions.Equal("Option3", checkbox.ValueAsString, null);
        JavaAssertions.Equal("Off", checkbox.Widgets[0].AppearanceState.Value, null);
        JavaAssertions.Equal("Off", checkbox.Widgets[1].AppearanceState.Value, null);
        JavaAssertions.Equal("Option3", checkbox.Widgets[2].AppearanceState.Value, null);
        JavaAssertions.Equal("Option3", checkbox.Widgets[3].AppearanceState.Value, null);
    }

    [Fact]
    public void SetCheckboxInvalidValue() {
        var checkbox = (PDCheckBox)this.acrobatAcroForm.GetField("Checkbox");
        JavaAssertions.Throws<ArgumentException>(() => checkbox.SetValue("InvalidValue"), null);
    }

    [Fact]
    public void SetCheckboxGroupInvalidValue() {
        var checkbox = (PDCheckBox)this.acrobatAcroForm.GetField("CheckboxGroup");
        JavaAssertions.Throws<ArgumentException>(() => checkbox.SetValue("InvalidValue"), null);
    }

    [Fact]
    public void SetAbstractedCheckboxInvalidValue() {
        var checkbox = this.acrobatAcroForm.GetField("Checkbox");
        JavaAssertions.Throws<ArgumentException>(() => checkbox.SetValue("InvalidValue"), null);
    }

    [Fact]
    public void SetAbstractedCheckboxGroupInvalidValue() {
        var checkbox = this.acrobatAcroForm.GetField("CheckboxGroup");
        JavaAssertions.Throws<ArgumentException>(() => checkbox.SetValue("InvalidValue"), null);
    }

    [Fact]
    public void RetrieveAcrobatRadioButtonProperties() {
        var radioButton = (PDRadioButton)this.acrobatAcroForm.GetField("RadioButtonGroup");
        JavaAssertions.NotNull(radioButton, null);
        JavaAssertions.Equal(2, radioButton.GetOnValues().Count, null);
        JavaAssertions.True(radioButton.GetOnValues().Contains("RadioButton01"), null);
        JavaAssertions.True(radioButton.GetOnValues().Contains("RadioButton02"), null);
    }

    [Fact]
    public void TestAcrobatRadioButtonProperties() {
        var radioButton = (PDRadioButton)this.acrobatAcroForm.GetField("RadioButtonGroup");
        radioButton.SetValue("RadioButton01");
        JavaAssertions.Equal("RadioButton01", radioButton.Value, null);
        JavaAssertions.Equal(
            COSName.GetPDFName("RadioButton01"),
            radioButton.Widgets[0].COSObject.GetDictionaryObject(COSName.As),
            null
        );
        JavaAssertions.Equal(
            COSName.Off,
            radioButton.Widgets[1].COSObject.GetDictionaryObject(COSName.As),
            null
        );
        radioButton.SetValue("RadioButton02");
        JavaAssertions.Equal("RadioButton02", radioButton.Value, null);
        JavaAssertions.Equal(
            COSName.Off,
            radioButton.Widgets[0].COSObject.GetDictionaryObject(COSName.As),
            null
        );
        JavaAssertions.Equal(
            COSName.GetPDFName("RadioButton02"),
            radioButton.Widgets[1].COSObject.GetDictionaryObject(COSName.As),
            null
        );
    }

    [Fact]
    public void SetValueForAbstractedAcrobatRadioButton() {
        var radioButton = this.acrobatAcroForm.GetField("RadioButtonGroup");
        radioButton.SetValue("RadioButton01");
        JavaAssertions.Equal("RadioButton01", radioButton.ValueAsString, null);
        JavaAssertions.Equal(
            COSName.GetPDFName("RadioButton01"),
            radioButton.Widgets[0].COSObject.GetDictionaryObject(COSName.As),
            null
        );
        JavaAssertions.Equal(
            COSName.Off,
            radioButton.Widgets[1].COSObject.GetDictionaryObject(COSName.As),
            null
        );
        radioButton.SetValue("RadioButton02");
        JavaAssertions.Equal("RadioButton02", radioButton.ValueAsString, null);
        JavaAssertions.Equal(
            COSName.Off,
            radioButton.Widgets[0].COSObject.GetDictionaryObject(COSName.As),
            null
        );
        JavaAssertions.Equal(
            COSName.GetPDFName("RadioButton02"),
            radioButton.Widgets[1].COSObject.GetDictionaryObject(COSName.As),
            null
        );
    }

    [Fact]
    public void SetRadioButtonInvalidValue() {
        var radioButton = (PDRadioButton)this.acrobatAcroForm.GetField("RadioButtonGroup");
        JavaAssertions.Throws<ArgumentException>(() => radioButton.SetValue("InvalidValue"), null);
    }

    [Fact]
    public void SetAbstractedRadioButtonInvalidValue() {
        var radioButton = this.acrobatAcroForm.GetField("RadioButtonGroup");
        JavaAssertions.Throws<ArgumentException>(() => radioButton.SetValue("InvalidValue"), null);
    }

    internal virtual void TearDown() {
        this.document.Dispose();
        this.acrobatDocument.Dispose();
    }
}
