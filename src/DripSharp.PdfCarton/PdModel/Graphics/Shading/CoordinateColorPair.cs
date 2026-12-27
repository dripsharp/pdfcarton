// Mechanically translated from: org/apache/pdfbox/pdmodel/graphics/shading/CoordinateColorPair.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Drawing;

namespace DripSharp.PdfCarton.PdModel.Graphics.Shading;

public class CoordinateColorPair {
    internal readonly Point2D coordinate = null;

    internal readonly float[] color = null;

    internal CoordinateColorPair(Point2D p, float[] c) {
        this.coordinate = p;
        this.color = c;
    }
}
