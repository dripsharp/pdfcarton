// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Tests;
using DripSharp.PdfCarton.Xmp.Types;
using DripSharp.PdfCarton.Xmp.Xml;
using DripSharp.Runtime;
using DripSharp.Testing;
using Xunit;

namespace DripSharp.PdfCarton.Xmp.Schema;

public class PDFAIdentificationOthersTest {
    [Fact]
    public void TestPDFAIdentification() {
        var metadata = XMPMetadata.CreateXMPMetadata();
        var pdfaid = metadata.CreateAndAddPDFAIdentificationSchema();
        int versionId = 1;
        string amdId = "2005";
        string conformance = "B";
        pdfaid.SetPartValueWithInt(versionId);
        pdfaid.Amd = Support.TestPath("xmpbox", amdId);
        pdfaid.Conformance = Support.TestPath("xmpbox", conformance);
        JavaAssertions.Equal(versionId, pdfaid.Part, null);
        JavaAssertions.Equal(amdId, pdfaid.Amendment, null);
        JavaAssertions.Equal(conformance, pdfaid.Conformance, null);
        JavaAssertions.Equal($"{versionId}", pdfaid.PartProperty.StringValue, null);
        JavaAssertions.Equal(amdId, pdfaid.AmdProperty.StringValue, null);
        JavaAssertions.Equal(conformance, pdfaid.ConformanceProperty.StringValue, null);
        JavaAssertions.Equal(pdfaid, metadata.PDFAIdentificationSchema, null);
        var bos = new JavaByteArrayOutputStream();
        new XmpSerializer().Serialize(metadata, bos, true);
        var rxmp = new DomXmpParser().Parse(bos.ToArray());
        pdfaid = rxmp.PDFAIdentificationSchema;
        JavaAssertions.Equal(versionId, pdfaid.Part, null);
        JavaAssertions.Equal(amdId, pdfaid.Amendment, null);
        JavaAssertions.Equal(conformance, pdfaid.Conformance, null);
        JavaAssertions.Equal($"{versionId}", pdfaid.PartProperty.StringValue, null);
        JavaAssertions.Equal(amdId, pdfaid.AmdProperty.StringValue, null);
        JavaAssertions.Equal(conformance, pdfaid.ConformanceProperty.StringValue, null);
    }

    [Fact]
    public void TestBadPDFAConformanceId() {
        var metadata = XMPMetadata.CreateXMPMetadata();
        var pdfaid = metadata.CreateAndAddPDFAIdentificationSchema();
        string conformance = "kiohiohiohiohio";
        JavaAssertions.Throws<BadFieldValueException>(
            () => pdfaid.Conformance = Support.TestPath("xmpbox", conformance),
            null
        );
    }

    [Fact]
    public void TestBadVersionIdValueType() {
        var metadata = XMPMetadata.CreateXMPMetadata();
        var pdfaid = metadata.CreateAndAddPDFAIdentificationSchema();
        pdfaid.SetPartValueWithString("1");
        JavaAssertions.Throws<ArgumentException>(() => pdfaid.SetPartValueWithString("ojoj"), null);
    }
}
