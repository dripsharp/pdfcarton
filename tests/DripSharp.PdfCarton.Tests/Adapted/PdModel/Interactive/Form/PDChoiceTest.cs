// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.PdModel.Interactive.Form;

public class PDChoiceTest {
    PDDocument document = null;

    PDAcroForm acroForm = null;

    IList<string> options = null;

    internal virtual void SetUp() {
        this.document = new PDDocument();
        this.acroForm = new PDAcroForm(this.document);
        this.options = new List<string>();
        this.options.Add(" ");
        this.options.Add("A");
        this.options.Add("B");
    }

    internal virtual void CreateListBox() {
        PDChoice choiceField = new PDListBox(this.acroForm);
        JavaAssertions.Equal(
            choiceField.FieldType,
            choiceField.COSObject.GetNameAsString(COSName.Ft),
            null
        );
        JavaAssertions.Equal("Ch", choiceField.FieldType, null);
        JavaAssertions.False(choiceField.IsCombo, null);
    }

    internal virtual void CreateComboBox() {
        PDChoice choiceField = new PDComboBox(this.acroForm);
        JavaAssertions.Equal(
            choiceField.FieldType,
            choiceField.COSObject.GetNameAsString(COSName.Ft),
            null
        );
        JavaAssertions.Equal("Ch", choiceField.FieldType, null);
        JavaAssertions.True(choiceField.IsCombo, null);
    }

    internal virtual void GetOptionsFromStrings() {
        PDChoice choiceField = new PDComboBox(this.acroForm);
        var choiceFieldOptions = new COSArray();
        choiceFieldOptions.Add(new COSString(" "));
        choiceFieldOptions.Add(new COSString("A"));
        choiceFieldOptions.Add(new COSString("B"));
        choiceField.COSObject.SetItem(COSName.Opt, choiceFieldOptions);
        JavaAssertions.Equal(this.options, choiceField.Options, null);
    }

    internal virtual void GetOptionsFromCOSArray() {
        PDChoice choiceField = new PDComboBox(this.acroForm);
        var choiceFieldOptions = new COSArray();
        var entry = new COSArray();
        entry.Add(new COSString(" "));
        choiceFieldOptions.Add(entry);
        entry = new COSArray();
        entry.Add(new COSString("A"));
        choiceFieldOptions.Add(entry);
        entry = new COSArray();
        entry.Add(new COSString("B"));
        choiceFieldOptions.Add(entry);
        choiceField.COSObject.SetItem(COSName.Opt, choiceFieldOptions);
        JavaAssertions.Equal(this.options, choiceField.Options, null);
    }

    internal virtual void GetOptionsFromMixed() {
        PDChoice choiceField = new PDComboBox(this.acroForm);
        var choiceFieldOptions = new COSArray();
        choiceFieldOptions.Add(new COSString(" "));
        var entry = new COSArray();
        entry.Add(new COSString("A"));
        choiceFieldOptions.Add(entry);
        entry = new COSArray();
        entry.Add(new COSString("B"));
        choiceFieldOptions.Add(entry);
        choiceField.COSObject.SetItem(COSName.Opt, choiceFieldOptions);
        JavaAssertions.Equal(this.options, choiceField.Options, null);
    }

    internal virtual void PDFBox6150() {
        var pdfFile = Support.TestFile(Support.TestPath("pdfbox", "target/pdfs/PDFBOX-6150.pdf"));
        if (!File.Exists(pdfFile.FullName)) {
            return;
        }
        using (var document = Loader.LoadPDF(pdfFile)) {
            var acroForm = document.DocumentCatalog.AcroForm;
            var field = (PDChoice)acroForm.GetField("shipping_country");
            field.SetValue("DE");
            JavaAssertions.Equal("DE", field.Value[0], "The fields value should be set to DE");
            var content = TestUtils.GetStringsFromStream(field);
            var hasContent = JavaCompat.Any(JavaCompat.Stream(content), "Deutschland".Equals);
            JavaAssertions.True(
                hasContent,
                "The content should contain the display value for DE which is Deutschland"
            );
            document.Dispose();
        }
    }

    [Xunit.Fact]
    public void __Upstream_0137141679_769adc65565fa8cc() {
        SetUp();
        try {
            PDFBox6150();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2457733753_80295b308e6b7a9d() {
        SetUp();
        try {
            CreateComboBox();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0280972209_d8a3694f30b43a41() {
        SetUp();
        try {
            CreateListBox();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3368570212_b73b8e626dfee0c7() {
        SetUp();
        try {
            GetOptionsFromCOSArray();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_4208677097_bbd7af2cc44818c0() {
        SetUp();
        try {
            GetOptionsFromMixed();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0019063792_a26b61534ce33baa() {
        SetUp();
        try {
            GetOptionsFromStrings();
        } finally { }
    }
}
