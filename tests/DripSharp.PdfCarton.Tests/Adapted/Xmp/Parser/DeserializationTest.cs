// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Tests;
using DripSharp.PdfCarton.Xmp.Types;
using DripSharp.PdfCarton.Xmp.Xml;
using DripSharp.Runtime;
using DripSharp.Testing;
using Xunit;

namespace DripSharp.PdfCarton.Xmp.Parser;

public class DeserializationTest : System.IDisposable {
    JavaByteArrayOutputStream baos = null;

    XmpSerializer serializer = null;

    DomXmpParser xdb = null;

    static TimeZoneInfo defaultTZ = null;

    public DeserializationTest() {
        InitAll();
        Init();
    }

    public void Dispose() {
        FinishAll();
    }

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

    [Fact]
    public void TestStructuredRecursive() {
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

    [Fact]
    public void TestEmptyLi() {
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

    [Fact]
    public void TestEmptyLi2() {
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

    [Fact]
    public void TestGetTitle() {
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

    [Fact]
    public void TestAltBagSeq() {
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

    [Fact]
    public void TestIsartorStyleWithThumbs() {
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

    [Fact]
    public void TestWithNoXPacketStart() {
        using (var @is = Support.ResourceStream(
            typeof(DomXmpParser),
            Support.TestPath("xmpbox", "/invalidxmp/noxpacket.xml")
        )) {
            var ex = JavaAssertions.Throws<XmpParsingException>(() => this.xdb.Parse(@is), null);
            JavaAssertions.Equal(XmpErrorType.XpacketBadStart, ex.ErrorType, null);
        }
    }

    [Fact]
    public void TestWithNoXPacketEnd() {
        using (var @is = Support.ResourceStream(
            typeof(DomXmpParser),
            Support.TestPath("xmpbox", "/invalidxmp/noxpacketend.xml")
        )) {
            var ex = JavaAssertions.Throws<XmpParsingException>(() => this.xdb.Parse(@is), null);
            JavaAssertions.Equal(XmpErrorType.XpacketBadEnd, ex.ErrorType, null);
        }
    }

    [Fact]
    public void TestWithNoRDFElement() {
        using (var @is = Support.ResourceStream(
            typeof(DomXmpParser),
            Support.TestPath("xmpbox", "/invalidxmp/noroot.xml")
        )) {
            var ex = JavaAssertions.Throws<XmpParsingException>(() => this.xdb.Parse(@is), null);
            JavaAssertions.Equal(XmpErrorType.Format, ex.ErrorType, null);
        }
    }

    [Fact]
    public void TestWithTwoRDFElement() {
        using (var @is = Support.ResourceStream(
            typeof(DomXmpParser),
            Support.TestPath("xmpbox", "/invalidxmp/tworoot.xml")
        )) {
            var ex = JavaAssertions.Throws<XmpParsingException>(() => this.xdb.Parse(@is), null);
            JavaAssertions.Equal(XmpErrorType.Format, ex.ErrorType, null);
        }
    }

    [Fact]
    public void TestWithInvalidRDFElementPrefix() {
        using (var @is = Support.ResourceStream(
            typeof(DomXmpParser),
            Support.TestPath("xmpbox", "/invalidxmp/invalidroot2.xml")
        )) {
            var ex = JavaAssertions.Throws<XmpParsingException>(() => this.xdb.Parse(@is), null);
            JavaAssertions.Equal(XmpErrorType.Format, ex.ErrorType, null);
        }
    }

    [Fact]
    public void TestWithRDFRootAsText() {
        using (var @is = Support.ResourceStream(
            typeof(DomXmpParser),
            Support.TestPath("xmpbox", "/invalidxmp/invalidroot.xml")
        )) {
            var ex = JavaAssertions.Throws<XmpParsingException>(() => this.xdb.Parse(@is), null);
            JavaAssertions.Equal(XmpErrorType.Format, ex.ErrorType, null);
        }
    }

    [Fact]
    public void TestUndefinedSchema() {
        using (var @is = Support.ResourceStream(
            typeof(DomXmpParser),
            Support.TestPath("xmpbox", "/invalidxmp/undefinedschema.xml")
        )) {
            var ex = JavaAssertions.Throws<XmpParsingException>(() => this.xdb.Parse(@is), null);
            JavaAssertions.Equal(XmpErrorType.NoSchema, ex.ErrorType, null);
        }
    }

    [Fact]
    public void TestUndefinedPropertyWithDefinedSchema() {
        using (var @is = Support.ResourceStream(
            typeof(DomXmpParser),
            Support.TestPath("xmpbox", "/invalidxmp/undefinedpropertyindefinedschema.xml")
        )) {
            var ex = JavaAssertions.Throws<XmpParsingException>(() => this.xdb.Parse(@is), null);
            JavaAssertions.Equal(XmpErrorType.NoType, ex.ErrorType, null);
        }
    }

    [Fact]
    public void TestUndefinedStructuredWithDefinedSchema() {
        using (var @is = Support.ResourceStream(
            typeof(DomXmpParser),
            Support.TestPath("xmpbox", "/invalidxmp/undefinedstructuredindefinedschema.xml")
        )) {
            var ex = JavaAssertions.Throws<XmpParsingException>(() => this.xdb.Parse(@is), null);
            JavaAssertions.Equal(XmpErrorType.NoValueType, ex.ErrorType, null);
        }
    }

    [Fact]
    public void TestRdfAboutFound() {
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

    [Fact]
    public void TestWithAttributesAsProperties() {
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

    [Fact]
    public void TestSpaceTextValues() {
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

    [Fact]
    public void TestMetadataParsing() {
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

    [Fact]
    public void TestEmptyDate() {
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
}
