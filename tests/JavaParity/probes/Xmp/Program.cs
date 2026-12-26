#nullable enable

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using DripSharp.PdfCarton.Xmp;
using DripSharp.PdfCarton.Xmp.Schema;
using DripSharp.PdfCarton.Xmp.Types;
using DripSharp.PdfCarton.Xmp.Xml;
using Architecture = System.Runtime.InteropServices.Architecture;
using OSPlatform = System.Runtime.InteropServices.OSPlatform;
using RuntimeInformation = System.Runtime.InteropServices.RuntimeInformation;

static class Program {
    static readonly List<string> Observations = ["DRIPSHARP_DIFFERENTIAL_OBSERVATIONS_V1"];

    static void Main(string[] args) {
        if (args.Length is not (2 or 3 or 5)) {
            throw new ArgumentException(
                "Expected output trace, XmpBox test-resource directory, "
                    + "optional canonical trace, and optional OS/architecture."
            );
        }

        var originalCulture = CultureInfo.CurrentCulture;
        var originalUiCulture = CultureInfo.CurrentUICulture;
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        CultureInfo.CurrentUICulture = CultureInfo.InvariantCulture;
        try {
            ObserveMetadataAndNamespaces();
            ObserveTypeMapping();
            ObserveSimpleAndStructuredValues();
            ObserveArraysAndLanguageAlternatives();
            ObserveDates();
            ObserveInvalidValues();
            ObserveFixtures(args[1]);
            ObserveDomParsing(args[1]);
            ObservePdfaExtensions(args[1]);
            ObserveSerializationAndRoundTrips(args[1], args[0]);
            ObserveXmlSecurityAndLifetimes();
        } finally {
            CultureInfo.CurrentCulture = originalCulture;
            CultureInfo.CurrentUICulture = originalUiCulture;
        }

        File.WriteAllLines(args[0], Observations, new UTF8Encoding(false));
        if (args.Length >= 3) {
            ValidateCanonical(args[2]);
        }
        if (args.Length == 5) {
            ValidateHost(args[3], args[4]);
        }
        Console.WriteLine(
            "DripSharp.PdfCarton.Xmp package differential passed: "
                + (Observations.Count - 1).ToString(CultureInfo.InvariantCulture)
                + " observations."
        );
    }

    static void ObserveMetadataAndNamespaces() {
        var metadata = XMPMetadata.CreateXMPMetadata("begin", "id", "bytes", "encoding");
        var first = metadata.CreateAndAddDublinCoreSchema();
        DublinCoreSchema second = new(metadata, "customDc");
        metadata.AddSchema(second);
        first.Format = "application/pdf";
        second.Coverage = "custom coverage";

        Observe(
            "namespace",
            "metadata-and-duplicate-schema",
            Join(
                metadata.XpacketBegin,
                metadata.XpacketId,
                metadata.XpacketBytes,
                metadata.XpacketEncoding,
                metadata.AllSchemas.Count,
                ReferenceEquals(metadata.DublinCoreSchema, first),
                ReferenceEquals(metadata.GetSchema("customDc", first.Namespace), second),
                metadata.GetSchema("missing") is null
            )
        );

        var copy = metadata.AllSchemas;
        copy.Clear();
        Observe("namespace", "schema-list-copy", Join(copy.Count, metadata.AllSchemas.Count));
    }

