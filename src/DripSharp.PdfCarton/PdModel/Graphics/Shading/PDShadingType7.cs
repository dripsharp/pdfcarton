// Mechanically translated from: org/apache/pdfbox/pdmodel/graphics/shading/PDShadingType7.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.Util;
using SkiaSharp;

namespace DripSharp.PdfCarton.PdModel.Graphics.Shading;

public class PDShadingType7 : PDMeshBasedShadingType {
    public PDShadingType7(COSDictionary shadingDictionary) : base(shadingDictionary) { }

    public override int ShadingType => PDShading.ShadingType7;

    public override IPaint ToPaint(Matrix matrix) {
        return new Type7ShadingPaint(this, matrix);
    }

    protected internal override Patch GeneratePatch(Point2D[] points, float[][] color) {
        return new TensorPatch(points, color);
    }

    public override SKRect GetBounds(SKMatrix xform, Matrix matrix) {
        return GetBounds(xform, matrix, 16);
    }
}
