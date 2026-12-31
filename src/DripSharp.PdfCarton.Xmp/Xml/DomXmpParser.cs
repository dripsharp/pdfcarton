// Mechanically translated from: org/apache/xmpbox/xml/DomXmpParser.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Xml;
using DripSharp.PdfCarton.Xmp.Schema;
using DripSharp.PdfCarton.Xmp.Types;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Xmp.Xml;

public class DomXmpParser {
    XmlReaderSettings dBuilder = null;

    NamespaceFinder nsFinder = null;

    bool strictParsing = true;

    // The first schema of each namespace. XMPMetadata.GetSchema looks through all of them.
    readonly Dictionary<string, XMPSchema> schemas = new Dictionary<string, XMPSchema>();

    public DomXmpParser() {
        try {
            var dbFactory = JavaCompat.NewXmlReaderSettings();
            JavaCompat.XmlReaderSetFeature(
                dbFactory,
                "http://apache.org/xml/features/disallow-doctype-decl",
                true
            );
            JavaCompat.XmlReaderSetFeature(
                dbFactory,
                "http://xml.org/sax/features/external-general-entities",
                false
            );
            JavaCompat.XmlReaderSetFeature(
                dbFactory,
                "http://xml.org/sax/features/external-parameter-entities",
                false
            );
            JavaCompat.XmlReaderSetFeature(
                dbFactory,
                "http://apache.org/xml/features/nonvalidating/load-external-dtd",
                false
            );
            JavaCompat.XmlReaderSetXIncludeAware(dbFactory, false);
            JavaCompat.XmlReaderSetExpandEntityReferences(dbFactory, false);
            dbFactory.IgnoreComments = true;
            JavaCompat.XmlReaderSetNamespaceAware(dbFactory, true);
            this.dBuilder = JavaCompat.XmlReaderSettingsClone(dbFactory);
            this.nsFinder = new NamespaceFinder();
        } catch (XmlException e) {
            throw new XmpParsingException(XmpErrorType.Configuration, "Failed to initialize", e);
        }
    }

    public virtual bool IsStrictParsing {
        get => this.strictParsing;
        set => this.strictParsing = value;
    }

    public virtual XMPMetadata Parse(byte[] xmp) {
        var input = JavaCompat.NewMemoryStream(xmp);
        return Parse(input);
    }

    public virtual XMPMetadata Parse(Stream input) {
        XmlDocument document = null;
        try {
            JavaCompat.XmlSetErrorHandler(this.dBuilder, (object)null);
            document = JavaCompat.XmlParse(this.dBuilder, input);
        } catch (Exception e) when (e is XmlException or IOException) {
            throw new XmpParsingException(
                XmpErrorType.Undefined,
                $"Failed to parse: {e.Message}",
                e
            );
        }
        XMPMetadata xmp = null;
        this.schemas.Clear();
        RemoveCommentsAndBlanks(document);
        var node = document.FirstChild;
        if (node is not XmlProcessingInstruction) {
            if (this.strictParsing) {
                throw new XmpParsingException(
                    XmpErrorType.XpacketBadStart,
                    "xmp should start with a processing instruction"
                );
            }
            xmp = XMPMetadata.CreateXMPMetadata(
                XmpConstants.DefaultXpacketBegin,
                XmpConstants.DefaultXpacketId,
                XmpConstants.DefaultXpacketBytes,
                XmpConstants.DefaultXpacketEncoding
            );
        } else {
            xmp = ParseInitialXpacket((XmlProcessingInstruction)node);
            node = node.NextSibling;
        }
        while (node is XmlProcessingInstruction) {
            node = node.NextSibling;
        }
        XmlElement root = null;
        if (node is not XmlElement) {
            throw new XmpParsingException(
                XmpErrorType.NoRootElement,
                "xmp should contain a root element"
            );
        } else {
            root = (XmlElement)node;
            node = node.NextSibling;
        }
        if (node is not XmlProcessingInstruction) {
            if (this.strictParsing) {
                throw new XmpParsingException(
                    XmpErrorType.XpacketBadEnd,
                    "xmp should end with a processing instruction"
                );
            }
            xmp.EndXPacket = XmpConstants.DefaultXpacketEnd;
        } else {
            ParseEndPacket(xmp, (XmlProcessingInstruction)node);
            node = node.NextSibling;
        }
        if (node != null) {
            throw new XmpParsingException(
                XmpErrorType.XpacketBadEnd,
                "xmp should end after xpacket end processing instruction"
            );
        }
        this.nsFinder.Push(root);
        var rdfRdf = FindDescriptionsParent(root);
        this.nsFinder.Push(rdfRdf);
        if (!this.strictParsing) {
            var nnm = rdfRdf.Attributes;
            foreach (var attr in JavaCompat.XmlAttributesByName(nnm)) {
                if ("xmlns" == JavaCompat.XmlNodePrefix(attr)) {
                    MaybeAddNonStandardNamespace(xmp, attr);
                }
            }
        }
        var descriptions = DomHelper.GetElementChildren(rdfRdf);
        foreach (var description in descriptions) {
            ParseSchemaExtensions(xmp, description);
        }
        PdfaExtensionHelper.PopulateSchemaMapping(xmp, this.strictParsing);
        foreach (var description in descriptions) {
            ParseDescriptionRoot(xmp, description);
        }
        this.nsFinder.Pop();
        this.nsFinder.Pop();
        return xmp;
    }

