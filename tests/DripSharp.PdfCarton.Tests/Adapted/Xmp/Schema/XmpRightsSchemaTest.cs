// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Tests;
using DripSharp.PdfCarton.Xmp.Types;
using DripSharp.Runtime;
using Xunit;

namespace DripSharp.PdfCarton.Xmp.Schema;

public class XmpRightsSchemaTest {
    XMPMetadata metadata = null;

    XMPSchema schema = null;

    Type schemaClass = null;

    public XmpRightsSchemaTest() {
        InitMetadata();
    }

    internal virtual void InitMetadata() {
        this.metadata = XMPMetadata.CreateXMPMetadata();
        this.schema = this.metadata.CreateAndAddXMPRightsManagementSchema();
        this.schemaClass = typeof(XMPRightsManagementSchema);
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
