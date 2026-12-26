// Mechanically translated from: org/apache/xmpbox/type/TypeMapping.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Security;
using System.Xml;
using DripSharp.PdfCarton.Xmp.Schema;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Xmp.Types;

public sealed class TypeMapping {
    IDictionary<Types, PropertiesDescription> structuredMappings = null;

    IDictionary<string, Types> structuredNamespaces = null;

    IDictionary<string, string> definedStructuredNamespaces = null;

    IDictionary<string, IList<PropertiesDescription>> definedStructuredNamespaces2 = null;

    IDictionary<string, PropertiesDescription> definedStructuredMappings = null;

    IDictionary<string, IList<Types>> structuredNamespaces2 = null;

    readonly XMPMetadata metadata = null;

    IDictionary<string, XMPSchemaFactory> schemaMap = null;

    public TypeMapping(XMPMetadata metadata) {
        this.metadata = metadata;
        Initialize();
    }

    static readonly Type[] SIMPLEPROPERTYCONSTPARAMS = new Type[] {
        typeof(XMPMetadata),
        typeof(string),
        typeof(string),
        typeof(string),
        typeof(object),
    };

    void Initialize() {
        this.structuredMappings = new Dictionary<Types, PropertiesDescription>();
        this.structuredNamespaces = JavaCompat.NewJavaDictionary<string, Types>();
        this.structuredNamespaces2 = JavaCompat.NewJavaDictionary<string, IList<Types>>();
        foreach (var type in Types.Values()) {
            if (type.IsStructured) {
                var clz = JavaCompat.ClassAsSubclass(
                    type.ImplementingClass,
                    typeof(AbstractStructuredType)
                );
                var st =
                    JavaCompat.ClassGetAnnotation<IStructuredType>(clz, typeof(IStructuredType));
                var ns = st.@Namespace();
                var pm = InitializePropMapping(clz);
                this.structuredNamespaces[ns] = type;
                var list = JavaCompat.MapGet(this.structuredNamespaces2, ns);
                if (list != null) {
                    list.Add(type);
                } else {
                    list = new List<Types>();
                    list.Add(type);
                    this.structuredNamespaces2[ns] = list;
                }
                this.structuredMappings[type] = pm;
            }
        }
        this.definedStructuredNamespaces = JavaCompat.NewJavaDictionary<string, string>();
        this.definedStructuredMappings = JavaCompat.NewJavaDictionary<string, PropertiesDescription>();
        this.definedStructuredNamespaces2 =
            JavaCompat.NewJavaDictionary<string, IList<PropertiesDescription>>();
        this.schemaMap = JavaCompat.NewJavaDictionary<string, XMPSchemaFactory>();
        AddNameSpace(typeof(XMPBasicSchema));
        AddNameSpace(typeof(DublinCoreSchema));
        AddNameSpace(typeof(PDFAExtensionSchema));
        AddNameSpace(typeof(XMPMediaManagementSchema));
        AddNameSpace(typeof(AdobePDFSchema));
        AddNameSpace(typeof(PDFAIdentificationSchema));
        AddNameSpace(typeof(XMPRightsManagementSchema));
        AddNameSpace(typeof(PhotoshopSchema));
        AddNameSpace(typeof(XMPBasicJobTicketSchema));
        AddNameSpace(typeof(ExifSchema));
        AddNameSpace(typeof(TiffSchema));
        AddNameSpace(typeof(XMPageTextSchema));
    }

    public void AddToDefinedStructuredTypes(string typeName, string ns, PropertiesDescription pm) {
        var list = JavaCompat.MapGet(this.definedStructuredNamespaces2, ns);
        if (list != null) {
            list.Add(pm);
        } else {
            list = new List<PropertiesDescription>();
            list.Add(pm);
            this.definedStructuredNamespaces2[ns] = list;
        }
        this.definedStructuredNamespaces[ns] = typeName;
        this.definedStructuredMappings[typeName] = pm;
    }

