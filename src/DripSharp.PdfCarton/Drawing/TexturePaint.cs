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

public sealed class TexturePaint : IPaint
{
    public TexturePaint(Bitmap image, SKRect anchor)
    {
        ArgumentNullException.ThrowIfNull(image);
        Image = image;
        Anchor = anchor;
    }

    public Bitmap Image { get; }
    public SKRect Anchor { get; }

    IPaintContext IPaint.CreateContext(
        ColorModel colorModel,
        SKRectI deviceBounds,
        SKRect userBounds,
        SKMatrix transform,
        RenderingHints hints)
    {
        _ = colorModel;
        _ = deviceBounds;
        _ = userBounds;
        return new TexturePaintContext(Image, Anchor, transform, hints);
    }

    public int GetTransparency() =>
        Image.AlphaType == SKAlphaType.Opaque
            ? Transparency.OPAQUE
            : Transparency.TRANSLUCENT;

    // java.awt.TexturePaintContext drawn by Skia: Graphics2D fills
    // with its shader, and GetRaster (custom paints such as SoftMask that
    // wrap it) draws that shader into an INT_ARGB raster. No pixel is
    // sampled in managed code.
    internal sealed class TexturePaintContext : IPaintContext
    {
        private readonly Bitmap image;
        private readonly SKMatrix deviceFromImage;
        private readonly SKSamplingOptions sampling;
        private readonly ColorModel colorModel =
            new(DrawingHelpers.TYPE_INT_ARGB);

        internal TexturePaintContext(
            Bitmap image,
            SKRect anchor,
            SKMatrix userToDevice,
            RenderingHints? hints)
        {
            if (anchor.Width == 0 || anchor.Height == 0)
                throw new ArgumentException(
                    "Texture paint anchor dimensions cannot be zero.",
                    nameof(anchor));
            this.image = image;
            // As Java: bilinear unless the interpolation hint is nearest
            // neighbour or, without one, the rendering hint is not quality.
            object? interpolation = null;
            hints?.TryGetValue(RenderingHints.KEY_INTERPOLATION, out interpolation);
            var filter = interpolation is null
                ? ReferenceEquals(
                    hints?.GetValueOrDefault(RenderingHints.KEY_RENDERING),
                    RenderingHints.VALUE_RENDER_QUALITY)
                : !ReferenceEquals(
                    interpolation,
                    RenderingHints.VALUE_INTERPOLATION_NEAREST_NEIGHBOR);
            sampling = new SKSamplingOptions(filter ? SKFilterMode.Linear : SKFilterMode.Nearest);
            // Java maps the device pixel's corner to image position u and
            // takes texel floor(u), or blends floor(u) and the next texel by
            // frac(u). Skia maps pixel centres and samples texel centres, so
            // shift by half a device pixel and, when filtering, half a texel.
            // A corner exactly on a texel edge takes the texel before it in
            // Java, at every edge; Skia's nearest sampling does so too except
            // at the edge where the tile repeats. Moving the sample point a
            // hair back makes every such corner fall inside the earlier texel
            // (Graphics2D.NearestEdgeBias).
            var shift = filter ? 0.5f : 0.5f + Graphics2D.NearestEdgeBias;
            var matrix = SKMatrix.Concat(
                SKMatrix.CreateTranslation(shift, shift),
                SKMatrix.Concat(
                    userToDevice,
                    SKMatrix.CreateScaleTranslation(
                        anchor.Width / image.Width,
                        anchor.Height / image.Height,
                        anchor.Left,
                        anchor.Top)));
            deviceFromImage = filter
                ? SKMatrix.Concat(matrix, SKMatrix.CreateTranslation(-0.5f, -0.5f))
                : matrix;
        }

        public ColorModel GetColorModel() => colorModel;

        // The repeating image shader for a canvas whose matrix is userToDevice;
        // null when that matrix cannot be inverted (nothing is drawn).
        // rasterTarget is the bitmap the shader is drawn on, as for DrawableImage.
        internal SKShader? CreateShader(SKMatrix userToDevice, SKBitmap? rasterTarget)
        {
            if (!userToDevice.TryInvert(out var deviceToUser)) return null;
            DrawingHelpers.EnsureNativePixels(image);
            using var view = DrawingHelpers.DrawableImage(image, rasterTarget);
            return view?.ToShader(
                SKShaderTileMode.Repeat,
                SKShaderTileMode.Repeat,
                sampling,
                SKMatrix.Concat(deviceToUser, deviceFromImage)) ?? SKShader.CreateEmpty();
        }

        public Raster GetRaster(int x, int y, int width, int height)
        {
            if (width <= 0 || height <= 0)
                throw new ArgumentException("Raster dimensions must be positive.");
            var bitmap = DrawingHelpers.CreateIntermediate(
                width,
                height,
                DrawingHelpers.TYPE_INT_ARGB);
            using (var bitmapLease = bitmap.Lease())
            using (var shader = CreateShader(SKMatrix.CreateTranslation(x, y), bitmapLease.Bitmap))
            {
                if (shader is not null)
                {
                    var canvas = bitmapLease.Canvas;
                    using var paint = new SKPaint { Shader = shader, BlendMode = SKBlendMode.Src };
                    canvas.DrawPaint(paint);
                }
            }
            return DrawingHelpers.GetRaster(bitmap);
        }

        public void Dispose()
        {
        }
    }
}
