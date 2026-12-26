// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

#nullable enable

using System;
using System.Runtime.CompilerServices;
using SkiaSharp;

namespace DripSharp.PdfCarton.Drawing;

#pragma warning disable CS0618 // SKPath stays mutable while a path is built.

// A raster's cached view of an image's pixels. Format, row stride and pixel
// array are read once, so per-pixel reads and writes make no native call and
// no lookup. Writes into an exposed byte sample array that is the image's
// storage are rendered into its pixels by Publish, which compat draws and
// encodes call before Skia reads an image.
sealed class BitmapView {
    sealed class PendingWrites {
        // Set when a raster's exposed sample array is the image's storage
        // (DrawingHelpers.ExposeSamples): renders the array's writes.
        internal volatile Action? Refresh;
    }

    static readonly ConditionalWeakTable<Bitmap, PendingWrites> PendingByBitmap = new();
    static readonly ConditionalWeakTable<Bitmap, PendingWrites>.CreateValueCallback CreatePendingWrites =
        _ => new PendingWrites();

    readonly Bitmap bitmap;
    readonly int[]? ints;
    readonly byte[]? bytes;
    readonly int width;
    readonly int height;
    readonly int rowBytes;
    readonly int bytesPerPixel;
    readonly SKColorType colorType;
    readonly SKAlphaType alphaType;

    internal BitmapView(Bitmap bitmap) {
        this.bitmap = bitmap;
        var pixels = bitmap.Storage;
        ints = pixels as int[];
        bytes = pixels as byte[];
        width = bitmap.Width;
        height = bitmap.Height;
        bytesPerPixel = bitmap.BytesPerPixel;
        colorType = bitmap.ColorType;
        alphaType = bitmap.AlphaType;
        rowBytes = bitmap.RowBytes;
    }

    internal SKAlphaType AlphaType => alphaType;

    internal SKColor Get(int x, int y) {
        var offset = Offset(x, y);
        if (colorType == SKColorType.Gray8 && bytes is not null) {
            var gray = bytes[offset];
            return new SKColor(gray, gray, gray);
        }
        if (colorType is SKColorType.Bgra8888 or SKColorType.Rgba8888 && ints is not null) {
            var value = ReadPixel(offset);
            var red = (byte)(colorType == SKColorType.Bgra8888 ? value >> 16 : value);
            var green = (byte)(value >> 8);
            var blue = (byte)(colorType == SKColorType.Bgra8888 ? value : value >> 16);
            var alpha = alphaType == SKAlphaType.Opaque ? byte.MaxValue : (byte)(value >> 24);
            if (alphaType == SKAlphaType.Premul && alpha != byte.MaxValue) {
                red = PixelAccess.Unpremultiply(red, alpha);
                green = PixelAccess.Unpremultiply(green, alpha);
                blue = PixelAccess.Unpremultiply(blue, alpha);
            }
            return new SKColor(red, green, blue, alpha);
        }
        using var lease = bitmap.Lease();
        return lease.Bitmap.GetPixel(x, y);
    }

    internal void Set(int x, int y, SKColor color) {
        var offset = Offset(x, y);
        if (colorType == SKColorType.Gray8
            && bytes is not null
            && color.Red == color.Green
            && color.Red == color.Blue
        ) {
            bytes[offset] = color.Red;
        } else if (colorType is SKColorType.Bgra8888 or SKColorType.Rgba8888 && ints is not null) {
            var red = color.Red;
            var green = color.Green;
            var blue = color.Blue;
            var alpha = alphaType == SKAlphaType.Opaque ? byte.MaxValue : color.Alpha;
            if (alphaType == SKAlphaType.Premul) {
                red = PixelAccess.Premultiply(red, alpha);
                green = PixelAccess.Premultiply(green, alpha);
                blue = PixelAccess.Premultiply(blue, alpha);
            }
            var (low, high) = colorType == SKColorType.Bgra8888 ? (blue, red) : (red, blue);
            WritePixel(offset, low | (uint)green << 8 | (uint)high << 16 | (uint)alpha << 24);
        } else {
            // Let Skia convert uncommon pixel formats; this does not create a canvas.
            using var lease = bitmap.Lease();
            using var pixmap = lease.Bitmap.PeekPixels();
            if (!pixmap.Erase(color, new SKRectI(x, y, x + 1, y + 1))) {
                throw new InvalidOperationException("Unable to write bitmap pixel.");
            }
        }
    }

    // Renders writes into an exposed byte sample array that is the image's
    // storage into its pixels, before Skia reads them.
    internal static void Publish(Bitmap bitmap) {
        if (PendingByBitmap.TryGetValue(bitmap, out var pending)) {
            pending.Refresh?.Invoke();
        }
    }

    internal static void SetRefresh(Bitmap bitmap, Action refresh) =>
        PendingByBitmap.GetValue(bitmap, CreatePendingWrites).Refresh = refresh;

    int Offset(int x, int y) {
        if ((uint)x >= (uint)width || (uint)y >= (uint)height) {
            throw new ArgumentOutOfRangeException();
        }
        return y * rowBytes + x * bytesPerPixel;
    }

    // Memory order B, G, R, A for BGRA: the low byte is the first in memory.
    uint ReadPixel(int offset) {
        var value = (uint)ints![offset >> 2];
        return BitConverter.IsLittleEndian
            ? value
            : System.Buffers.Binary.BinaryPrimitives.ReverseEndianness(value);
    }

    void WritePixel(int offset, uint value) =>
        ints![offset >> 2] = (int)(BitConverter.IsLittleEndian
                ? value
                : System.Buffers.Binary.BinaryPrimitives.ReverseEndianness(value)
        );
}
