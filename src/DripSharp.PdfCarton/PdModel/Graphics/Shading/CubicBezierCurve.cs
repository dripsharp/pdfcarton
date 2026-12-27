// Mechanically translated from: org/apache/pdfbox/pdmodel/graphics/shading/CubicBezierCurve.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Text;
using DripSharp.PdfCarton.Drawing;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Graphics.Shading;

class CubicBezierCurve {
    readonly Point2D[] controlPoints = null;

    readonly int level = default;

    readonly Point2D[] curve = null;

    internal CubicBezierCurve(Point2D[] ctrlPnts, int l) {
        this.controlPoints = JavaCompat.Clone(ctrlPnts);
        this.level = l;
        this.curve = GetPoints(this.level);
    }

    internal virtual int Level => this.level;

    Point2D[] GetPoints(int l) {
        if (l < 0) {
            l = 0;
        }
        var sz = (1 << l) + 1;
        var res = new Point2D[sz];
        var step = (double)1 / (sz - 1);
        var t = -step;
        for (int i = 0; i < sz; i++) {
            t += step;
            var tmpX = (1 - t) * (1 - t) * (1 - t) * this.controlPoints[0].X
                + 3 * t * (1 - t) * (1 - t) * this.controlPoints[1].X
                + 3 * t * t * (1 - t) * this.controlPoints[2].X
                + t * t * t * this.controlPoints[3].X;
            var tmpY = (1 - t) * (1 - t) * (1 - t) * this.controlPoints[0].Y
                + 3 * t * (1 - t) * (1 - t) * this.controlPoints[1].Y
                + 3 * t * t * (1 - t) * this.controlPoints[2].Y
                + t * t * t * this.controlPoints[3].Y;
            res[i] = new Point2D(tmpX, tmpY);
        }
        return res;
    }

    internal virtual Point2D[] Points => this.curve;

    public override string ToString() {
        var sb = new StringBuilder();
        foreach (var p in this.controlPoints) {
            if (sb.Length > 0) {
                sb.Append(' ');
            }
            sb.Append(JavaCompat.StringValueOf(p));
        }
        return $"Cubic Bezier curve{{control points p0, p1, p2, p3: {JavaCompat.StringValueOf(sb)}}}";
    }
}