    public PropertiesDescription GetDefinedDescriptionByNamespace(string @namespace) {
        var dt = JavaCompat.MapGet(this.definedStructuredNamespaces, @namespace);
        return JavaCompat.MapGet(this.definedStructuredMappings, dt);
    }

    public PropertiesDescription GetDefinedDescriptionByNamespace(
        string @namespace,
        string pdfaFieldName
    ) {
        var propDescList = JavaCompat.MapGet(this.definedStructuredNamespaces2, @namespace);
        foreach (var propDesc in propDescList) {
            if (propDesc.PropertiesNames.Contains(pdfaFieldName)) {
                return propDesc;
            }
        }
        return null;
    }

    public AbstractStructuredType InstanciateStructuredType(Types type, string propertyName) {
        try {
            var propertyTypeClass =
                JavaCompat.ClassAsSubclass(type.ImplementingClass, typeof(AbstractStructuredType));
            var construct =
                JavaCompat.ClassGetDeclaredConstructor(propertyTypeClass, typeof(XMPMetadata));
            var tmp =
                JavaCompat.ConstructorInvoke<AbstractStructuredType>(construct, this.metadata);
            tmp.PropertyName = propertyName;
            return tmp;
        } catch (Exception e)
            when (e
                    is TargetInvocationException
                        or ArgumentException
                        or MemberAccessException
                        or SecurityException
                        or MissingMethodException
            ) {
            throw new BadFieldValueException($"Failed to instantiate structured type : {type}", e);
        }
    }

    public AbstractStructuredType InstanciateDefinedType(string propertyName, string @namespace) {
        return new DefinedStructuredType(this.metadata, @namespace, (string)null, propertyName);
    }

    public AbstractSimpleProperty InstanciateSimpleProperty(
        string nsuri,
        string prefix,
        string name,
        object value,
        Types type
    ) {
        var @params = new object[] { this.metadata, nsuri, prefix, name, value };
        var clz =
            JavaCompat.ClassAsSubclass(type.ImplementingClass, typeof(AbstractSimpleProperty));
        try {
            var cons = JavaCompat.ClassGetDeclaredConstructor(clz, SIMPLEPROPERTYCONSTPARAMS);
            return JavaCompat.ConstructorInvoke<AbstractSimpleProperty>(cons, @params);
        } catch (Exception e)
            when (e
                    is MissingMethodException
                        or ArgumentException
                        or MemberAccessException
                        or TargetInvocationException
                        or SecurityException
            ) {
            throw new ArgumentException(
                $"Failed to instantiate {clz.Name} property with value '{JavaCompat.StringValueOf(value)}'",
                e
            );
        }
    }

    public AbstractSimpleProperty InstanciateSimpleField(
        Type clz,
        string nsuri,
        string prefix,
        string propertyName,
        object value
    ) {
        var pm = InitializePropMapping(clz);
        var simpleType = pm.GetPropertyType(propertyName);
        var type = simpleType.Type;
        return InstanciateSimpleProperty(nsuri, prefix, propertyName, value, type);
    }

    public bool IsStructuredTypeNamespace(string @namespace) {
        return JavaCompat.MapContainsKey(this.structuredNamespaces2, @namespace);
    }

    public bool IsDefinedTypeNamespace(string @namespace) {
        return JavaCompat.MapContainsKey(this.definedStructuredNamespaces2, @namespace);
    }

    public bool IsDefinedType(string name) {
        return JavaCompat.MapContainsKey(this.definedStructuredMappings, name);
    }

    void AddNameSpace(Type classSchem) {
        var st =
            JavaCompat.ClassGetAnnotation<IStructuredType>(classSchem, typeof(IStructuredType));
        var ns = st.@Namespace();
        this.schemaMap[ns] =
            new XMPSchemaFactory(ns, classSchem, InitializePropMapping(classSchem));
    }

    public void AddNewNameSpace(string ns, string preferred) {
        var mapping = new PropertiesDescription();
        this.schemaMap[ns] = new XMPSchemaFactory(ns, typeof(XMPSchema), mapping);
    }

    public PropertiesDescription GetStructuredPropMapping(Types type) {
        return JavaCompat.MapGet(this.structuredMappings, type);
    }

