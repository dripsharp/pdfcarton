// Mechanically translated from: org/apache/pdfbox/rendering/SoftMask.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.IO;
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.PdModel.Common.Function;
using DripSharp.PdfCarton.PdModel.Graphics.Color;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;
using SkiaSharp;

namespace DripSharp.PdfCarton.Rendering;

class SoftMask : IPaint {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(SoftMask));

    static readonly ColorModel ARGB_COLOR_MODEL = DrawingHelpers.GetColorModel(
        DrawingHelpers.CreateBitmap(1, 1, DrawingHelpers.TYPE_INT_ARGB)
    );

    readonly IPaint paint = null;

    readonly Bitmap mask = null;

    readonly SKRect bboxDevice = default;

    int bc;

    readonly PDFunction transferFunction = null;

    internal SoftMask(
        IPaint paint,
        Bitmap mask,
        SKRect bboxDevice,
        PDColor backdropColor,
        PDFunction transferFunction
    ) {
        this.bc = 0;

        this.paint = paint;
        this.mask = mask;
        this.bboxDevice = bboxDevice;
        if (transferFunction is PDFunctionTypeIdentity) {
            this.transferFunction = null;
        } else {
            this.transferFunction = transferFunction;
        }
        if (backdropColor != null) {
            try {
                var color = DrawingHelpers.ColorFromRgb(backdropColor.ToRGB());
                this.bc = (299 * color.Red + 587 * color.Green + 114 * color.Blue) / 1000;
            } catch (IOException ex) {
                LOG.LogDebug(ex, "Couldn't convert backdropColor to RGB - keeping default");
            }
        }
    }

    public virtual IPaintContext CreateContext(
        ColorModel cm,
        SKRectI deviceBounds,
        SKRect userBounds,
        SKMatrix xform,
        RenderingHints hints
    ) {
        var ctx = this.paint.CreateContext(cm, deviceBounds, userBounds, xform, hints);
        return new SoftPaintContext(ctx, this);
    }

    public virtual int Transparency => Drawing.Transparency.TRANSLUCENT;

    internal class SoftPaintContext : IPaintContext {
        internal readonly IPaintContext context = null;

        // What each gray of the mask multiplies alpha by, NaN until it is known.
        readonly float[] factors = new float[256];

        // The pixels and the mask of a row, reused from tile to tile.
        int[] row = new int[0];

        int[] gray = new int[0];

        internal SoftPaintContext(IPaintContext context, SoftMask __outer) {
            this.outer = __outer;

            this.context = context;
            for (int g = 0; g < this.factors.Length; g++) {
                this.factors[g] = __outer.transferFunction != null ? float.NaN : g / 255.0F;
            }
        }

        public virtual ColorModel ColorModel => ARGB_COLOR_MODEL;

        public virtual Raster GetRaster(int x1, int y1, int w, int h) {
            var contextRaster = this.context.GetRaster(x1, y1, w, h);
            var contextRasterColorModel = this.context.ColorModel;
            var outputRaster = ColorModel.CreateCompatibleWritableRaster(w, h);
            x1 = x1 - JavaCompat.NumberIntValue(this.outer.bboxDevice.Left);
            y1 = y1 - JavaCompat.NumberIntValue(this.outer.bboxDevice.Top);
            var maskRaster = DrawingHelpers.GetRaster(this.outer.mask);
            var outside = this.outer.bc / 255.0F;
            if (this.gray.Length < w) {
                this.gray = new int[w];
                this.row = new int[(w * 4)];
            }
            var row = this.row;
            var gray = this.gray;
            object pixel = null;
            var readsSamples = contextRasterColorModel.ReadsSrgbSamples(contextRaster);
            // The columns the mask covers.
            var left = Math.Min(w, Math.Max(0, -x1));
            var right = Math.Max(left, Math.Min(w, maskRaster.Width - x1));
            for (int y = 0; y < h; y++) {
                if (readsSamples) {
                    contextRaster.GetPixels(0, y, w, 1, row);
                } else {
                    for (int x = 0; x < w; x++) {
                        pixel = contextRaster.GetDataElements(x, y, pixel);
                        var argb = contextRasterColorModel.GetRgb(pixel);
                        row[x * 4] = (argb >> 16) & 255;
                        row[x * 4 + 1] = (argb >> 8) & 255;
                        row[x * 4 + 2] = argb & 255;
                        row[x * 4 + 3] = (argb >> 24) & 255;
                    }
                }
                var covered = right > left && y1 + y >= 0 && y1 + y < maskRaster.Height;
                if (covered) {
                    maskRaster.GetSamples(x1 + left, y1 + y, right - left, 1, 0, gray);
                }
                for (int x = 0; x < w; x++) {
                    var factor = outside;
                    if (covered && x >= left && x < right) {
                        var g = gray[x - left];
                        factor = this.factors[g];
                        if (float.IsNaN(factor)) {
                            factor = Transfer(g, outside);
                            this.factors[g] = factor;
                        }
                    }
                    row[x * 4 + 3] = JavaCompat.MathRoundFloat(row[x * 4 + 3] * factor);
                }
                outputRaster.SetPixels(0, y, w, 1, row);
            }
            return outputRaster;
        }

        float Transfer(int gray, float outside) {
            try {
                return this.outer.transferFunction.Eval(new float[] { gray / 255.0F })[0];
            } catch (IOException ex) {
                LOG.LogDebug(ex, "Couldn't apply transferFunction - treating as outside");
                return outside;
            }
        }

        public virtual void Dispose() {
            this.context.Dispose();
        }

        readonly SoftMask outer;
    }
}
