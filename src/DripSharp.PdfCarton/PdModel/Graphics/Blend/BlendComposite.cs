// Mechanically translated from: org/apache/pdfbox/pdmodel/graphics/blend/BlendComposite.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using DripSharp.PdfCarton.Drawing;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.PdModel.Graphics.Blend;

sealed class BlendComposite : IComposite {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(BlendComposite));

    public static IComposite GetInstance(BlendMode blendMode, float constantAlpha) {
        if (constantAlpha < 0) {
            LOG.LogWarning("using 0 instead of incorrect Alpha {ConstantAlpha}", constantAlpha);
            constantAlpha = 0;
        } else {
            if (constantAlpha > 1) {
                LOG.LogWarning("using 1 instead of incorrect Alpha {ConstantAlpha}", constantAlpha);
                constantAlpha = 1;
            }
        }
        if (blendMode == null) {
            throw new ArgumentException("blendMode parameter cannot be null");
        }
        if (blendMode == BlendMode.Normal) {
            return AlphaComposite.GetInstance(AlphaComposite.SRC_OVER, constantAlpha);
        } else {
            return new BlendComposite(blendMode, constantAlpha);
        }
    }

    readonly BlendMode blendMode = null;

    readonly float constantAlpha = default;

    BlendComposite(BlendMode blendMode, float constantAlpha) {
        this.blendMode = blendMode;
        this.constantAlpha = constantAlpha;
    }

    public ICompositeContext CreateContext(
        ColorModel srcColorModel,
        ColorModel dstColorModel,
        RenderingHints hints
    ) {
        return new BlendCompositeContext(srcColorModel, dstColorModel, this);
    }

    internal class BlendCompositeContext : ICompositeContext {
        internal readonly ColorModel srcColorModel = null;

        internal readonly ColorModel dstColorModel = null;

        internal BlendCompositeContext(
            ColorModel srcColorModel,
            ColorModel dstColorModel,
            BlendComposite __outer
        ) {
            this.outer = __outer;

            this.srcColorModel = srcColorModel;
            this.dstColorModel = dstColorModel;
        }

        public virtual void Dispose() { }

        public virtual void Compose(Raster src, Raster dstIn, Raster dstOut) {
            var x0 = src.MinX;
            var y0 = src.MinY;
            var width = Math.Min(Math.Min(src.Width, dstIn.Width), dstOut.Width);
            var height = Math.Min(Math.Min(src.Height, dstIn.Height), dstOut.Height);
            var x1 = x0 + width;
            var y1 = y0 + height;
            var dstInXShift = dstIn.MinX - x0;
            var dstInYShift = dstIn.MinY - y0;
            var dstOutXShift = dstOut.MinX - x0;
            var dstOutYShift = dstOut.MinY - y0;
            var srcColorSpace = this.srcColorModel.ColorSpace;
            var numSrcColorComponents = this.srcColorModel.NumberOfColorComponents;
            var numSrcComponents = src.NumberOfBands;
            var srcHasAlpha = numSrcComponents > numSrcColorComponents;
            var dstColorSpace = this.dstColorModel.ColorSpace;
            var numDstColorComponents = this.dstColorModel.NumberOfColorComponents;
            var numDstComponents = dstIn.NumberOfBands;
            var dstHasAlpha = numDstComponents > numDstColorComponents;
            var srcColorSpaceType = srcColorSpace.Type;
            var dstColorSpaceType = dstColorSpace.Type;
            var subtractive = dstColorSpaceType != ColorSpace.TYPE_RGB
                && dstColorSpaceType != ColorSpace.TYPE_GRAY;
            var blendModeIsSeparable = this.outer.blendMode.IsSeparableBlendMode;
            var needsColorConversion = !object.Equals(srcColorSpace, dstColorSpace);
            object srcPixel = null;
            object dstPixel = null;
            var srcComponents = new float[numSrcComponents];
            float[] dstComponents = null;
            var srcColor = new float[numSrcColorComponents];
            float[] srcConverted;
            float[] dstConverted;
            float[] rgbResult = blendModeIsSeparable ? (float[])null : new float[(dstHasAlpha ? 4 : 3)];
            for (int y = y0; y < y1; y++) {
                for (int x = x0; x < x1; x++) {
                    srcPixel = src.GetDataElements(x, y, srcPixel);
                    dstPixel = dstIn.GetDataElements(dstInXShift + x, dstInYShift + y, dstPixel);
                    srcComponents =
                        this.srcColorModel.GetNormalizedComponents(srcPixel, srcComponents, 0);
                    dstComponents =
                        this.dstColorModel.GetNormalizedComponents(dstPixel, dstComponents, 0);
                    float srcAlpha = srcHasAlpha ? srcComponents[numSrcColorComponents] : 1.0F;
                    float dstAlpha = dstHasAlpha ? dstComponents[numDstColorComponents] : 1.0F;
                    srcAlpha = srcAlpha * this.outer.constantAlpha;
                    var resultAlpha = dstAlpha + srcAlpha - srcAlpha * dstAlpha;
                    float srcAlphaRatio = resultAlpha > 0 ? srcAlpha / resultAlpha : 0;
                    if (blendModeIsSeparable) {
                        JavaCompat.ArrayCopy(srcComponents, 0, srcColor, 0, numSrcColorComponents);
                        if (needsColorConversion) {
                            var cieXYZ = srcColorSpace.ToCieXyz(srcColor);
                            srcConverted = dstColorSpace.FromCieXyz(cieXYZ);
                        } else {
                            srcConverted = srcColor;
                        }
                        for (int k = 0; k < numDstColorComponents; k++) {
                            var srcValue = srcConverted[k];
                            var dstValue = dstComponents[k];
                            if (subtractive) {
                                srcValue = 1 - srcValue;
                                dstValue = 1 - dstValue;
                            }
                            var value2 =
                                this.outer.blendMode.BlendChannelFunction(srcValue, dstValue);
                            value2 = srcValue + dstAlpha * (value2 - srcValue);
                            value2 = dstValue + srcAlphaRatio * (value2 - dstValue);
                            if (subtractive) {
                                value2 = 1 - value2;
                            }
                            dstComponents[k] = value2;
                        }
                    } else {
                        if (srcColorSpaceType == ColorSpace.TYPE_RGB) {
                            srcConverted = srcComponents;
                        } else {
                            srcConverted = srcColorSpace.ToRgb(srcComponents);
                        }
                        if (dstColorSpaceType == ColorSpace.TYPE_RGB) {
                            dstConverted = dstComponents;
                        } else {
                            dstConverted = dstColorSpace.ToRgb(dstComponents);
                        }
                        this.outer.blendMode.BlendFunction(srcConverted, dstConverted, rgbResult);
                        for (int k = 0; k < 3; k++) {
                            var srcValue = srcConverted[k];
                            var dstValue = dstConverted[k];
                            var value2 = rgbResult[k];
                            value2 = Math.Max(Math.Min(value2, 1.0F), 0.0F);
                            value2 = srcValue + dstAlpha * (value2 - srcValue);
                            value2 = dstValue + srcAlphaRatio * (value2 - dstValue);
                            rgbResult[k] = value2;
                        }
                        if (dstColorSpaceType == ColorSpace.TYPE_RGB) {
                            JavaCompat.ArrayCopy(
                                rgbResult,
                                0,
                                dstComponents,
                                0,
                                dstComponents.Length
                            );
                        } else {
                            var temp = dstColorSpace.FromRgb(rgbResult);
                            JavaCompat.ArrayCopy(
                                temp,
                                0,
                                dstComponents,
                                0,
                                Math.Min(dstComponents.Length, temp.Length)
                            );
                        }
                    }
                    if (dstHasAlpha) {
                        dstComponents[numDstColorComponents] = resultAlpha;
                    }
                    dstPixel = this.dstColorModel.GetDataElements(dstComponents, 0, dstPixel);
                    dstOut.SetDataElements(dstOutXShift + x, dstOutYShift + y, dstPixel);
                }
            }
        }

        readonly BlendComposite outer;
    }
}
