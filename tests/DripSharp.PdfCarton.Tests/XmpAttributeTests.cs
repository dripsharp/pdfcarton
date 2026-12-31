// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

using System.Text;
using System.Text.RegularExpressions;
using DripSharp.PdfCarton.Preflight.Metadata;
using DripSharp.PdfCarton.Xmp;
using DripSharp.PdfCarton.Xmp.Schema;
using DripSharp.PdfCarton.Xmp.Xml;
using Xunit;
using static DripSharp.PdfCarton.Tests.AttackFileTests;

namespace DripSharp.PdfCarton.Tests;

/// <summary>The attributes of an rdf:Description, which all of its schemas have.</summary>
public sealed class XmpAttributeTests {
    const string Xml = "http://www.w3.org/XML/1998/namespace";

    const string Rdf = "http://www.w3.org/1999/02/22-rdf-syntax-ns#";

    const string Extension = "http://www.aiim.org/pdfa/ns/extension/";

    const string TwoExtensions = "<rdf:Description rdf:about='uuid:1' xml:lang='en' xml:base='b'>"
        + "<pdfaExtension:schemas><rdf:Bag/></pdfaExtension:schemas>"
        + "<pdfaExtension:schemas><rdf:Bag/></pdfaExtension:schemas></rdf:Description>";

    // Each schema had its own copy of all attributes: 503 MB for the largest file, of 233 KB.
    [Theory]
    [InlineData("extension schemas", 1000)]
    [InlineData("extension schemas", 4000)]
    [InlineData("namespaces", 450)]
    [InlineData("namespaces", 900)]
    public void ManySchemasDoNotEachCopyTheAttributes(string kind, int schemas) {
        const int attributes = 900;
        Read(ManySchemas(kind, 5, 5), kind);
        var xmp = ManySchemas(kind, schemas, attributes);

        XMPMetadata? metadata = null;
        var before = Heap();
        var allocated = Allocated(() => metadata = Read(xmp, kind));
        var retained = Heap() - before;

        Assert.Equal(schemas, metadata!.AllSchemas.Count);
        Assert.Equal(attributes + 1, metadata.AllSchemas[schemas - 1].AllAttributes.Count);
        // The objects of a schema take about 30 times the 58 bytes that it has in the file.
        Assert.InRange(retained, 0, 60L * xmp.Length);
        Assert.InRange(allocated, 0, 250L * xmp.Length);
    }

    [Fact]
    public void ExtensionSchemasHaveTheAttributesOfTheirDescription() {
        var metadata = Parse(
            "<rdf:Description xml:lang='en' xmlns:pdfaSchema='http://www.aiim.org/pdfa/ns/schema#'"
                + " xmlns:pdfaProperty='http://www.aiim.org/pdfa/ns/property#' rdf:about='uuid:1'>"
                + "<pdfaExtension:schemas xml:lang='fr'><rdf:Bag><rdf:li rdf:parseType='Resource'>"
                + "<pdfaSchema:schema>Test</pdfaSchema:schema>"
                + "<pdfaSchema:namespaceURI>http://test/</pdfaSchema:namespaceURI>"
                + "<pdfaSchema:prefix>t</pdfaSchema:prefix>"
                + "<pdfaSchema:property><rdf:Seq><rdf:li rdf:parseType='Resource'>"
                + "<pdfaProperty:name>One</pdfaProperty:name>"
                + "<pdfaProperty:valueType>Text</pdfaProperty:valueType>"
                + "<pdfaProperty:category>external</pdfaProperty:category>"
                + "<pdfaProperty:description xml:lang='de'>d</pdfaProperty:description>"
                + "</rdf:li></rdf:Seq></pdfaSchema:property></rdf:li></rdf:Bag></pdfaExtension:schemas>"
                + "</rdf:Description>"
                + "<rdf:Description rdf:about='uuid:2' xmlns:t='http://test/' xml:base='b'>"
                + "<t:One xml:lang='nl'>1</t:One></rdf:Description>"
        );

        Assert.Equal(
            [
                $"{Extension} [attr:{{{Rdf}}}about=uuid:1] [attr:{{{Xml}}}lang=en]",
                $"http://test/ [attr:{{{Rdf}}}about=uuid:2] [attr:{{{Xml}}}base=b]",
            ],
            Attributes(metadata)
        );
        Assert.Equal(
            $"[attr:{{{Xml}}}lang=nl]",
            Assert.Single(metadata.AllSchemas[1].GetProperty("One").AllAttributes).ToString()
        );
        Assert.Equal(
            [
                $"<rdf:Description xmlns:pdfaExtension=\"{Extension}\" rdf:about=\"uuid:1\" lang=\"en\">",
                "<rdf:Description rdf:about=\"uuid:2\" base=\"b\">",
            ],
            Regex.Matches(Serialized(metadata), "<rdf:Description[^>]*>").Select(tag => tag.Value)
        );
    }

