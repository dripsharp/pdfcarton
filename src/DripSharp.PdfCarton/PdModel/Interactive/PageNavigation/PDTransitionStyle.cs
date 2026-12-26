// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/pagenavigation/PDTransitionStyle.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Interactive.PageNavigation;

public sealed class PDTransitionStyle {
    [JavaEnumName("Split")]
    [JavaEnumOrdinal(0)]
    public static readonly PDTransitionStyle Split = new PDTransitionStyle();

    [JavaEnumName("Blinds")]
    [JavaEnumOrdinal(1)]
    public static readonly PDTransitionStyle Blinds = new PDTransitionStyle();

    [JavaEnumName("Box")]
    [JavaEnumOrdinal(2)]
    public static readonly PDTransitionStyle Box = new PDTransitionStyle();

    [JavaEnumName("Wipe")]
    [JavaEnumOrdinal(3)]
    public static readonly PDTransitionStyle Wipe = new PDTransitionStyle();

    [JavaEnumName("Dissolve")]
    [JavaEnumOrdinal(4)]
    public static readonly PDTransitionStyle Dissolve = new PDTransitionStyle();

    [JavaEnumName("Glitter")]
    [JavaEnumOrdinal(5)]
    public static readonly PDTransitionStyle Glitter = new PDTransitionStyle();

    [JavaEnumName("R")]
    [JavaEnumOrdinal(6)]
    public static readonly PDTransitionStyle R = new PDTransitionStyle();

    [JavaEnumName("Fly")]
    [JavaEnumOrdinal(7)]
    public static readonly PDTransitionStyle Fly = new PDTransitionStyle();

    [JavaEnumName("Push")]
    [JavaEnumOrdinal(8)]
    public static readonly PDTransitionStyle Push = new PDTransitionStyle();

    [JavaEnumName("Cover")]
    [JavaEnumOrdinal(9)]
    public static readonly PDTransitionStyle Cover = new PDTransitionStyle();

    [JavaEnumName("Uncover")]
    [JavaEnumOrdinal(10)]
    public static readonly PDTransitionStyle Uncover = new PDTransitionStyle();

    [JavaEnumName("Fade")]
    [JavaEnumOrdinal(11)]
    public static readonly PDTransitionStyle Fade = new PDTransitionStyle();

    PDTransitionStyle() { }

    public static PDTransitionStyle[] Values() => JavaCompat.EnumValues<PDTransitionStyle>();

    public static PDTransitionStyle ValueOf(string name) =>
        JavaCompat.EnumValueOf<PDTransitionStyle>(name);

    public override string ToString() => JavaCompat.EnumName(this);
}
