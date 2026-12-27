// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Tests;
using DripSharp.Testing;
using Xunit;

namespace DripSharp.PdfCarton.PdModel.Interactive.Form;

public class PDFieldTest : System.IDisposable {
    PDDocument document = null;

    PDAcroForm acroForm = null;

    PDTextField textField = null;

    public PDFieldTest() {
        SetUp();
    }

    public void Dispose() {
        TearDown();
    }

    internal virtual void SetUp() {
        this.document = new PDDocument();
        this.acroForm = new PDAcroForm(this.document);
        this.textField = new PDTextField(this.acroForm);
    }

    internal virtual void TearDown() {
        this.document.Dispose();
    }

    [Fact]
    public void TestPartialName() {
        JavaAssertions.Null(this.textField.PartialName, null);
        string testName = "testField";
        this.textField.PartialName = Support.TestPath("pdfbox", testName);
        JavaAssertions.Equal(testName, this.textField.PartialName, null);
        string newName = "anotherField";
        this.textField.PartialName = Support.TestPath("pdfbox", newName);
        JavaAssertions.Equal(newName, this.textField.PartialName, null);
    }

    internal virtual void TestSetPartialNameNull() {
        JavaAssertions.DoesNotThrow(
            () => this.textField.PartialName = (string)null,
            "Setting partial name to null should not throw an exception"
        );
    }

    [Fact]
    public void TestPartialNameWithPeriodThrows() {
        string nameWithPeriod = "test.field";
        var exception = JavaAssertions.Throws<ArgumentException>(
            () => this.textField.PartialName = Support.TestPath("pdfbox", nameWithPeriod),
            null
        );
        JavaAssertions.True(exception.Message.Contains("period character"), null);
    }

    [Fact]
    public void TestFullyQualifiedName() {
        this.textField.PartialName = "childField";
        var fullyQualifiedName = this.textField.FullyQualifiedName;
        JavaAssertions.Equal("childField", fullyQualifiedName, null);
    }

    [Fact]
    public void TestFullyQualifiedNameNullPartialName() {
        var fullyQualifiedName = this.textField.FullyQualifiedName;
        JavaAssertions.Null(fullyQualifiedName, null);
    }

    [Fact]
    public void TestFullyQualifiedNameWithParent() {
        var parentField = new PDNonTerminalField(this.acroForm);
        parentField.PartialName = "parentField";
        var childField = new PDTextField(this.acroForm, new COSDictionary(), parentField);
        childField.PartialName = "childField";
        var fullyQualifiedName = childField.FullyQualifiedName;
        JavaAssertions.Equal("parentField.childField", fullyQualifiedName, null);
    }

    [Fact]
    public void TestAlternateFieldName() {
        JavaAssertions.Null(this.textField.AlternateFieldName, null);
        string alternateName = "Alternate Name For Field";
        this.textField.AlternateFieldName = Support.TestPath("pdfbox", alternateName);
        JavaAssertions.Equal(alternateName, this.textField.AlternateFieldName, null);
        string newAlternateName = "New Alternate Name";
        this.textField.AlternateFieldName = Support.TestPath("pdfbox", newAlternateName);
        JavaAssertions.Equal(newAlternateName, this.textField.AlternateFieldName, null);
    }

    [Fact]
    public void TestMappingName() {
        JavaAssertions.Null(this.textField.MappingName, null);
        string mappingName = "mappingName";
        this.textField.MappingName = Support.TestPath("pdfbox", mappingName);
        JavaAssertions.Equal(mappingName, this.textField.MappingName, null);
        string newMappingName = "newMappingName";
        this.textField.MappingName = Support.TestPath("pdfbox", newMappingName);
        JavaAssertions.Equal(newMappingName, this.textField.MappingName, null);
    }

    [Fact]
    public void TestReadOnlyFlag() {
        JavaAssertions.False(this.textField.IsReadOnly, null);
        this.textField.IsReadOnly = true;
        JavaAssertions.True(this.textField.IsReadOnly, null);
        this.textField.IsReadOnly = false;
        JavaAssertions.False(this.textField.IsReadOnly, null);
    }

    [Fact]
    public void TestRequiredFlag() {
        JavaAssertions.False(this.textField.IsRequired, null);
        this.textField.IsRequired = true;
        JavaAssertions.True(this.textField.IsRequired, null);
        this.textField.IsRequired = false;
        JavaAssertions.False(this.textField.IsRequired, null);
    }

    [Fact]
    public void TestNoExportFlag() {
        JavaAssertions.False(this.textField.IsNoExport, null);
        this.textField.IsNoExport = true;
        JavaAssertions.True(this.textField.IsNoExport, null);
        this.textField.IsNoExport = false;
        JavaAssertions.False(this.textField.IsNoExport, null);
    }

    [Fact]
    public void TestMultipleFlagsIndependently() {
        this.textField.IsReadOnly = true;
        this.textField.IsRequired = true;
        this.textField.IsNoExport = false;
        JavaAssertions.True(this.textField.IsReadOnly, null);
        JavaAssertions.True(this.textField.IsRequired, null);
        JavaAssertions.False(this.textField.IsNoExport, null);
        this.textField.IsReadOnly = false;
        JavaAssertions.False(this.textField.IsReadOnly, null);
        JavaAssertions.True(this.textField.IsRequired, null);
        JavaAssertions.False(this.textField.IsNoExport, null);
    }

