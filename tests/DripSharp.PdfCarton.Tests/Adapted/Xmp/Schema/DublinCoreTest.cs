// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Tests;
using DripSharp.PdfCarton.Xmp.Types;
using DripSharp.Runtime;
using Xunit;

namespace DripSharp.PdfCarton.Xmp.Schema;

public class DublinCoreTest {
    XMPMetadata metadata = null;

    Type schemaClass = null;

    public DublinCoreTest() {
        InitMetadata();
    }

    internal virtual void InitMetadata() {
        this.metadata = XMPMetadata.CreateXMPMetadata();
        this.schemaClass = typeof(DublinCoreSchema);
    }

    [Theory]
    [MemberData(nameof(TestInitializedToNullData))]
    public void TestInitializedToNull(string fieldName, XmpType type, Cardinality card) {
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
    public void TestSettingValue(string fieldName, XmpType type, Cardinality card) {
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
    public void TestRandomSettingValue(string fieldName, XmpType type, Cardinality card) {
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
    public void TestSettingValueInArray(string fieldName, XmpType type, Cardinality card) {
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
    public void TestRandomSettingValueInArray(string fieldName, XmpType type, Cardinality card) {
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
    public void TestPropertySetterSimple(string fieldName, XmpType type, Cardinality card) {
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
    public void TestRandomPropertySetterSimple(string fieldName, XmpType type, Cardinality card) {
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
    [MemberData(nameof(TestPropertySetterInArrayData))]
    public void TestPropertySetterInArray(string fieldName, XmpType type, Cardinality card) {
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
    public void TestRandomPropertySetterInArray(string fieldName, XmpType type, Cardinality card) {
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
            new object[] { "contributor", XmpType.ProperName, Cardinality.Bag },
            new object[] { "coverage", XmpType.Text, Cardinality.Simple },
            new object[] { "creator", XmpType.ProperName, Cardinality.Seq },
            new object[] { "date", XmpType.Date, Cardinality.Seq },
            new object[] { "format", XmpType.MIMEType, Cardinality.Simple },
            new object[] { "identifier", XmpType.Text, Cardinality.Simple },
            new object[] { "language", XmpType.Locale, Cardinality.Bag },
            new object[] { "publisher", XmpType.ProperName, Cardinality.Bag },
            new object[] { "relation", XmpType.Text, Cardinality.Bag },
            new object[] { "source", XmpType.Text, Cardinality.Simple },
            new object[] { "subject", XmpType.Text, Cardinality.Bag },
            new object[] { "type", XmpType.Text, Cardinality.Bag }
        );
    }

    public static IEnumerable<object[]> TestInitializedToNullData() {
        foreach (var value in InitializeParameters()) {
            object[] row = (object?)value is object[] values ? values : new object[] { value };
            yield return new object[] {
                Support.TheoryArgument<string>(row[0]),
                Support.TheoryArgument<XmpType>(row[1]),
                Support.TheoryArgument<Cardinality>(row[2]),
            };
        }
    }

    public static IEnumerable<object[]> TestPropertySetterInArrayData() {
        foreach (var value in InitializeParameters()) {
            object[] row = (object?)value is object[] values ? values : new object[] { value };
            yield return new object[] {
                Support.TheoryArgument<string>(row[0]),
                Support.TheoryArgument<XmpType>(row[1]),
                Support.TheoryArgument<Cardinality>(row[2]),
            };
        }
    }

    public static IEnumerable<object[]> TestPropertySetterSimpleData() {
        foreach (var value in InitializeParameters()) {
            object[] row = (object?)value is object[] values ? values : new object[] { value };
            yield return new object[] {
                Support.TheoryArgument<string>(row[0]),
                Support.TheoryArgument<XmpType>(row[1]),
                Support.TheoryArgument<Cardinality>(row[2]),
            };
        }
    }

    public static IEnumerable<object[]> TestRandomPropertySetterInArrayData() {
        foreach (var value in InitializeParameters()) {
            object[] row = (object?)value is object[] values ? values : new object[] { value };
            yield return new object[] {
                Support.TheoryArgument<string>(row[0]),
                Support.TheoryArgument<XmpType>(row[1]),
                Support.TheoryArgument<Cardinality>(row[2]),
            };
        }
    }

    public static IEnumerable<object[]> TestRandomPropertySetterSimpleData() {
        foreach (var value in InitializeParameters()) {
            object[] row = (object?)value is object[] values ? values : new object[] { value };
            yield return new object[] {
                Support.TheoryArgument<string>(row[0]),
                Support.TheoryArgument<XmpType>(row[1]),
                Support.TheoryArgument<Cardinality>(row[2]),
            };
        }
    }

    public static IEnumerable<object[]> TestRandomSettingValueData() {
        foreach (var value in InitializeParameters()) {
            object[] row = (object?)value is object[] values ? values : new object[] { value };
            yield return new object[] {
                Support.TheoryArgument<string>(row[0]),
                Support.TheoryArgument<XmpType>(row[1]),
                Support.TheoryArgument<Cardinality>(row[2]),
            };
        }
    }

    public static IEnumerable<object[]> TestRandomSettingValueInArrayData() {
        foreach (var value in InitializeParameters()) {
            object[] row = (object?)value is object[] values ? values : new object[] { value };
            yield return new object[] {
                Support.TheoryArgument<string>(row[0]),
                Support.TheoryArgument<XmpType>(row[1]),
                Support.TheoryArgument<Cardinality>(row[2]),
            };
        }
    }

    public static IEnumerable<object[]> TestSettingValueData() {
        foreach (var value in InitializeParameters()) {
            object[] row = (object?)value is object[] values ? values : new object[] { value };
            yield return new object[] {
                Support.TheoryArgument<string>(row[0]),
                Support.TheoryArgument<XmpType>(row[1]),
                Support.TheoryArgument<Cardinality>(row[2]),
            };
        }
    }

    public static IEnumerable<object[]> TestSettingValueInArrayData() {
        foreach (var value in InitializeParameters()) {
            object[] row = (object?)value is object[] values ? values : new object[] { value };
            yield return new object[] {
                Support.TheoryArgument<string>(row[0]),
                Support.TheoryArgument<XmpType>(row[1]),
                Support.TheoryArgument<Cardinality>(row[2]),
            };
        }
    }
}