    static void ObserveTypeMapping() {
        var metadata = XMPMetadata.CreateXMPMetadata();
        var mapping = metadata.TypeMapping;
        var factory = mapping.GetSchemaFactory("http://purl.org/dc/elements/1.1/");
        var propertyNames = factory.PropertyDefinition.PropertiesNames.ToList();
        var repeatedPropertyNames = XMPMetadata
            .CreateXMPMetadata()
            .TypeMapping.GetSchemaFactory("http://purl.org/dc/elements/1.1/")
            .PropertyDefinition.PropertiesNames.ToList();
        var deterministicRegistryOrder = propertyNames.SequenceEqual(repeatedPropertyNames);
        propertyNames.Sort(StringComparer.Ordinal);

        Observe(
            "registry",
            "built-in-schema",
            Join(
                factory.Namespace,
                propertyNames.Count,
                string.Join(",", propertyNames),
                factory.GetPropertyType("title").Type.ToString(),
                factory.GetPropertyType("title").Card().ToString(),
                deterministicRegistryOrder
            )
        );

        const string extensionNamespace = "urn:pdfcube:xmp:extension";
        mapping.AddNewNameSpace(extensionNamespace, "pcx");
        var extension = mapping.GetAssociatedSchemaObject(metadata, extensionNamespace, "pcx");
        extension.AddProperty(
            mapping.CreateText(extensionNamespace, "pcx", "sample", "extension-value")
        );
        Observe(
            "registry",
            "runtime-extension",
            Join(
                mapping.IsDefinedSchema(extensionNamespace),
                mapping.IsDefinedNamespace(extensionNamespace),
                extension.Namespace,
                extension.Prefix,
                extension.GetUnqualifiedTextPropertyValue("sample"),
                ReferenceEquals(metadata.GetSchema(extensionNamespace), extension)
            )
        );

        PropertiesDescription description = new();
        description.AddNewProperty(
            "field",
            TypeMapping.CreatePropertyType(XmpType.Text, Cardinality.Simple)
        );
        mapping.AddToDefinedStructuredTypes("PdfCartonExtension", extensionNamespace, description);
        Observe(
            "registry",
            "defined-structured-extension",
            Join(
                mapping.IsDefinedType("PdfCartonExtension"),
                mapping.IsDefinedTypeNamespace(extensionNamespace),
                mapping
                    .GetDefinedDescriptionByNamespace(extensionNamespace, "field")
                    .GetPropertyType("field")
                    .Type.ToString()
            )
        );
    }

    static void ObserveSimpleAndStructuredValues() {
        var metadata = XMPMetadata.CreateXMPMetadata();
        var mapping = metadata.TypeMapping;
        var boolean = mapping.CreateBoolean("urn:values", "v", "boolean", true);
        var integer = mapping.CreateInteger("urn:values", "v", "integer", 17);
        var real = mapping.CreateReal("urn:values", "v", "real", 1.25f);
        var text = mapping.CreateText("urn:values", "v", "text", "hello");
        var date = mapping.CreateDate(
            "urn:values",
            "v",
            "date",
            DateConverter.ToCalendar("2024-03-04T05:06:07+05:30")
        );

        Observe(
            "simple",
            "typed-values",
            Join(
                boolean.Value,
                boolean.StringValue,
                integer.Value,
                integer.StringValue,
                real.Value,
                real.StringValue,
                text.Value,
                date.StringValue,
                text.Namespace,
                text.Prefix
            )
        );

        var structured = mapping.InstanciateStructuredType(XmpType.Job, "jobs");
        var job = (JobType)structured;
        job.Id = "job-1";
        job.Name = "translate";
        job.Url = "https://example.test/job-1";
        Observe(
            "structured",
            "job",
            Join(
                structured.PropertyName,
                structured.Namespace,
                structured.Prefix,
                job.Id,
                job.Name,
                job.Url,
                job.AllProperties.Count
            )
        );
    }

