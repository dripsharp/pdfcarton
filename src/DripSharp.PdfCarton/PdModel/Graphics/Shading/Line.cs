// Mechanically translated from: org/apache/pdfbox/pdmodel/graphics/shading/Line.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using DripSharp.PdfCarton.Drawing;

namespace DripSharp.PdfCarton.PdModel.Graphics.Shading;

class Line {
    readonly int x0;

    readonly int y0;

    readonly int x1;

    readonly int y1;

    readonly float[] color0 = null;

    readonly float[] color1 = null;

    // The colours are kept, not copied.
    internal Line(int x0, int y0, int x1, int y1, float[] c0, float[] c1) {
        this.x0 = x0;
        this.y0 = y0;
        this.x1 = x1;
        this.y1 = y1;
        this.color0 = c0;
        this.color1 = c1;
    }

    /// <summary>The points of the line, by Bresenham's algorithm, each once.</summary>
    internal PointSequence Points => new PointSequence(this);

    // Not a list: a line can be billions of pixels long. The differences are longs because
    // they can be larger than an int.
    internal struct PointSequence {
        readonly int x1;

        readonly int y1;

        readonly int sx;

        readonly int sy;

        readonly long dx;

        readonly long dy;

        int x;

        int y;

        long err;

        bool started;

        internal PointSequence(Line line) {
            this.x = line.x0;
            this.y = line.y0;
            this.x1 = line.x1;
            this.y1 = line.y1;
            this.dx = Math.Abs((long)line.x1 - line.x0);
            this.dy = Math.Abs((long)line.y1 - line.y0);
            this.sx = line.x0 < line.x1 ? 1 : -1;
            this.sy = line.y0 < line.y1 ? 1 : -1;
            this.err = this.dx - this.dy;
            this.started = false;
        }

        public readonly PointSequence GetEnumerator() => this;

        public readonly (int X, int Y) Current => (this.x, this.y);

        public bool MoveNext() {
            if (!this.started) {
                this.started = true;
                return true;
            }
            if (this.x == this.x1 && this.y == this.y1) {
                return false;
            }
            var e2 = 2 * this.err;
            if (e2 > -this.dy) {
                this.err -= this.dy;
                this.x += this.sx;
            }
            if (e2 < this.dx) {
                this.err += this.dx;
                this.y += this.sy;
            }
            return true;
        }
    }

    internal bool Contains(int x, int y) {
        foreach (var point in Points) {
            if (point.X == x && point.Y == y) {
                return true;
            }
        }
        return false;
    }

    protected internal virtual float[] CalcColor(PixelPoint p) {
        return CalcColor(p.IntX, p.IntY);
    }

    internal float[] CalcColor(int x, int y) {
        if (this.x0 == this.x1 && this.y0 == this.y1) {
            // The caller may change the result.
            return new ReadOnlySpan<float>(this.color0).ToArray();
        }
        var numberOfColorComponents = this.color0.Length;
        var pc = new float[numberOfColorComponents];
        if (this.x0 == this.x1) {
            float l = this.y1 - this.y0;
            for (int i = 0; i < numberOfColorComponents; i++) {
                pc[i] = this.color0[i] * (this.y1 - y) / l + this.color1[i] * (y - this.y0) / l;
            }
        } else {
            float l = this.x1 - this.x0;
            for (int i = 0; i < numberOfColorComponents; i++) {
                pc[i] = this.color0[i] * (this.x1 - x) / l + this.color1[i] * (x - this.x0) / l;
            }
        }
        return pc;
    }
}
