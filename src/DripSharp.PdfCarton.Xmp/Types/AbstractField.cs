// Mechanically translated from: org/apache/xmpbox/type/AbstractField.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Xmp.Types;

public abstract class AbstractField {
    readonly XMPMetadata metadata = null;

    string propertyName = null;

    readonly IDictionary<string, Attribute> attributes = null;

    public AbstractField(XMPMetadata metadata, string propertyName) {
        this.metadata = metadata;
        this.propertyName = propertyName;
        this.attributes = JavaCompat.NewJavaDictionary<string, Attribute>();
    }

    public string PropertyName {
        get => this.propertyName;
        set => this.propertyName = value;
    }

    public void SetAttribute(Attribute value) {
        this.attributes[value.Name] = value;
    }

    public bool ContainsAttribute(string qualifiedName) {
        return JavaCompat.MapContainsKey(this.attributes, qualifiedName);
    }

    public Attribute GetAttribute(string qualifiedName) {
        return JavaCompat.MapGet(this.attributes, qualifiedName);
    }

    public IList<Attribute> AllAttributes => new List<Attribute>(this.attributes.Values);

    public void RemoveAttribute(string qualifiedName) {
        JavaCompat.MapRemove(this.attributes, qualifiedName);
    }

    public XMPMetadata Metadata => this.metadata;

    public abstract string Namespace { get; }

    public abstract string Prefix { get; }
}
