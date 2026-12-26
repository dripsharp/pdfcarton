// Mechanically translated from: org/apache/pdfbox/pdmodel/graphics/shading/PDMeshBasedShadingType.java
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
using Microsoft.Extensions.Logging;
using SkiaSharp;

namespace DripSharp.PdfCarton.PdModel.Graphics.Shading;

public abstract class PDMeshBasedShadingType : PDShadingType4 {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(PDMeshBasedShadingType));

    internal PDMeshBasedShadingType(COSDictionary shadingDictionary) : base(shadingDictionary) { }

    internal IList<Patch> CollectPatches(SKMatrix xform, Matrix matrix, int controlPoints) {
        var dict = COSObject;
        if (dict is not COSStream) {
            return Array.Empty<Patch>();
        }
        var rangeX = GetDecodeForParameter(0);
        var rangeY = GetDecodeForParameter(1);
        if (rangeX == null
            || rangeY == null
            || JavaCompat.CompareFloat(rangeX.Min, rangeX.Max) == 0
            || JavaCompat.CompareFloat(rangeY.Min, rangeY.Max) == 0
        ) {
            return Array.Empty<Patch>();
        }
        var bitsPerFlag = BitsPerFlag;
        // Without any bits the end of the data is never reached.
        if (BitsPerCoordinate <= 0 || BitsPerComponent <= 0) {
            throw new IOException("nothing to read, check bitsPerCoordinate and bitsPerColorComponent");
        }
        var colRange = new PDRange[NumberOfColorComponents];
        for (int i = 0; i < colRange.Length; ++i) {
            colRange[i] = GetDecodeForParameter(2 + i);
            if (colRange[i] == null) {
                throw new IOException("Range missing in shading /Decode entry");
            }
        }
        IList<Patch> list = new List<Patch>();
        var maxSrcCoord = JavaCompat.NumberLongValue(Math.Pow(2, BitsPerCoordinate)) - 1;
        var maxSrcColor = JavaCompat.NumberLongValue(Math.Pow(2, BitsPerComponent)) - 1;
        using (Stream imageStream = ((COSStream)dict).CreateInputStream())
        using (var mciis = new ImageInputStream(imageStream)) {
            var implicitEdge = new Point2D[4];
            var implicitCornerColor = JavaCompat.NewJaggedArray<float>(2, colRange.Length);
            byte flag = (byte)0;
            try {
                flag = (byte)(mciis.ReadBits(bitsPerFlag) & 3);
            } catch (EndOfStreamException ex) {
                LOG.LogError("{Ex}", ex);
                return list;
            }
            bool eof = false;
            while (!eof) {
                PageBudget.Check();
                try {
                    var isFree = flag == 0;
                    var current = ReadPatch(
                        mciis,
                        isFree,
                        implicitEdge,
                        implicitCornerColor,
                        maxSrcCoord,
                        maxSrcColor,
                        rangeX,
                        rangeY,
                        colRange,
                        matrix,
                        xform,
                        controlPoints
                    );
                    if (current == null) {
                        break;
                    }
                    list.Add(current);
                    flag = (byte)(mciis.ReadBits(bitsPerFlag) & 3);
                    switch (flag) {
                        case var __case_128_30_0 when __case_128_30_0 == (byte)0:
                            break;
                        case var __case_130_30_0 when __case_130_30_0 == (byte)1:
                            implicitEdge = current.GetFlag1Edge();
                            implicitCornerColor = current.GetFlag1Color();
                            break;
                        case var __case_134_30_0 when __case_134_30_0 == (byte)2:
                            implicitEdge = current.GetFlag2Edge();
                            implicitCornerColor = current.GetFlag2Color();
                            break;
                        case var __case_138_30_0 when __case_138_30_0 == (byte)3:
                            implicitEdge = current.GetFlag3Edge();
                            implicitCornerColor = current.GetFlag3Color();
                            break;
                        default:
                            LOG.LogWarning("bad flag: {Flag}", (sbyte)flag);
                            break;
                    }
                } catch (EndOfStreamException) {
                    eof = true;
                }
            }
        }
        return list;
    }

    internal virtual Patch ReadPatch(
        ImageInputStream input,
        bool isFree,
        Point2D[] implicitEdge,
        float[][] implicitCornerColor,
        long maxSrcCoord,
        long maxSrcColor,
        PDRange rangeX,
        PDRange rangeY,
        PDRange[] colRange,
        Matrix matrix,
        SKMatrix xform,
        int controlPoints
    ) {
        var numberOfColorComponents = NumberOfColorComponents;
        var color = JavaCompat.NewJaggedArray<float>(4, numberOfColorComponents);
        var points = new Point2D[controlPoints];
        int pStart = 4;
        int cStart = 2;
        if (isFree) {
            pStart = 0;
            cStart = 0;
        } else {
            points[0] = implicitEdge[0];
            points[1] = implicitEdge[1];
            points[2] = implicitEdge[2];
            points[3] = implicitEdge[3];
            for (int i = 0; i < numberOfColorComponents; i++) {
                color[0][i] = implicitCornerColor[0][i];
                color[1][i] = implicitCornerColor[1][i];
            }
        }
        try {
            var bitsPerCoordinate = BitsPerCoordinate;
            for (int i = pStart; i < controlPoints; i++) {
                var x = input.ReadBits(bitsPerCoordinate);
                var y = input.ReadBits(bitsPerCoordinate);
                var px = Interpolate(x, maxSrcCoord, rangeX.Min, rangeX.Max);
                var py = Interpolate(y, maxSrcCoord, rangeY.Min, rangeY.Max);
                var p = matrix.TransformPoint(px, py);
                DrawingHelpers.TransformPoint(xform, p, p);
                points[i] = p;
            }
            var bitsPerComponent = BitsPerComponent;
            for (int i = cStart; i < 4; i++) {
                for (int j = 0; j < numberOfColorComponents; j++) {
                    var c = input.ReadBits(bitsPerComponent);
                    color[i][j] = Interpolate(c, maxSrcColor, colRange[j].Min, colRange[j].Max);
                }
            }
        } catch (EndOfStreamException ex) {
            LOG.LogDebug(ex, "EOF");
            return null;
        }
        return GeneratePatch(points, color);
    }

    protected internal abstract Patch GeneratePatch(Point2D[] points, float[][] color);

    public abstract override SKRect GetBounds(SKMatrix xform, Matrix matrix);

    internal virtual SKRect GetBounds(SKMatrix xform, Matrix matrix, int controlPoints) {
        SKRect bounds = default;
        foreach (var patch in CollectPatches(xform, matrix, controlPoints)) {
            foreach (var shadedTriangle in patch.ListOfTriangles) {
                if (bounds == default) {
                    bounds = DrawingHelpers.Rectangle(
                        shadedTriangle.Corner[0].X,
                        shadedTriangle.Corner[0].Y,
                        0,
                        0
                    );
                }
                DrawingHelpers.AddPoint(ref bounds, shadedTriangle.Corner[0]);
                DrawingHelpers.AddPoint(ref bounds, shadedTriangle.Corner[1]);
                DrawingHelpers.AddPoint(ref bounds, shadedTriangle.Corner[2]);
            }
        }
        return bounds;
    }
}
