// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Tests;
using DripSharp.PdfCarton.Xmp.Types;
using DripSharp.Runtime;
using Xunit;

namespace DripSharp.PdfCarton.Xmp.Schema;

public class XMPBasicTest {
    XMPMetadata metadata = null;

    XMPSchema schema = null;

    Type schemaClass = null;

    public XMPBasicTest() {
        InitMetadata();
    }

    internal virtual void InitMetadata() {
        this.metadata = XMPMetadata.CreateXMPMetadata();
        this.schema = this.metadata.CreateAndAddXMPBasicSchema();
        this.schemaClass = typeof(XMPBasicSchema);
    }

    [Theory]
    [MemberData(nameof(TestElementValueData))]
    public void TestElementValue(string property, IPropertyType type, object value) {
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

    [Theory]
    [MemberData(nameof(TestElementPropertyData))]
    public void TestElementProperty(string property, IPropertyType type, object value) {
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
                XMPSchemaTester.CreatePropertyType(XmpType.XPath, Cardinality.Bag),
                new string[] { "xpath1", "xpath2" },
            },
            new object[] { "BaseURL", XMPSchemaTester.CreatePropertyType(XmpType.URL), "URL" },
            new object[] {
                "CreateDate",
                XMPSchemaTester.CreatePropertyType(XmpType.Date),
                DateTimeOffset.Now,
            },
            new object[] {
                "CreatorTool",
                XMPSchemaTester.CreatePropertyType(XmpType.AgentName),
                "CreatorTool",
            },
            new object[] {
                "Identifier",
                XMPSchemaTester.CreatePropertyType(XmpType.Text, Cardinality.Bag),
                new string[] { "id1", "id2" },
            },
            new object[] { "Label", XMPSchemaTester.CreatePropertyType(XmpType.Text), "label" },
            new object[] {
                "MetadataDate",
                XMPSchemaTester.CreatePropertyType(XmpType.Date),
                DateTimeOffset.Now,
            },
            new object[] {
                "ModifyDate",
                XMPSchemaTester.CreatePropertyType(XmpType.Date),
                DateTimeOffset.Now,
            },
            new object[] {
                "Nickname",
                XMPSchemaTester.CreatePropertyType(XmpType.Text),
                "nick name",
            },
            new object[] { "Rating", XMPSchemaTester.CreatePropertyType(XmpType.Integer), 7 },
            new object[] {
                "Thumbnails",
                XMPSchemaTester.CreatePropertyType(XmpType.Thumbnail, Cardinality.Alt),
                (object[])null,
            }
        );
    }

    public static IEnumerable<object[]> TestElementPropertyData() {
        foreach (var value in InitializeParameters()) {
            object[] row = (object?)value is object[] values ? values : new object[] { value };
            yield return new object[] {
                Support.TheoryArgument<string>(row[0]),
                Support.TheoryArgument<IPropertyType>(row[1]),
                Support.TheoryArgument<object>(row[2]),
            };
        }
    }

    public static IEnumerable<object[]> TestElementValueData() {
        foreach (var value in InitializeParameters()) {
            object[] row = (object?)value is object[] values ? values : new object[] { value };
            yield return new object[] {
                Support.TheoryArgument<string>(row[0]),
                Support.TheoryArgument<IPropertyType>(row[1]),
                Support.TheoryArgument<object>(row[2]),
            };
        }
    }
}
