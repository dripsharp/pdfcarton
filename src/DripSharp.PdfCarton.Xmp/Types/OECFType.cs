// Mechanically translated from: org/apache/xmpbox/type/OECFType.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
namespace DripSharp.PdfCarton.Xmp.Types;

[StructuredType("http://ns.adobe.com/exif/1.0/", "exif")]
public class OECFType : AbstractStructuredType {
    [PropertyType(XmpType.Integer, Cardinality.Simple)]
    public const string ColumnsKey = "Columns";

    [PropertyType(XmpType.Text, Cardinality.Seq)]
    public const string NamesKey = "Names";

    [PropertyType(XmpType.Integer, Cardinality.Simple)]
    public const string RowsKey = "Rows";

    [PropertyType(XmpType.Real, Cardinality.Seq)]
    public const string ValuesKey = "Values";

    public OECFType(XMPMetadata metadata) : base(metadata) { }
}
