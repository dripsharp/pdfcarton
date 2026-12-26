// Mechanically translated from: org/apache/pdfbox/util/Vector.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Util;

public sealed class Vector {
    readonly float x = default;

    readonly float y = default;

    public Vector(float x, float y) {
        this.x = x;
        this.y = y;
    }

    public float X => this.x;

    public float Y => this.y;

    public Vector Scale(float sxy) {
        return new Vector(this.x * sxy, this.y * sxy);
    }

    public override string ToString() {
        return $"({JavaCompat.StringValueOf(this.x)}, {JavaCompat.StringValueOf(this.y)})";
    }
}
