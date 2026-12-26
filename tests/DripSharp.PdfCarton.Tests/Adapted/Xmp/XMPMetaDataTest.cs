// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Tests;
using DripSharp.PdfCarton.Xmp.Schema;
using DripSharp.PdfCarton.Xmp.Xml;
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.Xmp;

public class XMPMetaDataTest {
    internal virtual void TestAddingSchem() {
        var metadata = XMPMetadata.CreateXMPMetadata();
        string tmpNsURI = "http://www.test.org/schem/";
        var tmp = new XMPSchema(metadata, Support.TestPath("xmpbox", tmpNsURI), "test");
        tmp.AddQualifiedBagValue("BagContainer", "Value1");
        tmp.AddQualifiedBagValue("BagContainer", "Value2");
        tmp.AddQualifiedBagValue("BagContainer", "Value3");
        tmp.AddUnqualifiedSequenceValue("SeqContainer", "Value1");
        tmp.AddUnqualifiedSequenceValue("SeqContainer", "Value2");
        tmp.AddUnqualifiedSequenceValue("SeqContainer", "Value3");
        tmp.AddProperty(
            metadata.TypeMapping.CreateText((string)null, "test", "simpleProperty", "YEP")
        );
        var tmp2 = new XMPSchema(
            metadata,
            Support.TestPath("xmpbox", "http://www.space.org/schem/"),
            "space",
            "space"
        );
        tmp2.AddUnqualifiedSequenceValue("SeqSpContainer", "ValueSpace1");
        tmp2.AddUnqualifiedSequenceValue("SeqSpContainer", "ValueSpace2");
        tmp2.AddUnqualifiedSequenceValue("SeqSpContainer", "ValueSpace3");
        metadata.AddSchema(tmp);
        metadata.AddSchema(tmp2);
        JavaAssertions.Equal(tmp, metadata.GetSchema(Support.TestPath("xmpbox", tmpNsURI)), null);
        JavaAssertions.Null(metadata.GetSchema("THIS URI NOT EXISTS !"), null);
        var vals = metadata.AllSchemas;
        JavaAssertions.True(vals.Contains(tmp), null);
        JavaAssertions.True(vals.Contains(tmp2), null);
    }

    internal virtual void TestTransformerExceptionMessage() {
        JavaAssertions.Throws<XmpSerializationException>(
            () => {
                throw new XmpSerializationException("TEST");
            },
            null
        );
    }

    internal virtual void TestTransformerExceptionWithCause() {
        JavaAssertions.Throws<XmpSerializationException>(
            () => {
                throw new XmpSerializationException("TEST", JavaCompat.NewThrowable());
            },
            null
        );
    }

    internal virtual void TestInitMetaDataWithInfo() {
        string xpacketBegin = "TESTBEG";
        string xpacketId = "TESTID";
        string xpacketBytes = "TESTBYTES";
        string xpacketEncoding = "TESTENCOD";
        var metadata = XMPMetadata.CreateXMPMetadata(
            Support.TestPath("xmpbox", xpacketBegin),
            Support.TestPath("xmpbox", xpacketId),
            Support.TestPath("xmpbox", xpacketBytes),
            Support.TestPath("xmpbox", xpacketEncoding)
        );
        JavaAssertions.Equal(xpacketBegin, metadata.XpacketBegin, null);
        JavaAssertions.Equal(xpacketId, metadata.XpacketId, null);
        JavaAssertions.Equal(xpacketBytes, metadata.XpacketBytes, null);
        JavaAssertions.Equal(xpacketEncoding, metadata.XpacketEncoding, null);
    }

    internal virtual void TestPDFBOX3257() {
        var xmpmeta =
            "<?xpacket id=\"W5M0MpCehiHzreSzNTczkc9d\"?>\n<x:xmpmeta xmlns:x=\"adobe:ns:meta/\" x:xmptk=\"Adobe XMP Core 4.0-c316 44.253921, Sun Oct 01 2006 17:14:39\">\n   <rdf:RDF xmlns:rdf=\"http://www.w3.org/1999/02/22-rdf-syntax-ns#\">\n      <rdf:Description rdf:about=\"\"\n            xmlns:xap=\"http://ns.adobe.com/xap/1.0/\">\n         <xap:CreatorTool>Acrobat PDFMaker 8.1 for Word</xap:CreatorTool>\n         <xap:ModifyDate>2008-11-12T15:29:43+01:00</xap:ModifyDate>\n         <xap:CreateDate>2008-11-12T15:29:40+01:00</xap:CreateDate>\n         <xap:MetadataDate>2008-11-12T15:29:43+01:00</xap:MetadataDate>\n      </rdf:Description>\n      <rdf:Description rdf:about=\"\"\n            xmlns:pdf=\"http://ns.adobe.com/pdf/1.3/\">\n         <pdf:Producer>Acrobat Distiller 8.1.0 (Windows)</pdf:Producer>\n      </rdf:Description>\n      <rdf:Description rdf:about=\"\"\n            xmlns:dc=\"http://purl.org/dc/elements/1.1/\">\n         <dc:format>application/pdf</dc:format>\n         <dc:creator>\n            <rdf:Seq>\n               <rdf:li>R002325</rdf:li>\n            </rdf:Seq>\n         </dc:creator>\n         <dc:subject>\n            <rdf:Bag>\n               <rdf:li>one</rdf:li>\n               <rdf:li>two</rdf:li>\n               <rdf:li>three</rdf:li>\n               <rdf:li>four</rdf:li>\n            </rdf:Bag>\n         </dc:subject>\n         <dc:title>\n            <rdf:Alt>\n               <rdf:li xml:lang=\"x-default\"> </rdf:li>\n            </rdf:Alt>\n         </dc:title>\n      </rdf:Description>\n      <rdf:Description rdf:about=\"\"\n            xmlns:xapMM=\"http://ns.adobe.com/xap/1.0/mm/\">\n         <xapMM:DocumentID>uuid:31ae92cf-9a27-45e0-9371-0d2741e25919</xapMM:DocumentID>\n         <xapMM:InstanceID>uuid:2c7eb5da-9210-4666-8cef-e02ef6631c5e</xapMM:InstanceID>\n      </rdf:Description>\n   </rdf:RDF>\n</x:xmpmeta>\n<?xpacket end=\"w\"?>";
        var xmpParser = new DomXmpParser();
        xmpParser.IsStrictParsing = false;
        var xmp = xmpParser.Parse(JavaCompat.StringGetBytes(xmpmeta, JavaStandardCharsets.UTF8));
        var basicSchema = xmp.XMPBasicSchema;
        var createDate1 = basicSchema.CreateDate;
        basicSchema.CreateDate = DateTimeOffset.Now;
        var createDate2 = basicSchema.CreateDate;
        JavaAssertions.NotEqual(createDate1, createDate2, "CreateDate has not been set");
        var dublinCoreSchema = xmp.DublinCoreSchema;
        var subjects = dublinCoreSchema.Subjects;
        JavaAssertions.Equal(4, subjects.Count, null);
    }

    [Xunit.Fact]
    public void __Upstream_0630240173_5d3a5ed78c33ddb3() {
        try {
            TestAddingSchem();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3627569125_4849bc4c101d2b4a() {
        try {
            TestInitMetaDataWithInfo();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0778860140_2da0670e3c4ea84c() {
        try {
            TestPDFBOX3257();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1844197375_bf03bf8d956162a8() {
        try {
            TestTransformerExceptionMessage();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0778500411_789d6ce7e11ccf7f() {
        try {
            TestTransformerExceptionWithCause();
        } finally { }
    }
}
