// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Tests;
using DripSharp.PdfCarton.Xmp.Types;
using DripSharp.PdfCarton.Xmp.Xml;
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.Xmp.Parser;

public class DeserializationTest {
    JavaByteArrayOutputStream baos = null;

    XmpSerializer serializer = null;

    DomXmpParser xdb = null;

    static TimeZoneInfo defaultTZ = null;

    internal static void InitAll() {
        defaultTZ = TimeZoneInfo.Local;
        Support.SetDefaultTimeZone(JavaCompat.GetTimeZone("UTC"));
    }

    internal virtual void Init() {
        this.baos = new JavaByteArrayOutputStream();
        this.serializer = new XmpSerializer();
        this.xdb = new DomXmpParser();
    }

    internal static void FinishAll() {
        Support.SetDefaultTimeZone(defaultTZ);
    }

    internal virtual void TestStructuredRecursive() {
        using (var @is = Support.ResourceStream(
            typeof(DomXmpParser),
            Support.TestPath("xmpbox", "/org/apache/xmpbox/parser/structured_recursive.xml")
        )) {
            var metadata = this.xdb.Parse(@is);
            CheckTransform(
                metadata,
                "62495942572014793625872774972947435765670563107818217447706375288846297812281",
                metadata.AllSchemas.Count
            );
        }
    }

    internal virtual void TestEmptyLi() {
        using (var @is = Support.ResourceStream(
            typeof(DomXmpParser),
            Support.TestPath("xmpbox", "/org/apache/xmpbox/parser/empty_list.xml")
        )) {
            var metadata = this.xdb.Parse(@is);
            CheckTransform(
                metadata,
                "95754993383010030299848397520773287413798669761891751126809013411187892693280",
                metadata.AllSchemas.Count
            );
        }
    }

    internal virtual void TestEmptyLi2() {
        using (var @is = Support.ResourceStream(
            typeof(DomXmpParser),
            Support.TestPath("xmpbox", "/validxmp/emptyli.xml")
        )) {
            var metadata = this.xdb.Parse(@is);
            var dc = metadata.DublinCoreSchema;
            _ = dc.CreatorsProperty;
            CheckTransform(
                metadata,
                "39450703080437563739186076111811684356424147071014681699119272065568305393521",
                metadata.AllSchemas.Count
            );
        }
    }

    internal virtual void TestGetTitle() {
        using (var @is = Support.ResourceStream(
            typeof(DomXmpParser),
            Support.TestPath("xmpbox", "/validxmp/emptyli.xml")
        )) {
            var metadata = this.xdb.Parse(@is);
            var dc = metadata.DublinCoreSchema;
            var s = dc.GetTitle((string)null);
            JavaAssertions.Equal("title value", s, null);
        }
    }

    internal virtual void TestAltBagSeq() {
        using (var @is = Support.ResourceStream(
            typeof(DomXmpParser),
            Support.TestPath("xmpbox", "/org/apache/xmpbox/parser/AltBagSeqTest.xml")
        )) {
            var metadata = this.xdb.Parse(@is);
            CheckTransform(
                metadata,
                "89123270336154452745819041017446278583816329940574853160909598044560152910018",
                metadata.AllSchemas.Count
            );
        }
    }

