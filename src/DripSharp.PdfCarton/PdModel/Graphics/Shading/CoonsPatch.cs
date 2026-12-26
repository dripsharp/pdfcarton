// Mechanically translated from: org/apache/pdfbox/pdmodel/graphics/shading/CoonsPatch.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using DripSharp.PdfCarton.Drawing;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Graphics.Shading;

class CoonsPatch : Patch {
    protected internal CoonsPatch(Point2D[] points, float[][] color) : base(color) {
        base.ControlPoints = ReshapeControlPoints(points);
        base.Level = CalcLevel();
        base.ListOfTriangles = Triangles;
    }

    Point2D[][] ReshapeControlPoints(Point2D[] points) {
        var fourRows = JavaCompat.NewJaggedArray<Point2D>(4, 4);
        fourRows[2] = new Point2D[] { points[0], points[1], points[2], points[3] };
        fourRows[1] = new Point2D[] { points[3], points[4], points[5], points[6] };
        fourRows[3] = new Point2D[] { points[9], points[8], points[7], points[6] };
        fourRows[0] = new Point2D[] { points[0], points[11], points[10], points[9] };
        return fourRows;
    }

    int[] CalcLevel() {
        var l = new int[] { 4, 4 };
        if (IsEdgeALine(base.ControlPoints[0]) && IsEdgeALine(base.ControlPoints[1])) {
            var lc1 = GetLen(base.ControlPoints[0][0], base.ControlPoints[0][3]);
            var lc2 = GetLen(base.ControlPoints[1][0], base.ControlPoints[1][3]);
            if (lc1 > 800 || lc2 > 800) { } else {
                if (lc1 > 400 || lc2 > 400) {
                    l[0] = 3;
                } else {
                    if (lc1 > 200 || lc2 > 200) {
                        l[0] = 2;
                    } else {
                        l[0] = 1;
                    }
                }
            }
        }
        if (IsEdgeALine(base.ControlPoints[2]) && IsEdgeALine(base.ControlPoints[3])) {
            var ld1 = GetLen(base.ControlPoints[2][0], base.ControlPoints[2][3]);
            var ld2 = GetLen(base.ControlPoints[3][0], base.ControlPoints[3][3]);
            if (ld1 > 800 || ld2 > 800) { } else {
                if (ld1 > 400 || ld2 > 400) {
                    l[1] = 3;
                } else {
                    if (ld1 > 200 || ld2 > 200) {
                        l[1] = 2;
                    } else {
                        l[1] = 1;
                    }
                }
            }
        }
        return l;
    }

    IList<ShadedTriangle> Triangles {
        get {
            var eC1 = new CubicBezierCurve(base.ControlPoints[0], base.Level[0]);
            var eC2 = new CubicBezierCurve(base.ControlPoints[1], base.Level[0]);
            var eD1 = new CubicBezierCurve(base.ControlPoints[2], base.Level[1]);
            var eD2 = new CubicBezierCurve(base.ControlPoints[3], base.Level[1]);
            var patchCC = GetPatchCoordinatesColor(eC1, eC2, eD1, eD2);
            return GetShadedTriangles(patchCC);
        }
    }

    protected internal override Point2D[] GetFlag1Edge() {
        return JavaCompat.Clone(base.ControlPoints[1]);
    }

    protected internal override Point2D[] GetFlag2Edge() {
        var implicitEdge = new Point2D[4];
        implicitEdge[0] = base.ControlPoints[3][3];
        implicitEdge[1] = base.ControlPoints[3][2];
        implicitEdge[2] = base.ControlPoints[3][1];
        implicitEdge[3] = base.ControlPoints[3][0];
        return implicitEdge;
    }

    protected internal override Point2D[] GetFlag3Edge() {
        var implicitEdge = new Point2D[4];
        implicitEdge[0] = base.ControlPoints[0][3];
        implicitEdge[1] = base.ControlPoints[0][2];
        implicitEdge[2] = base.ControlPoints[0][1];
        implicitEdge[3] = base.ControlPoints[0][0];
        return implicitEdge;
    }

    CoordinateColorPair[][] GetPatchCoordinatesColor(
        CubicBezierCurve c1,
        CubicBezierCurve c2,
        CubicBezierCurve d1,
        CubicBezierCurve d2
    ) {
        var curveC1 = c1.Points;
        var curveC2 = c2.Points;
        var curveD1 = d1.Points;
        var curveD2 = d2.Points;
        var numberOfColorComponents = base.CornerColor[0].Length;
        var szV = curveD1.Length;
        var szU = curveC1.Length;
        var patchCC = JavaCompat.NewJaggedArray<CoordinateColorPair>(szV, szU);
        var stepV = (double)1 / (szV - 1);
        var stepU = (double)1 / (szU - 1);
        var v = -stepV;
        for (int i = 0; i < szV; i++) {
            v += stepV;
            var u = -stepU;
            for (int j = 0; j < szU; j++) {
                u += stepU;
                var scx = (1 - v) * curveC1[j].X + v * curveC2[j].X;
                var scy = (1 - v) * curveC1[j].Y + v * curveC2[j].Y;
                var sdx = (1 - u) * curveD1[i].X + u * curveD2[i].X;
                var sdy = (1 - u) * curveD1[i].Y + u * curveD2[i].Y;
                var sbx = (1 - v)
                        * ((1 - u) * base.ControlPoints[0][0].X + u * base.ControlPoints[0][3].X)
                    + v * ((1 - u) * base.ControlPoints[1][0].X + u * base.ControlPoints[1][3].X);
                var sby = (1 - v)
                        * ((1 - u) * base.ControlPoints[0][0].Y + u * base.ControlPoints[0][3].Y)
                    + v * ((1 - u) * base.ControlPoints[1][0].Y + u * base.ControlPoints[1][3].Y);
                var sx = scx + sdx - sbx;
                var sy = scy + sdy - sby;
                var tmpC = new Point2D(sx, sy);
                var paramSC = new float[numberOfColorComponents];
                for (int ci = 0; ci < numberOfColorComponents; ci++) {
                    paramSC[ci] = (float)((1 - v)
                            * ((1 - u) * base.CornerColor[0][ci] + u * base.CornerColor[3][ci])
                        + v * ((1 - u) * base.CornerColor[1][ci] + u * base.CornerColor[2][ci])
                    );
                }
                patchCC[i][j] = new CoordinateColorPair(tmpC, paramSC);
            }
        }
        return patchCC;
    }
}
