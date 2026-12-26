// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Tests;
using DripSharp.PdfCarton.Xmp.Types;
using DripSharp.Runtime;
using Xunit;

namespace DripSharp.PdfCarton.Xmp.Schema;

public class PhotoshopSchemaTest {
    XMPMetadata metadata = null;

    Type schemaClass = null;

    public PhotoshopSchemaTest() {
        InitMetadata();
    }

    internal virtual void InitMetadata() {
        this.metadata = XMPMetadata.CreateXMPMetadata();
        this.schemaClass = typeof(PhotoshopSchema);
    }

    [Theory]
    [MemberData(nameof(TestInitializedToNullData))]
    public void TestInitializedToNull(string fieldName, Types.Types type, Cardinality card) {
        var schemaTester = new SchemaTester(
            this.metadata,
            this.schemaClass,
            Support.TestPath("xmpbox", fieldName),
            type,
            card
        );
        schemaTester.TestInitializedToNull();
    }

    [Theory]
    [MemberData(nameof(TestSettingValueData))]
    public void TestSettingValue(string fieldName, Types.Types type, Cardinality card) {
        var schemaTester = new SchemaTester(
            this.metadata,
            this.schemaClass,
            Support.TestPath("xmpbox", fieldName),
            type,
            card
        );
        schemaTester.TestSettingValue();
    }

    [Theory]
    [MemberData(nameof(TestRandomSettingValueData))]
    public void TestRandomSettingValue(string fieldName, Types.Types type, Cardinality card) {
        var schemaTester = new SchemaTester(
            this.metadata,
            this.schemaClass,
            Support.TestPath("xmpbox", fieldName),
            type,
            card
        );
        schemaTester.TestRandomSettingValue();
    }

    [Theory]
    [MemberData(nameof(TestSettingValueInArrayData))]
    public void TestSettingValueInArray(string fieldName, Types.Types type, Cardinality card) {
        var schemaTester = new SchemaTester(
            this.metadata,
            this.schemaClass,
            Support.TestPath("xmpbox", fieldName),
            type,
            card
        );
        schemaTester.TestSettingValueInArray();
    }

    [Theory]
    [MemberData(nameof(TestRandomSettingValueInArrayData))]
    public void TestRandomSettingValueInArray(
        string fieldName,
        Types.Types type,
        Cardinality card
    ) {
        var schemaTester = new SchemaTester(
            this.metadata,
            this.schemaClass,
            Support.TestPath("xmpbox", fieldName),
            type,
            card
        );
        schemaTester.TestRandomSettingValueInArray();
    }

    [Theory]
    [MemberData(nameof(TestPropertySetterSimpleData))]
    public void TestPropertySetterSimple(string fieldName, Types.Types type, Cardinality card) {
        var schemaTester = new SchemaTester(
            this.metadata,
            this.schemaClass,
            Support.TestPath("xmpbox", fieldName),
            type,
            card
        );
        schemaTester.TestPropertySetterSimple();
    }

    [Theory]
    [MemberData(nameof(TestRandomPropertySetterSimpleData))]
    public void TestRandomPropertySetterSimple(
        string fieldName,
        Types.Types type,
        Cardinality card
    ) {
        var schemaTester = new SchemaTester(
            this.metadata,
            this.schemaClass,
            Support.TestPath("xmpbox", fieldName),
            type,
            card
        );
        schemaTester.TestRandomPropertySetterSimple();
    }

    [Theory]
    [MemberData(nameof(TestRandomSetterSimpleData))]
    public void TestRandomSetterSimple(string fieldName, Types.Types type, Cardinality card) {
        var schemaTester = new SchemaTester(
            this.metadata,
            this.schemaClass,
            Support.TestPath("xmpbox", fieldName),
            type,
            card
        );
        schemaTester.TestRandomSetterSimple();
    }

    [Theory]
    [MemberData(nameof(TestPropertySetterInArrayData))]
    public void TestPropertySetterInArray(string fieldName, Types.Types type, Cardinality card) {
        var schemaTester = new SchemaTester(
            this.metadata,
            this.schemaClass,
            Support.TestPath("xmpbox", fieldName),
            type,
            card
        );
        schemaTester.TestPropertySetterInArray();
    }

    [Theory]
    [MemberData(nameof(TestRandomPropertySetterInArrayData))]
    public void TestRandomPropertySetterInArray(
        string fieldName,
        Types.Types type,
        Cardinality card
    ) {
        var schemaTester = new SchemaTester(
            this.metadata,
            this.schemaClass,
            Support.TestPath("xmpbox", fieldName),
            type,
            card
        );
        schemaTester.TestRandomPropertySetterInArray();
    }

