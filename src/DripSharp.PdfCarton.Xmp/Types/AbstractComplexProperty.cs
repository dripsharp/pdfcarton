// Mechanically translated from: org/apache/xmpbox/type/AbstractComplexProperty.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Xmp.Types;

public abstract class AbstractComplexProperty : AbstractField {
    readonly ComplexPropertyContainer container = null;

    readonly IDictionary<string, string> namespaceToPrefix = null;

    public AbstractComplexProperty(XMPMetadata metadata, string propertyName)
        : base(metadata, propertyName) {
        this.container = new ComplexPropertyContainer();
        this.namespaceToPrefix = JavaCompat.NewJavaDictionary<string, string>();
    }

    public virtual void AddNamespace(string @namespace, string prefix) {
        this.namespaceToPrefix[@namespace] = prefix;
    }

    public virtual string GetNamespacePrefix(string @namespace) {
        return JavaCompat.MapGet(this.namespaceToPrefix, @namespace);
    }

    public virtual IDictionary<string, string> AllNamespacesWithPrefix => this.namespaceToPrefix;

    public void AddProperty(AbstractField obj) {
        if (this is not ArrayProperty) {
            this.container.RemovePropertiesByName(obj.PropertyName);
        }
        this.container.AddProperty(obj);
    }

    public void RemoveProperty(AbstractField property) {
        this.container.RemoveProperty(property);
    }

    public ComplexPropertyContainer Container => this.container;

    public IList<AbstractField> AllProperties => this.container.AllProperties;

    public AbstractField GetProperty(string fieldName) {
        var list = this.container.GetPropertiesByLocalName(fieldName);
        if (list == null) {
            return null;
        }
        return list[0];
    }

    public ArrayProperty GetArrayProperty(string fieldName) {
        var list = this.container.GetPropertiesByLocalName(fieldName);
        if (list == null) {
            return null;
        }
        return (ArrayProperty)list[0];
    }

    protected internal AbstractField GetFirstEquivalentProperty(string localName, Type type) {
        return this.container.GetFirstEquivalentProperty(localName, type);
    }
}
