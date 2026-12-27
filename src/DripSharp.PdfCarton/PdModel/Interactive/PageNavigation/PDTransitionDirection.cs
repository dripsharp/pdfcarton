// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/pagenavigation/PDTransitionDirection.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable

namespace DripSharp.PdfCarton.PdModel.Interactive.PageNavigation;

/// <summary>The direction of a transition: its angle, counterclockwise from left to right.</summary>
public enum PDTransitionDirection {
    /// <summary>No direction; only for the Fly style with a scale other than 1.</summary>
    None = -1,
    LeftToRight = 0,
    BottomToTop = 90,
    RightToLeft = 180,
    TopToBottom = 270,
    TopLeftToBottomRight = 315,
}
