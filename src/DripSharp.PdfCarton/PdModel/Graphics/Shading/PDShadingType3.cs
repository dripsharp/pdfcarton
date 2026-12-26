// Mechanically translated from: org/apache/pdfbox/pdmodel/graphics/shading/PDShadingType3.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.Util;

namespace DripSharp.PdfCarton.PdModel.Graphics.Shading;

public class PDShadingType3 : PDShadingType2 {
    public PDShadingType3(COSDictionary shadingDictionary) : base(shadingDictionary) { }

    public override int ShadingType => PDShading.ShadingType3;

    public override IPaint ToPaint(Matrix matrix) {
        return new RadialShadingPaint(this, matrix);
    }
}
