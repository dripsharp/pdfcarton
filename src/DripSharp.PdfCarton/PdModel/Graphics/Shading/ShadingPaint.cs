// Mechanically translated from: org/apache/pdfbox/pdmodel/graphics/shading/ShadingPaint.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.Util;
using SkiaSharp;

namespace DripSharp.PdfCarton.PdModel.Graphics.Shading;

abstract class ShadingPaint<T> : IPaint
    where T : PDShading {
    protected internal readonly T shading = null;

    protected internal readonly Matrix matrix = null;

    internal ShadingPaint(T shading, Matrix matrix) {
        this.shading = shading;
        this.matrix = matrix;
    }

    public virtual T Shading => this.shading;

    public virtual Matrix Matrix => this.matrix;

    public abstract IPaintContext CreateContext(
        ColorModel colorModel,
        SKRectI deviceBounds,
        SKRect userBounds,
        SKMatrix transform,
        RenderingHints hints
    );

    public abstract int Transparency { get; }
}
