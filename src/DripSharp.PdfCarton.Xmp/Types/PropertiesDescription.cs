// Mechanically translated from: org/apache/xmpbox/type/PropertiesDescription.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Xmp.Types;

public class PropertiesDescription {
    readonly IDictionary<string, IPropertyType> types = null;

    public PropertiesDescription() {
        this.types = JavaCompat.NewJavaDictionary<string, IPropertyType>();
    }

    public virtual IList<string> PropertiesName => PropertiesNames;

    public virtual IList<string> PropertiesNames =>
        new List<string>(JavaCompat.MapKeySet(this.types));

    public virtual void AddNewProperty(string name, IPropertyType type) {
        this.types[name] = type;
    }

    public virtual IPropertyType GetPropertyType(string name) {
        return JavaCompat.MapGet(this.types, name);
    }

    public override string ToString() {
        return $"PropertiesDescription{{types={JavaCompat.StringValueOf(this.types)}}}";
    }
}