    static void ObserveArraysAndLanguageAlternatives() {
        var metadata = XMPMetadata.CreateXMPMetadata();
        var dc = metadata.CreateAndAddDublinCoreSchema();
        dc.AddCreator("first");
        dc.AddCreator("second");
        dc.AddSubject("alpha");
        dc.AddSubject("beta");
        dc.RemoveSubject("alpha");
        Observe(
            "array",
            "sequence-bag-order",
            Join(
                string.Join(",", dc.Creators),
                string.Join(",", dc.Subjects),
                dc.CreatorsProperty.ArrayType.ToString(),
                dc.SubjectsProperty.ArrayType.ToString(),
                FailureKind(() => dc.Creators.Add("forbidden"))
            )
        );

        var identityArray = metadata.TypeMapping.CreateArrayProperty(
            "urn:identity",
            "id",
            "values",
            Cardinality.Seq
        );
        var same = metadata.TypeMapping.CreateText(null!, "rdf", "li", "same");
        var distinct = metadata.TypeMapping.CreateText(null!, "rdf", "li", "same");
        identityArray.AddProperty(same);
        identityArray.AddProperty(same);
        identityArray.AddProperty(distinct);
        Observe(
            "array",
            "identity-and-order",
            Join(
                identityArray.AllProperties.Count,
                identityArray.Container.ContainsProperty(same),
                identityArray.Container.ContainsProperty(distinct),
                string.Join(",", identityArray.ElementsAsString)
            )
        );

        dc.SetTitle("fr-FR", "Titre");
        dc.SetTitle(null!, "Default");
        dc.SetTitle("en-US", "Title");
        dc.SetTitle("fr-FR", "Titre modifié");
        Observe(
            "lang-alt",
            "default-first-and-update",
            Join(
                string.Join(",", dc.TitleLanguages),
                dc.Title,
                dc.GetTitle("en-US"),
                dc.GetTitle("fr-FR"),
                dc.TitleProperty.AllProperties.Count
            )
        );
        dc.SetTitle("en-US", null!);
        Observe(
            "lang-alt",
            "remove-language",
            Join(string.Join(",", dc.TitleLanguages), dc.GetTitle("en-US") is null, dc.Title)
        );
    }

    static void ObserveDates() {
        var offset = DateConverter.ToCalendar("2015-02-02T16:37:19.192+05:30")
            ?? throw new InvalidDataException("Offset timestamp did not parse.");
        var partial = DateConverter.ToCalendar("2015-05")
            ?? throw new InvalidDataException("Partial timestamp did not parse.");
        var missingSeconds = DateConverter.ToCalendar("2015-12-08T12:07-05:00")
            ?? throw new InvalidDataException("Minute timestamp did not parse.");
        var legacy = DateConverter.ToCalendar("D:20150203101112+0530")
            ?? throw new InvalidDataException("Legacy timestamp did not parse.");
        Observe(
            "date",
            "offset-and-format",
            Join(
                offset.ToUnixTimeMilliseconds(),
                (int)offset.Offset.TotalMinutes,
                DateConverter.ToISO8601(offset, true)
            )
        );
        Observe(
            "date",
            "partial-and-missing-seconds",
            Join(
                partial.Year,
                partial.Month,
                partial.Day,
                missingSeconds.Second,
                missingSeconds.ToUniversalTime()
                    == DateTimeOffset.Parse("2015-12-08T17:07:00Z", CultureInfo.InvariantCulture)
            )
        );
        Observe(
            "date",
            "legacy-pdf-offset",
            Join(
                legacy.ToUnixTimeMilliseconds(),
                (int)legacy.Offset.TotalMinutes,
                DateConverter.ToISO8601(legacy)
            )
        );
    }

    static void ObserveInvalidValues() {
        var metadata = XMPMetadata.CreateXMPMetadata();
        var pdfaid = metadata.CreateAndAddPDFAIdentificationSchema();
        Observe(
            "invalid",
            "simple-values",
            Join(
                FailureKind(() =>
                    _ = new BooleanType(metadata, null!, "test", "boolean", "not-a-boolean")
                ),
                FailureKind(() =>
                    _ = new IntegerType(metadata, null!, "test", "integer", "not-an-int")
                ),
                FailureKind(() => _ = new RealType(metadata, null!, "test", "real", "not-a-real")),
                FailureKind(() => _ = new DateType(metadata, null!, "test", "date", "not-a-date"))
            )
        );
        Observe(
            "invalid",
            "schema-validation",
            Join(
                FailureKind(() => pdfaid.Conformance = "invalid"),
                FailureKind(() => pdfaid.SetPartValueWithString("invalid"))
            )
        );
    }

