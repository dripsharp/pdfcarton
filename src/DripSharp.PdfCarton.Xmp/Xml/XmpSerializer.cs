// Mechanically translated from: org/apache/xmpbox/xml/XmpSerializer.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Xml;
using DripSharp.PdfCarton.Xmp.Schema;
using DripSharp.PdfCarton.Xmp.Types;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Xmp.Xml;

public class XmpSerializer {
    readonly XmlWriterSettings transformerFactory = null;

    readonly XmlReaderSettings documentBuilder = null;

    XmlElement rdf = null;

    public XmpSerializer() : this(new XmlWriterSettings(), JavaCompat.NewXmlReaderSettings()) { }

    public XmpSerializer(
        XmlWriterSettings transformerFactory,
        XmlReaderSettings documentBuilderFactory
    ) {
        this.transformerFactory = transformerFactory;
        try {
            this.documentBuilder = JavaCompat.XmlReaderSettingsClone(documentBuilderFactory);
        } catch (XmlException e) {
            throw new Exception(null, e);
        }
    }

    public virtual void Serialize(XMPMetadata metadata, Stream os, bool withXpacket) {
        var doc = new XmlDocument();
        this.rdf = CreateRdfElement(doc, metadata, withXpacket);
        foreach (var schema in metadata.AllSchemas) {
            this.rdf.AppendChild(SerializeSchema(doc, schema));
        }
        Save(doc, os, "UTF-8");
    }

    protected internal virtual XmlElement SerializeSchema(XmlDocument doc, XMPSchema schema) {
        var selem =
            JavaCompat.XmlCreateElementNs(doc, XmpConstants.RdfNamespace, "rdf:Description");
        JavaCompat.XmlSetAttributeNs(
            selem,
            XmpConstants.RdfNamespace,
            "rdf:about",
            schema.AboutValue
        );
        JavaCompat.XmlSetAttributeNs(
            selem,
            "http://www.w3.org/2000/xmlns/",
            $"xmlns:{schema.Prefix}",
            schema.Namespace
        );
        FillElementWithAttributes(selem, schema);
        var fields = schema.AllProperties;
        SerializeFields(doc, selem, fields, schema.Prefix, (string)null, true);
        return selem;
    }

    public virtual void SerializeFields(
        XmlDocument doc,
        XmlElement parent,
        IList<AbstractField> fields,
        string resourceNS,
        string prefix,
        bool wrapWithProperty
    ) {
        RuntimeHelpers.EnsureSufficientExecutionStack();
        var usePrefix = prefix != null && prefix.Length != 0;
        foreach (var field in fields) {
            if (field is AbstractSimpleProperty) {
                var simple = (AbstractSimpleProperty)field;
                string localPrefix;
                if (usePrefix) {
                    localPrefix = prefix;
                } else {
                    localPrefix = simple.Prefix;
                }
                var esimple = doc.CreateElement($"{localPrefix}:{simple.PropertyName}");
                esimple.InnerText = simple.StringValue;
                var attributes = simple.AllAttributes;
                foreach (var attribute in attributes) {
                    var name = attribute.Name;
                    if ("http://www.w3.org/XML/1998/namespace" == attribute.Namespace
                        && name != null
                        && !name.Contains(":")
                    ) {
                        JavaCompat.XmlSetAttributeNs(
                            esimple,
                            "http://www.w3.org/XML/1998/namespace",
                            $"xml:{name}",
                            attribute.Value
                        );
                    } else {
                        JavaCompat.XmlSetAttributeNs(
                            esimple,
                            attribute.Namespace,
                            name,
                            attribute.Value
                        );
                    }
                }
                if (field.Prefix.Length != 0 && field.Namespace != null && field.Namespace.Length != 0) {
                    JavaCompat.XmlSetAttributeNs(
                        this.rdf,
                        "http://www.w3.org/2000/xmlns/",
                        $"xmlns:{field.Prefix}",
                        field.Namespace
                    );
                }
                parent.AppendChild(esimple);
            } else {
                if (field is ArrayProperty) {
                    var array = (ArrayProperty)field;
                    var asimple = doc.CreateElement($"{array.Prefix}:{array.PropertyName}");
                    parent.AppendChild(asimple);
                    FillElementWithAttributes(asimple, array);
                    var econtainer =
                        doc.CreateElement($"{XmpConstants.DefaultRdfPrefix}:{array.ArrayType}");
                    asimple.AppendChild(econtainer);
                    var innerFields = array.AllProperties;
                    SerializeFields(
                        doc,
                        econtainer,
                        innerFields,
                        resourceNS,
                        XmpConstants.DefaultRdfPrefix,
                        false
                    );
                } else {
                    if (field is AbstractStructuredType) {
                        var structured = (AbstractStructuredType)field;
                        var innerFields = structured.AllProperties;
                        var listParent = parent;
                        if (wrapWithProperty) {
                            var nstructured = doc.CreateElement($"{resourceNS}:{structured.PropertyName}");
                            parent.AppendChild(nstructured);
                            listParent = nstructured;
                        }
                        var estructured = doc.CreateElement(
                            $"{XmpConstants.DefaultRdfPrefix}:{XmpConstants.ListName}"
                        );
                        listParent.AppendChild(estructured);
                        estructured.SetAttribute("rdf:parseType", "Resource");
                        SerializeFields(
                            doc,
                            estructured,
                            innerFields,
                            resourceNS,
                            (string)null,
                            true
                        );
                    }
                }
            }
        }
    }

