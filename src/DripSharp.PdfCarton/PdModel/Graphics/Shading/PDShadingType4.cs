// Mechanically translated from: org/apache/pdfbox/pdmodel/graphics/shading/PDShadingType4.java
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

public class PDShadingType4 : PDTriangleBasedShadingType {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(PDShadingType4));

    public PDShadingType4(COSDictionary shadingDictionary) : base(shadingDictionary) { }

    public override int ShadingType => PDShading.ShadingType4;

    public virtual int BitsPerFlag {
        get => COSObject.GetInt(COSName.BitsPerFlag, -1);
        set => COSObject.SetInt(COSName.BitsPerFlag, value);
    }

    public override IPaint ToPaint(Matrix matrix) {
        return new Type4ShadingPaint(this, matrix);
    }

    internal override IEnumerable<ShadedTriangle> ReadTriangles(SKMatrix xform, Matrix matrix) {
        var bitsPerFlag = BitsPerFlag;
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
            byte flag = (byte)0;
            try {
                flag = (byte)(mciis.ReadBits(bitsPerFlag) & 3);
            } catch (EndOfStreamException ex) {
                LOG.LogError("{Ex}", ex);
            }
            Func<Vertex> readVertex = () =>
                ReadVertex(
                    mciis,
                    maxSrcCoord,
                    maxSrcColor,
                    rangeX,
                    rangeY,
                    colRange,
                    matrix,
                    xform
                );
            Func<long> readFlag = () => mciis.ReadBits(bitsPerFlag);
            ShadedTriangle triangle = null;
            while (true) {
                PageBudget.Check();
                try {
                    triangle = ReadTriangle(flag, triangle, readVertex, readFlag);
                } catch (EndOfStreamException) {
                    triangle = null;
                }
                if (triangle == null) {
                    yield break;
                }
                yield return triangle;
                try {
                    flag = (byte)(mciis.ReadBits(bitsPerFlag) & 3);
                } catch (EndOfStreamException) {
                    yield break;
                }
            }
        }
    }

    // Null if the flag does not allow another triangle.
    static ShadedTriangle ReadTriangle(
        byte flag,
        ShadedTriangle previous,
        Func<Vertex> readVertex,
        Func<long> readFlag
    ) {
        switch (flag) {
            case (byte)0:
                var p0 = readVertex();
                flag = (byte)(readFlag() & 3);
                if (flag != 0) {
                    LOG.LogError("bad triangle: {Flag}", (sbyte)flag);
                }
                var p1 = readVertex();
                readFlag();
                if (flag != 0) {
                    LOG.LogError("bad triangle: {Flag}", (sbyte)flag);
                }
                var p2 = readVertex();
                return new ShadedTriangle(
                    new Point2D[] { p0.point, p1.point, p2.point },
                    new float[][] { p0.color, p1.color, p2.color }
                );
            case (byte)1:
            case (byte)2:
                if (previous == null) {
                    LOG.LogError("broken data stream: 0, aborting");
                    return null;
                }
                var next = readVertex();
                var shared = flag == 1 ? 1 : 0;
                return new ShadedTriangle(
                    new Point2D[] { previous.Corner[shared], previous.Corner[2], next.point },
                    new float[][] { previous.Color[shared], previous.Color[2], next.color }
                );
            default:
                LOG.LogError("bad flag {Flag}, aborting", (sbyte)flag);
                return null;
        }
    }
}