    static void ObserveFixtures(string resources) {
        DomXmpParser parser = new();
        XMPMetadata alt;
        using (FileStream input = File.OpenRead(
            Path.Combine(resources, "org", "apache", "xmpbox", "parser", "AltBagSeqTest.xml")
        )) {
            alt = parser.Parse(input);
        }

        var dc = alt.DublinCoreSchema;
        var extension = alt.GetSchema("http://test.apache.com/xap/adn/");
        Observe(
            "fixture",
            "alt-bag-seq-built-ins",
            Join(
                alt.AllSchemas.Count,
                dc.Format,
                dc.Description,
                dc.Title,
                string.Join(",", dc.Subjects),
                string.Join(",", dc.Creators),
                alt.PDFAIdentificationSchema.Part,
                alt.PDFAIdentificationSchema.Conformance,
                alt.XMPBasicSchema.CreateDateProperty.StringValue
            )
        );
        Observe(
            "fixture",
            "alt-bag-seq-extension",
            Join(
                extension.Prefix,
                extension.GetUnqualifiedTextPropertyValue("nom"),
                string.Join(",", extension.GetUnqualifiedSequenceValueList("prenom")),
                string.Join(",", extension.GetUnqualifiedBagValueList("bagTest")),
                extension.GetUnqualifiedLanguagePropertyValue("LangAltTest", null!),
                extension.GetUnqualifiedLanguagePropertyValue("LangAltTest", "fr-FR")
            )
        );

        XMPMetadata thumbs;
        using (FileStream input = File.OpenRead(
            Path.Combine(
                resources,
                "org",
                "apache",
                "xmpbox",
                "parser",
                "ThumbisartorStyle.xml"
            )
        )) {
            thumbs = new DomXmpParser().Parse(input);
        }
        var values = thumbs.XMPBasicSchema.GetThumbnailsProperty();
        var first = values[0];
        Observe(
            "fixture",
            "structured-thumbnails",
            Join(
                values.Count,
                first.Height,
                first.Width,
                first.Format,
                first.Image,
                thumbs.XMPMediaManagementSchema.DocumentID
            )
        );
    }

    static void ObserveDomParsing(string resources) {
        string[] valid = [
            "org/apache/xmpbox/parser/structured_recursive.xml",
            "org/apache/xmpbox/parser/empty_list.xml",
            "org/apache/xmpbox/xml/PDFBOX-5649.xml",
            "org/apache/xmpbox/xml/PDFBOX-5835.xml",
            "validxmp/PDFBOX-6099.xmp",
            "validxmp/attr_as_props.xml",
            "validxmp/only_space_fields.xmp",
            "validxmp/override_ns.rdf",
        ];
        foreach (var path in valid) {
            var metadata = ParseFile(resources, path, strict: true);
            Observe(
                "parser",
                path,
                Join(metadata.AllSchemas.Count, metadata.XpacketId, metadata.EndXPacket)
            );
        }

        string[] invalid = [
            "invalidxmp/invalidroot.xml",
            "invalidxmp/invalidroot2.xml",
            "invalidxmp/noroot.xml",
            "invalidxmp/noxpacket.xml",
            "invalidxmp/noxpacketend.xml",
            "invalidxmp/tworoot.xml",
            "invalidxmp/undefinedpropertyindefinedschema.xml",
            "invalidxmp/undefinedschema.xml",
            "invalidxmp/undefinedstructuredindefinedschema.xml",
        ];
        foreach (var path in invalid) {
            Observe(
                "parser-failure",
                path,
                ParsingFailure(() => ParseFile(resources, path, strict: true))
            );
        }

        var prism = ParseFile(resources, "undefinedxmp/prism.xmp", strict: false);
        Observe(
            "strict-lenient",
            "undefined-schema",
            Join(
                ParsingFailure(() => ParseFile(resources, "undefinedxmp/prism.xmp", strict: true)),
                prism
                    .GetSchema("http://prismstandard.org/namespaces/basic/2.0/")
                    .GetUnqualifiedTextPropertyValue("aggregationType")
            )
        );

        var noPacket = ParseFile(resources, "invalidxmp/noxpacket.xml", strict: false);
        Observe(
            "strict-lenient",
            "missing-packet",
            Join(
                ParsingFailure(() =>
                    ParseFile(resources, "invalidxmp/noxpacket.xml", strict: true)
                ),
                noPacket.XpacketId,
                noPacket.EndXPacket,
                noPacket.AllSchemas.Count
            )
        );

        var duplicate = Packet(
            "<rdf:Description xmlns:dc=\"http://purl.org/dc/elements/1.1/\" rdf:about=\"\">"
                + "<dc:format>first</dc:format>"
                + "<dc:format>second</dc:format>"
                + "</rdf:Description>"
        );
        var duplicateMetadata =
            new DomXmpParser().Parse(SignedBytes(Encoding.UTF8.GetBytes(duplicate)));
        Observe(
            "parser",
            "duplicate-properties",
            Join(
                duplicateMetadata.DublinCoreSchema.AllProperties.Count,
                duplicateMetadata.DublinCoreSchema.Format
            )
        );

        var namespaceConflict = "<?xpacket begin=\"\" id=\"id\"?>"
            + "<x:xmpmeta xmlns:x=\"adobe:ns:meta/\">"
            + "<rdf:RDF xmlns:rdf=\"http://www.w3.org/1999/02/22-rdf-syntax-ns#\">"
            + "<rdf:Description xmlns:dc=\"http://purl.org/dc/elements/1.1/\""
            + " xmlns:dc=\"urn:conflict\"/>"
            + "</rdf:RDF></x:xmpmeta><?xpacket end=\"w\"?>";
        Observe(
            "parser-failure",
            "namespace-conflict",
            ParsingFailure(() =>
                new DomXmpParser().Parse(SignedBytes(Encoding.UTF8.GetBytes(namespaceConflict)))
            )
        );
    }

