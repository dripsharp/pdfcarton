// Mechanically translated from: org/apache/xmpbox/schema/PDFAExtensionSchema.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Xmp.Types;

namespace DripSharp.PdfCarton.Xmp.Schema;

[StructuredType("http://www.aiim.org/pdfa/ns/extension/", "pdfaExtension")]
public class PDFAExtensionSchema : XMPSchema {
    [PropertyType(XmpType.PDFASchema, Cardinality.Bag)]
    public const string SchemasKey = "schemas";

    public PDFAExtensionSchema(XMPMetadata metadata) : base(metadata) { }

    public PDFAExtensionSchema(XMPMetadata metadata, string prefix) : base(metadata, prefix) { }

    public virtual ArrayProperty SchemasProperty =>
        GetPropertyAs<ArrayProperty>(SchemasKey, typeof(ArrayProperty));
}
