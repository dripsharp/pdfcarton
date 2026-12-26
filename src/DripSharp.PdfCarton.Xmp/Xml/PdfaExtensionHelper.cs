// Mechanically translated from: org/apache/xmpbox/xml/PdfaExtensionHelper.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Xml;
using DripSharp.PdfCarton.Xmp.Schema;
using DripSharp.PdfCarton.Xmp.Types;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Xmp.Xml;

public sealed class PdfaExtensionHelper {
    public const string ClosedChoice = "closed Choice of ";

    public const string ClosedChoiceU = "Closed Choice of ";

    public const string OpenChoice = "open Choice of ";

    public const string OpenChoiceU = "Open Choice of ";

    PdfaExtensionHelper() { }

    public static void ValidateNaming(XMPMetadata meta, XmlElement description) {
        var nnm = description.Attributes;
        for (int i = 0; i < nnm.Count; i++) {
            var attr = JavaCompat.XmlAttributeItem(nnm, i);
            CheckNamespaceDeclaration(attr, typeof(PDFAExtensionSchema));
            CheckNamespaceDeclaration(attr, typeof(PDFAFieldType));
            CheckNamespaceDeclaration(attr, typeof(PDFAPropertyType));
            CheckNamespaceDeclaration(attr, typeof(PDFASchemaType));
            CheckNamespaceDeclaration(attr, typeof(PDFATypeType));
        }
    }

    static void CheckNamespaceDeclaration(XmlAttribute attr, Type clz) {
        if (JavaCompat.XmlNodePrefix(attr) == null) {
            return;
        }
        var prefix = attr.LocalName;
        var @namespace = attr.Value;
        var cprefix = JavaCompat
            .ClassGetAnnotation<StructuredType>(clz, typeof(StructuredType))
            .PreferredPrefix;
        var cnamespace =
            JavaCompat.ClassGetAnnotation<StructuredType>(clz, typeof(StructuredType)).@Namespace();
        if (cprefix == prefix && cnamespace != @namespace) {
            throw new XmpParsingException(
                XmpErrorType.InvalidPdfaSchema,
                $"Invalid PDF/A namespace definition, prefix: {prefix}, namespace: {@namespace}"
            );
        }
        if (cnamespace == @namespace && cprefix != prefix) {
            throw new XmpParsingException(
                XmpErrorType.InvalidPdfaSchema,
                $"Invalid PDF/A namespace definition, prefix: {prefix}, namespace: {@namespace}"
            );
        }
    }

    public static void PopulateSchemaMapping(XMPMetadata meta) {
        PopulateSchemaMapping(meta, true);
    }

    public static void PopulateSchemaMapping(XMPMetadata meta, bool strictParsing) {
        var schems = meta.AllSchemas;
        var tm = meta.TypeMapping;
        var stPdfaExt = JavaCompat.ClassGetAnnotation<StructuredType>(
            typeof(PDFAExtensionSchema),
            typeof(StructuredType)
        );
        foreach (var xmpSchema in schems) {
            if (xmpSchema.Namespace == stPdfaExt.@Namespace()) {
                if (xmpSchema.Prefix != stPdfaExt.PreferredPrefix) {
                    throw new XmpParsingException(
                        XmpErrorType.InvalidPrefix,
                        $"Found invalid prefix for PDF/A extension, found '{xmpSchema.Prefix}', should be '{stPdfaExt.PreferredPrefix}'"
                    );
                }
                var pes = (PDFAExtensionSchema)xmpSchema;
                var sp = pes.SchemasProperty;
                foreach (var af in sp.AllProperties) {
                    if (af is PDFASchemaType) {
                        PopulatePDFASchemaType(meta, (PDFASchemaType)af, tm, strictParsing);
                    }
                }
            }
        }
    }

    static void PopulatePDFASchemaType(
        XMPMetadata meta,
        PDFASchemaType st,
        TypeMapping tm,
        bool strictParsing
    ) {
        var namespaceUri = st.NamespaceURI;
        RequireNonNull(namespaceUri, () => "Missing pdfaSchema:namespaceURI in type definition");
        namespaceUri = JavaCompat.StringTrim(namespaceUri);
        var prefix = st.PrefixValue;
        var properties = st.Property;
        var valueTypes = st.ValueType;
        var xsf = tm.GetSchemaFactory(namespaceUri);
        if (xsf == null) {
            tm.AddNewNameSpace(namespaceUri, prefix);
            xsf = tm.GetSchemaFactory(namespaceUri);
        }
        if (valueTypes != null) {
            foreach (var af2 in valueTypes.AllProperties) {
                if (af2 is PDFATypeType) {
                    PopulatePDFAType(meta, (PDFATypeType)af2, tm);
                }
            }
        }
        if (properties == null && !strictParsing) {
            return;
        }
        RequireNonNull(properties, () => "Missing pdfaSchema:property in type definition");
        foreach (var af2 in properties.AllProperties) {
            if (af2 is PDFAPropertyType) {
                PopulatePDFAPropertyType((PDFAPropertyType)af2, tm, xsf);
            }
        }
    }

