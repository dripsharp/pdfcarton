// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Tests;
using DripSharp.PdfCarton.Xmp.Types;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Xmp.Schema;

public class PhotoshopSchemaTest {
    XMPMetadata metadata = null;

    Type schemaClass = null;

    internal virtual void InitMetadata() {
        this.metadata = XMPMetadata.CreateXMPMetadata();
        this.schemaClass = typeof(PhotoshopSchema);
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

    internal virtual void TestRandomSetterSimple(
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
        schemaTester.TestRandomSetterSimple();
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

    public static IEnumerable<object[]> __Data_d2336221150c0906() {
        foreach (var value in InitializeParameters()) {
            object[] row = (object?)value is object[] values ? values : new object[] { value };
            yield return new object[] {
                Support.TheoryArgument<string>(row[0]),
                Support.TheoryArgument<Types.Types>(row[1]),
                Support.TheoryArgument<Cardinality>(row[2]),
            };
        }
    }

    public static IEnumerable<object[]> __Data_970c926acb00b2a7() {
        foreach (var value in InitializeParameters()) {
            object[] row = (object?)value is object[] values ? values : new object[] { value };
            yield return new object[] {
                Support.TheoryArgument<string>(row[0]),
                Support.TheoryArgument<Types.Types>(row[1]),
                Support.TheoryArgument<Cardinality>(row[2]),
            };
        }
    }

    public static IEnumerable<object[]> __Data_77dadfe7d5f64524() {
        foreach (var value in InitializeParameters()) {
            object[] row = (object?)value is object[] values ? values : new object[] { value };
            yield return new object[] {
                Support.TheoryArgument<string>(row[0]),
                Support.TheoryArgument<Types.Types>(row[1]),
                Support.TheoryArgument<Cardinality>(row[2]),
            };
        }
    }

    public static IEnumerable<object[]> __Data_0a794bb67d085c7b() {
        foreach (var value in InitializeParameters()) {
            object[] row = (object?)value is object[] values ? values : new object[] { value };
            yield return new object[] {
                Support.TheoryArgument<string>(row[0]),
                Support.TheoryArgument<Types.Types>(row[1]),
                Support.TheoryArgument<Cardinality>(row[2]),
            };
        }
    }

    public static IEnumerable<object[]> __Data_6f60392dfa9d0628() {
        foreach (var value in InitializeParameters()) {
            object[] row = (object?)value is object[] values ? values : new object[] { value };
            yield return new object[] {
                Support.TheoryArgument<string>(row[0]),
                Support.TheoryArgument<Types.Types>(row[1]),
                Support.TheoryArgument<Cardinality>(row[2]),
            };
        }
    }

    public static IEnumerable<object[]> __Data_e5a518bb7763f26e() {
        foreach (var value in InitializeParameters()) {
            object[] row = (object?)value is object[] values ? values : new object[] { value };
            yield return new object[] {
                Support.TheoryArgument<string>(row[0]),
                Support.TheoryArgument<Types.Types>(row[1]),
                Support.TheoryArgument<Cardinality>(row[2]),
            };
        }
    }

    public static IEnumerable<object[]> __Data_b8ede3b66ba21565() {
        foreach (var value in InitializeParameters()) {
            object[] row = (object?)value is object[] values ? values : new object[] { value };
            yield return new object[] {
                Support.TheoryArgument<string>(row[0]),
                Support.TheoryArgument<Types.Types>(row[1]),
                Support.TheoryArgument<Cardinality>(row[2]),
            };
        }
    }

    public static IEnumerable<object[]> __Data_195a963fd8e99a03() {
        foreach (var value in InitializeParameters()) {
            object[] row = (object?)value is object[] values ? values : new object[] { value };
            yield return new object[] {
                Support.TheoryArgument<string>(row[0]),
                Support.TheoryArgument<Types.Types>(row[1]),
                Support.TheoryArgument<Cardinality>(row[2]),
            };
        }
    }

    public static IEnumerable<object[]> __Data_ea672e79b158a43e() {
        foreach (var value in InitializeParameters()) {
            object[] row = (object?)value is object[] values ? values : new object[] { value };
            yield return new object[] {
                Support.TheoryArgument<string>(row[0]),
                Support.TheoryArgument<Types.Types>(row[1]),
                Support.TheoryArgument<Cardinality>(row[2]),
            };
        }
    }

    public static IEnumerable<object[]> __Data_57b1bef0772c8097() {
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
    [Xunit.MemberData(nameof(__Data_d2336221150c0906))]
    public void __Upstream_3540789284_55ae831725c5dc6f(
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
    [Xunit.MemberData(nameof(__Data_970c926acb00b2a7))]
    public void __Upstream_0974183790_8462faba26e2cce1(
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
    [Xunit.MemberData(nameof(__Data_77dadfe7d5f64524))]
    public void __Upstream_3916638520_cecceaa0d1ad0a3a(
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
    [Xunit.MemberData(nameof(__Data_0a794bb67d085c7b))]
    public void __Upstream_3372502507_8a76233f7da562fe(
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
    [Xunit.MemberData(nameof(__Data_6f60392dfa9d0628))]
    public void __Upstream_3024172315_4ef80300eea47203(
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
    [Xunit.MemberData(nameof(__Data_e5a518bb7763f26e))]
    public void __Upstream_4049502118_aa665d9d3eed04fa(
        string fieldName,
        Types.Types type,
        Cardinality card
    ) {
        InitMetadata();
        try {
            TestRandomSetterSimple(fieldName, type, card);
        } finally { }
    }

    [Xunit.Theory]
    [Xunit.MemberData(nameof(__Data_b8ede3b66ba21565))]
    public void __Upstream_3730436502_7fef9b46e247d2f8(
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
    [Xunit.MemberData(nameof(__Data_195a963fd8e99a03))]
    public void __Upstream_2849682878_df6a3c557be795fa(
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
    [Xunit.MemberData(nameof(__Data_ea672e79b158a43e))]
    public void __Upstream_3686552243_64a7cda1c1666dad(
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
    [Xunit.MemberData(nameof(__Data_57b1bef0772c8097))]
    public void __Upstream_1354451457_f43b9989588a61ff(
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
