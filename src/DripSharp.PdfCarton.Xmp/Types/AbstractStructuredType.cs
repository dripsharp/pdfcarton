// Mechanically translated from: org/apache/xmpbox/type/AbstractStructuredType.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Xmp.Types;

public abstract class AbstractStructuredType : AbstractComplexProperty {
    protected internal const string StructureArrayName = "li";

    string @namespace = null;

    string preferedPrefix = null;

    string prefix = null;

    public AbstractStructuredType(XMPMetadata metadata)
        : this(metadata, (string)null, (string)null, (string)null) { }

    public AbstractStructuredType(XMPMetadata metadata, string namespaceURI)
        : this(metadata, namespaceURI, (string)null, (string)null) {
        var st = JavaCompat.ClassGetAnnotation<IStructuredType>(
            ((object)this).GetType(),
            typeof(IStructuredType)
        );
        if (st != null) {
            this.@namespace = st.@Namespace();
            this.preferedPrefix = st.PreferredPrefix;
        } else {
            throw new ArgumentException(" StructuredType annotation cannot be null");
        }
        this.prefix = this.preferedPrefix;
    }

    public AbstractStructuredType(
        XMPMetadata metadata,
        string namespaceURI,
        string fieldPrefix,
        string propertyName
    )
        : base(metadata, propertyName) {
        var st = JavaCompat.ClassGetAnnotation<IStructuredType>(
            ((object)this).GetType(),
            typeof(IStructuredType)
        );
        if (st != null) {
            this.@namespace = st.@Namespace();
            this.preferedPrefix = st.PreferredPrefix;
        } else {
            if (namespaceURI == null) {
                throw new ArgumentException(
                    "Both StructuredType annotation and namespace parameter cannot be null"
                );
            }
            this.@namespace = namespaceURI;
            this.preferedPrefix = fieldPrefix;
        }
        this.prefix = fieldPrefix == null ? this.preferedPrefix : fieldPrefix;
    }

    public override string Namespace => this.@namespace;

    public void SetNamespace(string ns) {
        this.@namespace = ns;
    }

    public override string Prefix => this.prefix;

    public void SetPrefix(string pf) {
        this.prefix = pf;
    }

    public string PreferedPrefix => this.preferedPrefix;

    protected internal virtual void AddSimpleProperty(string propertyName, object value) {
        var tm = Metadata.TypeMapping;
        var asp = tm.InstanciateSimpleField(
            ((object)this).GetType(),
            (string)null,
            Prefix,
            propertyName,
            value
        );
        AddProperty(asp);
    }

    protected internal virtual string GetPropertyValueAsString(string fieldName) {
        var absProp = GetProperty(fieldName);
        if (absProp is AbstractSimpleProperty) {
            return ((AbstractSimpleProperty)absProp).StringValue;
        }
        return null;
    }

    protected internal virtual DateTimeOffset? GetDatePropertyAsCalendar(string fieldName) {
        var absProp = (DateType)GetFirstEquivalentProperty(fieldName, typeof(DateType));
        if (absProp != null) {
            return absProp.Value;
        } else {
            return null;
        }
    }

    public virtual TextType CreateTextType(string propertyName, string value) {
        return Metadata.TypeMapping.CreateText(Namespace, Prefix, propertyName, value);
    }

    public virtual ArrayProperty CreateArrayProperty(string propertyName, Cardinality type) {
        return Metadata.TypeMapping.CreateArrayProperty(Namespace, Prefix, propertyName, type);
    }
}