    static void PopulatePDFAPropertyType(
        PDFAPropertyType property,
        TypeMapping tm,
        XMPSchemaFactory xsf
    ) {
        var pname = property.Name;
        var ptype = property.ValueType;
        RequireNonNull(
            pname,
            () => JavaCompat.JavaStringFormat(
                "Missing field '%s' in property definition",
                PDFAPropertyType.NameKey
            )
        );
        RequireNonNull(
            ptype,
            () => JavaCompat.JavaStringFormat(
                "Missing field '%s' in property definition",
                PDFAPropertyType.ValuetypeKey
            )
        );
        RequireNonNull(
            property.Description,
            () => JavaCompat.JavaStringFormat(
                "Missing field '%s' in property definition",
                PDFAPropertyType.DescriptionKey
            )
        );
        RequireNonNull(
            property.Category,
            () => JavaCompat.JavaStringFormat(
                "Missing field '%s' in property definition",
                PDFAPropertyType.CategoryKey
            )
        );
        var pt = TransformValueType(tm, ptype);
        if (pt == null) {
            throw new XmpParsingException(
                XmpErrorType.NoValueType,
                $"Unknown property value type : {ptype}"
            );
        }
        if (pt.Type == null) {
            throw new XmpParsingException(XmpErrorType.NoValueType, $"Type not defined : {ptype}");
        } else {
            if (pt.Type.IsSimple || pt.Type.IsStructured || pt.Type == Types.Types.DefinedType) {
                xsf.PropertyDefinition.AddNewProperty(pname, pt);
            } else {
                throw new XmpParsingException(
                    XmpErrorType.NoValueType,
                    $"Type not defined : {ptype}"
                );
            }
        }
    }

    static void PopulatePDFAType(XMPMetadata meta, PDFATypeType type, TypeMapping tm) {
        var ttype = type.Type;
        var tns = type.NamespaceURI;
        var tprefix = type.PrefixValue;
        RequireNonNull(
            ttype,
            () => JavaCompat.JavaStringFormat(
                "Missing field '%s' in type definition",
                PDFATypeType.TypeKey
            )
        );
        RequireNonNull(
            tns,
            () => JavaCompat.JavaStringFormat(
                "Missing field '%s' in type definition",
                PDFATypeType.NsUriKey
            )
        );
        RequireNonNull(
            tprefix,
            () => JavaCompat.JavaStringFormat(
                "Missing field '%s' in type definition",
                PDFATypeType.PrefixKey
            )
        );
        RequireNonNull(
            type.Description,
            () => JavaCompat.JavaStringFormat(
                "Missing field '%s' in type definition",
                PDFATypeType.DescriptionKey
            )
        );
        var structuredType = new DefinedStructuredType(meta, tns, tprefix, (string)null);
        var fields = type.Fields;
        if (fields != null) {
            var definedFields = fields.AllProperties;
            foreach (var af3 in definedFields) {
                if (af3 is PDFAFieldType) {
                    PopulatePDFAFieldType((PDFAFieldType)af3, structuredType);
                }
            }
        }
        var pm = new PropertiesDescription();
        JavaCompat.ForEach(structuredType.DefinedProperties, pm.AddNewProperty);
        tm.AddToDefinedStructuredTypes(ttype, tns, pm);
    }

    static void PopulatePDFAFieldType(PDFAFieldType field, DefinedStructuredType structuredType) {
        var fName = field.Name;
        var fValueType = field.ValueType;
        RequireNonNull(
            fName,
            () => JavaCompat.JavaStringFormat(
                "Missing field '%s' in field definition",
                PDFAFieldType.NameKey
            )
        );
        RequireNonNull(
            field.Description,
            () => JavaCompat.JavaStringFormat(
                "Missing field '%s' in field definition",
                PDFAFieldType.DescriptionKey
            )
        );
        RequireNonNull(
            fValueType,
            () => JavaCompat.JavaStringFormat(
                "Missing field '%s' in field definition",
                PDFAFieldType.ValuetypeKey
            )
        );
        try {
            var fValue = Types.Types.ValueOf(fValueType);
            structuredType.AddProperty(
                fName,
                TypeMapping.CreatePropertyType(fValue, Cardinality.Simple)
            );
        } catch (ArgumentException e) {
            throw new XmpParsingException(
                XmpErrorType.NoValueType,
                $"Type not defined : {fValueType}",
                e
            );
        }
    }

    static PropertyType TransformValueType(TypeMapping tm, string valueType) {
        if ("Lang Alt" == valueType) {
            return TypeMapping.CreatePropertyType(Types.Types.LangAlt, Cardinality.Simple);
        }
        if (valueType.StartsWith(ClosedChoice, StringComparison.Ordinal)
            || valueType.StartsWith(ClosedChoiceU, StringComparison.Ordinal)
        ) {
            valueType = valueType.Substring(ClosedChoice.Length);
        } else {
            if (valueType.StartsWith(OpenChoice, StringComparison.Ordinal)
                || valueType.StartsWith(OpenChoiceU, StringComparison.Ordinal)
            ) {
                valueType = valueType.Substring(OpenChoice.Length);
            }
        }
        var pos = JavaCompat.StringIndexOf(valueType, (int)' ');
        var card = Cardinality.Simple;
        if (pos > 0) {
            var scard = valueType.Substring(0, pos).ToLowerInvariant();
            switch (scard) {
                case var __case_300_22_0 when object.Equals(__case_300_22_0, "seq"):
                    card = Cardinality.Seq;
                    break;
                case var __case_303_22_0 when object.Equals(__case_303_22_0, "bag"):
                    card = Cardinality.Bag;
                    break;
                case var __case_306_22_0 when object.Equals(__case_306_22_0, "alt"):
                    card = Cardinality.Alt;
                    break;
                default:
                    return null;
            }
        }
        var vt = valueType.Substring(pos + 1);
        Types.Types type = null;
        try {
            type = pos < 0 ? Types.Types.ValueOf(valueType) : Types.Types.ValueOf(vt);
        } catch (ArgumentException) {
            if (tm.IsDefinedType(vt)) {
                type = Types.Types.DefinedType;
            }
        }
        return TypeMapping.CreatePropertyType(type, card);
    }

    static void RequireNonNull(object value, Func<string> message) {
        if (value == null) {
            throw new XmpParsingException(XmpErrorType.RequiredProperty, message());
        }
    }
}
