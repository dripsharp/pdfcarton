// Mechanically translated from: org/apache/xmpbox/type/PDFATypeType.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
namespace DripSharp.PdfCarton.Xmp.Types;

[StructuredType("http://www.aiim.org/pdfa/ns/type#", "pdfaType")]
public class PDFATypeType : AbstractStructuredType {
    [PropertyType(XmpType.Text, Cardinality.Simple)]
    public const string TypeKey = "type";

    [PropertyType(XmpType.URI, Cardinality.Simple)]
    public const string NsUriKey = "namespaceURI";

    [PropertyType(XmpType.Text, Cardinality.Simple)]
    public const string PrefixKey = "prefix";

    [PropertyType(XmpType.Text, Cardinality.Simple)]
    public const string DescriptionKey = "description";

    [PropertyType(XmpType.PDFAField, Cardinality.Seq)]
    public const string FieldKey = "field";

    public PDFATypeType(XMPMetadata metadata) : base(metadata) { }

    public virtual string NamespaceURI {
        get {
            var tt = (URIType)GetProperty(NsUriKey);
            return tt == null ? (string)null : tt.StringValue;
        }
    }

    public virtual string Type {
        get {
            var tt = (TextType)GetProperty(TypeKey);
            return tt == null ? (string)null : tt.StringValue;
        }
    }

    public virtual string PrefixValue {
        get {
            var tt = (TextType)GetProperty(PrefixKey);
            return tt == null ? (string)null : tt.StringValue;
        }
    }

    public virtual string Description {
        get {
            var tt = (TextType)GetProperty(DescriptionKey);
            return tt == null ? (string)null : tt.StringValue;
        }
    }

    public virtual ArrayProperty Fields => GetArrayProperty(FieldKey);
}
