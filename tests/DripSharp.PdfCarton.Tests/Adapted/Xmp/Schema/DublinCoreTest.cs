// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Tests;
using DripSharp.PdfCarton.Xmp.Types;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Xmp.Schema;

public class DublinCoreTest {
    XMPMetadata metadata = null;

    Type schemaClass = null;

    internal virtual void InitMetadata() {
        this.metadata = XMPMetadata.CreateXMPMetadata();
        this.schemaClass = typeof(DublinCoreSchema);
    }

    internal virtual void TestInitializedToNull(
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
        schemaTester.TestInitializedToNull();
    }

    internal virtual void TestSettingValue(string fieldName, Types.Types type, Cardinality card) {
        var schemaTester = new SchemaTester(
            this.metadata,
            this.schemaClass,
            Support.TestPath("xmpbox", fieldName),
            type,
            card
        );
        schemaTester.TestSettingValue();
    }

    internal virtual void TestRandomSettingValue(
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
        schemaTester.TestRandomSettingValue();
    }

    internal virtual void TestSettingValueInArray(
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
        schemaTester.TestSettingValueInArray();
    }

    internal virtual void TestRandomSettingValueInArray(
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

    internal virtual void TestPropertySetterSimple(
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
        schemaTester.TestPropertySetterSimple();
    }

    internal virtual void TestRandomPropertySetterSimple(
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

    internal virtual void TestPropertySetterInArray(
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
        schemaTester.TestPropertySetterInArray();
    }

    internal virtual void TestRandomPropertySetterInArray(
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
            new object[] { "contributor", Types.Types.ProperName, Cardinality.Bag },
            new object[] { "coverage", Types.Types.Text, Cardinality.Simple },
            new object[] { "creator", Types.Types.ProperName, Cardinality.Seq },
            new object[] { "date", Types.Types.Date, Cardinality.Seq },
            new object[] { "format", Types.Types.MIMEType, Cardinality.Simple },
            new object[] { "identifier", Types.Types.Text, Cardinality.Simple },
            new object[] { "language", Types.Types.Locale, Cardinality.Bag },
            new object[] { "publisher", Types.Types.ProperName, Cardinality.Bag },
            new object[] { "relation", Types.Types.Text, Cardinality.Bag },
            new object[] { "source", Types.Types.Text, Cardinality.Simple },
            new object[] { "subject", Types.Types.Text, Cardinality.Bag },
            new object[] { "type", Types.Types.Text, Cardinality.Bag }
        );
    }

    public static IEnumerable<object[]> __Data_ce1065a850bee249() {
        foreach (var value in InitializeParameters()) {
            object[] row = (object?)value is object[] values ? values : new object[] { value };
            yield return new object[] {
                Support.TheoryArgument<string>(row[0]),
                Support.TheoryArgument<Types.Types>(row[1]),
                Support.TheoryArgument<Cardinality>(row[2]),
            };
        }
    }

    public static IEnumerable<object[]> __Data_637b6d8e5cb4dc96() {
        foreach (var value in InitializeParameters()) {
            object[] row = (object?)value is object[] values ? values : new object[] { value };
            yield return new object[] {
                Support.TheoryArgument<string>(row[0]),
                Support.TheoryArgument<Types.Types>(row[1]),
                Support.TheoryArgument<Cardinality>(row[2]),
            };
        }
    }

    public static IEnumerable<object[]> __Data_49c7d3f332bbe36a() {
        foreach (var value in InitializeParameters()) {
            object[] row = (object?)value is object[] values ? values : new object[] { value };
            yield return new object[] {
                Support.TheoryArgument<string>(row[0]),
                Support.TheoryArgument<Types.Types>(row[1]),
                Support.TheoryArgument<Cardinality>(row[2]),
            };
        }
    }

    public static IEnumerable<object[]> __Data_2c764b6be486823f() {
        foreach (var value in InitializeParameters()) {
            object[] row = (object?)value is object[] values ? values : new object[] { value };
            yield return new object[] {
                Support.TheoryArgument<string>(row[0]),
                Support.TheoryArgument<Types.Types>(row[1]),
                Support.TheoryArgument<Cardinality>(row[2]),
            };
        }
    }

    public static IEnumerable<object[]> __Data_78e6764673cac450() {
        foreach (var value in InitializeParameters()) {
            object[] row = (object?)value is object[] values ? values : new object[] { value };
            yield return new object[] {
                Support.TheoryArgument<string>(row[0]),
                Support.TheoryArgument<Types.Types>(row[1]),
                Support.TheoryArgument<Cardinality>(row[2]),
            };
        }
    }

    public static IEnumerable<object[]> __Data_293f79197f9ec8d8() {
        foreach (var value in InitializeParameters()) {
            object[] row = (object?)value is object[] values ? values : new object[] { value };
            yield return new object[] {
                Support.TheoryArgument<string>(row[0]),
                Support.TheoryArgument<Types.Types>(row[1]),
                Support.TheoryArgument<Cardinality>(row[2]),
            };
        }
    }

    public static IEnumerable<object[]> __Data_2215ff7584759bde() {
        foreach (var value in InitializeParameters()) {
            object[] row = (object?)value is object[] values ? values : new object[] { value };
            yield return new object[] {
                Support.TheoryArgument<string>(row[0]),
                Support.TheoryArgument<Types.Types>(row[1]),
                Support.TheoryArgument<Cardinality>(row[2]),
            };
        }
    }

    public static IEnumerable<object[]> __Data_25a468f1982c262d() {
        foreach (var value in InitializeParameters()) {
            object[] row = (object?)value is object[] values ? values : new object[] { value };
            yield return new object[] {
                Support.TheoryArgument<string>(row[0]),
                Support.TheoryArgument<Types.Types>(row[1]),
                Support.TheoryArgument<Cardinality>(row[2]),
            };
        }
    }

    public static IEnumerable<object[]> __Data_b49e6697abc8de71() {
        foreach (var value in InitializeParameters()) {
            object[] row = (object?)value is object[] values ? values : new object[] { value };
            yield return new object[] {
                Support.TheoryArgument<string>(row[0]),
                Support.TheoryArgument<Types.Types>(row[1]),
                Support.TheoryArgument<Cardinality>(row[2]),
            };
        }
    }

    [Xunit.Theory]
    [Xunit.MemberData(nameof(__Data_ce1065a850bee249))]
    public void __Upstream_3540789284_daea56c35d5632bd(
        string fieldName,
        Types.Types type,
        Cardinality card
    ) {
        InitMetadata();
        try {
            TestInitializedToNull(fieldName, type, card);
        } finally { }
    }

    [Xunit.Theory]
    [Xunit.MemberData(nameof(__Data_637b6d8e5cb4dc96))]
    public void __Upstream_0974183790_bdb3937a5bc7c8ba(
        string fieldName,
        Types.Types type,
        Cardinality card
    ) {
        InitMetadata();
        try {
            TestPropertySetterInArray(fieldName, type, card);
        } finally { }
    }

    [Xunit.Theory]
    [Xunit.MemberData(nameof(__Data_49c7d3f332bbe36a))]
    public void __Upstream_3916638520_c6c36ef31e05b9b5(
        string fieldName,
        Types.Types type,
        Cardinality card
    ) {
        InitMetadata();
        try {
            TestPropertySetterSimple(fieldName, type, card);
        } finally { }
    }

    [Xunit.Theory]
    [Xunit.MemberData(nameof(__Data_2c764b6be486823f))]
    public void __Upstream_3372502507_80f3519a373e93c2(
        string fieldName,
        Types.Types type,
        Cardinality card
    ) {
        InitMetadata();
        try {
            TestRandomPropertySetterInArray(fieldName, type, card);
        } finally { }
    }

    [Xunit.Theory]
    [Xunit.MemberData(nameof(__Data_78e6764673cac450))]
    public void __Upstream_3024172315_c5c2d7db7c057bd3(
        string fieldName,
        Types.Types type,
        Cardinality card
    ) {
        InitMetadata();
        try {
            TestRandomPropertySetterSimple(fieldName, type, card);
        } finally { }
    }

    [Xunit.Theory]
    [Xunit.MemberData(nameof(__Data_293f79197f9ec8d8))]
    public void __Upstream_3730436502_b0c678e5e4229a7b(
        string fieldName,
        Types.Types type,
        Cardinality card
    ) {
        InitMetadata();
        try {
            TestRandomSettingValue(fieldName, type, card);
        } finally { }
    }

    [Xunit.Theory]
    [Xunit.MemberData(nameof(__Data_2215ff7584759bde))]
    public void __Upstream_2849682878_ce49da0e24eb50e6(
        string fieldName,
        Types.Types type,
        Cardinality card
    ) {
        InitMetadata();
        try {
            TestRandomSettingValueInArray(fieldName, type, card);
        } finally { }
    }

    [Xunit.Theory]
    [Xunit.MemberData(nameof(__Data_25a468f1982c262d))]
    public void __Upstream_3686552243_3128b46ef0ef5411(
        string fieldName,
        Types.Types type,
        Cardinality card
    ) {
        InitMetadata();
        try {
            TestSettingValue(fieldName, type, card);
        } finally { }
    }

    [Xunit.Theory]
    [Xunit.MemberData(nameof(__Data_b49e6697abc8de71))]
    public void __Upstream_1354451457_2fe6d3fb732620f5(
        string fieldName,
        Types.Types type,
        Cardinality card
    ) {
        InitMetadata();
        try {
            TestSettingValueInArray(fieldName, type, card);
        } finally { }
    }
}
