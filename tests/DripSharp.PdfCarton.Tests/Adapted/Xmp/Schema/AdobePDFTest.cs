// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Tests;
using DripSharp.PdfCarton.Xmp.Types;
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.Xmp.Schema;

public class AdobePDFTest {
    XMPMetadata metadata = null;

    XMPSchema schema = null;

    Type schemaClass = null;

    internal virtual void InitMetadata() {
        this.metadata = XMPMetadata.CreateXMPMetadata();
        this.schema = this.metadata.CreateAndAddAdobePDFSchema();
        this.schemaClass = typeof(AdobePDFSchema);
    }

    internal virtual void TestElementValue(string property, IPropertyType type, string value) {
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

    internal virtual void TestElementProperty(string property, IPropertyType type, string value) {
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
                "Keywords",
                XMPSchemaTester.CreatePropertyType(Types.Types.Text),
                "kw1 kw2 kw3",
            },
            new object[] {
                "PDFVersion",
                XMPSchemaTester.CreatePropertyType(Types.Types.Text),
                "1.4",
            },
            new object[] {
                "Producer",
                XMPSchemaTester.CreatePropertyType(Types.Types.Text),
                "testcase",
            }
        );
    }

    internal virtual void TestPDFAIdentification() {
        var metadata2 = XMPMetadata.CreateXMPMetadata();
        var schem = metadata2.CreateAndAddAdobePDFSchema();
        string keywords = "keywords ihih";
        string pdfVersion = "1.4";
        string producer = "producer";
        schem.Keywords = Support.TestPath("xmpbox", keywords);
        schem.PDFVersion = Support.TestPath("xmpbox", pdfVersion);
        JavaAssertions.Null(schem.Producer, null);
        schem.Producer = Support.TestPath("xmpbox", producer);
        JavaAssertions.Equal("pdf", schem.KeywordsProperty.Prefix, null);
        JavaAssertions.Equal("Keywords", schem.KeywordsProperty.PropertyName, null);
        JavaAssertions.Equal(keywords, schem.Keywords, null);
        JavaAssertions.Equal("pdf", schem.PDFVersionProperty.Prefix, null);
        JavaAssertions.Equal("PDFVersion", schem.PDFVersionProperty.PropertyName, null);
        JavaAssertions.Equal(pdfVersion, schem.PDFVersion, null);
        JavaAssertions.Equal("pdf", schem.ProducerProperty.Prefix, null);
        JavaAssertions.Equal("Producer", schem.ProducerProperty.PropertyName, null);
        JavaAssertions.Equal(producer, schem.Producer, null);
    }

    internal virtual void TestBadPDFAConformanceId() {
        var metadata2 = XMPMetadata.CreateXMPMetadata();
        var pdfaid = metadata2.CreateAndAddPDFAIdentificationSchema();
        string conformance = "kiohiohiohiohio";
        JavaAssertions.Throws<BadFieldValueException>(
            () => {
                pdfaid.Conformance = Support.TestPath("xmpbox", conformance);
            },
            null
        );
    }

    public static IEnumerable<object[]> __Data_72360d4ff6f4ddb2() {
        foreach (var value in InitializeParameters()) {
            object[] row = (object?)value is object[] values ? values : new object[] { value };
            yield return new object[] {
                Support.TheoryArgument<string>(row[0]),
                Support.TheoryArgument<IPropertyType>(row[1]),
                Support.TheoryArgument<string>(row[2]),
            };
        }
    }

    public static IEnumerable<object[]> __Data_7a27442fa6395e6e() {
        foreach (var value in InitializeParameters()) {
            object[] row = (object?)value is object[] values ? values : new object[] { value };
            yield return new object[] {
                Support.TheoryArgument<string>(row[0]),
                Support.TheoryArgument<IPropertyType>(row[1]),
                Support.TheoryArgument<string>(row[2]),
            };
        }
    }

    [Xunit.Fact]
    public void __Upstream_1655032942_75a20cb52b367ca2() {
        InitMetadata();
        try {
            TestBadPDFAConformanceId();
        } finally { }
    }

    [Xunit.Theory]
    [Xunit.MemberData(nameof(__Data_72360d4ff6f4ddb2))]
    public void __Upstream_1084695039_d73afb776a94e59c(
        string property,
        IPropertyType type,
        string value
    ) {
        InitMetadata();
        try {
            TestElementProperty(property, type, value);
        } finally { }
    }

    [Xunit.Theory]
    [Xunit.MemberData(nameof(__Data_7a27442fa6395e6e))]
    public void __Upstream_2596523399_347caddb44c68241(
        string property,
        IPropertyType type,
        string value
    ) {
        InitMetadata();
        try {
            TestElementValue(property, type, value);
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3790297615_36a5712055d1a772() {
        InitMetadata();
        try {
            TestPDFAIdentification();
        } finally { }
    }
}