    void MaybeAddNonStandardNamespace(XMPMetadata xmp, XmlAttribute attr) {
        var tm = xmp.TypeMapping;
        var @namespace = attr.Value;
        if (XmpConstants.RdfNamespace != @namespace
            && !tm.IsStructuredTypeNamespace(@namespace)
            && FindSchema(@namespace) == null
            && tm.GetSchemaFactory(@namespace) == null
        ) {
            tm.AddNewNameSpace(@namespace, attr.LocalName);
        }
    }

    XMPSchema FindSchema(string @namespace) =>
        @namespace != null && this.schemas.TryGetValue(@namespace, out var schema) ? schema : null;

    XMPSchema CreateSchema(XMPMetadata xmp, string @namespace, string prefix) {
        var schema = xmp.TypeMapping.GetSchemaFactory(@namespace).CreateXMPSchema(xmp, prefix);
        if (!this.schemas.ContainsKey(@namespace)) {
            this.schemas.Add(@namespace, schema);
        }
        return schema;
    }

    bool IsSchemaExtensionProperty(XmlElement element) {
        return element != null && "pdfaExtension" == JavaCompat.XmlNodePrefix(element);
    }

    void ParseSchemaExtensions(XMPMetadata xmp, XmlElement description) {
        var tm = xmp.TypeMapping;
        this.nsFinder.Push(description);
        try {
            var schemaExtensions = JavaCompat.ToListValues(
                JavaCompat.StreamFilter(
                    JavaCompat.Stream(DomHelper.GetElementChildren(description)),
                    IsSchemaExtensionProperty
                )
            );
            if (schemaExtensions.Count == 0) {
                return;
            }
            PdfaExtensionHelper.ValidateNaming(xmp, description);
            var attributes = ReadSchemaAttributes(description);
            foreach (var schemaExtension in schemaExtensions) {
                var @namespace = JavaCompat.XmlNodeNamespaceUri(schemaExtension);
                if (!tm.IsDefinedSchema(@namespace)) {
                    throw new XmpParsingException(
                        XmpErrorType.NoSchema,
                        $"This namespace is not from a schema: {@namespace}"
                    );
                }
                var type =
                    CheckPropertyDefinition(tm, DomHelper.GetQName(schemaExtension), (string)null);
                var schema =
                    CreateSchema(xmp, @namespace, JavaCompat.XmlNodePrefix(schemaExtension));
                schema.ShareAttributes(attributes);
                var container = schema.Container;
                CreateProperty(xmp, schemaExtension, type, container);
            }
        } catch (XmpSchemaException e) {
            throw new XmpParsingException(XmpErrorType.Undefined, "Parsing failed", e);
        } finally {
            this.nsFinder.Pop();
        }
    }

    void ParseDescriptionRoot(XMPMetadata xmp, XmlElement description) {
        this.nsFinder.Push(description);
        var tm = xmp.TypeMapping;
        try {
            var properties = DomHelper.GetElementChildren(description);
            var attributes = ReadSchemaAttributes(description);
            var nnm = description.Attributes;
            foreach (var attr in JavaCompat.XmlAttributesByName(nnm)) {
                if ((XmpConstants.AboutName == attr.LocalName
                        && JavaCompat.XmlNodePrefix(attr) == null
                    )
                    || XmpConstants.DefaultRdfPrefix == JavaCompat.XmlNodePrefix(attr)
                ) { } else {
                    if ("xmlns" == JavaCompat.XmlNodePrefix(attr)) {
                        if (!this.strictParsing) {
                            MaybeAddNonStandardNamespace(xmp, attr);
                        }
                    } else {
                        ParseDescriptionRootAttr(xmp, attributes, attr, tm);
                    }
                }
            }
            ParseChildrenAsProperties(xmp, properties, tm, attributes);
        } catch (XmpSchemaException e) {
            throw new XmpParsingException(XmpErrorType.Undefined, "Parsing failed", e);
        } finally {
            this.nsFinder.Pop();
        }
    }

