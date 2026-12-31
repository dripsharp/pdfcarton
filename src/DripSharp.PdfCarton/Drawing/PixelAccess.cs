// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

#nullable enable

using System;
using System.Buffers.Binary;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using DripSharp.Runtime;
using SkiaSharp;

namespace DripSharp.PdfCarton.Drawing;

#pragma warning disable CS0618 // SKPath stays mutable while a path is built.

// A scoped view of an image's pixel bytes.
ref struct PixelAccess {
    readonly Bitmap? bitmap;

    // Or a Skia bitmap compat made over pixels it owns (a paint tile).
    readonly SKBitmap? native;
    readonly Span<byte> bytes;
    readonly SKImageInfo info;
    readonly int rowBytes;

    internal PixelAccess(Bitmap bitmap) {
        this.bitmap = bitmap;
        native = null;
        info = bitmap.Info;
        rowBytes = bitmap.RowBytes;
        bytes = bitmap.PixelSpan;
    }

    internal PixelAccess(SKBitmap native) {
        bitmap = null;
        this.native = native;
        info = native.Info;
        rowBytes = native.RowBytes;
        bytes = native.GetPixelSpan();
    }

    PixelLease? Lease(out SKBitmap target) {
        var lease = bitmap?.Lease();
        target = lease?.Bitmap ?? native!;
        return lease;
    }

    internal SKColor Get(int x, int y) {
        Validate(x, y);
        var offset = y * rowBytes + x * info.BytesPerPixel;
        if (info.ColorType == SKColorType.Gray8) {
            return new SKColor(bytes[offset], bytes[offset], bytes[offset]);
        }
        if (info.ColorType is not SKColorType.Bgra8888 and not SKColorType.Rgba8888) {
            using var lease = Lease(out var target);
            return target.GetPixel(x, y);
        }
        var red = bytes[offset + (info.ColorType == SKColorType.Bgra8888 ? 2 : 0)];
        var green = bytes[offset + 1];
        var blue = bytes[offset + (info.ColorType == SKColorType.Bgra8888 ? 0 : 2)];
        var alpha = info.AlphaType == SKAlphaType.Opaque ? (byte)255 : bytes[offset + 3];
        if (info.AlphaType == SKAlphaType.Premul && alpha != 255) {
            red = Unpremultiply(red, alpha);
            green = Unpremultiply(green, alpha);
            blue = Unpremultiply(blue, alpha);
        }
        return new SKColor(red, green, blue, alpha);
    }

    internal void Set(int x, int y, SKColor color) {
        Validate(x, y);
        var offset = y * rowBytes + x * info.BytesPerPixel;
        if (info.ColorType == SKColorType.Gray8 && color.Red == color.Green && color.Red == color.Blue) {
            bytes[offset] = color.Red;
        } else if (info.ColorType is SKColorType.Bgra8888 or SKColorType.Rgba8888) {
            var red = color.Red;
            var green = color.Green;
            var blue = color.Blue;
            var alpha = info.AlphaType == SKAlphaType.Opaque ? (byte)255 : color.Alpha;
            if (info.AlphaType == SKAlphaType.Premul) {
                red = Premultiply(red, alpha);
                green = Premultiply(green, alpha);
                blue = Premultiply(blue, alpha);
            }
            bytes[offset + (info.ColorType == SKColorType.Bgra8888 ? 2 : 0)] = red;
            bytes[offset + 1] = green;
            bytes[offset + (info.ColorType == SKColorType.Bgra8888 ? 0 : 2)] = blue;
            bytes[offset + 3] = alpha;
        } else {
            // Let Skia convert uncommon pixel formats; this does not create a canvas.
            using var lease = Lease(out var target);
            using var pixels = target.PeekPixels();
            if (!pixels.Erase(color, new SKRectI(x, y, x + 1, y + 1))) {
                throw new InvalidOperationException("Unable to write bitmap pixel.");
            }
        }
    }

    // Copies every pixel's components, exactly as Get returns them, into
    // interleaved byte samples of a width x height raster: band b of pixel
    // (x, y) lands at (y * width + x) * bands + bandOffsets[b]. Bands are gray,
    // or red, green, blue and alpha. False for formats Get converts.
    internal bool TryCopyComponents(int width, int height, Span<byte> samples, int[] bandOffsets) {
        var bands = bandOffsets.Length;
        if (width != info.Width
            || height != info.Height
            || samples.Length < checked(width * height * bands)
        ) {
            return false;
        }
        if (info.ColorType == SKColorType.Gray8) {
            if (bands != 1) {
                return false;
            }
            for (var y = 0; y < height; y++) {
                var input = bytes.Slice(y * rowBytes, width);
                var output = samples.Slice(y * width);
                for (var x = 0; x < width; x++) {
                    output[x + bandOffsets[0]] = input[x];
                }
            }
            return true;
        }
        if (info.ColorType is not SKColorType.Bgra8888 and not SKColorType.Rgba8888
            || info.AlphaType == SKAlphaType.Premul
            || bands is not 3 and not 4
        ) {
            return false;
        }
        var redIndex = info.ColorType == SKColorType.Bgra8888 ? 2 : 0;
        var blueIndex = 2 - redIndex;
        var opaque = info.AlphaType == SKAlphaType.Opaque;
        int red = bandOffsets[0], green = bandOffsets[1], blue = bandOffsets[2];
        var alpha = bands == 4 ? bandOffsets[3] : -1;
        for (var y = 0; y < height; y++) {
            var input = bytes.Slice(y * rowBytes, width * 4);
            var output = samples.Slice(y * width * bands, width * bands);
            for (int x = 0, source = 0, target = 0; x < width; x++, source += 4, target += bands) {
                output[target + red] = input[source + redIndex];
                output[target + green] = input[source + 1];
                output[target + blue] = input[source + blueIndex];
                if (alpha >= 0) {
                    output[target + alpha] = opaque ? (byte)0xFF : input[source + 3];
                }
            }
        }
        return true;
    }

    // Writes one full row, storing exactly what Set stores for each color.
    internal void SetRow(int y, ReadOnlySpan<SKColor> colors) {
        if ((uint)y >= (uint)info.Height || colors.Length != info.Width) {
            throw new ArgumentOutOfRangeException();
        }
        var offset = y * rowBytes;
        if (info.ColorType == SKColorType.Bgra8888
            && info.AlphaType != SKAlphaType.Premul
            && BitConverter.IsLittleEndian
        ) {
            // SKColor is 0xAARRGGBB, so its little-endian bytes are BGRA.
            var output = MemoryMarshal.Cast<byte, uint>(bytes.Slice(offset, colors.Length * 4));
            var input = MemoryMarshal.Cast<SKColor, uint>(colors);
            if (info.AlphaType != SKAlphaType.Opaque) {
                input.CopyTo(output);
                return;
            }
            for (var x = 0; x < input.Length; x++) {
                output[x] = input[x] | 0xff000000;
            }
            return;
        }
        if (info.ColorType == SKColorType.Gray8) {
            for (var x = 0; x < colors.Length; x++) {
                var color = colors[x];
                if (color.Red == color.Green && color.Red == color.Blue) {
                    bytes[offset + x] = color.Red;
                } else {
                    Set(x, y, color);
                }
            }
            return;
        }
        for (var x = 0; x < colors.Length; x++) {
            Set(x, y, colors[x]);
        }
    }

    // Writes the packed ARGB of width pixels of row y from x into
    // values[start...], each as getRGB derives it from Get: a Gray8 sample
    // through grayTable (TYPE_BYTE_GRAY) or as opaque gray, unpremultiplied
    // BGRA as stored. False, writing nothing, for other formats and for any
    // region outside the pixels or the array; the caller then converts
    // pixel by pixel, keeping Get's bounds checks. A short-lived process reads
    // few images, so this loop is optimized from its first call (512 is
    // MethodImplOptions.AggressiveOptimization, which netstandard2.0 lacks).
    [MethodImpl((MethodImplOptions)512)]
    internal bool TryGetArgbRow(
        int x,
        int y,
        int width,
        int[] values,
        int start,
        int[]? grayTable
    ) {
        if (width <= 0
            || (uint)y >= (uint)info.Height
            || x < 0
            || x > info.Width - width
            || start < 0
            || start > values.Length - width
            || (long)y * rowBytes + (long)(x + width) * info.BytesPerPixel > bytes.Length
        ) {
            return false;
        }
        var output = values.AsSpan(start, width);
        if (info.ColorType == SKColorType.Gray8) {
            var samples = bytes.Slice(y * rowBytes + x, width);
            if (grayTable is not null) {
                for (var column = 0; column < width; column++) {
                    output[column] = grayTable[samples[column]];
                }
            } else {
                for (var column = 0; column < width; column++) {
                    output[column] = unchecked((int)0xff000000) | samples[column] * 0x010101;
                }
            }
            return true;
        }
        if (info.ColorType != SKColorType.Bgra8888
            || info.AlphaType == SKAlphaType.Premul
            || !BitConverter.IsLittleEndian
        ) {
            return false;
        }
        // Little-endian BGRA bytes are the packed 0xAARRGGBB value.
        var input = MemoryMarshal.Cast<byte, int>(bytes.Slice(y * rowBytes + x * 4, width * 4));
        if (info.AlphaType != SKAlphaType.Opaque) {
            input.CopyTo(output);
            return true;
        }
        var opaque = 0;
        if (Vector.IsHardwareAccelerated) {
            var alpha = new Vector<int>(unchecked((int)0xff000000));
            var inputVectors = MemoryMarshal.Cast<int, Vector<int>>(input);
            var outputVectors = MemoryMarshal.Cast<int, Vector<int>>(output);
            for (var vector = 0; vector < inputVectors.Length; vector++) {
                outputVectors[vector] = inputVectors[vector] | alpha;
            }
            opaque = inputVectors.Length * Vector<int>.Count;
        }
        for (; opaque < width; opaque++) {
            output[opaque] = input[opaque] | unchecked((int)0xff000000);
        }
        return true;
    }

    // Packs the inverted low bit of each sample of row y of a Gray8 image, the
    // first pixel in the highest bit, into packed, which starts out zero.
    // Optimized from the first call, as TryGetArgbRow is.
    [MethodImpl((MethodImplOptions)512)]
    internal void PackInvertedLowBits(int y, Span<byte> packed) {
        var samples = bytes.Slice(y * rowBytes, info.Width);
        var x = 0;
        for (; x <= samples.Length - 8; x += 8) {
            var lowBits =
                ~BinaryPrimitives.ReadUInt64LittleEndian(samples.Slice(x)) & 0x0101010101010101;
            // Moves the low bit of byte n to bit 63 - n; no two products meet.
            packed[x / 8] = (byte)((lowBits * 0x8040201008040201) >> 56);
        }
        for (; x < samples.Length; x++) {
            packed[x / 8] |= (byte)((~samples[x] & 1) << (7 - x % 8));
        }
    }

    // The caller validates the region and sample array before entering these bulk
    // paths. Other formats and alpha modes retain the per-pixel conversion above.
    // The offset in a pixel's bytes of a band, red, green, blue, alpha or
    // gray, of an image Get and Set store as is; -1 for other formats.
    int PlainBandOffset(int band) => info.ColorType == SKColorType.Gray8
        ? 0
        : info.ColorType != SKColorType.Bgra8888 || info.AlphaType == SKAlphaType.Premul
            ? -1
            : band == 3
                ? 3
                : 2 - band;

    // Reads one band as Get returns it; false for formats Get converts.
    internal bool TryGetSamples(int x, int y, int width, int height, int band, int[] samples) {
        var bandOffset = PlainBandOffset(band);
        if (bandOffset < 0 || band == 3 && info.AlphaType == SKAlphaType.Opaque) {
            return false;
        }
        var step = info.BytesPerPixel;
        var offset = 0;
        for (var row = y; row < y + height; row++) {
            var line = bytes.Slice(row * rowBytes, info.Width * step);
            for (int column = 0, index = x * step + bandOffset; column < width; column++, index += step) {
                samples[offset++] = line[index];
            }
        }
        return true;
    }

    // Writes one band, leaving the others, as Set would; false for formats
    // Set converts and for the alpha an opaque image does not have.
    internal bool TrySetSamples(int x, int y, int width, int height, int band, int[] samples) {
        var bandOffset = PlainBandOffset(band);
        if (bandOffset < 0
            || info.ColorType != SKColorType.Gray8 && info.AlphaType != SKAlphaType.Unpremul
        ) {
            return false;
        }
        var step = info.BytesPerPixel;
        var offset = 0;
        for (var row = y; row < y + height; row++) {
            var line = bytes.Slice(row * rowBytes, info.Width * step);
            for (int column = 0, index = x * step + bandOffset; column < width; column++, index += step) {
                line[index] = (byte)samples[offset++];
            }
        }
        return true;
    }

    // The red, green and blue samples of an opaque image.
    internal bool TryGetOpaquePixels(int x, int y, int width, int height, int[] pixels) {
        if (info.ColorType != SKColorType.Bgra8888 || info.AlphaType != SKAlphaType.Opaque) {
            return false;
        }
        var offset = 0;
        for (var row = y; row < y + height; row++) {
            var line = bytes.Slice(row * rowBytes + x * 4, width * 4);
            for (var index = 0; index < line.Length; index += 4, offset += 3) {
                pixels[offset] = line[index + 2];
                pixels[offset + 1] = line[index + 1];
                pixels[offset + 2] = line[index];
            }
        }
        return true;
    }

    internal bool TrySetOpaquePixels(int x, int y, int width, int height, int[] pixels) {
        if (info.ColorType != SKColorType.Bgra8888 || info.AlphaType != SKAlphaType.Opaque) {
            return false;
        }
        var offset = 0;
        for (var row = y; row < y + height; row++) {
            var line = bytes.Slice(row * rowBytes + x * 4, width * 4);
            for (var index = 0; index < line.Length; index += 4, offset += 3) {
                line[index + 2] = (byte)pixels[offset];
                line[index + 1] = (byte)pixels[offset + 1];
                line[index] = (byte)pixels[offset + 2];
                line[index + 3] = byte.MaxValue;
            }
        }
        return true;
    }

    internal bool TryGetPixels(int x, int y, int width, int height, int[] pixels) {
        if (info.ColorType != SKColorType.Bgra8888
            || info.AlphaType != SKAlphaType.Unpremul
            || !BitConverter.IsLittleEndian
        ) {
            return false;
        }
        if (width == 0 || height == 0) {
            return true;
        }
        // Out-of-bounds regions take the original per-pixel path, which keeps
        // its bounds checks and partial-write behavior.
        if (x > info.Width - width || y > info.Height - height) {
            return false;
        }

        var sampleCount = checked(width * 4);
        for (var row = 0; row < height; row++) {
            var input = bytes.Slice((y + row) * rowBytes + x * 4, sampleCount);
            var output = pixels.AsSpan(row * sampleCount, sampleCount);
            var offset = 0;
            if (Vector.IsHardwareAccelerated) {
                for (; offset <= sampleCount - Vector<byte>.Count; offset += Vector<byte>.Count) {
                    var rgba = SwapRedBlue(Unsafe.ReadUnaligned<Vector<uint>>(ref input[offset]));
                    Vector.Widen(
                        Vector.AsVectorByte(rgba),
                        out Vector<ushort> low,
                        out Vector<ushort> high
                    );
                    Vector.Widen(low, out Vector<uint> first, out Vector<uint> second);
                    Vector.Widen(high, out Vector<uint> third, out Vector<uint> fourth);
                    Unsafe.WriteUnaligned(ref Unsafe.As<int, byte>(ref output[offset]), first);
                    Unsafe.WriteUnaligned(
                        ref Unsafe.As<int, byte>(ref output[offset + Vector<uint>.Count]),
                        second
                    );
                    Unsafe.WriteUnaligned(
                        ref Unsafe.As<int, byte>(ref output[offset + Vector<uint>.Count * 2]),
                        third
                    );
                    Unsafe.WriteUnaligned(
                        ref Unsafe.As<int, byte>(ref output[offset + Vector<uint>.Count * 3]),
                        fourth
                    );
                }
            }
            for (; offset < sampleCount; offset += 4) {
                var pixel = Unsafe.ReadUnaligned<uint>(ref input[offset]);
                output[offset] = (int)((pixel >> 16) & 255);
                output[offset + 1] = (int)((pixel >> 8) & 255);
                output[offset + 2] = (int)(pixel & 255);
                output[offset + 3] = (int)(pixel >> 24);
            }
        }
        return true;
    }

    internal bool TrySetPixels(int x, int y, int width, int height, int[] pixels) {
        if (info.ColorType != SKColorType.Bgra8888
            || info.AlphaType != SKAlphaType.Unpremul
            || !BitConverter.IsLittleEndian
        ) {
            return false;
        }
        if (width == 0 || height == 0) {
            return true;
        }
        if (x > info.Width - width || y > info.Height - height) {
            return false;
        }

        var sampleCount = checked(width * 4);
        var byteMask = new Vector<uint>(255);
        for (var row = 0; row < height; row++) {
            var input = pixels.AsSpan(row * sampleCount, sampleCount);
            var output = bytes.Slice((y + row) * rowBytes + x * 4, sampleCount);
            // Mark before writing so Dispose also invalidates Skia after any
            // partially completed write, just as the per-pixel path does.
            var offset = 0;
            if (Vector.IsHardwareAccelerated) {
                for (; offset <= sampleCount - Vector<byte>.Count; offset += Vector<byte>.Count) {
                    // Mask before narrowing to preserve unchecked byte conversion
                    // for negative samples and values greater than 255.
                    var first = Unsafe.ReadUnaligned<Vector<uint>>(
                            ref Unsafe.As<int, byte>(ref input[offset])
                        ) & byteMask;
                    var second = Unsafe.ReadUnaligned<Vector<uint>>(
                            ref Unsafe.As<int, byte>(ref input[offset + Vector<uint>.Count])
                        ) & byteMask;
                    var third = Unsafe.ReadUnaligned<Vector<uint>>(
                            ref Unsafe.As<int, byte>(ref input[offset + Vector<uint>.Count * 2])
                        ) & byteMask;
                    var fourth = Unsafe.ReadUnaligned<Vector<uint>>(
                            ref Unsafe.As<int, byte>(ref input[offset + Vector<uint>.Count * 3])
                        ) & byteMask;
                    var packed =
                        Vector.Narrow(Vector.Narrow(first, second), Vector.Narrow(third, fourth));
                    Unsafe.WriteUnaligned(
                        ref output[offset],
                        SwapRedBlue(Vector.AsVectorUInt32(packed))
                    );
                }
            }
            for (; offset < sampleCount; offset += 4) {
                var pixel = (byte)input[offset + 2]
                    | ((uint)(byte)input[offset + 1] << 8)
                    | ((uint)(byte)input[offset] << 16)
                    | ((uint)(byte)input[offset + 3] << 24);
                Unsafe.WriteUnaligned(ref output[offset], pixel);
            }
        }
        return true;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    static Vector<uint> SwapRedBlue(Vector<uint> pixel) {
        // netstandard2.0 Vector<T> has no shift or byte-shuffle API. Multiply
        // moves blue left; exact float scaling moves masked red right. Every
        // masked red value is below 2^24 and exactly representable, and scaling
        // by 2^-16 produces an exact integer, so conversion cannot round.
        var red = Vector.AsVectorInt32(pixel & new Vector<uint>(0x00ff0000));
        var redToBlue = Vector.AsVectorUInt32(
            Vector.ConvertToInt32(Vector.ConvertToSingle(red) * new Vector<float>(1f / 65536f))
        );
        var blueToRed = (pixel & new Vector<uint>(255)) * new Vector<uint>(65536);
        return (pixel & new Vector<uint>(0xff00ff00)) | blueToRed | redToBlue;
    }

    void Validate(int x, int y) {
        if ((uint)x >= (uint)info.Width || (uint)y >= (uint)info.Height) {
            throw new ArgumentOutOfRangeException();
        }
    }

    internal static byte Premultiply(byte value, byte alpha) => (byte)((value * alpha + 127) / 255);

    internal static byte Unpremultiply(byte value, byte alpha) {
        if (alpha == 0) {
            return 0;
        }
        // Match SkUnPreMultiply's 24-bit scale and rounding, including ties.
        var scale = ((255UL << 24) + (uint)alpha / 2) / alpha;
        return (byte)Math.Min(255UL, (scale * value + (1UL << 23)) >> 24);
    }

    public void Dispose() { }

    internal static SKColor Read(Bitmap bitmap, int x, int y) {
        using var pixels = new PixelAccess(bitmap);
        return pixels.Get(x, y);
    }

    internal static void Write(Bitmap bitmap, int x, int y, SKColor color) {
        using var pixels = new PixelAccess(bitmap);
        pixels.Set(x, y, color);
    }
}
