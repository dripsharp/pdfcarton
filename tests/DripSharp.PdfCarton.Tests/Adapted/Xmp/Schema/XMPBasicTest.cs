// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Tests;
using DripSharp.PdfCarton.Xmp.Types;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Xmp.Schema;

public class XMPBasicTest {
    XMPMetadata metadata = null;

    XMPSchema schema = null;

    Type schemaClass = null;

    internal virtual void InitMetadata() {
        this.metadata = XMPMetadata.CreateXMPMetadata();
        this.schema = this.metadata.CreateAndAddXMPBasicSchema();
        this.schemaClass = typeof(XMPBasicSchema);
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
                "Advisory",
                XMPSchemaTester.CreatePropertyType(Types.Types.XPath, Cardinality.Bag),
                new string[] { "xpath1", "xpath2" },
            },
            new object[] { "BaseURL", XMPSchemaTester.CreatePropertyType(Types.Types.Url), "URL" },
            new object[] {
                "CreateDate",
                XMPSchemaTester.CreatePropertyType(Types.Types.Date),
                DateTimeOffset.Now,
            },
            new object[] {
                "CreatorTool",
                XMPSchemaTester.CreatePropertyType(Types.Types.AgentName),
                "CreatorTool",
            },
            new object[] {
                "Identifier",
                XMPSchemaTester.CreatePropertyType(Types.Types.Text, Cardinality.Bag),
                new string[] { "id1", "id2" },
            },
            new object[] { "Label", XMPSchemaTester.CreatePropertyType(Types.Types.Text), "label" },
            new object[] {
                "MetadataDate",
                XMPSchemaTester.CreatePropertyType(Types.Types.Date),
                DateTimeOffset.Now,
            },
            new object[] {
                "ModifyDate",
                XMPSchemaTester.CreatePropertyType(Types.Types.Date),
                DateTimeOffset.Now,
            },
            new object[] {
                "Nickname",
                XMPSchemaTester.CreatePropertyType(Types.Types.Text),
                "nick name",
            },
            new object[] { "Rating", XMPSchemaTester.CreatePropertyType(Types.Types.Integer), 7 },
            new object[] {
                "Thumbnails",
                XMPSchemaTester.CreatePropertyType(Types.Types.Thumbnail, Cardinality.Alt),
                (object[])null,
            }
        );
    }

    public static IEnumerable<object[]> __Data_23cfb0a8d7c9b5b0() {
        foreach (var value in InitializeParameters()) {
            object[] row = (object?)value is object[] values ? values : new object[] { value };
            yield return new object[] {
                Support.TheoryArgument<string>(row[0]),
                Support.TheoryArgument<IPropertyType>(row[1]),
                Support.TheoryArgument<object>(row[2]),
            };
        }
    }

    public static IEnumerable<object[]> __Data_98ac8efe9808605a() {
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
    [Xunit.MemberData(nameof(__Data_23cfb0a8d7c9b5b0))]
    public void __Upstream_1084695039_5952eda082c3e218(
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
    [Xunit.MemberData(nameof(__Data_98ac8efe9808605a))]
    public void __Upstream_2596523399_43f56218c3b8893e(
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