    void ParseDescriptionRootAttr(
        XMPMetadata xmp,
        IDictionary<string, Types.Attribute> attributes,
        XmlAttribute attr,
        TypeMapping tm
    ) {
        var @namespace = JavaCompat.XmlNodeNamespaceUri(attr);
        var schema = FindSchema(@namespace);
        if (schema == null && tm.GetSchemaFactory(@namespace) != null) {
            schema = CreateSchema(xmp, @namespace, JavaCompat.XmlNodePrefix(attr));
            schema.ShareAttributes(attributes);
        }
        if (schema != null) {
            var container = schema.Container;
            var type = CheckPropertyDefinition(
                tm,
                JavaCompat.NewXmlQualifiedName(
                    JavaCompat.XmlNodeNamespaceUri(attr),
                    attr.LocalName,
                    JavaCompat.XmlNodePrefix(attr)
                ),
                (string)null
            );
            if (type == null) {
                if (this.strictParsing) {
                    throw new XmpParsingException(
                        XmpErrorType.InvalidType,
                        $"No type defined for {{{JavaCompat.XmlNodeNamespaceUri(attr)}}}{attr.LocalName}"
                    );
                }
                type = TypeMapping.CreatePropertyType(XmpType.Text, Cardinality.Simple);
            } else {
                if (!type.Type.IsSimple() || type.Card().IsArray() || type.Type == XmpType.LangAlt) {
                    if (this.strictParsing) {
                        throw new XmpParsingException(
                            XmpErrorType.InvalidType,
                            $"The type '{type.Type}' in '{JavaCompat.XmlNodePrefix(attr)}:{attr.LocalName}={attr.Value}' is a structured or array type, but attributes are simple types"
                        );
                    }
                    if (attr.Value.Length == 0) {
                        schema.RemoveAttribute(attr.LocalName);
                        return;
                    }
                    type = TypeMapping.CreatePropertyType(XmpType.Text, Cardinality.Simple);
                }
            }
            try {
                var sp = tm.InstanciateSimpleProperty(
                    @namespace,
                    schema.Prefix,
                    attr.LocalName,
                    attr.Value,
                    type.Type
                );
                container.AddNewProperty(sp);
            } catch (ArgumentException e) {
                throw new XmpParsingException(
                    XmpErrorType.Format,
                    $"{e.Message} in {schema.Prefix}:{attr.LocalName}",
                    e
                );
            }
        }
    }

    void ParseChildrenAsProperties(
        XMPMetadata xmp,
        IList<XmlElement> properties,
        TypeMapping tm,
        IDictionary<string, Types.Attribute> attributes
    ) {
        foreach (var property in properties) {
            this.nsFinder.Push(property);
            var @namespace = JavaCompat.XmlNodeNamespaceUri(property);
            var type = CheckPropertyDefinition(tm, DomHelper.GetQName(property), (string)null);
            if (!tm.IsDefinedSchema(@namespace)) {
                throw new XmpParsingException(
                    XmpErrorType.NoSchema,
                    $"This namespace is not from a schema: {@namespace}"
                );
            }
            if (IsSchemaExtensionProperty(property)) {
                continue;
            }
            var schema = FindSchema(@namespace);
            if (schema == null) {
                schema = CreateSchema(xmp, @namespace, JavaCompat.XmlNodePrefix(property));
                schema.ShareAttributes(attributes);
            }
            var container = schema.Container;
            CreateProperty(xmp, property, type, container);
            this.nsFinder.Pop();
        }
    }

    void CreateProperty(
        XMPMetadata xmp,
        XmlElement property,
        IPropertyType type,
        ComplexPropertyContainer container
    ) {
        RuntimeHelpers.EnsureSufficientExecutionStack();
        var prefix = JavaCompat.XmlNodePrefix(property);
        var name = property.LocalName;
        var @namespace = JavaCompat.XmlNodeNamespaceUri(property);
        this.nsFinder.Push(property);
        try {
            if (type == null) {
                if (this.strictParsing) {
                    throw new XmpParsingException(
                        XmpErrorType.InvalidType,
                        $"No type defined for {{{@namespace}}}{name}"
                    );
                }
                ManageSimpleType(xmp, property, XmpType.Text, container);
            } else {
                if (type.Type == XmpType.LangAlt) {
                    ManageLangAlt(xmp, property, container);
                } else {
                    if (type.Card().IsArray()) {
                        ManageArray(xmp, property, type, container);
                    } else {
                        if (type.Type.IsSimple()) {
                            ManageSimpleType(xmp, property, type.Type, container);
                        } else {
                            if (type.Type.IsStructured()) {
                                ManageStructuredType(xmp, property, prefix, container);
                            } else {
                                if (type.Type == XmpType.DefinedType) {
                                    ManageDefinedType(xmp, property, prefix, container);
                                }
                            }
                        }
                    }
                }
            }
        } catch (ArgumentException e) {
            throw new XmpParsingException(
                XmpErrorType.Format,
                $"{e.Message} in {prefix}:{name}",
                e
            );
        } finally {
            this.nsFinder.Pop();
        }
    }

    void ManageDefinedType(
        XMPMetadata xmp,
        XmlElement property,
        string prefix,
        ComplexPropertyContainer container
    ) {
        if (DomHelper.IsParseTypeResource(property)) {
            var ast = ParseLiDescription(xmp, DomHelper.GetQName(property), property);
            if (ast == null) {
                throw new XmpParsingException(
                    XmpErrorType.Format,
                    $"property should contain child elements : {JavaCompat.StringValueOf(property)}"
                );
            }
            ast.SetPrefix(prefix);
            container.AddNewProperty(ast);
        } else {
            var inner = DomHelper.GetFirstChildElement(property);
            if (inner == null) {
                throw new XmpParsingException(
                    XmpErrorType.Format,
                    $"property should contain child element : {JavaCompat.StringValueOf(property)}"
                );
            }
            var ast = ParseLiDescription(xmp, DomHelper.GetQName(property), inner);
            if (ast == null) {
                throw new XmpParsingException(
                    XmpErrorType.Format,
                    $"inner element should contain child elements : {JavaCompat.StringValueOf(inner)}"
                );
            }
            ast.SetPrefix(prefix);
            container.AddNewProperty(ast);
        }
    }