    static void ObservePdfaExtensions(string resources) {
        var dematbox =
            ParseFile(resources, "org/apache/xmpbox/xml/PDFBOX-3882-dematbox.xml", strict: true);
        var extension = dematbox.GetSchema("http://www.sagemcom.com/documents/xmlns/dematbox");
        var pageInfo = (ArrayProperty)extension.GetProperty("PageInfo");
        var page = (AbstractStructuredType)pageInfo.AllProperties[0];
        Observe(
            "extension",
            "defined-structured-type",
            Join(
                extension.Prefix,
                pageInfo.ArrayType,
                page.GetProperty("number").ToString(),
                page.GetProperty("origNumber").ToString()
            )
        );

        var isartor = File.ReadAllText(
            Path.Combine(resources, "org", "apache", "xmpbox", "parser", "isartorStyleXMPOK.xml"),
            Encoding.UTF8
        );
        var missingProperty = new Regex(
            "<pdfaSchema:property>.*?</pdfaSchema:property>",
            RegexOptions.Singleline,
            TimeSpan.FromSeconds(1)
        ).Replace(isartor, "", count: 1);
        DomXmpParser lenient = new();
        lenient.IsStrictParsing = false;
        var lenientMetadata = lenient.Parse(SignedBytes(Encoding.UTF8.GetBytes(missingProperty)));
        Observe(
            "extension",
            "missing-property",
            Join(
                ParsingFailure(() =>
                    new DomXmpParser().Parse(SignedBytes(Encoding.UTF8.GetBytes(missingProperty)))
                ),
                lenientMetadata.AllSchemas.Count
            )
        );

        var unknownType = new Regex(
            "<pdfaProperty:valueType>.*?</pdfaProperty:valueType>",
            RegexOptions.Singleline,
            TimeSpan.FromSeconds(1)
        ).Replace(isartor, "<pdfaProperty:valueType>Bogus</pdfaProperty:valueType>", count: 1);
        Observe(
            "extension",
            "unknown-value-type",
            ParsingFailure(() =>
                new DomXmpParser().Parse(SignedBytes(Encoding.UTF8.GetBytes(unknownType)))
            )
        );

        var invalidNamespace = Packet(
            "<rdf:Description xmlns:pdfaExtension=\"urn:wrong\" rdf:about=\"\">"
                + "<pdfaExtension:schemas><rdf:Bag/></pdfaExtension:schemas>"
                + "</rdf:Description>"
        );
        Observe(
            "extension",
            "invalid-namespace",
            ParsingFailure(() =>
                new DomXmpParser().Parse(SignedBytes(Encoding.UTF8.GetBytes(invalidNamespace)))
            )
        );
    }

