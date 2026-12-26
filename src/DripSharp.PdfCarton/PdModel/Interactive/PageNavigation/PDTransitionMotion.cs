// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/pagenavigation/PDTransitionMotion.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Interactive.PageNavigation;

public sealed class PDTransitionMotion {
    [JavaEnumName("I")]
    [JavaEnumOrdinal(0)]
    public static readonly PDTransitionMotion I = new PDTransitionMotion();

    [JavaEnumName("O")]
    [JavaEnumOrdinal(1)]
    public static readonly PDTransitionMotion O = new PDTransitionMotion();

    PDTransitionMotion() { }

    public static PDTransitionMotion[] Values() => JavaCompat.EnumValues<PDTransitionMotion>();

    public static PDTransitionMotion ValueOf(string name) =>
        JavaCompat.EnumValueOf<PDTransitionMotion>(name);

    public override string ToString() => JavaCompat.EnumName(this);
}