    [Fact]
    public void SchemasOfOneDescriptionHaveTheSameAttributes() {
        var metadata = Parse(
            "<rdf:Description xml:space='default' xmlns:xmp='http://ns.adobe.com/xap/1.0/'"
                + " xmlns:pdf='http://ns.adobe.com/pdf/1.3/' xmp:CreatorTool='tool' xml:lang='en'"
                + " rdf:about='uuid:1' pdf:Producer='producer'>"
                + "<dc:format>application/pdf</dc:format></rdf:Description>"
                + "<rdf:Description xml:base='later' xmlns:xmp='http://ns.adobe.com/xap/1.0/'>"
                + "<xmp:Label>label</xmp:Label></rdf:Description>"
        );

        var attributes = $" [attr:{{{Rdf}}}about=uuid:1] [attr:{{{Xml}}}lang=en]"
            + $" [attr:{{{Xml}}}space=default]";
        // The schema of the second description exists already.
        Assert.Equal(
            [
                "http://ns.adobe.com/pdf/1.3/" + attributes,
                "http://ns.adobe.com/xap/1.0/" + attributes,
                "http://purl.org/dc/elements/1.1/" + attributes,
            ],
            Attributes(metadata)
        );
        var reparsed = new DomXmpParser().Parse(Encoding.UTF8.GetBytes(Serialized(metadata)));
        Assert.All(reparsed.AllSchemas, schema => Assert.Equal("uuid:1", schema.AboutValue));
        Assert.Equal("tool", reparsed.XMPBasicSchema.CreatorTool);
    }