    static void ObserveSerializationAndRoundTrips(string resources, string trace) {
        var metadata = XMPMetadata.CreateXMPMetadata("\uFEFF", "packet-id", "4096", "UTF-8");
        metadata.EndXPacket = "r";
        var dc = metadata.CreateAndAddDublinCoreSchema();
        dc.SetTitle("x-default", "A <tag> & \"quote\"");
        dc.SetTitle("fr-FR", "Caf\u00E9");
        dc.AddCreator("first");
        dc.AddCreator("second");

        TrackingMemoryStream first = new();
        new XmpSerializer().Serialize(metadata, first, withXpacket: true);
        var firstBytes = first.ToArray();
        File.WriteAllBytes(
            Path.Combine(Path.GetDirectoryName(trace)!, "generated-programmatic.xml"),
            firstBytes
        );
        TrackingMemoryStream second = new();
        new XmpSerializer().Serialize(metadata, second, withXpacket: true);
        var secondBytes = second.ToArray();
        var serialized = Encoding.UTF8.GetString(firstBytes);
        Observe(
            "serialization",
            "deterministic-packet",
            Join(
                NormalizedSha256(firstBytes),
                NormalizedSha256(secondBytes),
                firstBytes.SequenceEqual(secondBytes),
                firstBytes.Length,
                StartsWithUtf8Bom(firstBytes),
                serialized.StartsWith(
                    "<?xpacket begin=\"\uFEFF\" id=\"packet-id\"?>",
                    StringComparison.Ordinal
                ),
                serialized.EndsWith("<?xpacket end=\"r\"?>", StringComparison.Ordinal)
                    || serialized
                        .TrimEnd()
                        .EndsWith("<?xpacket end=\"r\"?>", StringComparison.Ordinal),
                !serialized.Contains("<?xml", StringComparison.Ordinal),
                serialized.EndsWith("\n", StringComparison.Ordinal)
            )
        );
        Observe(
            "serialization",
            "escaping-and-order",
            Join(
                serialized.Contains("A &lt;tag&gt; &amp; \"quote\"", StringComparison.Ordinal),
                serialized.IndexOf(">first<", StringComparison.Ordinal)
                    < serialized.IndexOf(">second<", StringComparison.Ordinal),
                serialized.IndexOf("x-default", StringComparison.Ordinal)
                    < serialized.IndexOf("fr-FR", StringComparison.Ordinal),
                serialized.Contains(
                    "xmlns:dc=\"http://purl.org/dc/elements/1.1/\"",
                    StringComparison.Ordinal
                )
            )
        );
        Observe("serialization", "programmatic-bytes", Convert.ToBase64String(firstBytes));

        using MemoryStream noPacket = new();
        new XmpSerializer().Serialize(metadata, noPacket, withXpacket: false);
        var noPacketXml = Encoding.UTF8.GetString(noPacket.ToArray());
        Observe(
            "serialization",
            "without-packet",
            Join(
                !noPacketXml.Contains("xpacket", StringComparison.Ordinal),
                noPacketXml.StartsWith("<x:xmpmeta", StringComparison.Ordinal),
                NormalizedSha256(noPacket.ToArray())
            )
        );

        var roundTrip = new DomXmpParser().Parse(SignedBytes(firstBytes));
        Observe(
            "round-trip",
            "programmatic",
            Join(
                roundTrip.AllSchemas.Count,
                roundTrip.DublinCoreSchema.Title,
                roundTrip.DublinCoreSchema.GetTitle("fr-FR"),
                string.Join(",", roundTrip.DublinCoreSchema.Creators),
                roundTrip.EndXPacket
            )
        );

        string[] fixturePaths = [
            "org/apache/xmpbox/parser/structured_recursive.xml",
            "org/apache/xmpbox/parser/empty_list.xml",
            "org/apache/xmpbox/parser/AltBagSeqTest.xml",
            "org/apache/xmpbox/parser/ThumbisartorStyle.xml",
            "validxmp/attr_as_props.xml",
            "validxmp/only_space_fields.xmp",
        ];
        foreach (var path in fixturePaths) {
            var parsed = ParseFile(resources, path, strict: true);
            using MemoryStream output = new();
            new XmpSerializer().Serialize(parsed, output, withXpacket: true);
            File.WriteAllBytes(
                Path.Combine(Path.GetDirectoryName(trace)!, "generated-" + path.Replace('/', '_')),
                output.ToArray()
            );
            var reparsed = new DomXmpParser().Parse(SignedBytes(output.ToArray()));
            Observe(
                "round-trip",
                path,
                Join(
                    NormalizedSha256(output.ToArray()),
                    parsed.AllSchemas.Count,
                    reparsed.AllSchemas.Count
                )
            );
        }
    }

