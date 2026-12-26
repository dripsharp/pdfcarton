// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/annotation/handlers/AnnotationBorder.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Interactive.Annotations.Handlers;

class AnnotationBorder {
    internal float[] dashArray = null;

    internal bool underline = false;

    internal float width = 0;

    internal static AnnotationBorder GetAnnotationBorder(
        PDAnnotation annotation,
        PDBorderStyleDictionary borderStyle
    ) {
        var ab = new AnnotationBorder();
        if (borderStyle == null) {
            var border = annotation.Border;
            if (border.Count >= 3) {
                var @base = border.GetObject(2);
                if (@base is COSNumber) {
                    ab.width = ((COSNumber)@base).FloatValue;
                }
            }
            if (border.Count > 3) {
                var base3 = border.GetObject(3);
                if (base3 is COSArray) {
                    ab.dashArray = ((COSArray)base3).ToFloatArray();
                }
            }
        } else {
            ab.width = borderStyle.Width;
            var style = borderStyle.Style;
            if (style == PDBorderStyleDictionary.StyleDashed) {
                ab.dashArray = borderStyle.DashStyle.DashArray;
            }
            if (style == PDBorderStyleDictionary.StyleUnderline) {
                ab.underline = true;
            }
        }
        if (ab.dashArray != null) {
            bool allZero = true;
            foreach (var f in ab.dashArray) {
                if (JavaCompat.CompareFloat(f, 0) != 0) {
                    allZero = false;
                    break;
                }
            }
            if (allZero) {
                ab.dashArray = null;
            }
        }
        return ab;
    }
}
