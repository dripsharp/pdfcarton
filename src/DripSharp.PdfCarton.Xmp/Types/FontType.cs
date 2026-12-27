// Mechanically translated from: org/apache/xmpbox/type/FontType.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
namespace DripSharp.PdfCarton.Xmp.Types;

[StructuredType("http://ns.adobe.com/xap/1.0/sType/Font#", "stFnt")]
public class FontType : AbstractStructuredType {
    [PropertyType(XmpType.Text, Cardinality.Seq)]
    public const string ChildFontFilesKey = "childFontFiles";

    [PropertyType(XmpType.Boolean, Cardinality.Simple)]
    public const string CompositeKey = "composite";

    [PropertyType(XmpType.Text, Cardinality.Simple)]
    public const string FontFaceKey = "fontFace";

    [PropertyType(XmpType.Text, Cardinality.Simple)]
    public const string FontFamilyKey = "fontFamily";

    [PropertyType(XmpType.Text, Cardinality.Simple)]
    public const string FontFileNameKey = "fontFileName";

    [PropertyType(XmpType.Text, Cardinality.Simple)]
    public const string FontNameKey = "fontName";

    [PropertyType(XmpType.Choice, Cardinality.Simple)]
    public const string FontTypeKey = "fontType";

    [PropertyType(XmpType.Text, Cardinality.Simple)]
    public const string VersionStringKey = "versionString";

    public FontType(XMPMetadata metadata) : base(metadata) { }
}
