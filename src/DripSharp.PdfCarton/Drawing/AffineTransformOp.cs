// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

#nullable enable

using System;
using DripSharp.Runtime;
using SkiaSharp;

namespace DripSharp.PdfCarton.Drawing;

#pragma warning disable CS0618 // SKPath stays mutable while a path is built.

sealed class AffineTransformOp {
    public const int TYPE_BILINEAR = 2;
    public const int TYPE_BICUBIC = 3;

    readonly SKMatrix transform;
    readonly int interpolationType;

    public AffineTransformOp(SKMatrix transform, int interpolationType) {
        if (interpolationType is not TYPE_BILINEAR and not TYPE_BICUBIC) {
            throw new ArgumentException(
                "Unsupported image interpolation type.",
                nameof(interpolationType)
            );
        }
        this.transform = transform;
        this.interpolationType = interpolationType;
    }

    public Bitmap Filter(Bitmap source, Bitmap destination) {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(destination);
        BitmapView.Publish(source);
        using var destinationLease = destination.Lease();
        var canvas = destinationLease.Canvas;
        canvas.Clear(SKColors.Transparent);
        canvas.SetMatrix(transform);
        using var paint = new SKPaint();
        var sampling = interpolationType == TYPE_BICUBIC
            ? new SKSamplingOptions(SKCubicResampler.Mitchell)
            : new SKSamplingOptions(SKFilterMode.Linear);
        using var image = DrawingHelpers.DrawableImage(source, destinationLease.Bitmap);
        canvas.DrawImage(image!, 0, 0, sampling, paint);
        return destination;
    }
}
