// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Tests;
using DripSharp.PdfCarton.Xmp.Types;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Xmp.Schema;

public class XMPMediaManagementTest {
    XMPMetadata metadata = null;

    XMPSchema schema = null;

    Type schemaClass = null;

    internal virtual void InitMetadata() {
        this.metadata = XMPMetadata.CreateXMPMetadata();
        this.schema = this.metadata.CreateAndAddXMPMediaManagementSchema();
        this.schemaClass = typeof(XMPMediaManagementSchema);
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
        return JavaCompat.StreamOf(
            new object[] {
                "DocumentID",
                XMPSchemaTester.CreatePropertyType(Types.Types.Uri),
                "uuid:FB031973-5E75-11B2-8F06-E7F5C101C07A",
            },
            new object[] {
                "Manager",
                XMPSchemaTester.CreatePropertyType(Types.Types.AgentName),
                "Raoul",
            },
            new object[] {
                "ManageTo",
                XMPSchemaTester.CreatePropertyType(Types.Types.Uri),
                "uuid:36",
            },
            new object[] {
                "ManageUI",
                XMPSchemaTester.CreatePropertyType(Types.Types.Uri),
                "uuid:3635",
            },
            new object[] {
                "InstanceID",
                XMPSchemaTester.CreatePropertyType(Types.Types.Uri),
                "uuid:42",
            },
            new object[] {
                "OriginalDocumentID",
                XMPSchemaTester.CreatePropertyType(Types.Types.Text),
                "uuid:142",
            },
            new object[] {
                "RenditionParams",
                XMPSchemaTester.CreatePropertyType(Types.Types.Text),
                "my params",
            },
            new object[] {
                "VersionID",
                XMPSchemaTester.CreatePropertyType(Types.Types.Text),
                "14",
            },
            new object[] {
                "Versions",
                XMPSchemaTester.CreatePropertyType(Types.Types.Version, Cardinality.Seq),
                new string[] { "1", "2", "3" },
            },
            new object[] {
                "History",
                XMPSchemaTester.CreatePropertyType(Types.Types.Text, Cardinality.Seq),
                new string[] { "action 1", "action 2", "action 3" },
            },
            new object[] {
                "Ingredients",
                XMPSchemaTester.CreatePropertyType(Types.Types.Text, Cardinality.Bag),
                new string[] { "resource1", "resource2" },
            }
        );
    }

    public static IEnumerable<object[]> __Data_b37f4cb60d75cb10() {
        foreach (var value in InitializeParameters()) {
            object[] row = (object?)value is object[] values ? values : new object[] { value };
            yield return new object[] {
                Support.TheoryArgument<string>(row[0]),
                Support.TheoryArgument<IPropertyType>(row[1]),
                Support.TheoryArgument<object>(row[2]),
            };
        }
    }

    public static IEnumerable<object[]> __Data_419d59d9cac79a98() {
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
    [Xunit.MemberData(nameof(__Data_b37f4cb60d75cb10))]
    public void __Upstream_1084695039_225f973950c0db28(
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
    [Xunit.MemberData(nameof(__Data_419d59d9cac79a98))]
    public void __Upstream_2596523399_7d62dc706603f88a(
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