    void ManageStructuredType(
        XMPMetadata xmp,
        XmlElement property,
        string prefix,
        ComplexPropertyContainer container
    ) {
        if (DomHelper.IsParseTypeResource(property)) {
            var ast = ParseLiDescription(xmp, DomHelper.GetQName(property), property);
            if (ast != null) {
                ast.SetPrefix(prefix);
                container.AddNewProperty(ast);
            }
        } else {
            var inner = DomHelper.GetFirstChildElement(property);
            if (inner != null) {
                try {
                    this.nsFinder.Push(inner);
                    var ast = ParseLiDescription(xmp, DomHelper.GetQName(property), inner);
                    if (ast == null) {
                        throw new XmpParsingException(
                            XmpErrorType.Format,
                            $"inner element should contain child elements : {JavaCompat.StringValueOf(inner)}"
                        );
                    }
                    ast.SetPrefix(prefix);
                    container.AddNewProperty(ast);
                } finally {
                    this.nsFinder.Pop();
                }
            }
        }
    }

    void ManageSimpleType(
        XMPMetadata xmp,
        XmlElement property,
        XmpType type,
        ComplexPropertyContainer container
    ) {
        var tm = xmp.TypeMapping;
        var prefix = JavaCompat.XmlNodePrefix(property);
        var name = property.LocalName;
        var @namespace = JavaCompat.XmlNodeNamespaceUri(property);
        var sp = tm.InstanciateSimpleProperty(@namespace, prefix, name, property.InnerText, type);
        LoadAttributes(sp, property);
        container.AddNewProperty(sp);
    }

    void ManageArray(
        XMPMetadata xmp,
        XmlElement property,
        IPropertyType type,
        ComplexPropertyContainer container
    ) {
        var tm = xmp.TypeMapping;
        var prefix = JavaCompat.XmlNodePrefix(property);
        var name = property.LocalName;
        var @namespace = JavaCompat.XmlNodeNamespaceUri(property);
        var bagOrSeq = DomHelper.GetUniqueElementChild(property);
        if (bagOrSeq == null) {
            var firstChild = property.FirstChild;
            if (!this.strictParsing) {
                if (firstChild == null) {
                    return;
                }
                if (firstChild is XmlText) {
                    ManageSimpleType(xmp, property, XmpType.Text, container);
                    return;
                }
            }
            string whatFound = "nothing";
            if (firstChild != null) {
                whatFound = firstChild is XmlText
                    ? "Text"
                    : JavaCompat.ClassName(
                        ((object)firstChild).GetType(),
                        "DripSharp.PdfCarton.Xmp",
                        "org.apache.xmpbox"
                    );
            }
            throw new XmpParsingException(
                XmpErrorType.Format,
                $"Invalid array definition, expecting {type.Card()} and found {whatFound} [prefix={prefix}; name={name}]"
            );
        }
        if (this.strictParsing && bagOrSeq.LocalName != type.Card().ToString()) {
            throw new XmpParsingException(
                XmpErrorType.Format,
                $"Invalid array type, expecting {type.Card()} and found {bagOrSeq.LocalName} [prefix={prefix}; name={name}]"
            );
        }
        var array = tm.CreateArrayProperty(@namespace, prefix, name, type.Card());
        container.AddNewProperty(array);
        var lis = DomHelper.GetElementChildren(bagOrSeq);
        foreach (var element in lis) {
            var propertyQName = JavaCompat.NewXmlQualifiedName(element.LocalName);
            var ast = ParseLiElement(xmp, propertyQName, element, type.Type);
            if (ast != null) {
                array.Container.AddNewProperty(ast);
            }
        }
    }

    void ManageLangAlt(XMPMetadata xmp, XmlElement property, ComplexPropertyContainer container) {
        ManageArray(
            xmp,
            property,
            TypeMapping.CreatePropertyType(XmpType.LangAlt, Cardinality.Alt),
            container
        );
    }

    void ParseDescriptionInner(
        XMPMetadata xmp,
        XmlElement description,
        ComplexPropertyContainer parentContainer
    ) {
        this.nsFinder.Push(description);
        var tm = xmp.TypeMapping;
        try {
            var properties = DomHelper.GetElementChildren(description);
            foreach (var property in properties) {
                var name = property.LocalName;
                var dtype = CheckPropertyDefinition(tm, DomHelper.GetQName(property), (string)null);
                var ptype = tm.GetStructuredPropMapping(dtype.Type).GetPropertyType(name);
                CreateProperty(xmp, property, ptype, parentContainer);
            }
        } finally {
            this.nsFinder.Pop();
        }
    }

