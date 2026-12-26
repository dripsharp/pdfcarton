// Mechanically translated from: org/apache/pdfbox/pdmodel/graphics/shading/RadialShadingContext.java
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

class RadialShadingContext : ShadingContext {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(RadialShadingContext));

    PDShadingType3 radialShadingType = null;

    readonly float[] coords = null;

    readonly float[] domain = null;

    readonly bool[] extend = null;

    readonly double x1x0 = default;

    readonly double y1y0 = default;

    readonly double r1r0 = default;

    readonly double r0pow2 = default;

    readonly float d1d0 = default;

    readonly double denom = default;

    readonly int factor = default;

    readonly int[] colorTable = null;

    SKMatrix rat = default;

    public RadialShadingContext(
        PDShadingType3 shading,
        ColorModel colorModel,
        SKMatrix xform,
        Matrix matrix,
        SKRectI deviceBounds
    )
        : base(shading, colorModel, xform, matrix) {
        this.radialShadingType = shading;
        this.coords = shading.Coords.ToFloatArray();
        if (this.radialShadingType.Domain != null) {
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
        this.x1x0 = this.coords[3] - this.coords[0];
        this.y1y0 = this.coords[4] - this.coords[1];
        this.r1r0 = this.coords[5] - this.coords[2];
        this.r0pow2 = Math.Pow(this.coords[2], 2);
        this.denom = Math.Pow(this.x1x0, 2) + Math.Pow(this.y1y0, 2) - Math.Pow(this.r1r0, 2);
        this.d1d0 = this.domain[1] - this.domain[0];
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
            var values = this.radialShadingType.EvalFunction(this.domain[0]);
            map[0] = ConvertToRGB(values);
        } else {
            for (int i = 0; i <= this.factor; i++) {
                var t = this.domain[0] + this.d1d0 * i / this.factor;
                var values = this.radialShadingType.EvalFunction(t);
                map[i] = ConvertToRGB(values);
            }
        }
        return map;
    }

    public override void Dispose() {
        base.Dispose();
        this.radialShadingType = null;
    }

    public override Raster GetRaster(int x, int y, int w, int h) {
        var raster = ColorModel.CreateCompatibleWritableRaster(w, h);
        float inputValue = -1;
        bool useBackground;
        var data = new int[(w * h * 4)];
        var values = new float[2];
        for (int j = 0; j < h; j++) {
            PageBudget.Check();
            for (int i = 0; i < w; i++) {
                values[0] = x + i;
                values[1] = y + j;
                DrawingHelpers.TransformPoints(this.rat, values, 0, values, 0, 1);
                useBackground = false;
                var inputValues = CalculateInputValues(values[0], values[1]);
                if (float.IsNaN(inputValues[0]) && float.IsNaN(inputValues[1])) {
                    if (Background == null) {
                        continue;
                    }
                    useBackground = true;
                } else {
                    if (inputValues[0] >= 0 && inputValues[0] <= 1) {
                        if (inputValues[1] >= 0 && inputValues[1] <= 1) {
                            inputValue = Math.Max(inputValues[0], inputValues[1]);
                        } else {
                            inputValue = inputValues[0];
                        }
                    } else {
                        if (inputValues[1] >= 0 && inputValues[1] <= 1) {
                            inputValue = inputValues[1];
                        } else {
                            if (this.extend[0] && this.extend[1]) {
                                inputValue = Math.Max(inputValues[0], inputValues[1]);
                            } else {
                                if (this.extend[0]) {
                                    inputValue = inputValues[0];
                                } else {
                                    if (this.extend[1]) {
                                        inputValue = inputValues[1];
                                    } else {
                                        if (Background != null) {
                                            useBackground = true;
                                        } else {
                                            continue;
                                        }
                                    }
                                }
                            }
                        }
                    }
                    if (inputValue > 1) {
                        if (this.extend[1] && this.coords[5] > 0) {
                            inputValue = 1;
                        } else {
                            if (Background == null) {
                                continue;
                            }
                            useBackground = true;
                        }
                    } else {
                        if (inputValue < 0) {
                            if (this.extend[0] && this.coords[2] > 0) {
                                inputValue = 0;
                            } else {
                                if (Background == null) {
                                    continue;
                                }
                                useBackground = true;
                            }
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

    float[] CalculateInputValues(double x, double y) {
        var p = -(x - this.coords[0]) * this.x1x0
            - (y - this.coords[1]) * this.y1y0
            - this.coords[2] * this.r1r0;
        var q = Math.Pow(x - this.coords[0], 2) + Math.Pow(y - this.coords[1], 2) - this.r0pow2;
        var root = Math.Sqrt(p * p - this.denom * q);
        var root1 = (float)((-p + root) / this.denom);
        var root2 = (float)((-p - root) / this.denom);
        if (this.denom < 0) {
            return new float[] { root1, root2 };
        } else {
            return new float[] { root2, root1 };
        }
    }

    public virtual float[] Coords => this.coords;

    public virtual float[] Domain => this.domain;

    public virtual bool[] Extend => this.extend;

    public virtual PDFunction Function => this.radialShadingType.Function;
}
