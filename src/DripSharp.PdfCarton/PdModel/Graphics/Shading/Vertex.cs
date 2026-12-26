// Mechanically translated from: org/apache/pdfbox/pdmodel/graphics/shading/Vertex.java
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

public class Vertex {
    internal readonly Point2D point = null;

    internal readonly float[] color = null;

    internal Vertex(Point2D p, float[] c) {
        this.point = p;
        this.color = JavaCompat.Clone(c);
    }

    public override string ToString() {
        var sb = new StringBuilder();
        foreach (var f in this.color) {
            if (sb.Length > 0) {
                sb.Append(' ');
            }
            sb.Append(JavaCompat.JavaStringFormat("%3.2f", f));
        }
        return $"Vertex{{ {this.point}, colors=[{JavaCompat.StringValueOf(sb)}] }}";
    }
}
