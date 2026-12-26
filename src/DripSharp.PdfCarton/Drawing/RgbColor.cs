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

public sealed class RgbColor : IPaint, IEquatable<RgbColor>
{
    internal RgbColor(SKColor value) => Value = value;

    internal SKColor Value { get; }
    public byte Red => Value.Red;
    public byte Green => Value.Green;
    public byte Blue => Value.Blue;
    public byte Alpha => Value.Alpha;

    public static RgbColor White { get; } = new(SKColors.White);
    public static RgbColor Gray { get; } = new(SKColors.Gray);

    IPaintContext IPaint.CreateContext(
        ColorModel colorModel, SKRectI deviceBounds, SKRect userBounds, SKMatrix transform,
        RenderingHints hints) => new SolidPaintContext(Value);
    internal IPaintContext CreateContext(
        ColorModel colorModel, SKRectI deviceBounds, SKRect userBounds, SKMatrix transform,
        RenderingHints hints) => new SolidPaintContext(Value);

    public int Transparency => Alpha == byte.MaxValue
            ? Drawing.Transparency.OPAQUE
            : Alpha == 0
                ? Drawing.Transparency.BITMASK
                : Drawing.Transparency.TRANSLUCENT;

    public bool Equals(RgbColor? other) =>
        other is not null && Value == other.Value;

    public override bool Equals(object? other) =>
        other is RgbColor color && Equals(color);

    public override int GetHashCode() => Value.GetHashCode();

    public static implicit operator SKColor(RgbColor color) => color.Value;
    public static implicit operator RgbColor(SKColor color) => new(color);

    // Java's ColorPaintContext: a raster of the default ARGB model holding
    // the colour's ARGB value, so the pixels and the model agree on alpha,
    // opaque colours included.
    private sealed class SolidPaintContext : IPaintContext
    {
        private readonly int argb;
        private readonly ColorModel colorModel =
            new(DrawingHelpers.TYPE_INT_ARGB);

        internal SolidPaintContext(SKColor color) => argb = unchecked((int)(uint)color);

        public ColorModel ColorModel => colorModel;

        public Raster GetRaster(int x, int y, int width, int height)
        {
            _ = x;
            _ = y;
            if (width <= 0 || height <= 0)
                throw new ArgumentException("Raster dimensions must be positive.");
            var raster = colorModel.CreateCompatibleWritableRaster(width, height);
            raster.FillStorage(argb);
            return raster;
        }

        public void Dispose() { }
    }
}
