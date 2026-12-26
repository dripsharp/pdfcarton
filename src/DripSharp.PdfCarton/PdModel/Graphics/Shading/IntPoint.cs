// Mechanically translated from: org/apache/pdfbox/pdmodel/graphics/shading/IntPoint.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Drawing;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.PdModel.Graphics.Shading;

class IntPoint : PixelPoint {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(IntPoint));

    internal IntPoint(int x, int y) : base(x, y) { }

    public override int GetHashCode() {
        return 89 * (623 + IntX) + IntY;
    }

    public override bool Equals(object obj) {
        if (this == obj) {
            return true;
        }
        if (obj == null) {
            return false;
        }
        if (((object)this).GetType() != obj.GetType()) {
            if (obj is Point2D) {
                LOG.LogError("IntPoint should not be used together with its base class");
            }
            return false;
        }
        var other = (IntPoint)obj;
        return IntX == other.IntX && IntY == other.IntY;
    }
}
