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

    internal override IList<ShadedTriangle> CollectTriangles(SKMatrix xform, Matrix matrix) {
        var bitsPerFlag = BitsPerFlag;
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
        var colRange = new PDRange[NumberOfColorComponents];
        for (int i = 0; i < colRange.Length; ++i) {
            colRange[i] = GetDecodeForParameter(2 + i);
            if (colRange[i] == null) {
                throw new IOException("Range missing in shading /Decode entry");
            }
        }
        IList<ShadedTriangle> list = new List<ShadedTriangle>();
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
            bool eof = false;
            while (!eof) {
                PageBudget.Check();
                Vertex p0;
                Vertex p1;
                Vertex p2;
                Point2D[] ps;
                float[][] cs;
                int lastIndex;
                try {
                    switch (flag) {
                        case var __case_150_30_0 when __case_150_30_0 == (byte)0:
                            p0 = ReadVertex(
                                mciis,
                                maxSrcCoord,
                                maxSrcColor,
                                rangeX,
                                rangeY,
                                colRange,
                                matrix,
                                xform
                            );
                            flag = (byte)(mciis.ReadBits(bitsPerFlag) & 3);
                            if (flag != 0) {
                                LOG.LogError("bad triangle: {Flag}", (sbyte)flag);
                            }
                            p1 = ReadVertex(
                                mciis,
                                maxSrcCoord,
                                maxSrcColor,
                                rangeX,
                                rangeY,
                                colRange,
                                matrix,
                                xform
                            );
                            mciis.ReadBits(bitsPerFlag);
                            if (flag != 0) {
                                LOG.LogError("bad triangle: {Flag}", (sbyte)flag);
                            }
                            p2 = ReadVertex(
                                mciis,
                                maxSrcCoord,
                                maxSrcColor,
                                rangeX,
                                rangeY,
                                colRange,
                                matrix,
                                xform
                            );
                            ps = new Point2D[] { p0.point, p1.point, p2.point };
                            cs = new float[][] { p0.color, p1.color, p2.color };
                            list.Add(new ShadedTriangle(ps, cs));
                            flag = (byte)(mciis.ReadBits(bitsPerFlag) & 3);
                            break;
                        case var __case_172_30_0 when __case_172_30_0 == (byte)1:
                        case var __case_173_30_0 when __case_173_30_0 == (byte)2:
                            lastIndex = list.Count - 1;
                            if (lastIndex < 0) {
                                LOG.LogError("broken data stream: {List}, aborting", list.Count);
                                eof = true;
                            } else {
                                var preTri = list[lastIndex];
                                p2 = ReadVertex(
                                    mciis,
                                    maxSrcCoord,
                                    maxSrcColor,
                                    rangeX,
                                    rangeY,
                                    colRange,
                                    matrix,
                                    xform
                                );
                                ps = new Point2D[] {
                                    flag == 1 ? preTri.Corner[1] : preTri.Corner[0],
                                    preTri.Corner[2],
                                    p2.point,
                                };
                                cs = new float[][] {
                                    flag == 1 ? preTri.Color[1] : preTri.Color[0],
                                    preTri.Color[2],
                                    p2.color,
                                };
                                list.Add(new ShadedTriangle(ps, cs));
                                flag = (byte)(mciis.ReadBits(bitsPerFlag) & 3);
                            }
                            break;
                        default:
                            LOG.LogError("bad flag {Flag}, aborting", (sbyte)flag);
                            eof = true;
                            break;
                    }
                } catch (EndOfStreamException) {
                    eof = true;
                }
            }
        }
        return list;
    }
}
