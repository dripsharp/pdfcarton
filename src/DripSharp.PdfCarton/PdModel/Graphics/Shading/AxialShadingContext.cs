// Mechanically translated from: org/apache/pdfbox/pdmodel/graphics/shading/AxialShadingContext.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.PdModel.Common.Function;
using DripSharp.PdfCarton.Util;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;
using SkiaSharp;

namespace DripSharp.PdfCarton.PdModel.Graphics.Shading;

class AxialShadingContext : ShadingContext {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(AxialShadingContext));

    PDShadingType2 axialShadingType = null;

    readonly float[] coords = null;

    readonly float[] domain = null;

    readonly bool[] extend = null;

    readonly double x1x0 = default;

    readonly double y1y0 = default;

    readonly float d1d0 = default;

    readonly double denom = default;

    readonly int factor = default;

    readonly int[] colorTable = null;

    SKMatrix rat = default;

    public AxialShadingContext(
        PDShadingType2 shading,
        ColorModel colorModel,
        SKMatrix xform,
        Matrix matrix,
        SKRectI deviceBounds
    )
        : base(shading, colorModel, xform, matrix) {
        this.axialShadingType = shading;
        this.coords = shading.Coords.ToFloatArray();
        if (shading.Domain != null) {
            this.domain = shading.Domain.ToFloatArray();
        } else {
            this.domain = new float[] { 0, 1 };
        }
        var extendValues = shading.Extend;
        if (extendValues != null) {
            this.extend = new bool[2];
            this.extend[0] = ((COSBoolean)extendValues.GetObject(0)).Value;
            this.extend[1] = ((COSBoolean)extendValues.GetObject(1)).Value;
        } else {
            this.extend = new bool[] { false, false };
        }
        this.x1x0 = this.coords[2] - this.coords[0];
        this.y1y0 = this.coords[3] - this.coords[1];
        this.d1d0 = this.domain[1] - this.domain[0];
        this.denom = Math.Pow(this.x1x0, 2) + Math.Pow(this.y1y0, 2);
        try {
            this.rat = DrawingHelpers.CreateInverse(matrix.CreateAffineTransform());
            DrawingHelpers.ConcatenateInPlace(ref this.rat, DrawingHelpers.CreateInverse(xform));
        } catch (InvalidOperationException ex) {
            LOG.LogError(ex, "{Message}, matrix: {Matrix}", ex.Message, matrix);
            this.rat = DrawingHelpers.Identity();
        }
        var shadingToDevice = xform;
        DrawingHelpers.ConcatenateInPlace(ref shadingToDevice, matrix.CreateAffineTransform());
        var dist = Math.Sqrt(
            Math.Pow(deviceBounds.Right - deviceBounds.Left, 2)
                + Math.Pow(deviceBounds.Bottom - deviceBounds.Top, 2)
        );
        this.factor = JavaCompat.NumberIntValue(Math.Ceiling(dist));
        this.colorTable = CalcColorTable();
    }

    int[] CalcColorTable() {
        var map = new int[(this.factor + 1)];
        if (this.factor == 0 || JavaCompat.CompareFloat(this.d1d0, 0) == 0) {
            var values = this.axialShadingType.EvalFunction(this.domain[0]);
            map[0] = ConvertToRGB(values);
        } else {
            for (int i = 0; i <= this.factor; i++) {
                var t = this.domain[0] + this.d1d0 * i / this.factor;
                var values = this.axialShadingType.EvalFunction(t);
                map[i] = ConvertToRGB(values);
            }
        }
        return map;
    }

    public override void Dispose() {
        base.Dispose();
        this.axialShadingType = null;
    }

    public override Raster GetRaster(int x, int y, int w, int h) {
        var raster = ColorModel.CreateCompatibleWritableRaster(w, h);
        bool useBackground;
        var data = new int[(w * h * 4)];
        var values = new float[2];
        for (int j = 0; j < h; j++) {
            PageBudget.Check();
            for (int i = 0; i < w; i++) {
                useBackground = false;
                values[0] = x + i;
                values[1] = y + j;
                DrawingHelpers.TransformPoints(this.rat, values, 0, values, 0, 1);
                var inputValue = this.x1x0 * (values[0] - this.coords[0])
                    + this.y1y0 * (values[1] - this.coords[1]);
                if (JavaCompat.CompareDouble(this.denom, 0) == 0) {
                    if (Background == null) {
                        continue;
                    }
                    useBackground = true;
                } else {
                    inputValue /= this.denom;
                }
                if (inputValue < 0) {
                    if (this.extend[0]) {
                        inputValue = this.domain[0];
                    } else {
                        if (Background == null) {
                            continue;
                        }
                        useBackground = true;
                    }
                } else {
                    if (inputValue > 1) {
                        if (this.extend[1]) {
                            inputValue = this.domain[1];
                        } else {
                            if (Background == null) {
                                continue;
                            }
                            useBackground = true;
                        }
                    }
                }
                int value;
                if (useBackground) {
                    value = RgbBackground;
                } else {
                    var key = JavaCompat.NumberIntValue(inputValue * this.factor);
                    value = this.colorTable[key];
                }
                var index = (j * w + i) * 4;
                data[index] = value & 255;
                value >>= 8;
                data[index + 1] = value & 255;
                value >>= 8;
                data[index + 2] = value & 255;
                data[index + 3] = 255;
            }
        }
        raster.SetPixels(0, 0, w, h, data);
        return raster;
    }

    public virtual float[] Coords => this.coords;

    public virtual float[] Domain => this.domain;

    public virtual bool[] Extend => this.extend;

    public virtual PDFunction Function => this.axialShadingType.Function;
}
