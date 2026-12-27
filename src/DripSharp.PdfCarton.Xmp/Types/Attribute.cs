// Mechanically translated from: org/apache/xmpbox/type/Attribute.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
namespace DripSharp.PdfCarton.Xmp.Types;

public class Attribute {
    string nsURI = null;

    string name = null;

    string value = null;

    public Attribute(string nsURI, string localName, string value) {
        this.nsURI = nsURI;
        this.name = localName;
        this.value = value;
    }

    public virtual string Name {
        get => this.name;
        set => this.name = value;
    }

    public virtual string Namespace => this.nsURI;

    public virtual void SetNsURI(string nsURI) {
        this.nsURI = nsURI;
    }

    public virtual string Value {
        get => this.value;
        set => this.value = value;
    }

    public override string ToString() {
        return $"[attr:{{{this.nsURI}}}{this.name}={this.value}]";
    }
}
