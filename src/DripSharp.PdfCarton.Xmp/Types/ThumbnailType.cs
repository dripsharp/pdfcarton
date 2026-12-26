// Mechanically translated from: org/apache/xmpbox/type/ThumbnailType.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
namespace DripSharp.PdfCarton.Xmp.Types;

[StructuredType("http://ns.adobe.com/xap/1.0/g/img/", "xmpGImg")]
public class ThumbnailType : AbstractStructuredType {
    [PropertyType(XmpType.Choice, Cardinality.Simple)]
    public const string FormatKey = "format";

    [PropertyType(XmpType.Integer, Cardinality.Simple)]
    public const string HeightKey = "height";

    [PropertyType(XmpType.Integer, Cardinality.Simple)]
    public const string WidthKey = "width";

    [PropertyType(XmpType.Text, Cardinality.Simple)]
    public const string ImageKey = "image";

    public ThumbnailType(XMPMetadata metadata) : base(metadata) {
        SetAttribute(new Attribute(XmpConstants.RdfNamespace, "parseType", "Resource"));
    }

    public virtual int? Height {
        get {
            var absProp = GetFirstEquivalentProperty(HeightKey, typeof(IntegerType));
            if (absProp != null) {
                return ((IntegerType)absProp).Value;
            }
            return null;
        }
        set => AddSimpleProperty(HeightKey, value);
    }

    public virtual int? Width {
        get {
            var absProp = GetFirstEquivalentProperty(WidthKey, typeof(IntegerType));
            if (absProp != null) {
                return ((IntegerType)absProp).Value;
            }
            return null;
        }
        set => AddSimpleProperty(WidthKey, value);
    }

    public virtual string Image {
        get {
            var absProp = GetFirstEquivalentProperty(ImageKey, typeof(TextType));
            if (absProp != null) {
                return ((TextType)absProp).StringValue;
            }
            return null;
        }
        set => AddSimpleProperty(ImageKey, value);
    }

    public virtual string Format {
        get {
            var absProp = GetFirstEquivalentProperty(FormatKey, typeof(ChoiceType));
            if (absProp != null) {
                return ((TextType)absProp).StringValue;
            }
            return null;
        }
        set => AddSimpleProperty(FormatKey, value);
    }
}
