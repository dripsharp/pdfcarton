// Mechanically translated from: org/apache/pdfbox/pdmodel/graphics/shading/PDShadingType5.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using System.IO;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.Imaging;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.PdfCarton.Util;
using DripSharp.Runtime;
using SkiaSharp;

namespace DripSharp.PdfCarton.PdModel.Graphics.Shading;

public class PDShadingType5 : PDTriangleBasedShadingType {
    public PDShadingType5(COSDictionary shadingDictionary) : base(shadingDictionary) { }

    public override int ShadingType => PDShading.ShadingType5;

    public virtual int VerticesPerRow {
        get => COSObject.GetInt(COSName.VerticesPerRow, -1);
        set => COSObject.SetInt(COSName.VerticesPerRow, value);
    }

    public override IPaint ToPaint(Matrix matrix) {
        return new Type5ShadingPaint(this, matrix);
    }

    internal override IList<ShadedTriangle> CollectTriangles(SKMatrix xform, Matrix matrix) {
        var dict = COSObject;
        if (dict is not COSStream) {
            return Array.Empty<ShadedTriangle>();
        }
        var rangeX = GetDecodeForParameter(0);
        var rangeY = GetDecodeForParameter(1);
        if (rangeX == null
            || rangeY == null
            || JavaCompat.CompareFloat(rangeX.Min, rangeX.Max) == 0
            || JavaCompat.CompareFloat(rangeY.Min, rangeY.Max) == 0
        ) {
            return Array.Empty<ShadedTriangle>();
        }
        var numPerRow = VerticesPerRow;
        var colRange = new PDRange[NumberOfColorComponents];
        for (int i = 0; i < colRange.Length; ++i) {
            colRange[i] = GetDecodeForParameter(2 + i);
            if (colRange[i] == null) {
                throw new IOException("Range missing in shading /Decode entry");
            }
        }
        IList<Vertex> vlist = new List<Vertex>();
        var maxSrcCoord = JavaCompat.NumberLongValue(Math.Pow(2, BitsPerCoordinate)) - 1;
        var maxSrcColor = JavaCompat.NumberLongValue(Math.Pow(2, BitsPerComponent)) - 1;
        using (Stream imageStream = ((COSStream)dict).CreateInputStream())
        using (var mciis = new ImageInputStream(imageStream)) {
            bool eof = false;
            while (!eof) {
                PageBudget.Check();
                Vertex p;
                try {
                    p = ReadVertex(
                        mciis,
                        maxSrcCoord,
                        maxSrcColor,
                        rangeX,
                        rangeY,
                        colRange,
                        matrix,
                        xform
                    );
                    vlist.Add(p);
                } catch (EndOfStreamException) {
                    eof = true;
                }
            }
        }
        var rowNum = JavaCompat.IntegralDivide(vlist.Count, numPerRow);
        if (rowNum < 2) {
            return Array.Empty<ShadedTriangle>();
        }
        var latticeArray = JavaCompat.NewJaggedArray<Vertex>(rowNum, numPerRow);
        for (int i = 0; i < rowNum; i++) {
            for (int j = 0; j < numPerRow; j++) {
                latticeArray[i][j] = vlist[i * numPerRow + j];
            }
        }
        return CreateShadedTriangleList(rowNum, numPerRow, latticeArray);
    }

    IList<ShadedTriangle> CreateShadedTriangleList(
        int rowNum,
        int numPerRow,
        Vertex[][] latticeArray
    ) {
        var ps = new Point2D[3];
        var cs = new float[3][];
        IList<ShadedTriangle> list = new List<ShadedTriangle>((rowNum - 1) * (numPerRow - 1));
        for (int i = 0; i < rowNum - 1; i++) {
            for (int j = 0; j < numPerRow - 1; j++) {
                var vertex1 = latticeArray[i][j];
                var vertex2 = latticeArray[i][j + 1];
                var vertex3 = latticeArray[i + 1][j];
                var vertex4 = latticeArray[i + 1][j + 1];
                ps[0] = vertex1.point;
                ps[1] = vertex2.point;
                ps[2] = vertex3.point;
                cs[0] = vertex1.color;
                cs[1] = vertex2.color;
                cs[2] = vertex3.color;
                list.Add(new ShadedTriangle(ps, cs));
                ps[0] = vertex2.point;
                ps[1] = vertex3.point;
                ps[2] = vertex4.point;
                cs[0] = vertex2.color;
                cs[1] = vertex3.color;
                cs[2] = vertex4.color;
                list.Add(new ShadedTriangle(ps, cs));
            }
        }
        return list;
    }
}
