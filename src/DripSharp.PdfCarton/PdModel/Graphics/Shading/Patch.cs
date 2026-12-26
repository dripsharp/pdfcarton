// Mechanically translated from: org/apache/pdfbox/pdmodel/graphics/shading/Patch.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using DripSharp.PdfCarton.Drawing;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Graphics.Shading;

public abstract class Patch {
    protected internal Point2D[][] ControlPoints = null;

    protected internal readonly float[][] CornerColor = null;

    protected internal int[] Level = null;

    protected internal IList<ShadedTriangle> ListOfTriangles = null;

    internal Patch(float[][] color) {
        this.CornerColor = JavaCompat.Clone(color);
    }

    protected internal abstract Point2D[] GetFlag1Edge();

    protected internal abstract Point2D[] GetFlag2Edge();

    protected internal abstract Point2D[] GetFlag3Edge();

    protected internal virtual float[][] GetFlag1Color() {
        var numberOfColorComponents = this.CornerColor[0].Length;
        var implicitCornerColor = JavaCompat.NewJaggedArray<float>(2, numberOfColorComponents);
        for (int i = 0; i < numberOfColorComponents; i++) {
            implicitCornerColor[0][i] = this.CornerColor[1][i];
            implicitCornerColor[1][i] = this.CornerColor[2][i];
        }
        return implicitCornerColor;
    }

    protected internal virtual float[][] GetFlag2Color() {
        var numberOfColorComponents = this.CornerColor[0].Length;
        var implicitCornerColor = JavaCompat.NewJaggedArray<float>(2, numberOfColorComponents);
        for (int i = 0; i < numberOfColorComponents; i++) {
            implicitCornerColor[0][i] = this.CornerColor[2][i];
            implicitCornerColor[1][i] = this.CornerColor[3][i];
        }
        return implicitCornerColor;
    }

    protected internal virtual float[][] GetFlag3Color() {
        var numberOfColorComponents = this.CornerColor[0].Length;
        var implicitCornerColor = JavaCompat.NewJaggedArray<float>(2, numberOfColorComponents);
        for (int i = 0; i < numberOfColorComponents; i++) {
            implicitCornerColor[0][i] = this.CornerColor[3][i];
            implicitCornerColor[1][i] = this.CornerColor[0][i];
        }
        return implicitCornerColor;
    }

    protected internal virtual double GetLen(Point2D ps, Point2D pe) {
        var x = pe.X - ps.X;
        var y = pe.Y - ps.Y;
        return Math.Sqrt(x * x + y * y);
    }

    protected internal virtual bool IsEdgeALine(Point2D[] ctl) {
        var ctl1 = Math.Abs(EdgeEquationValue(ctl[1], ctl[0], ctl[3]));
        var ctl2 = Math.Abs(EdgeEquationValue(ctl[2], ctl[0], ctl[3]));
        var x = Math.Abs(ctl[0].X - ctl[3].X);
        var y = Math.Abs(ctl[0].Y - ctl[3].Y);
        return (ctl1 <= x && ctl2 <= x) || (ctl1 <= y && ctl2 <= y);
    }

    protected internal virtual double EdgeEquationValue(Point2D p, Point2D p1, Point2D p2) {
        return (p2.Y - p1.Y) * (p.X - p1.X) - (p2.X - p1.X) * (p.Y - p1.Y);
    }

    protected internal virtual IList<ShadedTriangle> GetShadedTriangles(CoordinateColorPair[][] patchCC) {
        IList<ShadedTriangle> list = new List<ShadedTriangle>();
        var szV = patchCC.Length;
        var szU = patchCC[0].Length;
        for (int i = 1; i < szV; i++) {
            for (int j = 1; j < szU; j++) {
                var p0 = patchCC[i - 1][j - 1].coordinate;
                var p1 = patchCC[i - 1][j].coordinate;
                var p2 = patchCC[i][j].coordinate;
                var p3 = patchCC[i][j - 1].coordinate;
                bool ll = true;
                if (Overlaps(p0, p1) || Overlaps(p0, p3)) {
                    ll = false;
                } else {
                    var llCorner = new Point2D[] { p0, p1, p3 };
                    var llColor = new float[][] {
                        patchCC[i - 1][j - 1].color,
                        patchCC[i - 1][j].color,
                        patchCC[i][j - 1].color,
                    };
                    var tmpll = new ShadedTriangle(llCorner, llColor);
                    list.Add(tmpll);
                }
                if (ll && (Overlaps(p2, p1) || Overlaps(p2, p3))) { } else {
                    var urCorner = new Point2D[] { p3, p1, p2 };
                    var urColor = new float[][] {
                        patchCC[i][j - 1].color,
                        patchCC[i - 1][j].color,
                        patchCC[i][j].color,
                    };
                    var tmpur = new ShadedTriangle(urCorner, urColor);
                    list.Add(tmpur);
                }
            }
        }
        return list;
    }

    bool Overlaps(Point2D p0, Point2D p1) {
        return Math.Abs(p0.X - p1.X) < 0.001D && Math.Abs(p0.Y - p1.Y) < 0.001D;
    }
}
