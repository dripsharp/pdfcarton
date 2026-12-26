// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
namespace DripSharp.PdfCarton.PdModel.Interactive.Form;

public class PDFieldTest {
  private global::DripSharp.PdfCarton.PdModel.PDDocument document = null!;

  private global::DripSharp.PdfCarton.PdModel.Interactive.Form.PDAcroForm acroForm = null!;

  private global::DripSharp.PdfCarton.PdModel.Interactive.Form.PDTextField textField = null!;

  internal virtual void SetUp() {
    this.document = new global::DripSharp.PdfCarton.PdModel.PDDocument();
    this.acroForm
      = new global::DripSharp.PdfCarton.PdModel.Interactive.Form.PDAcroForm(this.document);
    this.textField
      = new global::DripSharp.PdfCarton.PdModel.Interactive.Form.PDTextField(this.acroForm);
  }

  internal virtual void TearDown() {
    this.document.Dispose();
  }

  internal virtual void TestPartialName() {
    global::DripSharp.Testing.JavaAssertions.Null(this.textField.PartialName, null);
    string testName = "testField";
    this.textField.PartialName = global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      testName);
    global::DripSharp.Testing.JavaAssertions.Equal(testName, this.textField.PartialName, null);
    string newName = "anotherField";
    this.textField.PartialName = global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      newName);
    global::DripSharp.Testing.JavaAssertions.Equal(newName, this.textField.PartialName, null);
  }

  internal virtual void TestSetPartialNameNull() {
    global::DripSharp.Testing.JavaAssertions.DoesNotThrow(()
      => this.textField.PartialName = (string)default!,
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "Setting partial name to null should not throw an exception"));
  }

  internal virtual void TestPartialNameWithPeriodThrows() {
    string nameWithPeriod = "test.field";
    global::System.ArgumentException exception
      = global::DripSharp.Testing.JavaAssertions.Throws<global::System.ArgumentException>(()
      => this.textField.PartialName = global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      nameWithPeriod), null);
    global::DripSharp.Testing.JavaAssertions.True(global::DripSharp.Runtime.JavaCompat.StringContains(global::DripSharp.Runtime.JavaCompat.ExceptionMessage(exception),
      "period character"), null);
  }

  internal virtual void TestFullyQualifiedName() {
    this.textField.PartialName = global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "childField");
    string fullyQualifiedName = this.textField.FullyQualifiedName;
    global::DripSharp.Testing.JavaAssertions.Equal("childField", fullyQualifiedName, null);
  }

  internal virtual void TestFullyQualifiedNameNullPartialName() {
    string fullyQualifiedName = this.textField.FullyQualifiedName;
    global::DripSharp.Testing.JavaAssertions.Null(fullyQualifiedName, null);
  }

  internal virtual void TestFullyQualifiedNameWithParent() {
    global::DripSharp.PdfCarton.PdModel.Interactive.Form.PDNonTerminalField parentField
      = new global::DripSharp.PdfCarton.PdModel.Interactive.Form.PDNonTerminalField(this.acroForm);
    parentField.PartialName = global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "parentField");
    global::DripSharp.PdfCarton.PdModel.Interactive.Form.PDTextField childField
      = new global::DripSharp.PdfCarton.PdModel.Interactive.Form.PDTextField(this.acroForm,
      new global::DripSharp.PdfCarton.Cos.COSDictionary(), parentField);
    childField.PartialName = global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "childField");
    string fullyQualifiedName = childField.FullyQualifiedName;
    global::DripSharp.Testing.JavaAssertions.Equal("parentField.childField", fullyQualifiedName,
      null);
  }

  internal virtual void TestAlternateFieldName() {
    global::DripSharp.Testing.JavaAssertions.Null(this.textField.AlternateFieldName, null);
    string alternateName = "Alternate Name For Field";
    this.textField.AlternateFieldName = global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      alternateName);
    global::DripSharp.Testing.JavaAssertions.Equal(alternateName,
      this.textField.AlternateFieldName, null);
    string newAlternateName = "New Alternate Name";
    this.textField.AlternateFieldName = global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      newAlternateName);
    global::DripSharp.Testing.JavaAssertions.Equal(newAlternateName,
      this.textField.AlternateFieldName, null);
  }

  internal virtual void TestMappingName() {
    global::DripSharp.Testing.JavaAssertions.Null(this.textField.MappingName, null);
    string mappingName = "mappingName";
    this.textField.MappingName = global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      mappingName);
    global::DripSharp.Testing.JavaAssertions.Equal(mappingName, this.textField.MappingName,
      null);
    string newMappingName = "newMappingName";
    this.textField.MappingName = global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      newMappingName);
    global::DripSharp.Testing.JavaAssertions.Equal(newMappingName, this.textField.MappingName,
      null);
  }

  internal virtual void TestReadOnlyFlag() {
    global::DripSharp.Testing.JavaAssertions.False(this.textField.IsReadOnly, null);
    this.textField.IsReadOnly = true;
    global::DripSharp.Testing.JavaAssertions.True(this.textField.IsReadOnly, null);
    this.textField.IsReadOnly = false;
    global::DripSharp.Testing.JavaAssertions.False(this.textField.IsReadOnly, null);
  }

  internal virtual void TestRequiredFlag() {
    global::DripSharp.Testing.JavaAssertions.False(this.textField.IsRequired, null);
    this.textField.IsRequired = true;
    global::DripSharp.Testing.JavaAssertions.True(this.textField.IsRequired, null);
    this.textField.IsRequired = false;
    global::DripSharp.Testing.JavaAssertions.False(this.textField.IsRequired, null);
  }

  internal virtual void TestNoExportFlag() {
    global::DripSharp.Testing.JavaAssertions.False(this.textField.IsNoExport, null);
    this.textField.IsNoExport = true;
    global::DripSharp.Testing.JavaAssertions.True(this.textField.IsNoExport, null);
    this.textField.IsNoExport = false;
    global::DripSharp.Testing.JavaAssertions.False(this.textField.IsNoExport, null);
  }

  internal virtual void TestMultipleFlagsIndependently() {
    this.textField.IsReadOnly = true;
    this.textField.IsRequired = true;
    this.textField.IsNoExport = false;
    global::DripSharp.Testing.JavaAssertions.True(this.textField.IsReadOnly, null);
    global::DripSharp.Testing.JavaAssertions.True(this.textField.IsRequired, null);
    global::DripSharp.Testing.JavaAssertions.False(this.textField.IsNoExport, null);
    this.textField.IsReadOnly = false;
    global::DripSharp.Testing.JavaAssertions.False(this.textField.IsReadOnly, null);
    global::DripSharp.Testing.JavaAssertions.True(this.textField.IsRequired, null);
    global::DripSharp.Testing.JavaAssertions.False(this.textField.IsNoExport, null);
  }

  internal virtual void TestSetFieldFlagsZeroAndClearing() {
    this.textField.IsReadOnly = true;
    this.textField.IsRequired = true;
    this.textField.IsNoExport = true;
    global::DripSharp.Testing.JavaAssertions.True(this.textField.IsReadOnly, null);
    global::DripSharp.Testing.JavaAssertions.True(this.textField.IsRequired, null);
    global::DripSharp.Testing.JavaAssertions.True(this.textField.IsNoExport, null);
    this.textField.FieldFlags = 0;
    global::DripSharp.Testing.JavaAssertions.False(this.textField.IsReadOnly, null);
    global::DripSharp.Testing.JavaAssertions.False(this.textField.IsRequired, null);
    global::DripSharp.Testing.JavaAssertions.False(this.textField.IsNoExport, null);
    global::DripSharp.Testing.JavaAssertions.Equal(0, this.textField.FieldFlags, null);
  }

  internal virtual void TestGetFieldType() {
    string fieldType = this.textField.FieldType;
    global::DripSharp.Testing.JavaAssertions.NotNull(fieldType, null);
    global::DripSharp.Testing.JavaAssertions.Equal("Tx", fieldType, null);
  }

  internal virtual void TestSetValueAndGetValueAsString() {
    global::DripSharp.Testing.JavaAssertions.Equal("", this.textField.ValueAsString, null);
  }

  internal virtual void TestGetWidgets() {
    global::DripSharp.Testing.JavaAssertions.NotNull(this.textField.Widgets, null);
    global::DripSharp.Testing.JavaAssertions.True((global::DripSharp.Runtime.JavaCompat.CollectionCount(this.textField.Widgets)
      >= 0), null);
  }

  internal virtual void TestGetActionsNonNull() {
    global::DripSharp.Testing.JavaAssertions.Null(this.textField.Actions, null);
    global::DripSharp.PdfCarton.Cos.COSDictionary aaDict
      = new global::DripSharp.PdfCarton.Cos.COSDictionary();
    this.textField.COSObject.SetItem(global::DripSharp.PdfCarton.Cos.COSName.Aa, aaDict);
    global::DripSharp.Testing.JavaAssertions.NotNull(this.textField.Actions, null);
  }

  internal virtual void TestToStringWithValue() {
    this.textField.PartialName = global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "fieldWithValue");
    string stringRepresentation = this.textField.ToString();
    global::DripSharp.Testing.JavaAssertions.NotNull(stringRepresentation, null);
    global::DripSharp.Testing.JavaAssertions.True(global::DripSharp.Runtime.JavaCompat.StringContains(stringRepresentation,
      "PDTextField"), null);
    global::DripSharp.Testing.JavaAssertions.True(global::DripSharp.Runtime.JavaCompat.StringContains(stringRepresentation,
      "fieldWithValue"), null);
  }

  internal virtual void TestGetAcroForm() {
    global::DripSharp.Testing.JavaAssertions.NotNull(this.textField.AcroForm, null);
    global::DripSharp.Testing.JavaAssertions.Equal(this.acroForm, this.textField.AcroForm,
      null);
  }

  internal virtual void TestGetParent() {
    global::DripSharp.Testing.JavaAssertions.Null(this.textField.Parent, null);
    global::DripSharp.PdfCarton.PdModel.Interactive.Form.PDNonTerminalField parent
      = new global::DripSharp.PdfCarton.PdModel.Interactive.Form.PDNonTerminalField(this.acroForm);
    global::DripSharp.PdfCarton.PdModel.Interactive.Form.PDTextField childField
      = new global::DripSharp.PdfCarton.PdModel.Interactive.Form.PDTextField(this.acroForm,
      new global::DripSharp.PdfCarton.Cos.COSDictionary(), parent);
    global::DripSharp.Testing.JavaAssertions.Equal(parent, childField.Parent, null);
  }

  internal virtual void TestGetCOSObject() {
    global::DripSharp.Testing.JavaAssertions.NotNull(this.textField.COSObject, null);
    global::DripSharp.Testing.JavaAssertions.True((this.textField.COSObject is global::DripSharp.PdfCarton.Cos.COSDictionary),
      null);
  }

  internal virtual void TestEquals() {
    global::DripSharp.PdfCarton.PdModel.Interactive.Form.PDTextField field1
      = new global::DripSharp.PdfCarton.PdModel.Interactive.Form.PDTextField(this.acroForm);
    global::DripSharp.PdfCarton.PdModel.Interactive.Form.PDTextField field2
      = new global::DripSharp.PdfCarton.PdModel.Interactive.Form.PDTextField(this.acroForm);
    field1.PartialName = global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "testField");
    global::DripSharp.PdfCarton.PdModel.Interactive.Form.PDTextField field3
      = new global::DripSharp.PdfCarton.PdModel.Interactive.Form.PDTextField(this.acroForm,
      field1.COSObject,
      (global::DripSharp.PdfCarton.PdModel.Interactive.Form.PDNonTerminalField)default!);
    global::DripSharp.Testing.JavaAssertions.Equal(field1, field3, null);
    field2.PartialName = global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "differentField");
    global::DripSharp.Testing.JavaAssertions.NotEqual(field1, field2, null);
    global::DripSharp.Testing.JavaAssertions.Equal(field1, field1, null);
    global::DripSharp.Testing.JavaAssertions.NotNull(field1, null);
    global::DripSharp.Testing.JavaAssertions.NotEqual(field1, "not a field", null);
  }

  internal virtual void TestHashCode() {
    global::DripSharp.PdfCarton.PdModel.Interactive.Form.PDTextField field1
      = new global::DripSharp.PdfCarton.PdModel.Interactive.Form.PDTextField(this.acroForm);
    global::DripSharp.PdfCarton.PdModel.Interactive.Form.PDTextField field2
      = new global::DripSharp.PdfCarton.PdModel.Interactive.Form.PDTextField(this.acroForm,
      field1.COSObject,
      (global::DripSharp.PdfCarton.PdModel.Interactive.Form.PDNonTerminalField)default!);
    global::DripSharp.Testing.JavaAssertions.Equal(field1.GetHashCode(), field2.GetHashCode(),
      null);
    int hashCode1 = field1.GetHashCode();
    int hashCode2 = field1.GetHashCode();
    global::DripSharp.Testing.JavaAssertions.Equal(hashCode1, hashCode2, null);
  }

  internal virtual void TestToString() {
    this.textField.PartialName = global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "myField");
    string stringRepresentation = this.textField.ToString();
    global::DripSharp.Testing.JavaAssertions.NotNull(stringRepresentation, null);
    global::DripSharp.Testing.JavaAssertions.True(global::DripSharp.Runtime.JavaCompat.StringContains(stringRepresentation,
      "myField"), null);
    global::DripSharp.Testing.JavaAssertions.True(global::DripSharp.Runtime.JavaCompat.StringContains(stringRepresentation,
      "PDTextField"), null);
  }

  internal virtual void TestGetActions() {
    global::DripSharp.Testing.JavaAssertions.Null(this.textField.Actions, null);
  }

  internal virtual void TestMultiplePropertiesTogether() {
    this.textField.PartialName = global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "complexField");
    this.textField.AlternateFieldName = global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "Complex Field");
    this.textField.MappingName = global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "complex_field");
    this.textField.IsReadOnly = true;
    this.textField.IsRequired = true;
    global::DripSharp.Testing.JavaAssertions.Equal("complexField", this.textField.PartialName,
      null);
    global::DripSharp.Testing.JavaAssertions.Equal("Complex Field",
      this.textField.AlternateFieldName, null);
    global::DripSharp.Testing.JavaAssertions.Equal("complex_field", this.textField.MappingName,
      null);
    global::DripSharp.Testing.JavaAssertions.True(this.textField.IsReadOnly, null);
    global::DripSharp.Testing.JavaAssertions.True(this.textField.IsRequired, null);
  }

  [Xunit.Fact]
  public void __Upstream_3708423037_ccaf19cca3e48cf9() {
    this.SetUp();
    try {
      this.TestAlternateFieldName();
    } finally {
      this.TearDown();
    }
  }

  [Xunit.Fact]
  public void __Upstream_3471735537_cf38b39770e93d56() {
    this.SetUp();
    try {
      this.TestEquals();
    } finally {
      this.TearDown();
    }
  }

  [Xunit.Fact]
  public void __Upstream_0718170575_739dd6bd4ab960b7() {
    this.SetUp();
    try {
      this.TestFullyQualifiedName();
    } finally {
      this.TearDown();
    }
  }

  [Xunit.Fact]
  public void __Upstream_1605213654_4f1a5980aca17463() {
    this.SetUp();
    try {
      this.TestFullyQualifiedNameNullPartialName();
    } finally {
      this.TearDown();
    }
  }

  [Xunit.Fact]
  public void __Upstream_2788362303_b275d94c12db26b2() {
    this.SetUp();
    try {
      this.TestFullyQualifiedNameWithParent();
    } finally {
      this.TearDown();
    }
  }

  [Xunit.Fact]
  public void __Upstream_1856799943_c7abed9f8670d0e1() {
    this.SetUp();
    try {
      this.TestGetAcroForm();
    } finally {
      this.TearDown();
    }
  }

  [Xunit.Fact]
  public void __Upstream_1308530425_99a04f865b15335c() {
    this.SetUp();
    try {
      this.TestGetActions();
    } finally {
      this.TearDown();
    }
  }

  [Xunit.Fact]
  public void __Upstream_1951702203_6552e5b04a859862() {
    this.SetUp();
    try {
      this.TestGetActionsNonNull();
    } finally {
      this.TearDown();
    }
  }

  [Xunit.Fact]
  public void __Upstream_3571534498_8609c6296a4feefc() {
    this.SetUp();
    try {
      this.TestGetCOSObject();
    } finally {
      this.TearDown();
    }
  }

  [Xunit.Fact]
  public void __Upstream_0139220560_e756644e8e216fc7() {
    this.SetUp();
    try {
      this.TestGetFieldType();
    } finally {
      this.TearDown();
    }
  }

  [Xunit.Fact]
  public void __Upstream_3517778734_5dc5b7d722c58b32() {
    this.SetUp();
    try {
      this.TestGetParent();
    } finally {
      this.TearDown();
    }
  }

  [Xunit.Fact]
  public void __Upstream_3810671787_fc025227df573a2c() {
    this.SetUp();
    try {
      this.TestGetWidgets();
    } finally {
      this.TearDown();
    }
  }

  [Xunit.Fact]
  public void __Upstream_3009520333_9d8f935e91efe6c9() {
    this.SetUp();
    try {
      this.TestHashCode();
    } finally {
      this.TearDown();
    }
  }

  [Xunit.Fact]
  public void __Upstream_0307045511_e5138a0b2e515592() {
    this.SetUp();
    try {
      this.TestMappingName();
    } finally {
      this.TearDown();
    }
  }

  [Xunit.Fact]
  public void __Upstream_3021295522_9c179a6798327ab4() {
    this.SetUp();
    try {
      this.TestMultipleFlagsIndependently();
    } finally {
      this.TearDown();
    }
  }

  [Xunit.Fact]
  public void __Upstream_3302046959_f55447a4a0511a8b() {
    this.SetUp();
    try {
      this.TestMultiplePropertiesTogether();
    } finally {
      this.TearDown();
    }
  }

  [Xunit.Fact]
  public void __Upstream_0506939283_b2b555a1767530b9() {
    this.SetUp();
    try {
      this.TestNoExportFlag();
    } finally {
      this.TearDown();
    }
  }

  [Xunit.Fact]
  public void __Upstream_2199929786_ee3225d8a705f558() {
    this.SetUp();
    try {
      this.TestPartialName();
    } finally {
      this.TearDown();
    }
  }

  [Xunit.Fact]
  public void __Upstream_0491545390_86be84a337b68ac4() {
    this.SetUp();
    try {
      this.TestPartialNameWithPeriodThrows();
    } finally {
      this.TearDown();
    }
  }

  [Xunit.Fact]
  public void __Upstream_3956994720_a6c311d67f5b8b78() {
    this.SetUp();
    try {
      this.TestReadOnlyFlag();
    } finally {
      this.TearDown();
    }
  }

  [Xunit.Fact]
  public void __Upstream_1549469021_0eb375e3111ce515() {
    this.SetUp();
    try {
      this.TestRequiredFlag();
    } finally {
      this.TearDown();
    }
  }

  [Xunit.Fact]
  public void __Upstream_4158908327_25b11a5e935f4677() {
    this.SetUp();
    try {
      this.TestSetFieldFlagsZeroAndClearing();
    } finally {
      this.TearDown();
    }
  }

  [Xunit.Fact]
  public void __Upstream_0262190356_522ea2819f2d440c() {
    this.SetUp();
    try {
      this.TestSetValueAndGetValueAsString();
    } finally {
      this.TearDown();
    }
  }

  [Xunit.Fact]
  public void __Upstream_1084901662_0c51109f9de73ad4() {
    this.SetUp();
    try {
      this.TestToString();
    } finally {
      this.TearDown();
    }
  }

  [Xunit.Fact]
  public void __Upstream_0499430605_4d7eef1292b35e5c() {
    this.SetUp();
    try {
      this.TestToStringWithValue();
    } finally {
      this.TearDown();
    }
  }
}