    public XMPSchema GetAssociatedSchemaObject(
        XMPMetadata metadata,
        string @namespace,
        string prefix
    ) {
        if (JavaCompat.MapContainsKey(this.schemaMap, @namespace)) {
            var factory = JavaCompat.MapGet(this.schemaMap, @namespace);
            return factory.CreateXMPSchema(metadata, prefix);
        } else {
            var factory = GetSchemaFactory(@namespace);
            return factory != null ? factory.CreateXMPSchema(metadata, prefix) : (XMPSchema)null;
        }
    }

    public XMPSchemaFactory GetSchemaFactory(string @namespace) {
        return JavaCompat.MapGet(this.schemaMap, @namespace);
    }

    public bool IsDefinedSchema(string @namespace) {
        return JavaCompat.MapContainsKey(this.schemaMap, @namespace);
    }

    public bool IsDefinedNamespace(string @namespace) {
        return IsDefinedSchema(@namespace)
            || IsStructuredTypeNamespace(@namespace)
            || IsDefinedTypeNamespace(@namespace);
    }

    public IPropertyType GetSpecifiedPropertyType(XmlQualifiedName qName) {
        return GetSpecifiedPropertyType(qName, (string)null);
    }

    public IPropertyType GetSpecifiedPropertyType(XmlQualifiedName qName, string parentTypeName) {
        var factory = GetSchemaFactory(qName.Namespace);
        if (factory != null) {
            var propertyType = factory.GetPropertyType(qName.Name);
            if (propertyType != null) {
                return propertyType;
            }
        }
        var list = JavaCompat.MapGet(this.structuredNamespaces2, qName.Namespace);
        if (list != null) {
            if (list.Count == 1) {
                var st = list[0];
                var propDesc = JavaCompat.MapGet(this.structuredMappings, st);
                if (factory == null || propDesc.PropertiesNames.Contains(qName.Name)) {
                    return CreatePropertyType(st, Cardinality.Simple);
                }
                return null;
            }
            if (list.Count > 1) {
                foreach (var type2 in list) {
                    if (JavaCompat.EnumName(type2) == parentTypeName) {
                        return CreatePropertyType(type2, Cardinality.Simple);
                    }
                }
                foreach (var type2 in list) {
                    var propDesc = JavaCompat.MapGet(this.structuredMappings, type2);
                    if (propDesc.PropertiesNames.Contains(qName.Name)) {
                        return CreatePropertyType(type2, Cardinality.Simple);
                    }
                }
            }
            return null;
        }
        if (!JavaCompat.MapContainsKey(this.definedStructuredNamespaces2, qName.Namespace)) {
            if (factory != null) {
                return null;
            }
            throw new BadFieldValueException($"No descriptor found for {JavaCompat.StringValueOf(qName)}");
        } else {
            return CreatePropertyType(Types.DefinedType, Cardinality.Simple);
        }
    }

