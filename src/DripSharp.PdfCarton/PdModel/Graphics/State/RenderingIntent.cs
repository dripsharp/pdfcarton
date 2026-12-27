// Mechanically translated from: org/apache/pdfbox/pdmodel/graphics/state/RenderingIntent.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Graphics.State;

public enum RenderingIntent {
    AbsoluteColorimetric,
    RelativeColorimetric,
    Saturation,
    Perceptual,
}

static class RenderingIntentExtensions {
    /// <summary>The intent with this name; readers use the relative one for unknown names.</summary>
    internal static RenderingIntent Parse(string name) => EnumNames.TryParse(
            name,
            out RenderingIntent intent
        )
        ? intent
        : RenderingIntent.RelativeColorimetric;
}