    static void ObserveXmlSecurityAndLifetimes() {
        var internalEntity = "<?xpacket begin=\"\" id=\"id\"?>"
            + "<!DOCTYPE x:xmpmeta [<!ENTITY injected \"boom\">]>"
            + "<x:xmpmeta xmlns:x=\"adobe:ns:meta/\">"
            + "<rdf:RDF xmlns:rdf=\"http://www.w3.org/1999/02/22-rdf-syntax-ns#\">"
            + "<rdf:Description rdf:about=\"\">&injected;</rdf:Description>"
            + "</rdf:RDF></x:xmpmeta><?xpacket end=\"w\"?>";
        var externalEntity = "<?xpacket begin=\"\" id=\"id\"?>"
            + "<!DOCTYPE x:xmpmeta [<!ENTITY injected SYSTEM \"file:///etc/passwd\">]>"
            + "<x:xmpmeta xmlns:x=\"adobe:ns:meta/\">"
            + "<rdf:RDF xmlns:rdf=\"http://www.w3.org/1999/02/22-rdf-syntax-ns#\">"
            + "<rdf:Description rdf:about=\"\">&injected;</rdf:Description>"
            + "</rdf:RDF></x:xmpmeta><?xpacket end=\"w\"?>";
        Observe(
            "security",
            "doctype-and-entities",
            Join(
                ParsingFailure(() =>
                    new DomXmpParser().Parse(SignedBytes(Encoding.UTF8.GetBytes(internalEntity)))
                ),
                ParsingFailure(() =>
                    new DomXmpParser().Parse(SignedBytes(Encoding.UTF8.GetBytes(externalEntity)))
                )
            )
        );

        TrackingMemoryStream successInput = new(Encoding.UTF8.GetBytes(Packet("")));
        new DomXmpParser().Parse(successInput);
        TrackingMemoryStream failureInput = new(Encoding.UTF8.GetBytes("<broken"));
        _ = ParsingFailure(() => new DomXmpParser().Parse(failureInput));
        TrackingMemoryStream output = new();
        new XmpSerializer().Serialize(XMPMetadata.CreateXMPMetadata(), output, withXpacket: true);
        Observe(
            "lifetime",
            "caller-owned-streams",
            Join(!successInput.Closed, !failureInput.Closed, !output.Closed)
        );
    }

    static XMPMetadata ParseFile(string resources, string path, bool strict) {
        DomXmpParser parser = new();
        parser.IsStrictParsing = strict;
        using var input =
            File.OpenRead(Path.Combine(resources, path.Replace('/', Path.DirectorySeparatorChar)));
        return parser.Parse(input);
    }

    static string Packet(string descriptions) {
        return "<?xpacket begin=\"\" id=\"id\"?>"
            + "<x:xmpmeta xmlns:x=\"adobe:ns:meta/\">"
            + "<rdf:RDF xmlns:rdf=\"http://www.w3.org/1999/02/22-rdf-syntax-ns#\">"
            + descriptions
            + "</rdf:RDF></x:xmpmeta><?xpacket end=\"w\"?>";
    }

