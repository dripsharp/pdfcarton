// Mechanically translated from: org/apache/pdfbox/pdmodel/graphics/shading/TriangleBasedShadingContext.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.Util;
using SkiaSharp;

namespace DripSharp.PdfCarton.PdModel.Graphics.Shading;

abstract class TriangleBasedShadingContext : ShadingContext {
    int[][] pixelTableArray = null;

    int xOffset;

    int yOffset;

    internal TriangleBasedShadingContext(
        PDShading shading,
        ColorModel cm,
        SKMatrix xform,
        Matrix matrix
    )
        : base(shading, cm, xform, matrix) {
        this.xOffset = 0;
        this.yOffset = 0;
    }

    protected internal void CreatePixelTable(SKRectI deviceBounds) {
        this.xOffset = -deviceBounds.Left;
        this.yOffset = -deviceBounds.Top;
        this.pixelTableArray = CalcPixelTableArray(deviceBounds);
    }

    protected internal abstract IDictionary<PixelPoint, int> CalcPixelTable(SKRectI deviceBounds);

    protected internal abstract int[][] CalcPixelTableArray(SKRectI deviceBounds);

    protected internal virtual void CalcPixelTable(
        IEnumerable<ShadedTriangle> triangleList,
        IDictionary<PixelPoint, int> map,
        SKRectI deviceBounds
    ) { }

    protected internal virtual int[][] CalcPixelTable(
        IEnumerable<ShadedTriangle> triangleList,
        int[][] array,
        SKRectI deviceBounds
    ) {
        foreach (var tri in triangleList) {
            PageBudget.Check();
            var degree = tri.Deg;
            if (degree == 2) {
                AddLinePoints(tri.Line, array);
            } else {
                var boundary = tri.Boundary;
                boundary[0] = Math.Max(boundary[0], deviceBounds.Left);
                boundary[1] = Math.Min(boundary[1], deviceBounds.Left + deviceBounds.Width);
                boundary[2] = Math.Max(boundary[2], deviceBounds.Top);
                boundary[3] = Math.Min(boundary[3], deviceBounds.Top + deviceBounds.Height);
                for (int x = boundary[0]; x <= boundary[1]; x++) {
                    PageBudget.Check();
                    for (int y = boundary[2]; y <= boundary[3]; y++) {
                        if (tri.Contains(x, y)) {
                            AddValueToArray(
                                x,
                                y,
                                EvalFunctionAndConvertToRGB(tri.CalcColor(x, y)),
                                array
                            );
                        }
                    }
                }
                AddLinePoints(tri.GetEdge(0, 1), array);
                AddLinePoints(tri.GetEdge(1, 2), array);
                AddLinePoints(tri.GetEdge(2, 0), array);
            }
        }
        return array;
    }

    void AddLinePoints(Line line, int[][] array) {
        int count = 0;
        foreach ((int x, int y) in line.Points) {
            // A corner can be billions of pixels away.
            if ((++count & 0xFFFF) == 0) {
                PageBudget.Check();
            }
            if (!IsInArray(x, y, array)) {
                continue;
            }
            AddValueToArray(x, y, EvalFunctionAndConvertToRGB(line.CalcColor(x, y)), array);
        }
    }

    void AddValueToArray(int x, int y, int value, int[][] array) {
        var xIndex = x + this.xOffset;
        var yIndex = y + this.yOffset;
        if (xIndex < 0 || yIndex < 0 || xIndex >= array.Length || yIndex >= array[0].Length) {
            return;
        }
        array[xIndex][yIndex] = value;
    }

    bool IsInArray(int x, int y, int[][] array) {
        var xIndex = x + this.xOffset;
        var yIndex = y + this.yOffset;
        return xIndex >= 0 && yIndex >= 0 && xIndex < array.Length && yIndex < array[0].Length;
    }

    int GetValueFromArray(int x, int y) {
        var xIndex = x + this.xOffset;
        var yIndex = y + this.yOffset;
        if (xIndex < 0
            || yIndex < 0
            || xIndex >= this.pixelTableArray.Length
            || yIndex >= this.pixelTableArray[0].Length
        ) {
            return -1;
        }
        return this.pixelTableArray[xIndex][yIndex];
    }

    int EvalFunctionAndConvertToRGB(float[] values) {
        if (Shading.Function != null) {
            values = Shading.EvalFunction(values);
        }
        return ConvertToRGB(values);
    }

    protected internal abstract bool IsDataEmpty { get; }

    public override Raster GetRaster(int x, int y, int w, int h) {
        var raster = ColorModel.CreateCompatibleWritableRaster(w, h);
        var data = new int[(w * h * 4)];
        if (!IsDataEmpty || Background != null) {
            for (int row = 0; row < h; row++) {
                for (int col = 0; col < w; col++) {
                    var value = GetValueFromArray(x + col, y + row);
                    if (value >= 0) {
                        var index = (row * w + col) * 4;
                        data[index] = value & 255;
                        value >>= 8;
                        data[index + 1] = value & 255;
                        value >>= 8;
                        data[index + 2] = value & 255;
                        data[index + 3] = 255;
                    }
                }
            }
        }
        raster.SetPixels(0, 0, w, h, data);
        return raster;
    }
}
