// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/pagenavigation/PDTransitionDirection.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Interactive.PageNavigation;

public class PDTransitionDirection {
    [JavaEnumName("LEFT_TO_RIGHT")]
    [JavaEnumOrdinal(0)]
    public static readonly PDTransitionDirection LeftToRight = new PDTransitionDirection(0);

    [JavaEnumName("BOTTOM_TO_TOP")]
    [JavaEnumOrdinal(1)]
    public static readonly PDTransitionDirection BottomToTop = new PDTransitionDirection(90);

    [JavaEnumName("RIGHT_TO_LEFT")]
    [JavaEnumOrdinal(2)]
    public static readonly PDTransitionDirection RightToLeft = new PDTransitionDirection(180);

    [JavaEnumName("TOP_TO_BOTTOM")]
    [JavaEnumOrdinal(3)]
    public static readonly PDTransitionDirection TopToBottom = new PDTransitionDirection(270);

    [JavaEnumName("TOP_LEFT_TO_BOTTOM_RIGHT")]
    [JavaEnumOrdinal(4)]
    public static readonly PDTransitionDirection TopLeftToBottomRight = new PDTransitionDirection(315);

    [JavaEnumName("NONE")]
    [JavaEnumOrdinal(5)]
    public static readonly PDTransitionDirection None = new Anonymous_50_9(0);

    readonly int degrees = default;

    PDTransitionDirection(int degrees) {
        this.degrees = degrees;
    }

    public virtual COSBase COSBase => COSInteger.Get(this.degrees);

    sealed class Anonymous_50_9 : PDTransitionDirection {
        public Anonymous_50_9(int baseArgument0) : base(baseArgument0) { }

        public override COSBase COSBase => COSName.None;
    }

    public static PDTransitionDirection[] Values() => JavaCompat.EnumValues<PDTransitionDirection>();

    public static PDTransitionDirection ValueOf(string name) =>
        JavaCompat.EnumValueOf<PDTransitionDirection>(name);

    public override string ToString() => JavaCompat.EnumName(this);
}
