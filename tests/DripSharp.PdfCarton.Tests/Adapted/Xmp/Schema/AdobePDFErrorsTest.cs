// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Tests;
using DripSharp.PdfCarton.Xmp.Types;
using DripSharp.PdfCarton.Xmp.Xml;
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.Xmp.Schema;

public class AdobePDFErrorsTest {
    readonly XMPMetadata metadata = XMPMetadata.CreateXMPMetadata();

    internal virtual void TestPDFAIdentification() {
        var schem = this.metadata.CreateAndAddAdobePDFSchema();
        string keywords = "keywords ihih";
        string pdfVersion = "1.4";
        string producer = "producer";
        schem.Keywords = Support.TestPath("xmpbox", keywords);
        schem.PDFVersion = Support.TestPath("xmpbox", pdfVersion);
        JavaAssertions.Null(schem.Producer, null);
        schem.Producer = Support.TestPath("xmpbox", producer);
        JavaAssertions.Equal("Keywords", schem.KeywordsProperty.PropertyName, null);
        JavaAssertions.Equal(keywords, schem.Keywords, null);
        JavaAssertions.Equal("PDFVersion", schem.PDFVersionProperty.PropertyName, null);
        JavaAssertions.Equal(pdfVersion, schem.PDFVersion, null);
        JavaAssertions.Equal("Producer", schem.ProducerProperty.PropertyName, null);
        JavaAssertions.Equal(producer, schem.Producer, null);
        JavaAssertions.Equal(schem, this.metadata.AdobePDFSchema, null);
        var bos = new JavaByteArrayOutputStream();
        new XmpSerializer().Serialize(this.metadata, bos, true);
        schem = new DomXmpParser().Parse(bos.ToArray()).AdobePDFSchema;
        JavaAssertions.Equal("Keywords", schem.KeywordsProperty.PropertyName, null);
        JavaAssertions.Equal(keywords, schem.Keywords, null);
        JavaAssertions.Equal("PDFVersion", schem.PDFVersionProperty.PropertyName, null);
        JavaAssertions.Equal(pdfVersion, schem.PDFVersion, null);
        JavaAssertions.Equal("Producer", schem.ProducerProperty.PropertyName, null);
        JavaAssertions.Equal(producer, schem.Producer, null);
    }

    internal virtual void TestBadPDFAConformanceId() {
        var pdfaid = this.metadata.CreateAndAddPDFAIdentificationSchema();
        string conformance = "kiohiohiohiohio";
        JavaAssertions.Throws<BadFieldValueException>(
            () => {
                pdfaid.Conformance = Support.TestPath("xmpbox", conformance);
            },
            null
        );
    }

    internal virtual void TestBadVersionIdValueType() {
        var pdfaid = this.metadata.CreateAndAddPDFAIdentificationSchema();
        pdfaid.SetPartValueWithString("1");
        JavaAssertions.Throws<ArgumentException>(
            () => {
                pdfaid.SetPartValueWithString("ojoj");
            },
            null
        );
    }

    [Xunit.Fact]
    public void __Upstream_1655032942_0ff3716437ef79e2() {
        try {
            TestBadPDFAConformanceId();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2869871851_e2dd474b852253d4() {
        try {
            TestBadVersionIdValueType();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3790297615_0513ce43d736d0bb() {
        try {
            TestPDFAIdentification();
        } finally { }
    }
}
