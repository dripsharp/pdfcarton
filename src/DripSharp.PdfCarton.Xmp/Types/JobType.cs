// Mechanically translated from: org/apache/xmpbox/type/JobType.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
namespace DripSharp.PdfCarton.Xmp.Types;

[StructuredType("http://ns.adobe.com/xap/1.0/sType/Job#", "stJob")]
public class JobType : AbstractStructuredType {
    [PropertyType(XmpType.Text, Cardinality.Simple)]
    public const string IdKey = "id";

    [PropertyType(XmpType.Text, Cardinality.Simple)]
    public const string NameKey = "name";

    [PropertyType(XmpType.URL, Cardinality.Simple)]
    public const string UrlKey = "url";

    public JobType(XMPMetadata metadata) : this(metadata, (string)null) { }

    public JobType(XMPMetadata metadata, string fieldPrefix)
        : base(metadata, (string)null, fieldPrefix, (string)null) {
        AddNamespace(Namespace, Prefix);
    }

    public virtual string Id {
        get => GetPropertyValueAsString(IdKey);
        set => AddSimpleProperty(IdKey, value);
    }

    public virtual string Name {
        get => GetPropertyValueAsString(NameKey);
        set => AddSimpleProperty(NameKey, value);
    }

    public virtual string Url {
        get => GetPropertyValueAsString(UrlKey);
        set => AddSimpleProperty(UrlKey, value);
    }
}
