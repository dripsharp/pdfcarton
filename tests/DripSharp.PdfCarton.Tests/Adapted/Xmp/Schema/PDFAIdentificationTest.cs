// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Tests;
using DripSharp.PdfCarton.Xmp.Types;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Xmp.Schema;

public class PDFAIdentificationTest {
    XMPMetadata metadata = null;

    XMPSchema schema = null;

    Type schemaClass = null;

    internal virtual void InitMetadata() {
        this.metadata = XMPMetadata.CreateXMPMetadata();
        this.schema = this.metadata.CreateAndAddPDFAIdentificationSchema();
        this.schemaClass = typeof(PDFAIdentificationSchema);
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
            new object[] { "part", XMPSchemaTester.CreatePropertyType(Types.Types.Integer), 1 },
            new object[] { "amd", XMPSchemaTester.CreatePropertyType(Types.Types.Text), "2005" },
            new object[] {
                "conformance",
                XMPSchemaTester.CreatePropertyType(Types.Types.Text),
                "B",
            },
            new object[] { "rev", XMPSchemaTester.CreatePropertyType(Types.Types.Integer), 2020 }
        );
    }

    public static IEnumerable<object[]> __Data_928d1f4ebc11768a() {
        foreach (var value in InitializeParameters()) {
            object[] row = (object?)value is object[] values ? values : new object[] { value };
            yield return new object[] {
                Support.TheoryArgument<string>(row[0]),
                Support.TheoryArgument<IPropertyType>(row[1]),
                Support.TheoryArgument<object>(row[2]),
            };
        }
    }

    public static IEnumerable<object[]> __Data_9d205129c65b3551() {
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
    [Xunit.MemberData(nameof(__Data_928d1f4ebc11768a))]
    public void __Upstream_1084695039_c7c7cc4fea5085c9(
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
    [Xunit.MemberData(nameof(__Data_9d205129c65b3551))]
    public void __Upstream_2596523399_8b5a599a52211643(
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
