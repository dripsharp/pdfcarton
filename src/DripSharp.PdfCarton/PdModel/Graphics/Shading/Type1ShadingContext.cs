// Mechanically translated from: org/apache/pdfbox/pdmodel/graphics/shading/Type1ShadingContext.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.IO;
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.Util;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;
using SkiaSharp;

namespace DripSharp.PdfCarton.PdModel.Graphics.Shading;

class Type1ShadingContext : ShadingContext {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(Type1ShadingContext));

    PDShadingType1 type1ShadingType = null;

    SKMatrix rat = default;

    readonly float[] domain = null;

    // Once the function or the color space fails, the rest is left out. An exception for each pixel
    // took 38 seconds for a page at 300 DPI.
    bool failed;

    internal Type1ShadingContext(
        PDShadingType1 shading,
        ColorModel colorModel,
        SKMatrix xform,
        Matrix matrix
    )
        : base(shading, colorModel, xform, matrix) {
        this.type1ShadingType = shading;
        if (shading.Domain != null) {
            this.domain = shading.Domain.ToFloatArray();
        } else {
            this.domain = new float[] { 0, 1, 0, 1 };
        }
        try {
            this.rat = DrawingHelpers.CreateInverse(shading.Matrix.CreateAffineTransform());
            DrawingHelpers.ConcatenateInPlace(
                ref this.rat,
                DrawingHelpers.CreateInverse(matrix.CreateAffineTransform())
            );
            DrawingHelpers.ConcatenateInPlace(ref this.rat, DrawingHelpers.CreateInverse(xform));
        } catch (InvalidOperationException ex) {
            LOG.LogError(ex, "{Message}, matrix: {Matrix}", ex.Message, matrix);
            this.rat = DrawingHelpers.Identity();
        }
    }

    public override void Dispose() {
        base.Dispose();
        this.type1ShadingType = null;
    }

    public override Raster GetRaster(int x, int y, int w, int h) {
        var raster = ColorModel.CreateCompatibleWritableRaster(w, h);
        if (this.failed) {
            return raster;
        }
        var data = new int[(w * h * 4)];
        var values = new float[2];
        for (int j = 0; j < h; j++) {
            PageBudget.Check();
            for (int i = 0; i < w; i++) {
                var index = (j * w + i) * 4;
                bool useBackground = false;
                values[0] = x + i;
                values[1] = y + j;
                DrawingHelpers.TransformPoints(this.rat, values, 0, values, 0, 1);
                if (values[0] < this.domain[0]
                    || values[0] > this.domain[1]
                    || values[1] < this.domain[2]
                    || values[1] > this.domain[3]
                ) {
                    if (Background == null) {
                        continue;
                    }
                    useBackground = true;
                }
                float[] tmpValues;
                if (useBackground) {
                    tmpValues = Background;
                } else {
                    try {
                        tmpValues = this.type1ShadingType.EvalFunction(values);
                    } catch (IOException e) when (ExceptionFilters.CanHandle(e)) {
                        LOG.LogError(e, "error while processing a function");
                        this.failed = true;
                        return raster;
                    }
                }
                var shadingColorSpace = ShadingColorSpace;
                if (shadingColorSpace != null) {
                    try {
                        tmpValues = shadingColorSpace.ToRGB(tmpValues);
                    } catch (IOException e) when (ExceptionFilters.CanHandle(e)) {
                        LOG.LogError(e, "error processing color space");
                        this.failed = true;
                        return raster;
                    }
                }
                data[index] = JavaCompat.NumberIntValue(tmpValues[0] * 255);
                data[index + 1] = JavaCompat.NumberIntValue(tmpValues[1] * 255);
                data[index + 2] = JavaCompat.NumberIntValue(tmpValues[2] * 255);
                data[index + 3] = 255;
            }
        }
        raster.SetPixels(0, 0, w, h, data);
        return raster;
    }

    public virtual float[] Domain => this.domain;
}
