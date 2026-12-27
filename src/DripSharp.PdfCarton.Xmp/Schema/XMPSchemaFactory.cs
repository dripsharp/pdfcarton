// Mechanically translated from: org/apache/xmpbox/schema/XMPSchemaFactory.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using DripSharp.PdfCarton.Xmp.Types;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Xmp.Schema;

public class XMPSchemaFactory {
    readonly string @namespace = null;

    readonly Type schemaClass = null;

    readonly PropertiesDescription propDef = null;

    public XMPSchemaFactory(string @namespace, Type schemaClass, PropertiesDescription propDef) {
        this.@namespace = @namespace;
        this.schemaClass = schemaClass;
        this.propDef = propDef;
    }

    public virtual string Namespace => this.@namespace;

    public virtual IPropertyType GetPropertyType(string name) {
        return this.propDef.GetPropertyType(name);
    }

    public virtual XMPSchema CreateXMPSchema(XMPMetadata metadata, string prefix) {
        XMPSchema schema;
        Type[] argsClass;
        object[] schemaArgs;
        if (this.schemaClass == typeof(XMPSchema)) {
            argsClass = new Type[] { typeof(XMPMetadata), typeof(string), typeof(string) };
            schemaArgs = new object[] { metadata, this.@namespace, prefix };
        } else {
            if (prefix != null && "" != prefix) {
                argsClass = new Type[] { typeof(XMPMetadata), typeof(string) };
                schemaArgs = new object[] { metadata, prefix };
            } else {
                argsClass = new Type[] { typeof(XMPMetadata) };
                schemaArgs = new object[] { metadata };
            }
        }
        try {
            schema = JavaCompat.ConstructorInvoke<XMPSchema>(
                JavaCompat.ClassGetDeclaredConstructor(this.schemaClass, argsClass),
                schemaArgs
            );
            metadata.AddSchema(schema);
            return schema;
        } catch (Exception e) when (e is not TypeInitializationException) {
            throw new XmpSchemaException("Cannot instantiate specified object schema", e);
        }
    }

    public virtual PropertiesDescription PropertyDefinition => this.propDef;
}
