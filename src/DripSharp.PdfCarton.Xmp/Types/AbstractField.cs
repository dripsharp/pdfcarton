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

    IDictionary<string, Attribute> attributes = null;

    // The attributes of an element that was read for many fields, or null. They are never handed out:
    // `attributes` has this field's own copies of those that were asked for, and null for those that
    // were removed. It has all of them once this is null. The lock lets threads read the same field.
    volatile IDictionary<string, Attribute> sharedAttributes = null;

    public AbstractField(XMPMetadata metadata, string propertyName) {
        this.metadata = metadata;
        this.propertyName = propertyName;
        this.attributes = JavaCompat.NewJavaDictionary<string, Attribute>();
    }

    public string PropertyName {
        get => this.propertyName;
        set => this.propertyName = value;
    }

    /// <summary>
    /// Gives a field that has no attributes yet those of an element, without a copy for each field.
    /// Nothing may change <paramref name="shared"/> afterwards.
    /// </summary>
    internal void ShareAttributes(IDictionary<string, Attribute> shared) {
        this.sharedAttributes = shared;
    }

    IDictionary<string, Attribute> OwnAttributes() {
        var shared = this.sharedAttributes;
        if (shared != null) {
            lock (shared) {
                if (this.sharedAttributes != null) {
                    var own = JavaCompat.NewJavaDictionary<string, Attribute>(shared.Count);
                    foreach (var entry in shared) {
                        if (!this.attributes.TryGetValue(entry.Key, out var attribute)) {
                            own[entry.Key] = Copy(entry.Value);
                        } else if (attribute != null) {
                            own[entry.Key] = attribute;
                        }
                    }
                    this.attributes = own;
                    this.sharedAttributes = null;
                }
            }
        }
        return this.attributes;
    }

    Attribute GetSharedAttribute(IDictionary<string, Attribute> shared, string name) {
        if (!this.attributes.TryGetValue(name, out var own)
            && shared.TryGetValue(name, out var attribute)
        ) {
            own = Copy(attribute);
            this.attributes[name] = own;
        }
        return own;
    }

    static Attribute Copy(Attribute attribute) =>
        new Attribute(attribute.Namespace, attribute.Name, attribute.Value);

    public void SetAttribute(Attribute value) {
        OwnAttributes()[value.Name] = value;
    }

    public bool ContainsAttribute(string qualifiedName) {
        return GetAttribute(qualifiedName) != null;
    }

    public Attribute GetAttribute(string qualifiedName) {
        var shared = this.sharedAttributes;
        if (shared != null) {
            lock (shared) {
                if (this.sharedAttributes != null) {
                    return GetSharedAttribute(shared, qualifiedName);
                }
            }
        }
        return JavaCompat.MapGet(this.attributes, qualifiedName);
    }

    public IList<Attribute> AllAttributes => new List<Attribute>(OwnAttributes().Values);

    public void RemoveAttribute(string qualifiedName) {
        var shared = this.sharedAttributes;
        if (shared != null) {
            lock (shared) {
                if (this.sharedAttributes != null) {
                    if (shared.ContainsKey(qualifiedName)) {
                        this.attributes[qualifiedName] = null;
                    }
                    return;
                }
            }
        }
        JavaCompat.MapRemove(this.attributes, qualifiedName);
    }

    public XMPMetadata Metadata => this.metadata;

    public abstract string Namespace { get; }

    public abstract string Prefix { get; }
}
