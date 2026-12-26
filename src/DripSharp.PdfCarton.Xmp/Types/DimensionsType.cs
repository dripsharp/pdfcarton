// Mechanically translated from: org/apache/xmpbox/type/DimensionsType.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Xmp.Types;

[StructuredType("http://ns.adobe.com/xap/1.0/sType/Dimensions#", "stDim")]
public class DimensionsType : AbstractStructuredType {
    [PropertyType(XmpType.Real, Cardinality.Simple)]
    public const string HKey = "h";

    [PropertyType(XmpType.Real, Cardinality.Simple)]
    public const string WKey = "w";

    [PropertyType(XmpType.Text, Cardinality.Simple)]
    public const string UnitKey = "unit";

    public DimensionsType(XMPMetadata metadata) : base(metadata) { }

    public virtual float? H {
        get {
            var prop = GetProperty(HKey);
            if (prop is RealType) {
                return ((RealType)prop).Value;
            }
            return null;
        }
    }

    public virtual float? W {
        get {
            var prop = GetProperty(WKey);
            if (prop is RealType) {
                return ((RealType)prop).Value;
            }
            return null;
        }
    }

    public virtual string Unit => GetPropertyValueAsString(UnitKey);

    public override string ToString() {
        return $"DimensionsType{{{JavaCompat.StringValueOf(W)} x {JavaCompat.StringValueOf(H)} {Unit ?? "null"}}}";
    }
}