    static string ParsingFailure(Action action) {
        try {
            action();
            return "none";
        } catch (XmpParsingException exception) {
            return exception.ErrorType.ToString();
        } catch (Exception exception) {
            return exception.GetType().Name;
        }
    }

    static string NormalizedSha256(byte[] bytes) {
        var normalized =
            Encoding.UTF8.GetString(bytes).Replace("\r\n", "\n", StringComparison.Ordinal);
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(normalized)));
    }

    static byte[] SignedBytes(byte[] bytes) {
        var result = new byte[bytes.Length];
        Buffer.BlockCopy(bytes, 0, result, 0, bytes.Length);
        return result;
    }

    static bool StartsWithUtf8Bom(byte[] bytes) {
        return bytes.Length >= 3 && bytes[0] == 0xEF && bytes[1] == 0xBB && bytes[2] == 0xBF;
    }

    sealed class TrackingMemoryStream : MemoryStream {
        internal TrackingMemoryStream() { }

        internal TrackingMemoryStream(byte[] bytes) : base(bytes) { }

        internal bool Closed { get; private set; }

        protected override void Dispose(bool disposing) {
            Closed = true;
            base.Dispose(disposing);
        }
    }

    static string FailureKind(Action action) {
        try {
            action();
            return "none";
        } catch (BadFieldValueException) {
            return "bad-field";
        } catch (ArgumentException) {
            return "argument";
        } catch (NotSupportedException) {
            return "read-only";
        } catch (Exception exception) {
            return exception.GetType().Name;
        }
    }

    static void ValidateCanonical(string canonicalPath) {
        var expected = File.ReadAllLines(canonicalPath, Encoding.UTF8);
        if (!expected.SequenceEqual(Observations, StringComparer.Ordinal)) {
            var mismatch = Enumerable
                .Range(0, Math.Max(expected.Length, Observations.Count))
                .First(index => index >= expected.Length
                    || index >= Observations.Count
                    || !string.Equals(
                        expected[index],
                        Observations[index],
                        StringComparison.Ordinal
                    )
                );
            throw new InvalidOperationException(
                $"Canonical differential mismatch at line {mismatch + 1}: "
                    + $"expected `{At(expected, mismatch)}`, "
                    + $"observed `{At(Observations, mismatch)}`."
            );
        }
    }

    static void ValidateHost(string expectedOs, string expectedArchitecture) {
        bool osMatches = expectedOs switch {
            "linux" => RuntimeInformation.IsOSPlatform(OSPlatform.Linux),
            "windows" => RuntimeInformation.IsOSPlatform(OSPlatform.Windows),
            "macos" => RuntimeInformation.IsOSPlatform(OSPlatform.OSX),
            _ => false,
        };
        bool architectureMatches = expectedArchitecture switch {
            "x64" => RuntimeInformation.ProcessArchitecture == Architecture.X64,
            "arm64" => RuntimeInformation.ProcessArchitecture == Architecture.Arm64,
            _ => false,
        };
        if (!osMatches || !architectureMatches) {
            throw new InvalidOperationException(
                $"Expected {expectedOs}/{expectedArchitecture}, observed "
                    + $"{RuntimeInformation.OSDescription}/"
                    + $"{RuntimeInformation.ProcessArchitecture}."
            );
        }
        Console.WriteLine(
            $"DripSharp.PdfCarton.Xmp host smoke passed: " + $"{expectedOs}/{expectedArchitecture}."
        );
    }

    static string At(IReadOnlyList<string> values, int index) {
        return index < values.Count ? values[index] : "<missing>";
    }

    static void Observe(string family, string id, string value) {
        Observations.Add(family + "\t" + id + "\t" + value);
    }

    static string Join(params object?[] values) {
        return string.Join(
            "|",
            values.Select(value => value is null
                ? "<null>"
                : value switch {
                    bool boolean => boolean ? "true" : "false",
                    IFormattable formattable => formattable.ToString(
                        null,
                        CultureInfo.InvariantCulture
                    ),
                    _ => value.ToString(),
                }
            )
        );
    }
}