    internal virtual void TestIsartorStyleWithThumbs() {
        using (var @is = Support.ResourceStream(
            typeof(DomXmpParser),
            Support.TestPath("xmpbox", "/org/apache/xmpbox/parser/ThumbisartorStyle.xml")
        )) {
            var metadata = this.xdb.Parse(@is);
            JavaAssertions.Equal(
                "uuid:09C78666-2F91-3A9C-92AF-3691A6D594F7",
                metadata.XMPMediaManagementSchema.DocumentID,
                null
            );
            JavaAssertions.Equal(
                DateConverter.ToCalendar(Support.TestPath("xmpbox", "2008-01-18T16:59:54+01:00")),
                metadata.XMPBasicSchema.CreateDate,
                null
            );
            JavaAssertions.Equal(
                DateConverter.ToCalendar(Support.TestPath("xmpbox", "2008-01-18T16:59:54+01:00")),
                metadata.XMPBasicSchema.ModifyDate,
                null
            );
            JavaAssertions.Equal(
                DateConverter.ToCalendar(Support.TestPath("xmpbox", "2008-01-18T16:59:54+01:00")),
                metadata.XMPBasicSchema.MetadataDate,
                null
            );
            var thumbs = metadata.XMPBasicSchema.GetThumbnailsProperty();
            JavaAssertions.NotNull(thumbs, null);
            JavaAssertions.Equal(2, thumbs.Count, null);
            var thumb = thumbs[0];
            JavaAssertions.Equal(162, thumb.Height, null);
            JavaAssertions.Equal(216, thumb.Width, null);
            JavaAssertions.Equal("JPEG", thumb.Format, null);
            JavaAssertions.Equal("/9j/4AAQSkZJRgABAgEASABIAAD", thumb.Image, null);
            thumb = thumbs[1];
            JavaAssertions.Equal(162, thumb.Height, null);
            JavaAssertions.Equal(216, thumb.Width, null);
            JavaAssertions.Equal("JPEG", thumb.Format, null);
            JavaAssertions.Equal("/9j/4AAQSkZJRgABAgEASABIAAD", thumb.Image, null);
            var acmeMailSchema =
                metadata.GetSchema(Support.TestPath("xmpbox", "http://www.acme.com/ns/email/1/"));
            var deliveryDate = (DateType)acmeMailSchema.GetProperty("Delivery-Date");
            JavaAssertions.Equal("2007-11-09T09:55:36+01:00", deliveryDate.StringValue, null);
            var dst = (DefinedStructuredType)acmeMailSchema.GetProperty("From");
            JavaAssertions.Equal(
                "[name=TextType:John Doe]",
                JavaCompat.StringValueOf(dst.GetProperty("name")),
                null
            );
            JavaAssertions.Equal(
                "[mailto=TextType:john@acme.com]",
                JavaCompat.StringValueOf(dst.GetProperty("mailto")),
                null
            );
            CheckTransform(
                metadata,
                "64755266855514150823517184659364700851455308334441170957883187622624192802093",
                metadata.AllSchemas.Count
            );
        }
    }

    internal virtual void TestWithNoXPacketStart() {
        using (var @is = Support.ResourceStream(
            typeof(DomXmpParser),
            Support.TestPath("xmpbox", "/invalidxmp/noxpacket.xml")
        )) {
            var ex = JavaAssertions.Throws<XmpParsingException>(() => this.xdb.Parse(@is), null);
            JavaAssertions.Equal(XmpErrorType.XpacketBadStart, ex.ErrorType, null);
        }
    }

    internal virtual void TestWithNoXPacketEnd() {
        using (var @is = Support.ResourceStream(
            typeof(DomXmpParser),
            Support.TestPath("xmpbox", "/invalidxmp/noxpacketend.xml")
        )) {
            var ex = JavaAssertions.Throws<XmpParsingException>(() => this.xdb.Parse(@is), null);
            JavaAssertions.Equal(XmpErrorType.XpacketBadEnd, ex.ErrorType, null);
        }
    }

    internal virtual void TestWithNoRDFElement() {
        using (var @is = Support.ResourceStream(
            typeof(DomXmpParser),
            Support.TestPath("xmpbox", "/invalidxmp/noroot.xml")
        )) {
            var ex = JavaAssertions.Throws<XmpParsingException>(() => this.xdb.Parse(@is), null);
            JavaAssertions.Equal(XmpErrorType.Format, ex.ErrorType, null);
        }
    }

    internal virtual void TestWithTwoRDFElement() {
        using (var @is = Support.ResourceStream(
            typeof(DomXmpParser),
            Support.TestPath("xmpbox", "/invalidxmp/tworoot.xml")
        )) {
            var ex = JavaAssertions.Throws<XmpParsingException>(() => this.xdb.Parse(@is), null);
            JavaAssertions.Equal(XmpErrorType.Format, ex.ErrorType, null);
        }
    }

