// Mechanically translated from: org/apache/xmpbox/type/LayerType.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
namespace DripSharp.PdfCarton.Xmp.Types;

[StructuredType("http://ns.adobe.com/photoshop/1.0/", "photoshop")]
public class LayerType : AbstractStructuredType {
    [PropertyType(XmpType.Text, Cardinality.Simple)]
    public const string LayerNameKey = "LayerName";

    [PropertyType(XmpType.Text, Cardinality.Simple)]
    public const string LayerTextKey = "LayerText";

    public LayerType(XMPMetadata metadata) : base(metadata) {
        SetAttribute(new Attribute(XmpConstants.RdfNamespace, "parseType", "Resource"));
    }

    public virtual string LayerName {
        get {
            var absProp = GetFirstEquivalentProperty(LayerNameKey, typeof(TextType));
            if (absProp != null) {
                return ((TextType)absProp).StringValue;
            }
            return null;
        }
        set => AddProperty(CreateTextType(LayerNameKey, value));
    }

    public virtual string LayerText {
        get {
            var absProp = GetFirstEquivalentProperty(LayerTextKey, typeof(TextType));
            if (absProp != null) {
                return ((TextType)absProp).StringValue;
            }
            return null;
        }
        set => AddProperty(CreateTextType(LayerTextKey, value));
    }
}