    [Theory]
    [InlineData("", "")]
    [InlineData(" about='x'", "")]
    [InlineData(" rdf:about=''", $" [attr:{{{Rdf}}}about=]")]
    // Attributes have one place for each local name.
    [InlineData(
        " xml:a='1' xml:about='2' rdf:about='3'",
        $" [attr:{{{Xml}}}about=2] [attr:{{{Xml}}}a=1]"
    )]
    public void OnlyAboutAndXmlAttributesAreKept(string attributes, string expected) {
        var metadata = Parse($"<rdf:Description{attributes}><dc:format>x</dc:format></rdf:Description>");

        Assert.Equal(["http://purl.org/dc/elements/1.1/" + expected], Attributes(metadata));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ChangingTheAttributesOfASchemaDoesNotChangeAnother(bool listedBefore) {
        var schemas = Parse(TwoExtensions).AllSchemas;
        if (listedBefore) {
            Assert.All(schemas, schema => Assert.Equal(3, schema.AllAttributes.Count));
        }
        var changed = schemas[0];

        var lang = changed.GetAttribute("lang");
        lang.Value = "fr";
        lang.SetNsURI("n");
        changed.AboutAttribute.Value = "uuid:2";
        changed.RemoveAttribute("base");
        changed.RemoveAttribute("none");
        Assert.False(changed.ContainsAttribute("base"));
        Assert.Null(changed.GetAttribute("base"));
        Assert.Null(changed.GetAttribute("none"));
        Assert.Same(lang, changed.GetAttribute("lang"));
        changed.SetAttribute(new Xmp.Types.Attribute("n", "base", "last"));
        changed.SetAttribute(new Xmp.Types.Attribute(Rdf, "about", "uuid:3"));

        // An attribute that is replaced keeps its place, and one that was removed loses it.
        Assert.Equal(
            $"[attr:{{{Rdf}}}about=uuid:3] [attr:{{n}}lang=fr] [attr:{{n}}base=last]",
            string.Join(" ", changed.AllAttributes)
        );
        Assert.Same(lang, changed.AllAttributes[1]);
        Assert.Equal(
            $"[attr:{{{Rdf}}}about=uuid:1] [attr:{{{Xml}}}base=b] [attr:{{{Xml}}}lang=en]",
            string.Join(" ", schemas[1].AllAttributes)
        );

        schemas[1].AllAttributes[2].Value = "it";
        Assert.Equal("it", schemas[1].GetAttribute("lang").Value);
        Assert.Equal("fr", lang.Value);
    }

    [Fact]
    public void AttributesCanBeReadByManyThreads() {
        for (var round = 0; round < 50; round++) {
            var schemas = Parse(TwoExtensions).AllSchemas;
            var read = new Xmp.Types.Attribute[16];
            Parallel.For(
                0,
                read.Length,
                i => {
                    var schema = schemas[i % 2];
                    read[i] = i % 4 < 2
                        ? schema.GetAttribute("lang")
                        : schema.AllAttributes.Single(attribute => attribute.Name == "lang");
                }
            );
            for (var i = 0; i < read.Length; i++) {
                Assert.Same(schemas[i % 2].GetAttribute("lang"), read[i]);
            }
        }
    }

    static XMPMetadata Read(byte[] xmp, string kind) {
        // Only lenient parsing takes namespaces that no schema defines.
        var metadata = new DomXmpParser { IsStrictParsing = kind != "namespaces" }.Parse(xmp);
        // Preflight reads rdf:about of every schema.
        new RDFAboutAttributeConcordanceValidation().ValidateRDFAboutAttributes(metadata);
        return metadata;
    }

    static byte[] ManySchemas(string kind, int schemas, int attributes) {
        string Repeat(int count, Func<int, string> part) =>
            string.Concat(Enumerable.Range(0, count).Select(part));

        var namespaces = kind == "namespaces";
        return Packet(
            $"<rdf:Description rdf:about=''{Repeat(attributes, i => $" xml:a{i}=''")}>"
                + Repeat(
                    schemas,
                    i => namespaces
                        ? $"<n{i}:p>x</n{i}:p>"
                        : "<pdfaExtension:schemas><rdf:Bag/></pdfaExtension:schemas>"
                )
                + "</rdf:Description>",
            namespaces ? Repeat(schemas, i => $" xmlns:n{i}='u:{i}'") : ""
        );
    }

    static XMPMetadata Parse(string descriptions) => new DomXmpParser().Parse(Packet(descriptions));

    static byte[] Packet(string descriptions, string namespaces = "") => Encoding.UTF8.GetBytes(
        "<?xpacket begin='' id='W5M0MpCehiHzreSzNTczkc9d'?><x:xmpmeta xmlns:x='adobe:ns:meta/'>"
            + $"<rdf:RDF xmlns:rdf='{Rdf}' xmlns:dc='http://purl.org/dc/elements/1.1/'"
            + $" xmlns:pdfaExtension='{Extension}'{namespaces}>{descriptions}</rdf:RDF>"
            + "</x:xmpmeta><?xpacket end='w'?>"
    );

    static IEnumerable<string> Attributes(XMPMetadata metadata) => metadata.AllSchemas.Select(schema =>
        string.Join(" ", [schema.Namespace, .. schema.AllAttributes])
    );

    static string Serialized(XMPMetadata metadata) {
        using var output = new MemoryStream();
        new XmpSerializer().Serialize(metadata, output, true);
        return Encoding.UTF8.GetString(output.ToArray());
    }

    static long Heap() {
        for (var i = 0; i < 3; i++) {
            GC.Collect();
            GC.WaitForPendingFinalizers();
        }
        return GC.GetTotalMemory(forceFullCollection: true);
    }
}
