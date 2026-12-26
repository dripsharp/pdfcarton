// Mechanically translated from: org/apache/pdfbox/pdmodel/graphics/shading/ShadedTriangle.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using DripSharp.PdfCarton.Drawing;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Graphics.Shading;

public class ShadedTriangle {
    protected internal readonly Point2D[] Corner = null;

    protected internal readonly float[][] Color = null;

    readonly double area = default;

    readonly int degree = default;

    readonly Line line = null;

    // The corners' coordinates.
    readonly double x0;

    readonly double y0;

    readonly double x1;

    readonly double y1;

    readonly double x2;

    readonly double y2;

    readonly double v0 = default;

    readonly double v1 = default;

    readonly double v2 = default;

    internal ShadedTriangle(Point2D[] p, float[][] c) {
        this.Corner = new Point2D[] { p[0], p[1], p[2] };
        this.Color = new float[][] { c[0], c[1], c[2] };
        this.x0 = p[0].X;
        this.y0 = p[0].Y;
        this.x1 = p[1].X;
        this.y1 = p[1].Y;
        this.x2 = p[2].X;
        this.y2 = p[2].Y;
        this.area = GetArea(this.x0, this.y0, this.x1, this.y1, this.x2, this.y2);
        this.degree = CalcDeg();
        if (this.degree == 2) {
            if (Overlaps(this.x1, this.y1, this.x2, this.y2)
                && !Overlaps(this.x0, this.y0, this.x2, this.y2)
            ) {
                this.line = GetEdge(0, 2);
            } else {
                this.line = GetEdge(1, 2);
            }
        } else {
            this.line = null;
        }
        this.v0 = EdgeEquationValue(this.x0, this.y0, this.x1, this.y1, this.x2, this.y2);
        this.v1 = EdgeEquationValue(this.x1, this.y1, this.x2, this.y2, this.x0, this.y0);
        this.v2 = EdgeEquationValue(this.x2, this.y2, this.x0, this.y0, this.x1, this.y1);
    }

    // The number of different corners.
    int CalcDeg() {
        (int, int) p0 =
            ((int)JavaCompat.MathRound(this.x0 * 1000), (int)JavaCompat.MathRound(this.y0 * 1000));
        (int, int) p1 =
            ((int)JavaCompat.MathRound(this.x1 * 1000), (int)JavaCompat.MathRound(this.y1 * 1000));
        (int, int) p2 =
            ((int)JavaCompat.MathRound(this.x2 * 1000), (int)JavaCompat.MathRound(this.y2 * 1000));
        if (p0.Equals(p1)) {
            return p0.Equals(p2) ? 1 : 2;
        }
        return p0.Equals(p2) || p1.Equals(p2) ? 2 : 3;
    }

    // The line between two corners, on whole pixels.
    internal Line GetEdge(int from, int to) {
        var p0 = this.Corner[from];
        var p1 = this.Corner[to];
        return new Line(
            (int)JavaCompat.MathRound(p0.X),
            (int)JavaCompat.MathRound(p0.Y),
            (int)JavaCompat.MathRound(p1.X),
            (int)JavaCompat.MathRound(p1.Y),
            this.Color[from],
            this.Color[to]
        );
    }

    public virtual int Deg => this.degree;

    public virtual int[] Boundary {
        get {
            var boundary = new int[4];
            var x0 = (int)JavaCompat.MathRound(this.x0);
            var x1 = (int)JavaCompat.MathRound(this.x1);
            var x2 = (int)JavaCompat.MathRound(this.x2);
            var y0 = (int)JavaCompat.MathRound(this.y0);
            var y1 = (int)JavaCompat.MathRound(this.y1);
            var y2 = (int)JavaCompat.MathRound(this.y2);
            boundary[0] = Math.Min(Math.Min(x0, x1), x2);
            boundary[1] = Math.Max(Math.Max(x0, x1), x2);
            boundary[2] = Math.Min(Math.Min(y0, y1), y2);
            boundary[3] = Math.Max(Math.Max(y0, y1), y2);
            return boundary;
        }
    }

    internal virtual Line Line => this.line;

    public virtual bool Contains(Point2D p) {
        return Contains(p.X, p.Y);
    }

    internal bool Contains(double x, double y) {
        if (this.degree == 1) {
            return Overlaps(this.x0, this.y0, x, y)
                || Overlaps(this.x1, this.y1, x, y)
                || Overlaps(this.x2, this.y2, x, y);
        } else {
            if (this.degree == 2) {
                return this.line.Contains(
                    (int)JavaCompat.MathRound(x),
                    (int)JavaCompat.MathRound(y)
                );
            }
        }
        var pv0 = EdgeEquationValue(x, y, this.x1, this.y1, this.x2, this.y2);
        if (pv0 * this.v0 < 0) {
            return false;
        }
        var pv1 = EdgeEquationValue(x, y, this.x2, this.y2, this.x0, this.y0);
        if (pv1 * this.v1 < 0) {
            return false;
        }
        var pv2 = EdgeEquationValue(x, y, this.x0, this.y0, this.x1, this.y1);
        return pv2 * this.v2 >= 0;
    }

    static bool Overlaps(double x0, double y0, double x1, double y1) {
        return Math.Abs(x0 - x1) < 0.001D && Math.Abs(y0 - y1) < 0.001D;
    }

    static double EdgeEquationValue(
        double x,
        double y,
        double x1,
        double y1,
        double x2,
        double y2
    ) {
        return (y2 - y1) * (x - x1) - (x2 - x1) * (y - y1);
    }

    static double GetArea(double ax, double ay, double bx, double by, double cx, double cy) {
        return Math.Abs((cx - bx) * (cy - ay) - (cx - ax) * (cy - by)) / 2.0D;
    }

    public virtual float[] CalcColor(Point2D p) {
        return CalcColor(p.X, p.Y);
    }

    internal float[] CalcColor(double x, double y) {
        var color0 = this.Color[0];
        var color1 = this.Color[1];
        var color2 = this.Color[2];
        float[] pCol;
        if (this.degree == 2) {
            return this.line.CalcColor((int)JavaCompat.MathRound(x), (int)JavaCompat.MathRound(y));
        }
        pCol = new float[color0.Length];
        if (this.degree == 1) {
            for (int i = 0; i < pCol.Length; i++) {
                pCol[i] = (color0[i] + color1[i] + color2[i]) / 3.0F;
            }
            return pCol;
        }
        var aw = (float)(GetArea(x, y, this.x1, this.y1, this.x2, this.y2) / this.area);
        var bw = (float)(GetArea(x, y, this.x2, this.y2, this.x0, this.y0) / this.area);
        var cw = (float)(GetArea(x, y, this.x0, this.y0, this.x1, this.y1) / this.area);
        for (int i = 0; i < pCol.Length; i++) {
            pCol[i] = color0[i] * aw + color1[i] * bw + color2[i] * cw;
        }
        return pCol;
    }

    public override string ToString() {
        return $"{this.Corner[0]} {this.Corner[1]} {this.Corner[2]}";
    }
}
