// Mechanically translated from: org/apache/pdfbox/pdmodel/font/FontFormat.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Font;

public sealed class FontFormat {
    [JavaEnumName("TTF")]
    [JavaEnumOrdinal(0)]
    public static readonly FontFormat Ttf = new FontFormat();

    [JavaEnumName("OTF")]
    [JavaEnumOrdinal(1)]
    public static readonly FontFormat Otf = new FontFormat();

    [JavaEnumName("PFB")]
    [JavaEnumOrdinal(2)]
    public static readonly FontFormat Pfb = new FontFormat();

    FontFormat() { }

    public static FontFormat[] Values() => JavaCompat.EnumValues<FontFormat>();

    public static FontFormat ValueOf(string name) => JavaCompat.EnumValueOf<FontFormat>(name);

    public override string ToString() => JavaCompat.EnumName(this);
}
