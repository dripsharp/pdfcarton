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

    internal override IEnumerable<ShadedTriangle> ReadTriangles(SKMatrix xform, Matrix matrix) {
        var dict = COSObject;
        if (dict is not COSStream) {
            yield break;
        }
        var rangeX = GetDecodeForParameter(0);
        var rangeY = GetDecodeForParameter(1);
        if (rangeX == null
            || rangeY == null
            || JavaCompat.CompareFloat(rangeX.Min, rangeX.Max) == 0
            || JavaCompat.CompareFloat(rangeY.Min, rangeY.Max) == 0
        ) {
            yield break;
        }
        var numPerRow = VerticesPerRow;
        var colRange = new PDRange[NumberOfColorComponents];
        for (int i = 0; i < colRange.Length; ++i) {
            colRange[i] = GetDecodeForParameter(2 + i);
            if (colRange[i] == null) {
                throw new IOException("Range missing in shading /Decode entry");
            }
        }
        var maxSrcCoord = JavaCompat.NumberLongValue(Math.Pow(2, BitsPerCoordinate)) - 1;
        var maxSrcColor = JavaCompat.NumberLongValue(Math.Pow(2, BitsPerComponent)) - 1;
        using (Stream imageStream = ((COSStream)dict).CreateInputStream())
        using (var mciis = new ImageInputStream(imageStream)) {
            // Two rows can be the whole stream, so not even those are kept. Each vertex starts
            // on a byte, so its place is known.
            var vertexBytes = VertexBytes;
            var rowNum = numPerRow < 2 ? 0 : mciis.Bytes.Length / vertexBytes / numPerRow;
            for (long i = 0; i < rowNum - 1; i++) {
                var vertex1 = VertexAt(i * numPerRow);
                var vertex3 = VertexAt((i + 1) * numPerRow);
                for (int j = 1; j < numPerRow; j++) {
                    PageBudget.Check();
                    var vertex2 = VertexAt(i * numPerRow + j);
                    var vertex4 = VertexAt((i + 1) * numPerRow + j);
                    yield return Triangle(vertex1, vertex2, vertex3);
                    yield return Triangle(vertex2, vertex3, vertex4);
                    vertex1 = vertex2;
                    vertex3 = vertex4;
                }
            }

            Vertex VertexAt(long index) {
                mciis.Seek(index * vertexBytes);
                return ReadVertex(
                    mciis,
                    maxSrcCoord,
                    maxSrcColor,
                    rangeX,
                    rangeY,
                    colRange,
                    matrix,
                    xform
                );
            }
        }
    }

    static ShadedTriangle Triangle(Vertex a, Vertex b, Vertex c) =>
        new ShadedTriangle(
            new Point2D[] { a.point, b.point, c.point },
            new float[][] { a.color, b.color, c.color }
        );
}
