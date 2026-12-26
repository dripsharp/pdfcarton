// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/pagenavigation/PDTransitionDimension.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Interactive.PageNavigation;

public sealed class PDTransitionDimension {
    [JavaEnumName("H")]
    [JavaEnumOrdinal(0)]
    public static readonly PDTransitionDimension H = new PDTransitionDimension();

    [JavaEnumName("V")]
    [JavaEnumOrdinal(1)]
    public static readonly PDTransitionDimension V = new PDTransitionDimension();

    PDTransitionDimension() { }

    public static PDTransitionDimension[] Values() => JavaCompat.EnumValues<PDTransitionDimension>();

    public static PDTransitionDimension ValueOf(string name) =>
        JavaCompat.EnumValueOf<PDTransitionDimension>(name);

    public override string ToString() => JavaCompat.EnumName(this);
}
