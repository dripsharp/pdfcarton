// Mechanically translated from: org/apache/xmpbox/type/PDFASchemaType.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
namespace DripSharp.PdfCarton.Xmp.Types;

[StructuredType("http://www.aiim.org/pdfa/ns/schema#", "pdfaSchema")]
public class PDFASchemaType : AbstractStructuredType {
    [PropertyType("Text", "Simple")]
    public const string SchemaKey = "schema";

    [PropertyType("URI", "Simple")]
    public const string NamespaceUriKey = "namespaceURI";

    [PropertyType("Text", "Simple")]
    public const string PrefixKey = "prefix";

    [PropertyType("PDFAProperty", "Seq")]
    public const string PropertyKey = "property";

    [PropertyType("PDFAType", "Seq")]
    public const string ValueTypeKey = "valueType";

    public PDFASchemaType(XMPMetadata metadata) : base(metadata) { }

    public virtual string NamespaceURI {
        get {
            var tt = (URIType)GetProperty(NamespaceUriKey);
            return tt == null ? (string)null : tt.StringValue;
        }
    }

    public virtual string PrefixValue {
        get {
            var tt = (TextType)GetProperty(PrefixKey);
            return tt == null ? (string)null : tt.StringValue;
        }
    }

    public virtual ArrayProperty Property => GetArrayProperty(PropertyKey);

    public virtual ArrayProperty ValueType => GetArrayProperty(ValueTypeKey);
}
