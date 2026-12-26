// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.PdModel.Interactive.Form;

public class PDButtonTest {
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

    internal virtual void SetUp() {
        this.document = new PDDocument();
        this.acroForm = new PDAcroForm(this.document);
        this.acrobatDocument =
            Loader.LoadPDF(JavaCompat.NewJavaFile(IN_DIR, Support.TestPath("pdfbox", NAME_OF_PDF)));
        this.acrobatAcroForm = this.acrobatDocument.DocumentCatalog.AcroForm;
    }

    internal virtual void CreateCheckBox() {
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

    internal virtual void CreatePushButton() {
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

    internal virtual void CreateRadioButton() {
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

    internal virtual void TestRadioButtonWithOptions() {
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

    internal virtual void TestOptionsAndNamesNotNumbers() {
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

    internal virtual void RetrieveAcrobatCheckBoxProperties() {
        var checkbox = (PDCheckBox)this.acrobatAcroForm.GetField("Checkbox");
        JavaAssertions.NotNull(checkbox, null);
        JavaAssertions.Equal("Yes", checkbox.OnValue, null);
        JavaAssertions.Equal(1, checkbox.GetOnValues().Count, null);
        JavaAssertions.True(checkbox.GetOnValues().Contains("Yes"), null);
    }

    internal virtual void TestAcrobatCheckBoxProperties() {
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

    internal virtual void SetValueForAbstractedAcrobatCheckBox() {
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

    internal virtual void TestAcrobatCheckBoxGroupProperties() {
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

    internal virtual void SetValueForAbstractedCheckBoxGroup() {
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

    internal virtual void SetCheckboxInvalidValue() {
        var checkbox = (PDCheckBox)this.acrobatAcroForm.GetField("Checkbox");
        JavaAssertions.Throws<ArgumentException>(() => checkbox.SetValue("InvalidValue"), null);
    }

    internal virtual void SetCheckboxGroupInvalidValue() {
        var checkbox = (PDCheckBox)this.acrobatAcroForm.GetField("CheckboxGroup");
        JavaAssertions.Throws<ArgumentException>(() => checkbox.SetValue("InvalidValue"), null);
    }

    internal virtual void SetAbstractedCheckboxInvalidValue() {
        var checkbox = this.acrobatAcroForm.GetField("Checkbox");
        JavaAssertions.Throws<ArgumentException>(() => checkbox.SetValue("InvalidValue"), null);
    }

    internal virtual void SetAbstractedCheckboxGroupInvalidValue() {
        var checkbox = this.acrobatAcroForm.GetField("CheckboxGroup");
        JavaAssertions.Throws<ArgumentException>(() => checkbox.SetValue("InvalidValue"), null);
    }

    internal virtual void RetrieveAcrobatRadioButtonProperties() {
        var radioButton = (PDRadioButton)this.acrobatAcroForm.GetField("RadioButtonGroup");
        JavaAssertions.NotNull(radioButton, null);
        JavaAssertions.Equal(2, radioButton.GetOnValues().Count, null);
        JavaAssertions.True(radioButton.GetOnValues().Contains("RadioButton01"), null);
        JavaAssertions.True(radioButton.GetOnValues().Contains("RadioButton02"), null);
    }

    internal virtual void TestAcrobatRadioButtonProperties() {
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

    internal virtual void SetValueForAbstractedAcrobatRadioButton() {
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

    internal virtual void SetRadioButtonInvalidValue() {
        var radioButton = (PDRadioButton)this.acrobatAcroForm.GetField("RadioButtonGroup");
        JavaAssertions.Throws<ArgumentException>(() => radioButton.SetValue("InvalidValue"), null);
    }

    internal virtual void SetAbstractedRadioButtonInvalidValue() {
        var radioButton = this.acrobatAcroForm.GetField("RadioButtonGroup");
        JavaAssertions.Throws<ArgumentException>(() => radioButton.SetValue("InvalidValue"), null);
    }

    internal virtual void TearDown() {
        this.document.Dispose();
        this.acrobatDocument.Dispose();
    }

    [Xunit.Fact]
    public void __Upstream_0311946431_b79ea66118c40d50() {
        SetUp();
        try {
            CreateCheckBox();
        } finally {
            TearDown();
        }
    }

    [Xunit.Fact]
    public void __Upstream_0791542024_882cb50224ab0b7c() {
        SetUp();
        try {
            CreatePushButton();
        } finally {
            TearDown();
        }
    }

    [Xunit.Fact]
    public void __Upstream_2012991601_34879c8bb7b91423() {
        SetUp();
        try {
            CreateRadioButton();
        } finally {
            TearDown();
        }
    }

    [Xunit.Fact]
    public void __Upstream_2361560272_e621f351730f5c48() {
        SetUp();
        try {
            RetrieveAcrobatCheckBoxProperties();
        } finally {
            TearDown();
        }
    }

    [Xunit.Fact]
    public void __Upstream_0990375494_c296c75986f27baa() {
        SetUp();
        try {
            RetrieveAcrobatRadioButtonProperties();
        } finally {
            TearDown();
        }
    }

    [Xunit.Fact]
    public void __Upstream_1892448083_f5b9b22bfa92ee16() {
        SetUp();
        try {
            SetAbstractedCheckboxGroupInvalidValue();
        } finally {
            TearDown();
        }
    }

    [Xunit.Fact]
    public void __Upstream_3644140544_168085f279d044aa() {
        SetUp();
        try {
            SetAbstractedCheckboxInvalidValue();
        } finally {
            TearDown();
        }
    }

    [Xunit.Fact]
    public void __Upstream_3894277028_2e325ef7ed988b5e() {
        SetUp();
        try {
            SetAbstractedRadioButtonInvalidValue();
        } finally {
            TearDown();
        }
    }

    [Xunit.Fact]
    public void __Upstream_0732204564_cd6a336ba4111149() {
        SetUp();
        try {
            SetCheckboxGroupInvalidValue();
        } finally {
            TearDown();
        }
    }

    [Xunit.Fact]
    public void __Upstream_0459808927_77aeba2c4af6a2e3() {
        SetUp();
        try {
            SetCheckboxInvalidValue();
        } finally {
            TearDown();
        }
    }

    [Xunit.Fact]
    public void __Upstream_2413741733_58a4d75051ea645b() {
        SetUp();
        try {
            SetRadioButtonInvalidValue();
        } finally {
            TearDown();
        }
    }

    [Xunit.Fact]
    public void __Upstream_3819271710_f6ff69790d3f5c13() {
        SetUp();
        try {
            SetValueForAbstractedAcrobatCheckBox();
        } finally {
            TearDown();
        }
    }

    [Xunit.Fact]
    public void __Upstream_0776001202_16c7011da0bea60d() {
        SetUp();
        try {
            SetValueForAbstractedAcrobatRadioButton();
        } finally {
            TearDown();
        }
    }

    [Xunit.Fact]
    public void __Upstream_0496373857_1851cb42fa29da2b() {
        SetUp();
        try {
            SetValueForAbstractedCheckBoxGroup();
        } finally {
            TearDown();
        }
    }

    [Xunit.Fact]
    public void __Upstream_2201620843_cd1864d6a90aa781() {
        SetUp();
        try {
            TestAcrobatCheckBoxGroupProperties();
        } finally {
            TearDown();
        }
    }

    [Xunit.Fact]
    public void __Upstream_0931132730_86fb88a3577f878d() {
        SetUp();
        try {
            TestAcrobatCheckBoxProperties();
        } finally {
            TearDown();
        }
    }

    [Xunit.Fact]
    public void __Upstream_1788982684_a5d1f6719c6e6ca8() {
        SetUp();
        try {
            TestAcrobatRadioButtonProperties();
        } finally {
            TearDown();
        }
    }

    [Xunit.Fact]
    public void __Upstream_3715236180_2df667dc966fcdca() {
        SetUp();
        try {
            TestOptionsAndNamesNotNumbers();
        } finally {
            TearDown();
        }
    }

    [Xunit.Fact]
    public void __Upstream_0846473437_14f6db280a844e00() {
        SetUp();
        try {
            TestRadioButtonWithOptions();
        } finally {
            TearDown();
        }
    }
}
