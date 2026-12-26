// Mechanically translated from: org/apache/xmpbox/type/PDFAPropertyType.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
namespace DripSharp.PdfCarton.Xmp.Types;

[StructuredType("http://www.aiim.org/pdfa/ns/property#", "pdfaProperty")]
public class PDFAPropertyType : AbstractStructuredType {
    [PropertyType(XmpType.Text, Cardinality.Simple)]
    public const string NameKey = "name";

    [PropertyType(XmpType.Choice, Cardinality.Simple)]
    public const string ValuetypeKey = "valueType";

    [PropertyType(XmpType.Choice, Cardinality.Simple)]
    public const string CategoryKey = "category";

    [PropertyType(XmpType.Text, Cardinality.Simple)]
    public const string DescriptionKey = "description";

    public PDFAPropertyType(XMPMetadata metadata) : base(metadata) { }

    public virtual string Name {
        get {
            var tt = (TextType)GetProperty(NameKey);
            return tt == null ? (string)null : tt.StringValue;
        }
    }

    public virtual string ValueType {
        get {
            var tt = (ChoiceType)GetProperty(ValuetypeKey);
            return tt == null ? (string)null : tt.StringValue;
        }
    }

    public virtual string Description {
        get {
            var tt = (TextType)GetProperty(DescriptionKey);
            return tt == null ? (string)null : tt.StringValue;
        }
    }

    public virtual string Category {
        get {
            var tt = (ChoiceType)GetProperty(CategoryKey);
            return tt == null ? (string)null : tt.StringValue;
        }
    }
}