    internal virtual void TestWithInvalidRDFElementPrefix() {
        using (var @is = Support.ResourceStream(
            typeof(DomXmpParser),
            Support.TestPath("xmpbox", "/invalidxmp/invalidroot2.xml")
        )) {
            var ex = JavaAssertions.Throws<XmpParsingException>(() => this.xdb.Parse(@is), null);
            JavaAssertions.Equal(XmpErrorType.Format, ex.ErrorType, null);
        }
    }

    internal virtual void TestWithRDFRootAsText() {
        using (var @is = Support.ResourceStream(
            typeof(DomXmpParser),
            Support.TestPath("xmpbox", "/invalidxmp/invalidroot.xml")
        )) {
            var ex = JavaAssertions.Throws<XmpParsingException>(() => this.xdb.Parse(@is), null);
            JavaAssertions.Equal(XmpErrorType.Format, ex.ErrorType, null);
        }
    }

    internal virtual void TestUndefinedSchema() {
        using (var @is = Support.ResourceStream(
            typeof(DomXmpParser),
            Support.TestPath("xmpbox", "/invalidxmp/undefinedschema.xml")
        )) {
            var ex = JavaAssertions.Throws<XmpParsingException>(() => this.xdb.Parse(@is), null);
            JavaAssertions.Equal(XmpErrorType.NoSchema, ex.ErrorType, null);
        }
    }

    internal virtual void TestUndefinedPropertyWithDefinedSchema() {
        using (var @is = Support.ResourceStream(
            typeof(DomXmpParser),
            Support.TestPath("xmpbox", "/invalidxmp/undefinedpropertyindefinedschema.xml")
        )) {
            var ex = JavaAssertions.Throws<XmpParsingException>(() => this.xdb.Parse(@is), null);
            JavaAssertions.Equal(XmpErrorType.NoType, ex.ErrorType, null);
        }
    }

    internal virtual void TestUndefinedStructuredWithDefinedSchema() {
        using (var @is = Support.ResourceStream(
            typeof(DomXmpParser),
            Support.TestPath("xmpbox", "/invalidxmp/undefinedstructuredindefinedschema.xml")
        )) {
            var ex = JavaAssertions.Throws<XmpParsingException>(() => this.xdb.Parse(@is), null);
            JavaAssertions.Equal(XmpErrorType.NoValueType, ex.ErrorType, null);
        }
    }

    internal virtual void TestRdfAboutFound() {
        using (var @is = Support.ResourceStream(
            typeof(DomXmpParser),
            Support.TestPath("xmpbox", "/validxmp/emptyli.xml")
        )) {
            var metadata = this.xdb.Parse(@is);
            var schemas = metadata.AllSchemas;
            foreach (var xmpSchema in schemas) {
                JavaAssertions.NotNull(xmpSchema.AboutAttribute, null);
            }
        }
    }

    internal virtual void TestWithAttributesAsProperties() {
        using (var @is = Support.ResourceStream(
            typeof(DomXmpParser),
            Support.TestPath("xmpbox", "/validxmp/attr_as_props.xml")
        )) {
            var metadata = this.xdb.Parse(@is);
            var pdf = metadata.AdobePDFSchema;
            JavaAssertions.Equal("GPL Ghostscript 8.64", pdf.Producer, null);
            var dc = metadata.DublinCoreSchema;
            JavaAssertions.Equal("application/pdf", dc.Format, null);
            var basic = metadata.XMPBasicSchema;
            JavaAssertions.NotNull(basic.CreateDate, null);
            var pdfaIdentificationSchema = metadata.PDFAIdentificationSchema;
            JavaAssertions.Equal("B", pdfaIdentificationSchema.Conformance, null);
            JavaAssertions.Equal(1, pdfaIdentificationSchema.Part, null);
            var xmpMediaManagementSchema = metadata.XMPMediaManagementSchema;
            JavaAssertions.Equal(
                "e7127190-445c-11ea-0000-b3bc74086807",
                xmpMediaManagementSchema.DocumentID,
                null
            );
            CheckTransform(
                metadata,
                "27499224985683016678197540524065114038595582230834506941950503218519476041225",
                metadata.AllSchemas.Count
            );
        }
    }

