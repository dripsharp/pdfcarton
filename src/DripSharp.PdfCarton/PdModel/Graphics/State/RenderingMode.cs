// Mechanically translated from: org/apache/pdfbox/pdmodel/graphics/state/RenderingMode.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable

namespace DripSharp.PdfCarton.PdModel.Graphics.State;

public enum RenderingMode {
    Fill = 0,
    Stroke = 1,
    FillStroke = 2,
    Neither = 3,
    FillClip = 4,
    StrokeClip = 5,
    FillStrokeClip = 6,
    NeitherClip = 7,
}

public static class RenderingModeExtensions {
    public static bool IsFill(this RenderingMode mode) =>
        mode
            is RenderingMode.Fill
                or RenderingMode.FillStroke
                or RenderingMode.FillClip
                or RenderingMode.FillStrokeClip;

    public static bool IsStroke(this RenderingMode mode) =>
        mode
            is RenderingMode.Stroke
                or RenderingMode.FillStroke
                or RenderingMode.StrokeClip
                or RenderingMode.FillStrokeClip;

    public static bool IsClip(this RenderingMode mode) => mode >= RenderingMode.FillClip;
}
