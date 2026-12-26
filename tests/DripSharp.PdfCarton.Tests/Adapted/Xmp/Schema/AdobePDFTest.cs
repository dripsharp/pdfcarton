// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Tests;
using DripSharp.PdfCarton.Xmp.Types;
using DripSharp.Runtime;
using DripSharp.Testing;
using Xunit;

namespace DripSharp.PdfCarton.Xmp.Schema;

public class AdobePDFTest {
    XMPMetadata metadata = null;

    XMPSchema schema = null;

    Type schemaClass = null;

    public AdobePDFTest() {
        InitMetadata();
    }

    internal virtual void InitMetadata() {
        this.metadata = XMPMetadata.CreateXMPMetadata();
        this.schema = this.metadata.CreateAndAddAdobePDFSchema();
        this.schemaClass = typeof(AdobePDFSchema);
    }

    [Theory]
    [MemberData(nameof(TestElementValueData))]
    public void TestElementValue(string property, IPropertyType type, string value) {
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
    public void TestElementProperty(string property, IPropertyType type, string value) {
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

    [Fact]
    public void TestPDFAIdentification() {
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

    [Fact]
    public void TestBadPDFAConformanceId() {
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

    public static IEnumerable<object[]> TestElementPropertyData() {
        foreach (var value in InitializeParameters()) {
            object[] row = (object?)value is object[] values ? values : new object[] { value };
            yield return new object[] {
                Support.TheoryArgument<string>(row[0]),
                Support.TheoryArgument<IPropertyType>(row[1]),
                Support.TheoryArgument<string>(row[2]),
            };
        }
    }

    public static IEnumerable<object[]> TestElementValueData() {
        foreach (var value in InitializeParameters()) {
            object[] row = (object?)value is object[] values ? values : new object[] { value };
            yield return new object[] {
                Support.TheoryArgument<string>(row[0]),
                Support.TheoryArgument<IPropertyType>(row[1]),
                Support.TheoryArgument<string>(row[2]),
            };
        }
    }
}