    public PropertiesDescription InitializePropMapping(Type classSchem) {
        var propMap = new PropertiesDescription();
        var fields = classSchem.GetFields();
        string propName = null;
        foreach (var field in fields) {
            if (JavaCompat.MemberIsAnnotationPresent(field, typeof(IPropertyType))) {
                try {
                    propName = (string)field.GetValue(propName);
                } catch (Exception e) when (e is not TypeInitializationException) {
                    throw new ArgumentException(
                        $"couldn't read one type declaration, please check accessibility and declaration of fields annotated in {JavaCompat.ClassName(classSchem,
            "DripSharp.PdfCarton.Xmp", "org.apache.xmpbox")}",
                        e
                    );
                }
                var propType =
                    JavaCompat.FieldGetAnnotation<IPropertyType>(field, typeof(IPropertyType));
                propMap.AddNewProperty(propName, propType);
            }
        }
        return propMap;
    }

    public BooleanType CreateBoolean(
        string namespaceURI,
        string prefix,
        string propertyName,
        bool value
    ) {
        return new BooleanType(this.metadata, namespaceURI, prefix, propertyName, value);
    }

    public DateType CreateDate(
        string namespaceURI,
        string prefix,
        string propertyName,
        DateTimeOffset? value
    ) {
        return new DateType(this.metadata, namespaceURI, prefix, propertyName, value);
    }

    public IntegerType CreateInteger(
        string namespaceURI,
        string prefix,
        string propertyName,
        int value
    ) {
        return new IntegerType(this.metadata, namespaceURI, prefix, propertyName, value);
    }

    public RealType CreateReal(
        string namespaceURI,
        string prefix,
        string propertyName,
        float value
    ) {
        return new RealType(this.metadata, namespaceURI, prefix, propertyName, value);
    }

    public TextType CreateText(
        string namespaceURI,
        string prefix,
        string propertyName,
        string value
    ) {
        return new TextType(this.metadata, namespaceURI, prefix, propertyName, value);
    }

    public ProperNameType CreateProperName(
        string namespaceURI,
        string prefix,
        string propertyName,
        string value
    ) {
        return new ProperNameType(this.metadata, namespaceURI, prefix, propertyName, value);
    }

    public URIType CreateURI(
        string namespaceURI,
        string prefix,
        string propertyName,
        string value
    ) {
        return new URIType(this.metadata, namespaceURI, prefix, propertyName, value);
    }

    public URLType CreateURL(
        string namespaceURI,
        string prefix,
        string propertyName,
        string value
    ) {
        return new URLType(this.metadata, namespaceURI, prefix, propertyName, value);
    }

    public RenditionClassType CreateRenditionClass(
        string namespaceURI,
        string prefix,
        string propertyName,
        string value
    ) {
        return new RenditionClassType(this.metadata, namespaceURI, prefix, propertyName, value);
    }

    public PartType CreatePart(
        string namespaceURI,
        string prefix,
        string propertyName,
        string value
    ) {
        return new PartType(this.metadata, namespaceURI, prefix, propertyName, value);
    }

    public MIMEType CreateMIMEType(
        string namespaceURI,
        string prefix,
        string propertyName,
        string value
    ) {
        return new MIMEType(this.metadata, namespaceURI, prefix, propertyName, value);
    }

    public LocaleType CreateLocale(
        string namespaceURI,
        string prefix,
        string propertyName,
        string value
    ) {
        return new LocaleType(this.metadata, namespaceURI, prefix, propertyName, value);
    }

    public GUIDType CreateGUID(
        string namespaceURI,
        string prefix,
        string propertyName,
        string value
    ) {
        return new GUIDType(this.metadata, namespaceURI, prefix, propertyName, value);
    }

    public ChoiceType CreateChoice(
        string namespaceURI,
        string prefix,
        string propertyName,
        string value
    ) {
        return new ChoiceType(this.metadata, namespaceURI, prefix, propertyName, value);
    }

    public AgentNameType CreateAgentName(
        string namespaceURI,
        string prefix,
        string propertyName,
        string value
    ) {
        return new AgentNameType(this.metadata, namespaceURI, prefix, propertyName, value);
    }

    public XPathType CreateXPath(
        string namespaceURI,
        string prefix,
        string propertyName,
        string value
    ) {
        return new XPathType(this.metadata, namespaceURI, prefix, propertyName, value);
    }

    public ArrayProperty CreateArrayProperty(
        string @namespace,
        string prefix,
        string propertyName,
        Cardinality type
    ) {
        return new ArrayProperty(this.metadata, @namespace, prefix, propertyName, type);
    }

    public static IPropertyType CreatePropertyType(Types type, Cardinality card) {
        return new Anonymous_531_16(type, card);
    }

    sealed class Anonymous_531_16 : IPropertyType {
        readonly Types capture;

        readonly Cardinality capture2;

        public Anonymous_531_16(Types capture, Cardinality capture2) {
            this.capture = capture;
            this.capture2 = capture2;
        }

        public Type AnnotationType => null;

        public Types Type => this.capture;

        public Cardinality Card() {
            return this.capture2;
        }

        public override string ToString() {
            return $"{{type: {this.capture}, card: {this.capture2}}}";
        }
    }
}