    AbstractField ParseLiElement(
        XMPMetadata xmp,
        XmlQualifiedName descriptor,
        XmlElement liElement,
        XmpType type
    ) {
        RuntimeHelpers.EnsureSufficientExecutionStack();
        if (DomHelper.IsParseTypeResource(liElement)) {
            try {
                this.nsFinder.Push(liElement);
                return ParseLiDescription(xmp, descriptor, liElement);
            } finally {
                this.nsFinder.Pop();
            }
        }
        var liChild = DomHelper.GetUniqueElementChild(liElement);
        if (liChild != null) {
            try {
                this.nsFinder.Push(liElement);
                this.nsFinder.Push(liChild);
                return ParseLiDescription(xmp, descriptor, liChild);
            } finally {
                this.nsFinder.Pop();
                this.nsFinder.Pop();
            }
        }
        var text = liElement.InnerText;
        var tm = xmp.TypeMapping;
        if (type.IsSimple()) {
            AbstractField af = tm.InstanciateSimpleProperty(
                descriptor.Namespace,
                JavaCompat.XmlQualifiedNamePrefix(descriptor),
                descriptor.Name,
                text,
                type
            );
            LoadAttributes(af, liElement);
            return af;
        }
        AbstractStructuredType af2;
        try {
            af2 = tm.InstanciateStructuredType(type, descriptor.Name);
        } catch (BadFieldValueException ex) {
            throw new XmpParsingException(
                XmpErrorType.InvalidType,
                "Parsing of structured type failed",
                ex
            );
        }
        LoadAttributes(af2, liElement);
        PropertiesDescription pm;
        if (type.IsStructured()) {
            pm = tm.GetStructuredPropMapping(type);
        } else {
            pm = tm.GetDefinedDescriptionByNamespace(
                JavaCompat.XmlNodeNamespaceUri(liElement),
                liElement.LocalName
            );
        }
        return TryParseAttributesAsProperties(tm, liElement, af2, pm, (XmlQualifiedName)null);
    }

    static void LoadAttributes(AbstractField sp, XmlElement element) {
        foreach (var attribute in ReadAttributes(element)) {
            if (attribute.Namespace != XmpConstants.RdfNamespace) {
                sp.SetAttribute(attribute);
            }
        }
    }

    // Each of the many schemas of a description has all of its attributes.
    static IDictionary<string, Types.Attribute> ReadSchemaAttributes(XmlElement description) {
        var attributes = JavaCompat.NewJavaDictionary<string, Types.Attribute>();
        foreach (var attribute in ReadAttributes(description)) {
            attributes[attribute.Name] = attribute;
        }
        return attributes;
    }

    // The xml:* attributes and rdf:about.
    static IEnumerable<Types.Attribute> ReadAttributes(XmlElement element) {
        // An element can have many others.
        var used = element.Attributes
            .Cast<XmlAttribute>()
            .Where((attr) => JavaCompat.XmlNodePrefix(attr) is "xml" or XmpConstants.DefaultRdfPrefix);
        foreach (var attr in JavaCompat.XmlAttributesByName(used)) {
            if (XmpConstants.DefaultRdfPrefix == JavaCompat.XmlNodePrefix(attr)
                && XmpConstants.AboutName == attr.LocalName
            ) {
                yield return new Types.Attribute(
                    XmpConstants.RdfNamespace,
                    XmpConstants.AboutName,
                    attr.Value
                );
            } else {
                if ("http://www.w3.org/XML/1998/namespace" == JavaCompat.XmlNodeNamespaceUri(attr)) {
                    yield return new Types.Attribute(
                        "http://www.w3.org/XML/1998/namespace",
                        attr.LocalName,
                        attr.Value
                    );
                }
            }
        }
    }

