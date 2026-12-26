// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Tests;
using DripSharp.PdfCarton.Xmp.Types;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Xmp.Schema;

public class XmpRightsSchemaTest {
    XMPMetadata metadata = null;

    XMPSchema schema = null;

    Type schemaClass = null;

    internal virtual void InitMetadata() {
        this.metadata = XMPMetadata.CreateXMPMetadata();
        this.schema = this.metadata.CreateAndAddXMPRightsManagementSchema();
        this.schemaClass = typeof(XMPRightsManagementSchema);
    }

    internal virtual void TestElementValue(string property, IPropertyType type, object value) {
        var xmpSchemaTester = new XMPSchemaTester(
            this.metadata,
            this.schema,
            this.schemaClass,
            Support.TestPath("xmpbox", property),
            type,
            value
        );
        xmpSchemaTester.TestGetSetValue();
    }

    internal virtual void TestElementProperty(string property, IPropertyType type, object value) {
        var xmpSchemaTester = new XMPSchemaTester(
            this.metadata,
            this.schema,
            this.schemaClass,
            Support.TestPath("xmpbox", property),
            type,
            value
        );
        xmpSchemaTester.TestGetSetProperty();
    }

    internal static IEnumerable<object[]> InitializeParameters() {
        IDictionary<string, string> desc = JavaCompat.NewJavaDictionary<string, string>(2);
        desc["fr"] = "Termes d'utilisation";
        desc["en"] = "Usage Terms";
        return JavaCompat.StreamOf(
            new object[] {
                "Certificate",
                XMPSchemaTester.CreatePropertyType(Types.Types.Url),
                "http://une.url.vers.un.certificat/moncert.cer",
            },
            new object[] {
                "Marked",
                XMPSchemaTester.CreatePropertyType(Types.Types.Boolean),
                true,
            },
            new object[] {
                "Owner",
                XMPSchemaTester.CreatePropertyType(Types.Types.ProperName, Cardinality.Bag),
                new string[] { "OwnerName" },
            },
            new object[] {
                "UsageTerms",
                XMPSchemaTester.CreatePropertyType(Types.Types.LangAlt),
                desc,
            },
            new object[] {
                "WebStatement",
                XMPSchemaTester.CreatePropertyType(Types.Types.Url),
                "http://une.url.vers.une.page.fr/",
            }
        );
    }

    public static IEnumerable<object[]> __Data_efe91ac87041e7de() {
        foreach (var value in InitializeParameters()) {
            object[] row = (object?)value is object[] values ? values : new object[] { value };
            yield return new object[] {
                Support.TheoryArgument<string>(row[0]),
                Support.TheoryArgument<IPropertyType>(row[1]),
                Support.TheoryArgument<object>(row[2]),
            };
        }
    }

    public static IEnumerable<object[]> __Data_bba5eb3d2243a28f() {
        foreach (var value in InitializeParameters()) {
            object[] row = (object?)value is object[] values ? values : new object[] { value };
            yield return new object[] {
                Support.TheoryArgument<string>(row[0]),
                Support.TheoryArgument<IPropertyType>(row[1]),
                Support.TheoryArgument<object>(row[2]),
            };
        }
    }

    [Xunit.Theory]
    [Xunit.MemberData(nameof(__Data_efe91ac87041e7de))]
    public void __Upstream_1084695039_77550cf2d1113370(
        string property,
        IPropertyType type,
        object value
    ) {
        InitMetadata();
        try {
            TestElementProperty(property, type, value);
        } finally { }
    }

    [Xunit.Theory]
    [Xunit.MemberData(nameof(__Data_bba5eb3d2243a28f))]
    public void __Upstream_2596523399_b3337c5388fb2449(
        string property,
        IPropertyType type,
        object value
    ) {
        InitMetadata();
        try {
            TestElementValue(property, type, value);
        } finally { }
    }
}
