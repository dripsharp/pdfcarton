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
    [PropertyType("Integer", "Simple")]
    public const string AKey = "A";

    [PropertyType("Integer", "Simple")]
    public const string BKey = "B";

    [PropertyType("Real", "Simple")]
    public const string LKey = "L";

    [PropertyType("Real", "Simple")]
    public const string BlackKey = "black";

    [PropertyType("Real", "Simple")]
    public const string CyanKey = "cyan";

    [PropertyType("Real", "Simple")]
    public const string MagentaKey = "magenta";

    [PropertyType("Real", "Simple")]
    public const string YellowKey = "yellow";

    [PropertyType("Integer", "Simple")]
    public const string BlueKey = "blue";

    [PropertyType("Integer", "Simple")]
    public const string GreenKey = "green";

    [PropertyType("Integer", "Simple")]
    public const string RedKey = "red";

    [PropertyType("Choice", "Simple")]
    public const string ModeKey = "mode";

    [PropertyType("Text", "Simple")]
    public const string SwatchNameKey = "swatchName";

    [PropertyType("Choice", "Simple")]
    public const string TypeKey = "type";

    public ColorantType(XMPMetadata metadata) : base(metadata) { }
}