    AbstractStructuredType ParseLiDescription(
        XMPMetadata xmp,
        XmlQualifiedName parentQName,
        XmlElement liDescriptionElement
    ) {
        RuntimeHelpers.EnsureSufficientExecutionStack();
        var tm = xmp.TypeMapping;
        var liDescriptionElementChildren = DomHelper.GetElementChildren(liDescriptionElement);
        if (liDescriptionElementChildren.Count == 0) {
            return TryParseAttributesAsProperties(
                tm,
                liDescriptionElement,
                (AbstractStructuredType)null,
                (PropertiesDescription)null,
                parentQName
            );
        }
        var firstLiDescriptionElementChild = liDescriptionElementChildren[0];
        if ("rdf:Description" == firstLiDescriptionElementChild.Name) {
            return ParseLiDescription(xmp, parentQName, firstLiDescriptionElementChild);
        }
        this.nsFinder.Push(firstLiDescriptionElementChild);
        var firstChildQName = DomHelper.GetQName(firstLiDescriptionElementChild);
        var ctype = CheckPropertyDefinition(tm, firstChildQName, parentQName.Name);
        if (ctype == null) {
            throw new XmpParsingException(
                XmpErrorType.NoType,
                $"Property '{JavaCompat.XmlQualifiedNamePrefix(firstChildQName)}:{firstChildQName.Name}' not defined in {firstChildQName.Namespace}"
            );
        }
        var tt = ctype.Type;
        var ast = InstanciateStructured(
            tm,
            tt,
            parentQName.Name,
            JavaCompat.XmlNodeNamespaceUri(firstLiDescriptionElementChild)
        );
        ast.SetNamespace(JavaCompat.XmlNodeNamespaceUri(firstLiDescriptionElementChild));
        ast.SetPrefix(JavaCompat.XmlNodePrefix(firstLiDescriptionElementChild));
        PropertiesDescription pm;
        if (tt.IsStructured()) {
            pm = tm.GetStructuredPropMapping(tt);
        } else {
            pm = tm.GetDefinedDescriptionByNamespace(
                JavaCompat.XmlNodeNamespaceUri(firstLiDescriptionElementChild),
                firstLiDescriptionElementChild.LocalName
            );
        }
        foreach (var liDescriptionElementChild in liDescriptionElementChildren) {
            var prefix = JavaCompat.XmlNodePrefix(liDescriptionElementChild);
            var name = liDescriptionElementChild.LocalName;
            var @namespace = JavaCompat.XmlNodeNamespaceUri(liDescriptionElementChild);
            var type = pm.GetPropertyType(name);
            if (type == null) {
                if (this.strictParsing) {
                    throw new XmpParsingException(
                        XmpErrorType.NoType,
                        $"Type '{prefix}:{name}' not defined in {JavaCompat.XmlNodeNamespaceUri(liDescriptionElementChild)}"
                    );
                }
                type = TypeMapping.CreatePropertyType(XmpType.Text, Cardinality.Simple);
            }
            if (type.Card().IsArray()) {
                var array = tm.CreateArrayProperty(@namespace, prefix, name, type.Card());
                ast.Container.AddNewProperty(array);
                var bagOrSeq = DomHelper.GetUniqueElementChild(liDescriptionElementChild);
                var lis = DomHelper.GetElementChildren(bagOrSeq);
                foreach (var element2 in lis) {
                    var ast2 = ParseLiElement(xmp, parentQName, element2, type.Type);
                    if (ast2 != null) {
                        array.Container.AddNewProperty(ast2);
                    }
                }
            } else {
                if (type.Type.IsSimple()) {
                    var sp = tm.InstanciateSimpleProperty(
                        @namespace,
                        prefix,
                        name,
                        liDescriptionElementChild.InnerText,
                        type.Type
                    );
                    LoadAttributes(sp, liDescriptionElementChild);
                    ast.Container.AddNewProperty(sp);
                } else {
                    if (type.Type.IsStructured()) {
                        var inner = InstanciateStructured(tm, type.Type, name, (string)null);
                        inner.SetNamespace(@namespace);
                        inner.SetPrefix(prefix);
                        ast.Container.AddNewProperty(inner);
                        var cpc = inner.Container;
                        if (DomHelper.IsParseTypeResource(liDescriptionElementChild)) {
                            ParseDescriptionInner(xmp, liDescriptionElementChild, cpc);
                        } else {
                            var descElement = DomHelper.GetFirstChildElement(liDescriptionElementChild);
                            if (descElement != null) {
                                ParseDescriptionInner(xmp, descElement, cpc);
                            }
                        }
                    } else {
                        throw new XmpParsingException(
                            XmpErrorType.NoType,
                            $"Unidentified element to parse {JavaCompat.StringValueOf(liDescriptionElementChild)} (type={JavaCompat.StringValueOf(type)})"
                        );
                    }
                }
            }
        }
        ast = TryParseAttributesAsProperties(tm, liDescriptionElement, ast, pm, parentQName);
        this.nsFinder.Pop();
        return ast;
    }

    XMPMetadata ParseInitialXpacket(XmlProcessingInstruction pi) {
        if ("xpacket" != pi.Name) {
            throw new XmpParsingException(
                XmpErrorType.XpacketBadStart,
                $"Bad processing instruction name : {pi.Name}"
            );
        }
        var data = pi.Data;
        var tokens = new JavaStringTokenizer(data, " ");
        string id = null;
        string begin = null;
        string bytes = null;
        string encoding = null;
        while (tokens.hasMoreTokens()) {
            var token = tokens.nextToken();
            if (!token.EndsWith("\"", StringComparison.Ordinal)
                && !token.EndsWith("'", StringComparison.Ordinal)
            ) {
                throw new XmpParsingException(
                    XmpErrorType.XpacketBadStart,
                    $"Cannot understand PI data part : '{token}' in '{data}'"
                );
            }
            var quote = token.Substring(token.Length - 1);
            var pos = token.IndexOf($"={quote}", StringComparison.Ordinal);
            if (pos <= 0) {
                throw new XmpParsingException(
                    XmpErrorType.XpacketBadStart,
                    $"Cannot understand PI data part : '{token}' in '{data}'"
                );
            }
            var name = token.Substring(0, pos);
            if (token.Length - 1 < pos + 2) {
                throw new XmpParsingException(
                    XmpErrorType.XpacketBadStart,
                    $"Cannot understand PI data part : '{token}' in '{data}'"
                );
            }
            var value = JavaCompat.StringSubstring(token, pos + 2, token.Length - 1);
            switch (name) {
                case "id":
                    id = value;
                    break;
                case "begin":
                    begin = value;
                    break;
                case "bytes":
                    bytes = value;
                    break;
                case "encoding":
                    encoding = value;
                    break;
                default:
                    throw new XmpParsingException(
                        XmpErrorType.XpacketBadStart,
                        $"Unknown attribute in xpacket PI : '{token}'"
                    );
            }
        }
        return XMPMetadata.CreateXMPMetadata(begin, id, bytes, encoding);
    }

