// Mechanically translated from: org/apache/xmpbox/type/ColorantType.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
namespace DripSharp.PdfCarton.Xmp.Types;

[StructuredType("http://ns.adobe.com/xap/1.0/g/", "xmpG")]
public class ColorantType : AbstractStructuredType {
    [PropertyType(XmpType.Integer, Cardinality.Simple)]
    public const string AKey = "A";

    [PropertyType(XmpType.Integer, Cardinality.Simple)]
    public const string BKey = "B";

    [PropertyType(XmpType.Real, Cardinality.Simple)]
    public const string LKey = "L";

    [PropertyType(XmpType.Real, Cardinality.Simple)]
    public const string BlackKey = "black";

    [PropertyType(XmpType.Real, Cardinality.Simple)]
    public const string CyanKey = "cyan";

    [PropertyType(XmpType.Real, Cardinality.Simple)]
    public const string MagentaKey = "magenta";

    [PropertyType(XmpType.Real, Cardinality.Simple)]
    public const string YellowKey = "yellow";

    [PropertyType(XmpType.Integer, Cardinality.Simple)]
    public const string BlueKey = "blue";

    [PropertyType(XmpType.Integer, Cardinality.Simple)]
    public const string GreenKey = "green";

    [PropertyType(XmpType.Integer, Cardinality.Simple)]
    public const string RedKey = "red";

    [PropertyType(XmpType.Choice, Cardinality.Simple)]
    public const string ModeKey = "mode";

    [PropertyType(XmpType.Text, Cardinality.Simple)]
    public const string SwatchNameKey = "swatchName";

    [PropertyType(XmpType.Choice, Cardinality.Simple)]
    public const string TypeKey = "type";

    public ColorantType(XMPMetadata metadata) : base(metadata) { }
}
