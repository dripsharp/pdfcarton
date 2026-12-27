// Mechanically translated from: org/apache/pdfbox/pdmodel/graphics/shading/TensorPatch.java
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

class TensorPatch : Patch {
    protected internal TensorPatch(Point2D[] tcp, float[][] color) : base(color) {
        base.ControlPoints = ReshapeControlPoints(tcp);
        base.Level = CalcLevel();
        base.ListOfTriangles = Triangles;
    }

    Point2D[][] ReshapeControlPoints(Point2D[] tcp) {
        var square = JavaCompat.NewJaggedArray<Point2D>(4, 4);
        for (int i = 0; i <= 3; i++) {
            square[0][i] = tcp[i];
            square[3][i] = tcp[9 - i];
        }
        for (int i = 1; i <= 2; i++) {
            square[i][0] = tcp[12 - i];
            square[i][2] = tcp[12 + i];
            square[i][3] = tcp[3 + i];
        }
        square[1][1] = tcp[12];
        square[2][1] = tcp[15];
        return square;
    }

    int[] CalcLevel() {
        var l = new int[] { 4, 4 };
        var ctlC1 = new Point2D[4];
        var ctlC2 = new Point2D[4];
        for (int j = 0; j < 4; j++) {
            ctlC1[j] = base.ControlPoints[j][0];
            ctlC2[j] = base.ControlPoints[j][3];
        }
        if (IsEdgeALine(ctlC1) && IsEdgeALine(ctlC2)) {
            if (IsOnSameSideCC(base.ControlPoints[1][1])
                || IsOnSameSideCC(base.ControlPoints[1][2])
                || IsOnSameSideCC(base.ControlPoints[2][1])
                || IsOnSameSideCC(base.ControlPoints[2][2])
            ) { } else {
                var lc1 = GetLen(ctlC1[0], ctlC1[3]);
                var lc2 = GetLen(ctlC2[0], ctlC2[3]);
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
        }
        if (IsEdgeALine(base.ControlPoints[0]) && IsEdgeALine(base.ControlPoints[3])) {
            if (IsOnSameSideDD(base.ControlPoints[1][1])
                || IsOnSameSideDD(base.ControlPoints[1][2])
                || IsOnSameSideDD(base.ControlPoints[2][1])
                || IsOnSameSideDD(base.ControlPoints[2][2])
            ) { } else {
                var ld1 = GetLen(base.ControlPoints[0][0], base.ControlPoints[0][3]);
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
        }
        return l;
    }

    bool IsOnSameSideCC(Point2D p) {
        var cc = EdgeEquationValue(p, base.ControlPoints[0][0], base.ControlPoints[3][0])
            * EdgeEquationValue(p, base.ControlPoints[0][3], base.ControlPoints[3][3]);
        return cc > 0;
    }

    bool IsOnSameSideDD(Point2D p) {
        var dd = EdgeEquationValue(p, base.ControlPoints[0][0], base.ControlPoints[0][3])
            * EdgeEquationValue(p, base.ControlPoints[3][0], base.ControlPoints[3][3]);
        return dd > 0;
    }

    IList<ShadedTriangle> Triangles {
        get {
            var patchCC = GetPatchCoordinatesColor();
            return GetShadedTriangles(patchCC);
        }
    }

    protected internal override Point2D[] GetFlag1Edge() {
        var implicitEdge = new Point2D[4];
        for (int i = 0; i < 4; i++) {
            implicitEdge[i] = base.ControlPoints[i][3];
        }
        return implicitEdge;
    }

    protected internal override Point2D[] GetFlag2Edge() {
        var implicitEdge = new Point2D[4];
        for (int i = 0; i < 4; i++) {
            implicitEdge[i] = base.ControlPoints[3][3 - i];
        }
        return implicitEdge;
    }

    protected internal override Point2D[] GetFlag3Edge() {
        var implicitEdge = new Point2D[4];
        for (int i = 0; i < 4; i++) {
            implicitEdge[i] = base.ControlPoints[3 - i][0];
        }
        return implicitEdge;
    }

    CoordinateColorPair[][] GetPatchCoordinatesColor() {
        var numberOfColorComponents = base.CornerColor[0].Length;
        var bernsteinPolyU = GetBernsteinPolynomials(base.Level[0]);
        var szU = bernsteinPolyU[0].Length;
        var bernsteinPolyV = GetBernsteinPolynomials(base.Level[1]);
        var szV = bernsteinPolyV[0].Length;
        var patchCC = JavaCompat.NewJaggedArray<CoordinateColorPair>(szV, szU);
        var stepU = 1.0D / (szU - 1);
        var stepV = 1.0D / (szV - 1);
        var v = -stepV;
        for (int k = 0; k < szV; k++) {
            v += stepV;
            var u = -stepU;
            for (int l = 0; l < szU; l++) {
                double tmpx = 0.0D;
                double tmpy = 0.0D;
                for (int i = 0; i < 4; i++) {
                    for (int j = 0; j < 4; j++) {
                        tmpx += base.ControlPoints[i][j].X * bernsteinPolyU[i][l] * bernsteinPolyV[j][k];
                        tmpy += base.ControlPoints[i][j].Y * bernsteinPolyU[i][l] * bernsteinPolyV[j][k];
                    }
                }
                var tmpC = new Point2D(tmpx, tmpy);
                u += stepU;
                var paramSC = new float[numberOfColorComponents];
                for (int ci = 0; ci < numberOfColorComponents; ci++) {
                    paramSC[ci] = (float)((1 - v)
                            * ((1 - u) * base.CornerColor[0][ci] + u * base.CornerColor[3][ci])
                        + v * ((1 - u) * base.CornerColor[1][ci] + u * base.CornerColor[2][ci])
                    );
                }
                patchCC[k][l] = new CoordinateColorPair(tmpC, paramSC);
            }
        }
        return patchCC;
    }

    double[][] GetBernsteinPolynomials(int lvl) {
        var sz = (1 << lvl) + 1;
        var poly = JavaCompat.NewJaggedArray<double>(4, sz);
        var step = 1.0D / (sz - 1);
        var t = -step;
        for (int i = 0; i < sz; i++) {
            t += step;
            poly[0][i] = (1 - t) * (1 - t) * (1 - t);
            poly[1][i] = 3 * t * (1 - t) * (1 - t);
            poly[2][i] = 3 * t * t * (1 - t);
            poly[3][i] = t * t * t;
        }
        return poly;
    }
}
