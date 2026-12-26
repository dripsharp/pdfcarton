// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

#nullable enable

using System;
using System.Collections.Generic;
using System.Formats.Asn1;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Security.Cryptography.Pkcs;
using System.Security.Cryptography.X509Certificates;
using System.Threading;
using System.Xml;
using SkiaSharp;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Drawing;

#pragma warning disable CS0618 // SKPath stays mutable while a path is built.

public interface IComposite
{
    internal ICompositeContext CreateContext(
        ColorModel sourceColorModel,
        ColorModel destinationColorModel,
        RenderingHints? hints);
}

internal interface ICompositeContext : IDisposable
{
    void Compose(Raster source, Raster destinationIn, Raster destinationOut);
}

public sealed class AlphaComposite : IComposite
{
    public const int SRC_OVER = 3;

    private readonly float alpha;

    private AlphaComposite(float alpha) => this.alpha = alpha;

    internal float Alpha => alpha;

    public static AlphaComposite GetInstance(int rule, float alpha)
    {
        if (rule != SRC_OVER)
            throw new ArgumentException("Only SRC_OVER alpha compositing is supported.", nameof(rule));
        if (!JavaCompat.IsFinite(alpha) || alpha < 0 || alpha > 1)
            throw new ArgumentException("Alpha must be between zero and one.", nameof(alpha));
        return new AlphaComposite(alpha);
    }

    ICompositeContext IComposite.CreateContext(
        ColorModel sourceColorModel,
        ColorModel destinationColorModel,
        RenderingHints? hints)
    {
        _ = hints;
        return new SourceOverContext(sourceColorModel, destinationColorModel, alpha);
    }

    private sealed class SourceOverContext : ICompositeContext
    {
        private readonly ColorModel sourceColorModel;
        private readonly ColorModel destinationColorModel;
        private readonly float constantAlpha;

        internal SourceOverContext(
            ColorModel sourceColorModel,
            ColorModel destinationColorModel,
            float constantAlpha)
        {
            this.sourceColorModel = sourceColorModel;
            this.destinationColorModel = destinationColorModel;
            this.constantAlpha = constantAlpha;
        }

        public void Compose(
            Raster source,
            Raster destinationIn,
            Raster destinationOut)
        {
            var width = Math.Min(source.Width, Math.Min(destinationIn.Width, destinationOut.Width));
            var height = Math.Min(source.Height, Math.Min(destinationIn.Height, destinationOut.Height));
            object? sourcePixel = null;
            object? destinationPixel = null;
            float[]? sourceComponents = null;
            float[]? destinationComponents = null;

            for (var y = 0; y < height; y++)
            {
                for (var x = 0; x < width; x++)
                {
                    sourcePixel = source.GetDataElements(x, y, 1, 1, sourcePixel);
                    destinationPixel =
                        destinationIn.GetDataElements(x, y, 1, 1, destinationPixel);
                    sourceComponents = sourceColorModel.GetNormalizedComponents(
                        sourcePixel, sourceComponents, 0);
                    destinationComponents = destinationColorModel.GetNormalizedComponents(
                        destinationPixel, destinationComponents, 0);

                    var sourceAlpha = (sourceColorModel.HasAlpha
                        ? sourceComponents[sourceColorModel.NumberOfColorComponents]
                        : 1f) * constantAlpha;
                    var destinationAlpha = destinationColorModel.HasAlpha
                        ? destinationComponents[destinationColorModel.NumberOfColorComponents]
                        : 1f;
                    var resultAlpha =
                        sourceAlpha + destinationAlpha * (1f - sourceAlpha);

                    var sourceRgb = sourceColorModel.DrawingSpace.ToRgb(sourceComponents);
                    var destinationRgb =
                        destinationColorModel.DrawingSpace.ToRgb(destinationComponents);
                    var resultRgb = new float[3];
                    for (var component = 0; component < resultRgb.Length; component++)
                    {
                        resultRgb[component] = resultAlpha == 0
                            ? 0
                            : (sourceRgb[component] * sourceAlpha +
                               destinationRgb[component] * destinationAlpha *
                               (1f - sourceAlpha)) / resultAlpha;
                    }

                    var result = destinationColorModel.DrawingSpace.FromRgb(resultRgb);
                    Array.Copy(
                        result,
                        destinationComponents,
                        Math.Min(result.Length, destinationColorModel.NumberOfColorComponents));
                    if (destinationColorModel.HasAlpha)
                        destinationComponents[destinationColorModel.NumberOfColorComponents] =
                            resultAlpha;
                    destinationPixel = destinationColorModel.GetDataElements(
                        destinationComponents, 0, destinationPixel);
                    destinationOut.SetDataElements(x, y, destinationPixel);
                }
            }
        }

        public void Dispose()
        {
        }
    }
}
