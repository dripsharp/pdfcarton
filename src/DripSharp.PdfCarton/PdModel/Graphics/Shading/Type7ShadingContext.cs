// Mechanically translated from: org/apache/pdfbox/pdmodel/graphics/shading/Type7ShadingContext.java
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

class Type7ShadingContext : PatchMeshesShadingContext {
    internal Type7ShadingContext(
        PDShadingType7 shading,
        ColorModel colorModel,
        SKMatrix xform,
        Matrix matrix,
        SKRectI deviceBounds
    )
        : base(shading, colorModel, xform, matrix, deviceBounds, 16) { }
}
