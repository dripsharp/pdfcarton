// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Tests;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.PdModel.Interactive.Form;

public class PDFieldTest {
    PDDocument document = null;

    PDAcroForm acroForm = null;

    PDTextField textField = null;

    internal virtual void SetUp() {
        this.document = new PDDocument();
        this.acroForm = new PDAcroForm(this.document);
        this.textField = new PDTextField(this.acroForm);
    }

    internal virtual void TearDown() {
        this.document.Dispose();
    }

    internal virtual void TestPartialName() {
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

    internal virtual void TestPartialNameWithPeriodThrows() {
        string nameWithPeriod = "test.field";
        var exception = JavaAssertions.Throws<ArgumentException>(
            () => this.textField.PartialName = Support.TestPath("pdfbox", nameWithPeriod),
            null
        );
        JavaAssertions.True(exception.Message.Contains("period character"), null);
    }

    internal virtual void TestFullyQualifiedName() {
        this.textField.PartialName = "childField";
        var fullyQualifiedName = this.textField.FullyQualifiedName;
        JavaAssertions.Equal("childField", fullyQualifiedName, null);
    }

    internal virtual void TestFullyQualifiedNameNullPartialName() {
        var fullyQualifiedName = this.textField.FullyQualifiedName;
        JavaAssertions.Null(fullyQualifiedName, null);
    }

    internal virtual void TestFullyQualifiedNameWithParent() {
        var parentField = new PDNonTerminalField(this.acroForm);
        parentField.PartialName = "parentField";
        var childField = new PDTextField(this.acroForm, new COSDictionary(), parentField);
        childField.PartialName = "childField";
        var fullyQualifiedName = childField.FullyQualifiedName;
        JavaAssertions.Equal("parentField.childField", fullyQualifiedName, null);
    }

    internal virtual void TestAlternateFieldName() {
        JavaAssertions.Null(this.textField.AlternateFieldName, null);
        string alternateName = "Alternate Name For Field";
        this.textField.AlternateFieldName = Support.TestPath("pdfbox", alternateName);
        JavaAssertions.Equal(alternateName, this.textField.AlternateFieldName, null);
        string newAlternateName = "New Alternate Name";
        this.textField.AlternateFieldName = Support.TestPath("pdfbox", newAlternateName);
        JavaAssertions.Equal(newAlternateName, this.textField.AlternateFieldName, null);
    }

    internal virtual void TestMappingName() {
        JavaAssertions.Null(this.textField.MappingName, null);
        string mappingName = "mappingName";
        this.textField.MappingName = Support.TestPath("pdfbox", mappingName);
        JavaAssertions.Equal(mappingName, this.textField.MappingName, null);
        string newMappingName = "newMappingName";
        this.textField.MappingName = Support.TestPath("pdfbox", newMappingName);
        JavaAssertions.Equal(newMappingName, this.textField.MappingName, null);
    }

    internal virtual void TestReadOnlyFlag() {
        JavaAssertions.False(this.textField.IsReadOnly, null);
        this.textField.IsReadOnly = true;
        JavaAssertions.True(this.textField.IsReadOnly, null);
        this.textField.IsReadOnly = false;
        JavaAssertions.False(this.textField.IsReadOnly, null);
    }

    internal virtual void TestRequiredFlag() {
        JavaAssertions.False(this.textField.IsRequired, null);
        this.textField.IsRequired = true;
        JavaAssertions.True(this.textField.IsRequired, null);
        this.textField.IsRequired = false;
        JavaAssertions.False(this.textField.IsRequired, null);
    }

    internal virtual void TestNoExportFlag() {
        JavaAssertions.False(this.textField.IsNoExport, null);
        this.textField.IsNoExport = true;
        JavaAssertions.True(this.textField.IsNoExport, null);
        this.textField.IsNoExport = false;
        JavaAssertions.False(this.textField.IsNoExport, null);
    }

    internal virtual void TestMultipleFlagsIndependently() {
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

    internal virtual void TestSetFieldFlagsZeroAndClearing() {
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

    internal virtual void TestGetFieldType() {
        var fieldType = this.textField.FieldType;
        JavaAssertions.NotNull(fieldType, null);
        JavaAssertions.Equal("Tx", fieldType, null);
    }

    internal virtual void TestSetValueAndGetValueAsString() {
        JavaAssertions.Equal("", this.textField.ValueAsString, null);
    }

    internal virtual void TestGetWidgets() {
        JavaAssertions.NotNull(this.textField.Widgets, null);
        JavaAssertions.True(this.textField.Widgets.Count >= 0, null);
    }

    internal virtual void TestGetActionsNonNull() {
        JavaAssertions.Null(this.textField.Actions, null);
        var aaDict = new COSDictionary();
        this.textField.COSObject.SetItem(COSName.Aa, aaDict);
        JavaAssertions.NotNull(this.textField.Actions, null);
    }

    internal virtual void TestToStringWithValue() {
        this.textField.PartialName = "fieldWithValue";
        var stringRepresentation = this.textField.ToString();
        JavaAssertions.NotNull(stringRepresentation, null);
        JavaAssertions.True(stringRepresentation.Contains("PDTextField"), null);
        JavaAssertions.True(stringRepresentation.Contains("fieldWithValue"), null);
    }

    internal virtual void TestGetAcroForm() {
        JavaAssertions.NotNull(this.textField.AcroForm, null);
        JavaAssertions.Equal(this.acroForm, this.textField.AcroForm, null);
    }

    internal virtual void TestGetParent() {
        JavaAssertions.Null(this.textField.Parent, null);
        var parent = new PDNonTerminalField(this.acroForm);
        var childField = new PDTextField(this.acroForm, new COSDictionary(), parent);
        JavaAssertions.Equal(parent, childField.Parent, null);
    }

    internal virtual void TestGetCOSObject() {
        JavaAssertions.NotNull(this.textField.COSObject, null);
        JavaAssertions.True(this.textField.COSObject is COSDictionary, null);
    }

    internal virtual void TestEquals() {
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

    internal virtual void TestHashCode() {
        var field1 = new PDTextField(this.acroForm);
        var field2 = new PDTextField(this.acroForm, field1.COSObject, (PDNonTerminalField)null);
        JavaAssertions.Equal(field1.GetHashCode(), field2.GetHashCode(), null);
        var hashCode1 = field1.GetHashCode();
        var hashCode2 = field1.GetHashCode();
        JavaAssertions.Equal(hashCode1, hashCode2, null);
    }

    internal virtual void TestToString() {
        this.textField.PartialName = "myField";
        var stringRepresentation = this.textField.ToString();
        JavaAssertions.NotNull(stringRepresentation, null);
        JavaAssertions.True(stringRepresentation.Contains("myField"), null);
        JavaAssertions.True(stringRepresentation.Contains("PDTextField"), null);
    }

    internal virtual void TestGetActions() {
        JavaAssertions.Null(this.textField.Actions, null);
    }

    internal virtual void TestMultiplePropertiesTogether() {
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

    [Xunit.Fact]
    public void __Upstream_3708423037_ccaf19cca3e48cf9() {
        SetUp();
        try {
            TestAlternateFieldName();
        } finally {
            TearDown();
        }
    }

    [Xunit.Fact]
    public void __Upstream_3471735537_cf38b39770e93d56() {
        SetUp();
        try {
            TestEquals();
        } finally {
            TearDown();
        }
    }

    [Xunit.Fact]
    public void __Upstream_0718170575_739dd6bd4ab960b7() {
        SetUp();
        try {
            TestFullyQualifiedName();
        } finally {
            TearDown();
        }
    }

    [Xunit.Fact]
    public void __Upstream_1605213654_4f1a5980aca17463() {
        SetUp();
        try {
            TestFullyQualifiedNameNullPartialName();
        } finally {
            TearDown();
        }
    }

    [Xunit.Fact]
    public void __Upstream_2788362303_b275d94c12db26b2() {
        SetUp();
        try {
            TestFullyQualifiedNameWithParent();
        } finally {
            TearDown();
        }
    }

    [Xunit.Fact]
    public void __Upstream_1856799943_c7abed9f8670d0e1() {
        SetUp();
        try {
            TestGetAcroForm();
        } finally {
            TearDown();
        }
    }

    [Xunit.Fact]
    public void __Upstream_1308530425_99a04f865b15335c() {
        SetUp();
        try {
            TestGetActions();
        } finally {
            TearDown();
        }
    }

    [Xunit.Fact]
    public void __Upstream_1951702203_6552e5b04a859862() {
        SetUp();
        try {
            TestGetActionsNonNull();
        } finally {
            TearDown();
        }
    }

    [Xunit.Fact]
    public void __Upstream_3571534498_8609c6296a4feefc() {
        SetUp();
        try {
            TestGetCOSObject();
        } finally {
            TearDown();
        }
    }

    [Xunit.Fact]
    public void __Upstream_0139220560_e756644e8e216fc7() {
        SetUp();
        try {
            TestGetFieldType();
        } finally {
            TearDown();
        }
    }

    [Xunit.Fact]
    public void __Upstream_3517778734_5dc5b7d722c58b32() {
        SetUp();
        try {
            TestGetParent();
        } finally {
            TearDown();
        }
    }

    [Xunit.Fact]
    public void __Upstream_3810671787_fc025227df573a2c() {
        SetUp();
        try {
            TestGetWidgets();
        } finally {
            TearDown();
        }
    }

    [Xunit.Fact]
    public void __Upstream_3009520333_9d8f935e91efe6c9() {
        SetUp();
        try {
            TestHashCode();
        } finally {
            TearDown();
        }
    }

    [Xunit.Fact]
    public void __Upstream_0307045511_e5138a0b2e515592() {
        SetUp();
        try {
            TestMappingName();
        } finally {
            TearDown();
        }
    }

    [Xunit.Fact]
    public void __Upstream_3021295522_9c179a6798327ab4() {
        SetUp();
        try {
            TestMultipleFlagsIndependently();
        } finally {
            TearDown();
        }
    }

    [Xunit.Fact]
    public void __Upstream_3302046959_f55447a4a0511a8b() {
        SetUp();
        try {
            TestMultiplePropertiesTogether();
        } finally {
            TearDown();
        }
    }

    [Xunit.Fact]
    public void __Upstream_0506939283_b2b555a1767530b9() {
        SetUp();
        try {
            TestNoExportFlag();
        } finally {
            TearDown();
        }
    }

    [Xunit.Fact]
    public void __Upstream_2199929786_ee3225d8a705f558() {
        SetUp();
        try {
            TestPartialName();
        } finally {
            TearDown();
        }
    }

    [Xunit.Fact]
    public void __Upstream_0491545390_86be84a337b68ac4() {
        SetUp();
        try {
            TestPartialNameWithPeriodThrows();
        } finally {
            TearDown();
        }
    }

    [Xunit.Fact]
    public void __Upstream_3956994720_a6c311d67f5b8b78() {
        SetUp();
        try {
            TestReadOnlyFlag();
        } finally {
            TearDown();
        }
    }

    [Xunit.Fact]
    public void __Upstream_1549469021_0eb375e3111ce515() {
        SetUp();
        try {
            TestRequiredFlag();
        } finally {
            TearDown();
        }
    }

    [Xunit.Fact]
    public void __Upstream_4158908327_25b11a5e935f4677() {
        SetUp();
        try {
            TestSetFieldFlagsZeroAndClearing();
        } finally {
            TearDown();
        }
    }

    [Xunit.Fact]
    public void __Upstream_0262190356_522ea2819f2d440c() {
        SetUp();
        try {
            TestSetValueAndGetValueAsString();
        } finally {
            TearDown();
        }
    }

    [Xunit.Fact]
    public void __Upstream_1084901662_0c51109f9de73ad4() {
        SetUp();
        try {
            TestToString();
        } finally {
            TearDown();
        }
    }

    [Xunit.Fact]
    public void __Upstream_0499430605_4d7eef1292b35e5c() {
        SetUp();
        try {
            TestToStringWithValue();
        } finally {
            TearDown();
        }
    }
}