    void ParseEndPacket(XMPMetadata metadata, XmlProcessingInstruction pi) {
        var xpackData = pi.Data;
        if (xpackData.StartsWith("end=", StringComparison.Ordinal)) {
            var end = xpackData.Length > 5 ? xpackData[5] : '\0';
            if ((int)end != (int)'r' && (int)end != (int)'w') {
                throw new XmpParsingException(
                    XmpErrorType.XpacketBadEnd,
                    "Expected xpacket 'end' attribute with value 'r' or 'w' "
                );
            } else {
                metadata.EndXPacket = JavaCompat.CodePointToString(end);
            }
        } else {
            throw new XmpParsingException(
                XmpErrorType.XpacketBadEnd,
                "Expected xpacket 'end' attribute (must be present and placed in first)"
            );
        }
    }

    XmlElement FindDescriptionsParent(XmlElement root) {
        XmlElement rdfRdf = null;
        if (XmpConstants.RdfNamespace != JavaCompat.XmlNodeNamespaceUri(root)) {
            if (!this.strictParsing && "xapmeta" == root.LocalName) {
                ExpectNaming(root, "adobe:ns:meta/", "x", "xapmeta");
            } else {
                ExpectNaming(root, "adobe:ns:meta/", "x", "xmpmeta");
            }
            var nl = root.ChildNodes;
            if (nl.Count == 0) {
                throw new XmpParsingException(
                    XmpErrorType.Format,
                    "No rdf description found in xmp"
                );
            } else {
                if (nl.Count > 1) {
                    throw new XmpParsingException(
                        XmpErrorType.Format,
                        "More than one element found in x:xmpmeta"
                    );
                } else {
                    if (root.FirstChild is not XmlElement) {
                        throw new XmpParsingException(
                            XmpErrorType.Format,
                            $"x:xmpmeta does not contains rdf:RDF element but {JavaCompat.StringValueOf(root.FirstChild)}"
                        );
                    }
                }
            }
            rdfRdf = (XmlElement)root.FirstChild;
        } else {
            rdfRdf = root;
        }
        ExpectNaming(
            rdfRdf,
            XmpConstants.RdfNamespace,
            XmpConstants.DefaultRdfPrefix,
            XmpConstants.DefaultRdfLocalName
        );
        return rdfRdf;
    }

    void ExpectNaming(XmlElement element, string ns, string prefix, string ln) {
        if (ns != null && ns != JavaCompat.XmlNodeNamespaceUri(element)) {
            throw new XmpParsingException(
                XmpErrorType.Format,
                $"Expecting namespace '{ns}' and found '{JavaCompat.XmlNodeNamespaceUri(element)}'"
            );
        } else {
            if (prefix != null && prefix != JavaCompat.XmlNodePrefix(element)) {
                throw new XmpParsingException(
                    XmpErrorType.Format,
                    $"Expecting prefix '{prefix}' and found '{JavaCompat.XmlNodePrefix(element)}'"
                );
            } else {
                if (ln != null && ln != element.LocalName) {
                    throw new XmpParsingException(
                        XmpErrorType.Format,
                        $"Expecting local name '{ln}' and found '{element.LocalName}'"
                    );
                }
            }
        }
    }

    void RemoveCommentsAndBlanks(XmlNode root) {
        RuntimeHelpers.EnsureSufficientExecutionStack();
        var forDeletion = new HashSet<XmlNode>();
        var nl = root.ChildNodes;
        if (root is not XmlDocument && nl.Count <= 1) {
            return;
        }
        var nodes = nl.Cast<XmlNode>().ToList();
        foreach (var node in nodes) {
            if (node is XmlComment) {
                forDeletion.Add(node);
            } else {
                if (node is XmlText) {
                    if (JavaCompat.StringTrim(node.InnerText).Length == 0) {
                        forDeletion.Add(node);
                    }
                } else {
                    if (node is XmlElement) {
                        RemoveCommentsAndBlanks(node);
                    }
                }
            }
        }
        if (forDeletion.Count > 0) {
            // XmlNode walks its list of children to remove any other than the first.
            foreach (var node in nodes) {
                root.RemoveChild(node);
            }
            foreach (var node in nodes) {
                if (!forDeletion.Contains(node)) {
                    root.AppendChild(node);
                }
            }
        }
    }

    AbstractStructuredType InstanciateStructured(
        TypeMapping tm,
        XmpType type,
        string name,
        string structuredNamespace
    ) {
        try {
            if (type.IsStructured()) {
                return tm.InstanciateStructuredType(type, name);
            } else {
                if (type == XmpType.DefinedType) {
                    return tm.InstanciateDefinedType(name, structuredNamespace);
                } else {
                    throw new XmpParsingException(
                        XmpErrorType.InvalidType,
                        $"Type not structured : {type}"
                    );
                }
            }
        } catch (BadFieldValueException e) {
            throw new XmpParsingException(XmpErrorType.InvalidType, "Parsing failed", e);
        }
    }

