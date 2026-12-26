// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Tests;
using DripSharp.PdfCarton.Xmp.Types;
using DripSharp.Runtime;
using Xunit;

namespace DripSharp.PdfCarton.Xmp.Schema;

public class XMPMediaManagementTest {
    XMPMetadata metadata = null;

    XMPSchema schema = null;

    Type schemaClass = null;

    public XMPMediaManagementTest() {
        InitMetadata();
    }

    internal virtual void InitMetadata() {
        this.metadata = XMPMetadata.CreateXMPMetadata();
        this.schema = this.metadata.CreateAndAddXMPMediaManagementSchema();
        this.schemaClass = typeof(XMPMediaManagementSchema);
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
                "DocumentID",
                XMPSchemaTester.CreatePropertyType(XmpType.URI),
                "uuid:FB031973-5E75-11B2-8F06-E7F5C101C07A",
            },
            new object[] {
                "Manager",
                XMPSchemaTester.CreatePropertyType(XmpType.AgentName),
                "Raoul",
            },
            new object[] { "ManageTo", XMPSchemaTester.CreatePropertyType(XmpType.URI), "uuid:36" },
            new object[] {
                "ManageUI",
                XMPSchemaTester.CreatePropertyType(XmpType.URI),
                "uuid:3635",
            },
            new object[] {
                "InstanceID",
                XMPSchemaTester.CreatePropertyType(XmpType.URI),
                "uuid:42",
            },
            new object[] {
                "OriginalDocumentID",
                XMPSchemaTester.CreatePropertyType(XmpType.Text),
                "uuid:142",
            },
            new object[] {
                "RenditionParams",
                XMPSchemaTester.CreatePropertyType(XmpType.Text),
                "my params",
            },
            new object[] { "VersionID", XMPSchemaTester.CreatePropertyType(XmpType.Text), "14" },
            new object[] {
                "Versions",
                XMPSchemaTester.CreatePropertyType(XmpType.Version, Cardinality.Seq),
                new string[] { "1", "2", "3" },
            },
            new object[] {
                "History",
                XMPSchemaTester.CreatePropertyType(XmpType.Text, Cardinality.Seq),
                new string[] { "action 1", "action 2", "action 3" },
            },
            new object[] {
                "Ingredients",
                XMPSchemaTester.CreatePropertyType(XmpType.Text, Cardinality.Bag),
                new string[] { "resource1", "resource2" },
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
