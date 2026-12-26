// Mechanically translated from: org/apache/xmpbox/schema/AdobePDFSchema.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Xmp.Types;

namespace DripSharp.PdfCarton.Xmp.Schema;

[StructuredType("http://ns.adobe.com/pdf/1.3/", "pdf")]
public class AdobePDFSchema : XMPSchema {
    [PropertyType(XmpType.Text, Cardinality.Simple)]
    public const string KeywordsKey = "Keywords";

    [PropertyType(XmpType.Text, Cardinality.Simple)]
    public const string PdfVersionKey = "PDFVersion";

    [PropertyType(XmpType.Text, Cardinality.Simple)]
    public const string ProducerKey = "Producer";

    public AdobePDFSchema(XMPMetadata metadata) : base(metadata) { }

    public AdobePDFSchema(XMPMetadata metadata, string ownPrefix) : base(metadata, ownPrefix) { }

    public virtual TextType KeywordsProperty {
        get {
            var tmp = GetProperty(KeywordsKey);
            if (tmp is TextType) {
                return (TextType)tmp;
            }
            return null;
        }
        set => AddProperty(value);
    }

    public virtual string Keywords {
        get {
            var tmp = GetProperty(KeywordsKey);
            if (tmp is TextType) {
                return ((TextType)tmp).StringValue;
            }
            return null;
        }
        set {
            var keywords = CreateTextType(KeywordsKey, value);
            AddProperty(keywords);
        }
    }

    public virtual TextType PDFVersionProperty {
        get {
            var tmp = GetProperty(PdfVersionKey);
            if (tmp is TextType) {
                return (TextType)tmp;
            }
            return null;
        }
        set => AddProperty(value);
    }

    public virtual string PDFVersion {
        get {
            var tmp = GetProperty(PdfVersionKey);
            if (tmp is TextType) {
                return ((TextType)tmp).StringValue;
            }
            return null;
        }
        set {
            var version = CreateTextType(PdfVersionKey, value);
            AddProperty(version);
        }
    }

    public virtual TextType ProducerProperty {
        get {
            var tmp = GetProperty(ProducerKey);
            if (tmp is TextType) {
                return (TextType)tmp;
            }
            return null;
        }
        set => AddProperty(value);
    }

    public virtual string Producer {
        get {
            var tmp = GetProperty(ProducerKey);
            if (tmp is TextType) {
                return ((TextType)tmp).StringValue;
            }
            return null;
        }
        set {
            var producer = CreateTextType(ProducerKey, value);
            AddProperty(producer);
        }
    }
}