    static IEnumerable<object[]> InitializeParameters() {
        return JavaCompat.StreamOf(
            new object[] { "AncestorID", Types.Types.Uri, Cardinality.Simple },
            new object[] { "AuthorsPosition", Types.Types.Text, Cardinality.Simple },
            new object[] { "CaptionWriter", Types.Types.ProperName, Cardinality.Simple },
            new object[] { "Category", Types.Types.Text, Cardinality.Simple },
            new object[] { "City", Types.Types.Text, Cardinality.Simple },
            new object[] { "ColorMode", Types.Types.Integer, Cardinality.Simple },
            new object[] { "Country", Types.Types.Text, Cardinality.Simple },
            new object[] { "Credit", Types.Types.Text, Cardinality.Simple },
            new object[] { "DateCreated", Types.Types.Date, Cardinality.Simple },
            new object[] { "Headline", Types.Types.Text, Cardinality.Simple },
            new object[] { "History", Types.Types.Text, Cardinality.Simple },
            new object[] { "ICCProfile", Types.Types.Text, Cardinality.Simple },
            new object[] { "Instructions", Types.Types.Text, Cardinality.Simple },
            new object[] { "Source", Types.Types.Text, Cardinality.Simple },
            new object[] { "State", Types.Types.Text, Cardinality.Simple },
            new object[] { "SupplementalCategories", Types.Types.Text, Cardinality.Simple },
            new object[] { "TransmissionReference", Types.Types.Text, Cardinality.Simple },
            new object[] { "Urgency", Types.Types.Integer, Cardinality.Simple }
        );
    }

    public static IEnumerable<object[]> TestInitializedToNullData() {
        foreach (var value in InitializeParameters()) {
            object[] row = (object?)value is object[] values ? values : new object[] { value };
            yield return new object[] {
                Support.TheoryArgument<string>(row[0]),
                Support.TheoryArgument<Types.Types>(row[1]),
                Support.TheoryArgument<Cardinality>(row[2]),
            };
        }
    }

    public static IEnumerable<object[]> TestPropertySetterInArrayData() {
        foreach (var value in InitializeParameters()) {
            object[] row = (object?)value is object[] values ? values : new object[] { value };
            yield return new object[] {
                Support.TheoryArgument<string>(row[0]),
                Support.TheoryArgument<Types.Types>(row[1]),
                Support.TheoryArgument<Cardinality>(row[2]),
            };
        }
    }

    public static IEnumerable<object[]> TestPropertySetterSimpleData() {
        foreach (var value in InitializeParameters()) {
            object[] row = (object?)value is object[] values ? values : new object[] { value };
            yield return new object[] {
                Support.TheoryArgument<string>(row[0]),
                Support.TheoryArgument<Types.Types>(row[1]),
                Support.TheoryArgument<Cardinality>(row[2]),
            };
        }
    }

    public static IEnumerable<object[]> TestRandomPropertySetterInArrayData() {
        foreach (var value in InitializeParameters()) {
            object[] row = (object?)value is object[] values ? values : new object[] { value };
            yield return new object[] {
                Support.TheoryArgument<string>(row[0]),
                Support.TheoryArgument<Types.Types>(row[1]),
                Support.TheoryArgument<Cardinality>(row[2]),
            };
        }
    }

    public static IEnumerable<object[]> TestRandomPropertySetterSimpleData() {
        foreach (var value in InitializeParameters()) {
            object[] row = (object?)value is object[] values ? values : new object[] { value };
            yield return new object[] {
                Support.TheoryArgument<string>(row[0]),
                Support.TheoryArgument<Types.Types>(row[1]),
                Support.TheoryArgument<Cardinality>(row[2]),
            };
        }
    }

    public static IEnumerable<object[]> TestRandomSetterSimpleData() {
        foreach (var value in InitializeParameters()) {
            object[] row = (object?)value is object[] values ? values : new object[] { value };
            yield return new object[] {
                Support.TheoryArgument<string>(row[0]),
                Support.TheoryArgument<Types.Types>(row[1]),
                Support.TheoryArgument<Cardinality>(row[2]),
            };
        }
    }

    public static IEnumerable<object[]> TestRandomSettingValueData() {
        foreach (var value in InitializeParameters()) {
            object[] row = (object?)value is object[] values ? values : new object[] { value };
            yield return new object[] {
                Support.TheoryArgument<string>(row[0]),
                Support.TheoryArgument<Types.Types>(row[1]),
                Support.TheoryArgument<Cardinality>(row[2]),
            };
        }
    }

    public static IEnumerable<object[]> TestRandomSettingValueInArrayData() {
        foreach (var value in InitializeParameters()) {
            object[] row = (object?)value is object[] values ? values : new object[] { value };
            yield return new object[] {
                Support.TheoryArgument<string>(row[0]),
                Support.TheoryArgument<Types.Types>(row[1]),
                Support.TheoryArgument<Cardinality>(row[2]),
            };
        }
    }

    public static IEnumerable<object[]> TestSettingValueData() {
        foreach (var value in InitializeParameters()) {
            object[] row = (object?)value is object[] values ? values : new object[] { value };
            yield return new object[] {
                Support.TheoryArgument<string>(row[0]),
                Support.TheoryArgument<Types.Types>(row[1]),
                Support.TheoryArgument<Cardinality>(row[2]),
            };
        }
    }

    public static IEnumerable<object[]> TestSettingValueInArrayData() {
        foreach (var value in InitializeParameters()) {
            object[] row = (object?)value is object[] values ? values : new object[] { value };
            yield return new object[] {
                Support.TheoryArgument<string>(row[0]),
                Support.TheoryArgument<Types.Types>(row[1]),
                Support.TheoryArgument<Cardinality>(row[2]),
            };
        }
    }
}
