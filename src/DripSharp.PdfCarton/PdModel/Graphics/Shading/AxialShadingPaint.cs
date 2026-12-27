// Mechanically translated from: org/apache/pdfbox/pdmodel/graphics/shading/AxialShadingPaint.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.IO;
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.Util;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;
using SkiaSharp;

namespace DripSharp.PdfCarton.PdModel.Graphics.Shading;

class AxialShadingPaint : ShadingPaint<PDShadingType2> {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(AxialShadingPaint));

    internal AxialShadingPaint(PDShadingType2 shadingType2, Matrix matrix)
        : base(shadingType2, matrix) { }

    public override int Transparency => 0;

    public override IPaintContext CreateContext(
        ColorModel cm,
        SKRectI deviceBounds,
        SKRect userBounds,
        SKMatrix xform,
        RenderingHints hints
    ) {
        try {
            return new AxialShadingContext(base.shading, cm, xform, base.matrix, deviceBounds);
        } catch (IOException e) {
            LOG.LogError(e, "An error occurred while painting");
            return DrawingHelpers
                .ColorFromComponents(0, 0, 0, 0)
                .CreateContext(cm, deviceBounds, userBounds, xform, hints);
        }
    }
}