    internal virtual void TestSpaceTextValues() {
        using (var @is = Support.ResourceStream(
            typeof(DomXmpParser),
            Support.TestPath("xmpbox", "/validxmp/only_space_fields.xmp")
        )) {
            var metadata = this.xdb.Parse(@is);
            JavaAssertions.Equal(" ", metadata.AdobePDFSchema.Producer, null);
            JavaAssertions.Equal("Canon ", metadata.XMPBasicSchema.CreatorTool, null);
            CheckTransform(
                metadata,
                "9220923061800113567693538810355030344095407871190202111473587642358933618073",
                metadata.AllSchemas.Count
            );
        }
    }

    internal virtual void TestMetadataParsing() {
        var metadata = XMPMetadata.CreateXMPMetadata();
        var dc = metadata.CreateAndAddDublinCoreSchema();
        dc.Coverage = "coverage";
        dc.AddContributor("contributor1");
        dc.AddContributor("contributor2");
        dc.AddDescription("x-default", "Description");
        var pdf = metadata.CreateAndAddAdobePDFSchema();
        pdf.Producer = "Producer";
        pdf.PDFVersion = Support.TestPath("xmpbox", "1.4");
        CheckTransform(
            metadata,
            "24727341753942351260821151680330022244742411666459385225917195999704816908515",
            metadata.AllSchemas.Count
        );
    }

    internal virtual void TestEmptyDate() {
        var xmpmeta =
            "<?xpacket begin=\"\uFEFF\" id=\"W5M0MpCehiHzreSzNTczkc9d\"?>\n<x:xmpmeta x:xmptk=\"Adobe XMP Core 4.2.1-c041 52.342996, 2008/05/07-20:48:00\" xmlns:x=\"adobe:ns:meta/\">\n  <rdf:RDF xmlns:rdf=\"http://www.w3.org/1999/02/22-rdf-syntax-ns#\">\n   <rdf:Description rdf:about=\"\" xmlns:xmp=\"http://ns.adobe.com/xap/1.0/\">\n    <xmp:CreateDate></xmp:CreateDate>\n   </rdf:Description>\n  </rdf:RDF>\n</x:xmpmeta>\n<?xpacket end=\"w\"?>";
        var metadata =
            this.xdb.Parse(JavaCompat.StringGetBytes(xmpmeta, JavaStandardCharsets.UTF8));
        CheckTransform(
            metadata,
            "19030153876683461724958694183980892665426846590791273142114566290124997390122",
            metadata.AllSchemas.Count
        );
    }

    void CheckTransform(XMPMetadata metadata, string expected, int expectedSchemaCount) {
        this.serializer.Serialize(metadata, this.baos, true);
        var replaced = JavaCompat.ReplaceOrdinal(
            JavaCompat.MemoryStreamToString(
                this.baos,
                Support.TestPath("xmpbox", JavaStandardCharsets.UTF8.WebName)
            ),
            "\r\n",
            "\n"
        );
        var ba = JavaCompat.StringGetBytes(replaced, JavaStandardCharsets.UTF8);
        var digest = JavaMessageDigest.GetInstance("SHA-256").Digest(ba);
        var result = JavaCompat.NewBigInteger(1, digest).ToString();
        JavaAssertions.Equal(expected, result, Support.TestPath("xmpbox", $"output:\n{replaced}"));
        var xmp = this.xdb.Parse(this.baos.ToArray());
        JavaAssertions.Equal(expectedSchemaCount, xmp.AllSchemas.Count, null);
    }

    [Xunit.Fact]
    public void __Upstream_0391220686_85738244369b0d60() {
        InitAll();
        Init();
        try {
            TestAltBagSeq();
        } finally {
            FinishAll();
        }
    }

    [Xunit.Fact]
    public void __Upstream_1396726313_34775d4296b81f84() {
        InitAll();
        Init();
        try {
            TestEmptyDate();
        } finally {
            FinishAll();
        }
    }

