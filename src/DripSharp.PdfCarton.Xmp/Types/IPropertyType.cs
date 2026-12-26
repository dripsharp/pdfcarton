// Mechanically translated from: org/apache/xmpbox/type/PropertyType.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;

namespace DripSharp.PdfCarton.Xmp.Types;

public interface IPropertyType {
    public Types Type { get; }

    public Cardinality Card();
}

[AttributeUsage(AttributeTargets.Field, AllowMultiple = false, Inherited = false)]
sealed class PropertyTypeAttribute : System.Attribute, IPropertyType {
    readonly string __type;
    readonly string __card;

    public PropertyTypeAttribute(string type, string card) {
        this.__type = type;
        this.__card = card;
    }

    public Types Type => Types.ValueOf(this.__type);

    public Cardinality Card() {
        return Cardinality.ValueOf(this.__card);
    }
}