    void FillElementWithAttributes(XmlElement target, AbstractComplexProperty property) {
        var toSerialize = NormalizeAttributes(property);
        JavaCompat.ForEach(
            toSerialize,
            (attribute) => {
                if (XmpConstants.RdfNamespace == attribute.Namespace) {
                    target.SetAttribute(
                        $"{XmpConstants.DefaultRdfPrefix}:{attribute.Name}",
                        attribute.Value
                    );
                } else {
                    target.SetAttribute(attribute.Name, attribute.Value);
                }
            }
        );
        JavaCompat.ForEach(
            property.AllNamespacesWithPrefix,
            (key, value) => target.SetAttribute($"xmlns:{value}", key)
        );
    }

    IList<Types.Attribute> NormalizeAttributes(AbstractComplexProperty property) {
        var attributes = property.AllAttributes;
        IList<Types.Attribute> toSerialize = new List<Types.Attribute>();
        var fields = property.AllProperties;
        foreach (var attribute in attributes) {
            bool matchesField = false;
            foreach (var field in fields) {
                if (JavaCompat.StringCompareTo(attribute.Name, field.PropertyName) == 0) {
                    matchesField = true;
                    break;
                }
            }
            if (!matchesField) {
                toSerialize.Add(attribute);
            }
        }
        return toSerialize;
    }

    protected internal virtual XmlElement CreateRdfElement(
        XmlDocument doc,
        XMPMetadata metadata,
        bool withXpacket
    ) {
        if (withXpacket) {
            var beginXPacket = doc.CreateProcessingInstruction(
                "xpacket",
                $"begin=\"{metadata.XpacketBegin}\" id=\"{metadata.XpacketId}\""
            );
            doc.AppendChild(beginXPacket);
        }
        var xmpmeta = JavaCompat.XmlCreateElementNs(doc, "adobe:ns:meta/", "x:xmpmeta");
        JavaCompat.XmlSetAttributeNs(
            xmpmeta,
            "http://www.w3.org/2000/xmlns/",
            "xmlns:x",
            "adobe:ns:meta/"
        );
        doc.AppendChild(xmpmeta);
        if (withXpacket) {
            var endXPacket =
                doc.CreateProcessingInstruction("xpacket", $"end=\"{metadata.EndXPacket}\"");
            doc.AppendChild(endXPacket);
        }
        var rdfElement = JavaCompat.XmlCreateElementNs(doc, XmpConstants.RdfNamespace, "rdf:RDF");
        xmpmeta.AppendChild(rdfElement);
        return rdfElement;
    }

    void Save(XmlNode doc, Stream outStream, string encoding) {
        var transformer = JavaCompat.XmlWriterSettingsClone(this.transformerFactory);
        JavaCompat.XmlSetOutputProperty(transformer, "indent", "yes");
        JavaCompat.XmlSetOutputProperty(
            transformer,
            "{http://xml.apache.org/xslt}indent-amount",
            "2"
        );
        JavaCompat.XmlSetOutputProperty(transformer, "encoding", encoding);
        JavaCompat.XmlSetOutputProperty(transformer, "omit-xml-declaration", "yes");
        var result = outStream;
        var source = doc;
        JavaCompat.XmlTransform(transformer, source, result);
    }
}
