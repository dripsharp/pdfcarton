// Mechanically translated from: org/apache/xmpbox/type/DefinedStructuredType.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Xmp.Types;

public class DefinedStructuredType : AbstractStructuredType {
    IDictionary<string, IPropertyType> definedProperties;

    public DefinedStructuredType(
        XMPMetadata metadata,
        string namespaceURI,
        string fieldPrefix,
        string propertyName
    )
        : base(metadata, namespaceURI, fieldPrefix, propertyName) {
        this.definedProperties = null;

        this.definedProperties = JavaCompat.NewJavaDictionary<string, IPropertyType>();
    }

    public DefinedStructuredType(XMPMetadata metadata) : base(metadata) {
        this.definedProperties = null;

        this.definedProperties = JavaCompat.NewJavaDictionary<string, IPropertyType>();
    }

    public virtual void AddProperty(string name, IPropertyType type) {
        this.definedProperties[name] = type;
    }

    public virtual IDictionary<string, IPropertyType> DefinedProperties => this.definedProperties;
}
