// Mechanically translated from: org/apache/pdfbox/pdmodel/graphics/shading/Type4ShadingContext.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.Util;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;
using SkiaSharp;

namespace DripSharp.PdfCarton.PdModel.Graphics.Shading;

class Type4ShadingContext : GouraudShadingContext {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(Type4ShadingContext));

    readonly int bitsPerFlag = default;

    internal Type4ShadingContext(
        PDShadingType4 shading,
        ColorModel cm,
        SKMatrix xform,
        Matrix matrix,
        SKRectI deviceBounds
    )
        : base(shading, cm, xform, matrix) {
        LOG.LogDebug("Type4ShadingContext");
        this.bitsPerFlag = shading.BitsPerFlag;
        LOG.LogDebug("bitsPerFlag: {BitsPerFlag}", this.bitsPerFlag);
        SetTriangleList(shading.CollectTriangles(xform, matrix));
        CreatePixelTable(deviceBounds);
    }
}
