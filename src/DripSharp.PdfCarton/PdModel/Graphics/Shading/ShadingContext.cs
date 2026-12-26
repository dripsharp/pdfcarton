// Mechanically translated from: org/apache/pdfbox/pdmodel/graphics/shading/ShadingContext.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.PdModel.Graphics.Color;
using DripSharp.PdfCarton.Util;
using DripSharp.Runtime;
using SkiaSharp;

namespace DripSharp.PdfCarton.PdModel.Graphics.Shading;

abstract class ShadingContext : IPaintContext {
    float[] background = null;

    int rgbBackground = default;

    readonly PDShading shading = null;

    ColorModel outputColorModel = null;

    PDColorSpace shadingColorSpace = null;

    public ShadingContext(PDShading shading, ColorModel cm, SKMatrix xform, Matrix matrix) {
        this.shading = shading;
        this.shadingColorSpace = shading.ColorSpace;
        var outputCS = DrawingHelpers.GetColorSpace(ColorSpace.CS_sRGB);
        this.outputColorModel = DrawingHelpers.ComponentColorModel(
            outputCS,
            true,
            false,
            Transparency.TRANSLUCENT,
            DrawingHelpers.DATA_BUFFER_TYPE_BYTE
        );
        var bg = shading.Background;
        if (bg != null) {
            this.background = bg.ToFloatArray();
            this.rgbBackground = ConvertToRGB(this.background);
        }
    }

    internal virtual PDColorSpace ShadingColorSpace => this.shadingColorSpace;

    internal virtual PDShading Shading => this.shading;

    internal virtual float[] Background => this.background;

    internal virtual int RgbBackground => this.rgbBackground;

    internal int ConvertToRGB(float[] values) {
        int normRGBValues;
        var rgbValues = this.shadingColorSpace.ToRGB(values);
        normRGBValues = JavaCompat.NumberIntValue(rgbValues[0] * 255);
        normRGBValues |= JavaCompat.NumberIntValue(rgbValues[1] * 255) << 8;
        normRGBValues |= JavaCompat.NumberIntValue(rgbValues[2] * 255) << 16;
        return normRGBValues;
    }

    public virtual ColorModel ColorModel => this.outputColorModel;

    public virtual void Dispose() {
        this.outputColorModel = null;
        this.shadingColorSpace = null;
    }

    public abstract Raster GetRaster(int x, int y, int width, int height);
}