    IPropertyType CheckPropertyDefinition(
        TypeMapping tm,
        XmlQualifiedName qName,
        string parentTypeName
    ) {
        var nsuri = qName.Namespace;
        if (!this.nsFinder.ContainsNamespace(nsuri)) {
            throw new XmpParsingException(
                XmpErrorType.NoSchema,
                $"Schema is not set in this document : {nsuri}, property: {JavaCompat.XmlQualifiedNamePrefix(qName)}:{qName.Name}"
            );
        }
        if (!tm.IsDefinedNamespace(nsuri)) {
            throw new XmpParsingException(
                XmpErrorType.NoSchema,
                $"Cannot find a definition for the namespace {nsuri}, property: {JavaCompat.XmlQualifiedNamePrefix(qName)}:{qName.Name}"
            );
        }
        try {
            return tm.GetSpecifiedPropertyType(qName, parentTypeName);
        } catch (BadFieldValueException e) {
            throw new XmpParsingException(
                XmpErrorType.InvalidType,
                $"Failed to retrieve property definition for {JavaCompat.StringValueOf(qName)}",
                e
            );
        }
    }

    AbstractStructuredType TryParseAttributesAsProperties(
        TypeMapping tm,
        XmlElement liElement,
        AbstractStructuredType ast,
        PropertiesDescription pm,
        XmlQualifiedName qName
    ) {
        var attributes = liElement.Attributes;
        foreach (var attr in JavaCompat.XmlAttributesByName(attributes)) {
            if ("xmlns" == JavaCompat.XmlNodePrefix(attr)
                || "http://www.w3.org/XML/1998/namespace" == JavaCompat.XmlNodeNamespaceUri(attr)
                || XmpConstants.DefaultRdfPrefix == JavaCompat.XmlNodePrefix(attr)
            ) {
                continue;
            }
            if (ast == null && JavaCompat.XmlNodeNamespaceUri(attr) != null) {
                var attrQName = JavaCompat.NewXmlQualifiedName(
                    JavaCompat.XmlNodeNamespaceUri(attr),
                    attr.LocalName,
                    JavaCompat.XmlNodePrefix(attr)
                );
                var ctype = CheckPropertyDefinition(tm, attrQName, (string)null);
                if (ctype == null) {
                    throw new XmpParsingException(
                        XmpErrorType.NoType,
                        $"Property '{attrQName.Name}' not defined in {attrQName.Namespace}"
                    );
                }
                var tt = ctype.Type;
                ast =
                    InstanciateStructured(tm, tt, qName.Name, JavaCompat.XmlNodeNamespaceUri(attr));
                if (tt.IsStructured()) {
                    pm = tm.GetStructuredPropMapping(tt);
                } else {
                    pm = tm.GetDefinedDescriptionByNamespace(
                        JavaCompat.XmlNodeNamespaceUri(attr),
                        attr.LocalName
                    );
                }
            }
            if (ast != null && pm != null && JavaCompat.XmlNodeNamespaceUri(attr) != null) {
                var type = pm.GetPropertyType(attr.LocalName);
                if (type == null) {
                    if (this.strictParsing) {
                        throw new XmpParsingException(
                            XmpErrorType.InvalidType,
                            $"No type defined for {{{JavaCompat.XmlNodeNamespaceUri(attr)}}}{attr.LocalName}"
                        );
                    }
                    type = TypeMapping.CreatePropertyType(XmpType.Text, Cardinality.Simple);
                } else {
                    if (!type.Type.IsSimple() || type.Card().IsArray() || type.Type == XmpType.LangAlt) {
                        if (this.strictParsing) {
                            throw new XmpParsingException(
                                XmpErrorType.InvalidType,
                                $"The type '{type.Type}' in '{JavaCompat.XmlNodePrefix(attr)}:{attr.LocalName}={attr.Value}' is a structured or array type, but attributes are simple types"
                            );
                        }
                        if (attr.Value.Length == 0) {
                            continue;
                        }
                        type = TypeMapping.CreatePropertyType(XmpType.Text, Cardinality.Simple);
                    }
                }
                var asp = tm.InstanciateSimpleProperty(
                    JavaCompat.XmlNodeNamespaceUri(attr),
                    JavaCompat.XmlNodePrefix(attr),
                    attr.LocalName,
                    attr.Value,
                    type.Type
                );
                ast.Container.AddNewProperty(asp);
            }
        }
        return ast;
    }

    protected internal class NamespaceFinder {
        internal readonly JavaDeque<IDictionary<string, string>> stack =
            new JavaDeque<IDictionary<string, string>>();

        // How often each namespace is in the stack.
        readonly Dictionary<string, int> declared = new Dictionary<string, int>();

        protected internal virtual void Push(XmlElement description) {
            var nnm = description.Attributes;
            IDictionary<string, string> map = JavaCompat.NewJavaDictionary<string, string>(nnm.Count);
            foreach (XmlAttribute no in nnm) {
                if ("http://www.w3.org/2000/xmlns/" == JavaCompat.XmlNodeNamespaceUri(no)) {
                    map[no.LocalName] = no.Value;
                }
            }
            JavaCompat.DequePush(this.stack, map);
            foreach (var @namespace in map.Values) {
                this.declared.TryGetValue(@namespace, out var count);
                this.declared[@namespace] = count + 1;
            }
        }

        protected internal virtual IDictionary<string, string> Pop() {
            var map = this.stack.Pop();
            foreach (var @namespace in map.Values) {
                this.declared[@namespace]--;
            }
            return map;
        }

        protected internal virtual bool ContainsNamespace(string @namespace) {
            return this.declared.TryGetValue(@namespace, out var count) && count > 0;
        }

        protected internal NamespaceFinder() { }
    }
}