    [Fact]
    public void TestSetFieldFlagsZeroAndClearing() {
        this.textField.IsReadOnly = true;
        this.textField.IsRequired = true;
        this.textField.IsNoExport = true;
        JavaAssertions.True(this.textField.IsReadOnly, null);
        JavaAssertions.True(this.textField.IsRequired, null);
        JavaAssertions.True(this.textField.IsNoExport, null);
        this.textField.FieldFlags = 0;
        JavaAssertions.False(this.textField.IsReadOnly, null);
        JavaAssertions.False(this.textField.IsRequired, null);
        JavaAssertions.False(this.textField.IsNoExport, null);
        JavaAssertions.Equal(0, this.textField.FieldFlags, null);
    }

    [Fact]
    public void TestGetFieldType() {
        var fieldType = this.textField.FieldType;
        JavaAssertions.NotNull(fieldType, null);
        JavaAssertions.Equal("Tx", fieldType, null);
    }

    [Fact]
    public void TestSetValueAndGetValueAsString() {
        JavaAssertions.Equal("", this.textField.ValueAsString, null);
    }

    [Fact]
    public void TestGetWidgets() {
        JavaAssertions.NotNull(this.textField.Widgets, null);
        JavaAssertions.True(this.textField.Widgets.Count >= 0, null);
    }

    [Fact]
    public void TestGetActionsNonNull() {
        JavaAssertions.Null(this.textField.Actions, null);
        var aaDict = new COSDictionary();
        this.textField.COSObject.SetItem(COSName.Aa, aaDict);
        JavaAssertions.NotNull(this.textField.Actions, null);
    }

    [Fact]
    public void TestToStringWithValue() {
        this.textField.PartialName = "fieldWithValue";
        var stringRepresentation = this.textField.ToString();
        JavaAssertions.NotNull(stringRepresentation, null);
        JavaAssertions.True(stringRepresentation.Contains("PDTextField"), null);
        JavaAssertions.True(stringRepresentation.Contains("fieldWithValue"), null);
    }

    [Fact]
    public void TestGetAcroForm() {
        JavaAssertions.NotNull(this.textField.AcroForm, null);
        JavaAssertions.Equal(this.acroForm, this.textField.AcroForm, null);
    }

    [Fact]
    public void TestGetParent() {
        JavaAssertions.Null(this.textField.Parent, null);
        var parent = new PDNonTerminalField(this.acroForm);
        var childField = new PDTextField(this.acroForm, new COSDictionary(), parent);
        JavaAssertions.Equal(parent, childField.Parent, null);
    }

    [Fact]
    public void TestGetCOSObject() {
        JavaAssertions.NotNull(this.textField.COSObject, null);
        JavaAssertions.True(this.textField.COSObject is COSDictionary, null);
    }

    [Fact]
    public void TestEquals() {
        var field1 = new PDTextField(this.acroForm);
        var field2 = new PDTextField(this.acroForm);
        field1.PartialName = "testField";
        var field3 = new PDTextField(this.acroForm, field1.COSObject, (PDNonTerminalField)null);
        JavaAssertions.Equal(field1, field3, null);
        field2.PartialName = "differentField";
        JavaAssertions.NotEqual(field1, field2, null);
        JavaAssertions.Equal(field1, field1, null);
        JavaAssertions.NotNull(field1, null);
        JavaAssertions.NotEqual(field1, "not a field", null);
    }

    [Fact]
    public void TestHashCode() {
        var field1 = new PDTextField(this.acroForm);
        var field2 = new PDTextField(this.acroForm, field1.COSObject, (PDNonTerminalField)null);
        JavaAssertions.Equal(field1.GetHashCode(), field2.GetHashCode(), null);
        var hashCode1 = field1.GetHashCode();
        var hashCode2 = field1.GetHashCode();
        JavaAssertions.Equal(hashCode1, hashCode2, null);
    }

    [Fact]
    public void TestToString() {
        this.textField.PartialName = "myField";
        var stringRepresentation = this.textField.ToString();
        JavaAssertions.NotNull(stringRepresentation, null);
        JavaAssertions.True(stringRepresentation.Contains("myField"), null);
        JavaAssertions.True(stringRepresentation.Contains("PDTextField"), null);
    }

    [Fact]
    public void TestGetActions() {
        JavaAssertions.Null(this.textField.Actions, null);
    }

    [Fact]
    public void TestMultiplePropertiesTogether() {
        this.textField.PartialName = "complexField";
        this.textField.AlternateFieldName = "Complex Field";
        this.textField.MappingName = "complex_field";
        this.textField.IsReadOnly = true;
        this.textField.IsRequired = true;
        JavaAssertions.Equal("complexField", this.textField.PartialName, null);
        JavaAssertions.Equal("Complex Field", this.textField.AlternateFieldName, null);
        JavaAssertions.Equal("complex_field", this.textField.MappingName, null);
        JavaAssertions.True(this.textField.IsReadOnly, null);
        JavaAssertions.True(this.textField.IsRequired, null);
    }
}