    [Xunit.Fact]
    public void __Upstream_0131062456_2116680b3fc6d339() {
        InitAll();
        Init();
        try {
            TestEmptyLi();
        } finally {
            FinishAll();
        }
    }

    [Xunit.Fact]
    public void __Upstream_4062936186_43889499750f0c9c() {
        InitAll();
        Init();
        try {
            TestEmptyLi2();
        } finally {
            FinishAll();
        }
    }

    [Xunit.Fact]
    public void __Upstream_0533053268_516a05da9c258dbb() {
        InitAll();
        Init();
        try {
            TestGetTitle();
        } finally {
            FinishAll();
        }
    }

    [Xunit.Fact]
    public void __Upstream_1544648010_c4979e67d3a41b34() {
        InitAll();
        Init();
        try {
            TestIsartorStyleWithThumbs();
        } finally {
            FinishAll();
        }
    }

    [Xunit.Fact]
    public void __Upstream_1254804879_b125a867b1c8ee9b() {
        InitAll();
        Init();
        try {
            TestMetadataParsing();
        } finally {
            FinishAll();
        }
    }

    [Xunit.Fact]
    public void __Upstream_1187360791_4dc5ac052056bafc() {
        InitAll();
        Init();
        try {
            TestRdfAboutFound();
        } finally {
            FinishAll();
        }
    }

    [Xunit.Fact]
    public void __Upstream_2771104611_65e40d58b9b93676() {
        InitAll();
        Init();
        try {
            TestSpaceTextValues();
        } finally {
            FinishAll();
        }
    }

    [Xunit.Fact]
    public void __Upstream_0035599343_1f5de7178aa59d76() {
        InitAll();
        Init();
        try {
            TestStructuredRecursive();
        } finally {
            FinishAll();
        }
    }

    [Xunit.Fact]
    public void __Upstream_0176021841_da632544d7d1b984() {
        InitAll();
        Init();
        try {
            TestUndefinedPropertyWithDefinedSchema();
        } finally {
            FinishAll();
        }
    }

    [Xunit.Fact]
    public void __Upstream_1011336223_006d2de3d982bc39() {
        InitAll();
        Init();
        try {
            TestUndefinedSchema();
        } finally {
            FinishAll();
        }
    }

    [Xunit.Fact]
    public void __Upstream_3882679509_c755f88737a5e4d0() {
        InitAll();
        Init();
        try {
            TestUndefinedStructuredWithDefinedSchema();
        } finally {
            FinishAll();
        }
    }

    [Xunit.Fact]
    public void __Upstream_2133419156_f72c9a25b085e4d7() {
        InitAll();
        Init();
        try {
            TestWithAttributesAsProperties();
        } finally {
            FinishAll();
        }
    }

    [Xunit.Fact]
    public void __Upstream_2975879449_87c220d051c626f0() {
        InitAll();
        Init();
        try {
            TestWithInvalidRDFElementPrefix();
        } finally {
            FinishAll();
        }
    }

    [Xunit.Fact]
    public void __Upstream_0637891873_bd47e500a16bea2f() {
        InitAll();
        Init();
        try {
            TestWithNoRDFElement();
        } finally {
            FinishAll();
        }
    }

    [Xunit.Fact]
    public void __Upstream_4177255124_b2d10b5f16f4b4a8() {
        InitAll();
        Init();
        try {
            TestWithNoXPacketEnd();
        } finally {
            FinishAll();
        }
    }

    [Xunit.Fact]
    public void __Upstream_2855828507_d317b9920c08667c() {
        InitAll();
        Init();
        try {
            TestWithNoXPacketStart();
        } finally {
            FinishAll();
        }
    }

    [Xunit.Fact]
    public void __Upstream_2669775357_3822937c7eac82bd() {
        InitAll();
        Init();
        try {
            TestWithRDFRootAsText();
        } finally {
            FinishAll();
        }
    }

    [Xunit.Fact]
    public void __Upstream_3841911228_beee51e2ddf723e8() {
        InitAll();
        Init();
        try {
            TestWithTwoRDFElement();
        } finally {
            FinishAll();
        }
    }
}
