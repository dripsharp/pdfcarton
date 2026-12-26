// Mechanically translated from: org/apache/xmpbox/schema/XMPageTextSchema.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Xmp.Types;

namespace DripSharp.PdfCarton.Xmp.Schema;

[StructuredType("http://ns.adobe.com/xap/1.0/t/pg/", "xmpTPg")]
public class XMPageTextSchema : XMPSchema {
    [PropertyType(XmpType.Dimensions, Cardinality.Simple)]
    public const string MaxPageSizeKey = "MaxPageSize";

    [PropertyType(XmpType.Integer, Cardinality.Simple)]
    public const string NPagesKey = "NPages";

    [PropertyType(XmpType.Text, Cardinality.Seq)]
    public const string PlatenamesKey = "PlateNames";

    [PropertyType(XmpType.Colorant, Cardinality.Seq)]
    public const string ColorantsKey = "Colorants";

    [PropertyType(XmpType.Font, Cardinality.Bag)]
    public const string FontsKey = "Fonts";

    public XMPageTextSchema(XMPMetadata metadata) : base(metadata) { }

    public XMPageTextSchema(XMPMetadata metadata, string prefix) : base(metadata, prefix) { }
}
