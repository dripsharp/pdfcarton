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

public sealed class Raster
{
    private readonly Bitmap? bitmap;
    private Array? storage;
    private readonly int width;
    private readonly int height;
    private readonly int numberOfBands;
    private readonly int transferType;
    private readonly int pixelStride;
    private readonly int scanlineStride;
    private readonly int[] bandOffsets;
    private readonly int packedPixelBits;
    private readonly int[]? bitMasks;
    private readonly int[]? bitShifts;
    // A bitmap view's image type and native pixel view, fixed when the view
    // is created, so per-pixel accessors make no native or table lookup.
    private readonly int imageType;
    private readonly BitmapView? view;

    internal Raster(Bitmap bitmap)
    {
        this.bitmap = bitmap;
        width = bitmap.Width;
        height = bitmap.Height;
        numberOfBands =
            bitmap.ColorType == SKColorType.Gray8 ? 1 :
            bitmap.AlphaType == SKAlphaType.Opaque ? 3 : 4;
        imageType = DrawingHelpers.GetImageType(bitmap);
        view = new BitmapView(bitmap);
        transferType = imageType switch
        {
            DrawingHelpers.TYPE_INT_RGB or
            DrawingHelpers.TYPE_INT_ARGB or
            DrawingHelpers.TYPE_INT_BGR => DrawingHelpers.DATA_BUFFER_TYPE_INT,
            DrawingHelpers.TYPE_CUSTOM when
                bitmap.ColorType == SKColorType.Bgra8888 =>
                DrawingHelpers.DATA_BUFFER_TYPE_INT,
            _ => DrawingHelpers.DATA_BUFFER_TYPE_BYTE
        };
        pixelStride = numberOfBands;
        scanlineStride = checked(width * pixelStride);
        // Java's PixelInterleavedSampleModel layouts: B,G,R and A,B,G,R bytes.
        bandOffsets = imageType == DrawingHelpers.TYPE_3BYTE_BGR ? [2, 1, 0]
            : imageType == DrawingHelpers.TYPE_4BYTE_ABGR && numberOfBands == 4 ? [3, 2, 1, 0]
            : Enumerable.Range(0, numberOfBands).ToArray();
    }

    internal Raster(int dataType, int width, int height, int bands)
        : this(dataType, width, height, bands, Enumerable.Range(0, bands).ToArray())
    {
    }

    private Raster(
        int dataType,
        int width,
        int height,
        int bands,
        int[] bandOffsets)
    {
        if (dataType is not DrawingHelpers.DATA_BUFFER_TYPE_BYTE and
            not DrawingHelpers.DATA_BUFFER_TYPE_USHORT and
            not DrawingHelpers.DATA_BUFFER_TYPE_INT)
            throw new ArgumentException("Unsupported raster data type.", nameof(dataType));
        if (width <= 0 || height <= 0 || bands <= 0)
            throw new ArgumentException("Raster dimensions and band count must be positive.");
        this.width = width;
        this.height = height;
        numberOfBands = bands;
        transferType = dataType;
        pixelStride = bands;
        scanlineStride = checked(width * pixelStride);
        this.bandOffsets = (int[])bandOffsets.Clone();
        var length = checked(width * height * bands);
        storage = dataType switch
        {
            DrawingHelpers.DATA_BUFFER_TYPE_BYTE => new byte[length],
            DrawingHelpers.DATA_BUFFER_TYPE_USHORT => new short[length],
            _ => new int[length]
        };
    }

    private Raster(
        int width,
        int height,
        int packedPixelBits,
        byte[] packedData)
    {
        if (packedPixelBits is not 1 and not 2 and not 4)
            throw new ArgumentOutOfRangeException(nameof(packedPixelBits));
        this.width = width;
        this.height = height;
        numberOfBands = 1;
        transferType = DrawingHelpers.DATA_BUFFER_TYPE_BYTE;
        pixelStride = 0;
        scanlineStride = checked((width * packedPixelBits + 7) / 8);
        bandOffsets = [0];
        if (packedData.Length < checked(scanlineStride * height))
            throw new ArgumentException("Packed raster storage is truncated.", nameof(packedData));
        storage = packedData;
        this.packedPixelBits = packedPixelBits;
    }

    internal static Raster Packed(int width, int height, int pixelBits) =>
        new(
            width,
            height,
            pixelBits,
            new byte[checked((width * pixelBits + 7) / 8 * height)]);

    // Wraps rows of (width * pixelBits + 7) / 8 bytes without copying them.
    internal static Raster Packed(int width, int height, int pixelBits, byte[] data) =>
        new(width, height, pixelBits, data);

    // Java's SinglePixelPackedSampleModel, as DirectColorModel's compatible
    // raster: one int per pixel, each band selected by its bit mask. Data
    // elements are the packed ints; pixels and samples are the band values.
    private Raster(int width, int height, int[] bitMasks, int[] packedData)
    {
        if (width <= 0 || height <= 0 || bitMasks.Length == 0)
            throw new ArgumentException("Raster dimensions and band count must be positive.");
        this.width = width;
        this.height = height;
        numberOfBands = bitMasks.Length;
        transferType = DrawingHelpers.DATA_BUFFER_TYPE_INT;
        pixelStride = 1;
        scanlineStride = width;
        bandOffsets = new int[numberOfBands];
        this.bitMasks = (int[])bitMasks.Clone();
        bitShifts = new int[numberOfBands];
        for (var band = 0; band < numberOfBands; band++)
            bitShifts[band] = JavaCompat.TrailingZeroCount(unchecked((uint)bitMasks[band]));
        if (packedData.Length < checked(width * height))
            throw new ArgumentException("Packed raster storage is truncated.", nameof(packedData));
        storage = packedData;
    }

    internal static Raster SinglePixelPacked(int width, int height, int[] bitMasks) =>
        new(width, height, bitMasks, new int[checked(width * height)]);

    internal bool IsSinglePixelPacked => bitMasks is not null;

    // Sets every packed pixel to one value, as Arrays.fill on the int data.
    internal void FillStorage(int value)
    {
        if (bitMasks is null || storage is not int[] packed)
            throw new InvalidOperationException("Only single-pixel-packed int rasters can be filled.");
        packed.AsSpan().Fill(value);
    }

    internal bool HasBitMasks(ReadOnlySpan<int> masks) =>
        bitMasks is not null && masks.SequenceEqual(bitMasks);

    internal static Raster BinarySnapshot(Bitmap bitmap)
    {
        ArgumentNullException.ThrowIfNull(bitmap);
        var scanlineStride = checked((bitmap.Width + 7) / 8);
        var data = new byte[checked(scanlineStride * bitmap.Height)];
        using var access = new PixelAccess(bitmap);
        for (var y = 0; y < bitmap.Height; y++)
        {
            for (var x = 0; x < bitmap.Width; x++)
            {
                if (access.Get(x, y).Red < 128) continue;
                var index = y * scanlineStride + x / 8;
                data[index] = unchecked(
                    (byte)(unchecked((byte)data[index]) | 1 << (7 - x % 8)));
            }
        }
        return new Raster(bitmap.Width, bitmap.Height, 1, data);
    }

    internal Raster(
        DataBuffer buffer,
        int width,
        int height,
        int scanlineStride,
        int pixelStride,
        int[] bandOffsets)
    {
        ArgumentNullException.ThrowIfNull(buffer);
        ArgumentNullException.ThrowIfNull(bandOffsets);
        if (width <= 0 || height <= 0 ||
            scanlineStride <= 0 || pixelStride <= 0 ||
            bandOffsets.Length == 0 || bandOffsets.Any(offset => offset < 0))
            throw new ArgumentException("Invalid interleaved raster layout.");
        storage = buffer.Raster.storage ?? buffer.Raster.ExposedPixelArray() ??
            throw new ArgumentException(
                "Interleaved raster construction requires an array-backed data buffer.",
                nameof(buffer));
        transferType = buffer.DataType;
        this.width = width;
        this.height = height;
        this.scanlineStride = scanlineStride;
        this.pixelStride = pixelStride;
        this.bandOffsets = (int[])bandOffsets.Clone();
        numberOfBands = bandOffsets.Length;
        var maximumIndex = checked(
            (height - 1) * scanlineStride +
            (width - 1) * pixelStride +
            bandOffsets.Max());
        if (maximumIndex >= storage.Length)
            throw new ArgumentException(
                "The data buffer is too small for the interleaved raster layout.",
                nameof(buffer));
    }

    public int Width => width;
    public int Height => height;
    public int MinX => 0;
    public int MinY => 0;
    public int NumberOfBands => numberOfBands;
    public int TransferType => transferType;
    internal int PackedPixelBits => packedPixelBits;
    internal int StorageSize => storage?.Length ?? checked(width * height);
    // True while this raster reads and writes an INT_ARGB bitmap's native pixels.
    internal bool IsLiveIntArgbView =>
        bitmap is not null && storage is null && imageType == DrawingHelpers.TYPE_INT_ARGB;
    // A managed sample array that no bitmap view shadows.
    internal bool HasArrayStorage => storage is not null && bitmap is null;
    // True while this raster reads and writes the bitmap's native pixels.
    internal bool IsLiveViewOf(Bitmap image) =>
        storage is null && ReferenceEquals(bitmap, image);

    public Raster CreateCompatibleWritableRaster() =>
        packedPixelBits != 0
            ? Packed(Width, Height, packedPixelBits)
            : bitMasks is not null
            ? SinglePixelPacked(Width, Height, bitMasks)
            : new(
                TransferType,
                Width,
                Height,
                NumberOfBands,
                bandOffsets);

    internal Raster DeepCopy()
    {
        if (packedPixelBits != 0)
        {
            return new Raster(
                Width,
                Height,
                packedPixelBits,
                (byte[])storage!.Clone());
        }
        if (bitMasks is not null)
            return new Raster(Width, Height, bitMasks, (int[])storage!.Clone());
        var copy = new Raster(
            TransferType,
            Width,
            Height,
            NumberOfBands,
            bandOffsets);
        if (bitmap is not null && storage is null && copy.storage is byte[] samples)
        {
            using var access = new PixelAccess(bitmap);
            if (access.TryCopyComponents(Width, Height, samples, bandOffsets))
                return copy;
        }
        var row = new int[checked(Width * NumberOfBands)];
        for (var y = 0; y < Height; y++)
            copy.SetPixels(0, y, Width, 1, GetPixels(0, y, Width, 1, row));
        return copy;
    }

    internal Raster CopyRegion(int x, int y, int width, int height)
    {
        ValidateRegion(x, y, width, height);
        if (bitmap is not null && storage is null &&
            imageType is DrawingHelpers.TYPE_INT_RGB or
                DrawingHelpers.TYPE_INT_ARGB or DrawingHelpers.TYPE_INT_BGR)
        {
            // An INT bitmap's data elements are packed pixels, so its copy is a
            // packed raster holding the same elements: the image's colour
            // model decodes element zero of each one (BlendComposite's dstIn).
            var packed = SinglePixelPacked(width, height, BitmapPixelMasks());
            var data = (int[])packed.storage!;
            var elements = new int[width];
            for (var line = 0; line < height; line++)
            {
                GetDataElements(x, y + line, width, 1, elements);
                Array.Copy(elements, 0, data, line * width, width);
            }
            return packed;
        }
        var copy = packedPixelBits != 0
            ? Packed(width, height, packedPixelBits)
            : bitMasks is not null
            ? SinglePixelPacked(width, height, bitMasks)
            : new Raster(TransferType, width, height, NumberOfBands, bandOffsets);
        var row = new int[checked(width * NumberOfBands)];
        for (var offset = 0; offset < height; offset++)
            copy.SetPixels(0, offset, width, 1, GetPixels(x, y + offset, width, 1, row));
        return copy;
    }

    // Band masks of the packed pixels an INT bitmap view's data elements hold.
    private int[] BitmapPixelMasks() =>
        imageType == DrawingHelpers.TYPE_INT_BGR ? [0xff, 0xff00, 0xff0000]
        : NumberOfBands == 4 ? [0xff0000, 0xff00, 0xff, unchecked((int)0xff000000)]
        : [0xff0000, 0xff00, 0xff];

    public DataBuffer DataBuffer => TransferType switch
        {
            DrawingHelpers.DATA_BUFFER_TYPE_BYTE => new DataBufferByte(this),
            DrawingHelpers.DATA_BUFFER_TYPE_USHORT => new DataBufferUShort(this),
            _ => new DataBufferInt(this)
        };

    public int[] GetSamples(int x, int y, int width, int height, int band, int[]? samples)
    {
        ValidateRegion(x, y, width, height);
        if ((uint)band >= (uint)NumberOfBands) throw new IndexOutOfRangeException();
        samples ??= new int[checked(width * height)];
        if (samples.Length < width * height) throw new IndexOutOfRangeException();
        var offset = 0;
        if (bitmap is not null && storage is null)
        {
            using var access = new PixelAccess(bitmap);
            if (access.TryGetSamples(x, y, width, height, band, samples)) return samples;
            for (var row = y; row < y + height; row++)
                for (var column = x; column < x + width; column++)
                    samples[offset++] = Component(access.Get(column, row), band);
            return samples;
        }
        if (InterleavedBytes is { } bytes)
        {
            for (var row = y; row < y + height; row++)
            {
                var index = StorageIndex(x, row, band);
                for (var column = 0; column < width; column++, index += pixelStride)
                    samples[offset++] = unchecked((byte)bytes[index]);
            }
            return samples;
        }
        for (var row = y; row < y + height; row++)
        {
            for (var column = x; column < x + width; column++)
            {
                samples[offset++] = GetComponent(column, row, band);
            }
        }
        return samples;
    }

    public void SetSamples(int x, int y, int width, int height, int band, int[] samples)
    {
        ArgumentNullException.ThrowIfNull(samples);
        ValidateRegion(x, y, width, height);
        if ((uint)band >= (uint)NumberOfBands || samples.Length < width * height)
            throw new IndexOutOfRangeException();
        var offset = 0;
        if (bitmap is not null && storage is null)
        {
            using var access = new PixelAccess(bitmap);
            if (access.TrySetSamples(x, y, width, height, band, samples)) return;
            for (var row = y; row < y + height; row++)
                for (var column = x; column < x + width; column++)
                    access.Set(column, row, WithComponent(access.Get(column, row), band, samples[offset++]));
            return;
        }
        if (InterleavedBytes is { } bytes)
        {
            for (var row = y; row < y + height; row++)
            {
                var index = StorageIndex(x, row, band);
                for (var column = 0; column < width; column++, index += pixelStride)
                    bytes[index] = unchecked((byte)samples[offset++]);
            }
            return;
        }
        for (var row = y; row < y + height; row++)
        {
            for (var column = x; column < x + width; column++)
            {
                SetComponent(column, row, band, samples[offset++]);
            }
        }
    }

    public int[] GetPixels(int x, int y, int width, int height, int[]? pixels)
    {
        ValidateRegion(x, y, width, height);
        var length = checked(width * height * NumberOfBands);
        pixels ??= new int[length];
        if (pixels.Length < length) throw new IndexOutOfRangeException();
        var offset = 0;
        if (bitmap is not null && storage is null)
        {
            using var access = new PixelAccess(bitmap);
            if (NumberOfBands switch
                {
                    4 => access.TryGetPixels(x, y, width, height, pixels),
                    3 => access.TryGetOpaquePixels(x, y, width, height, pixels),
                    1 => access.TryGetSamples(x, y, width, height, 0, pixels),
                    _ => false
                })
                return pixels;
            for (var row = y; row < y + height; row++)
                for (var column = x; column < x + width; column++)
                {
                    var color = access.Get(column, row);
                    for (var band = 0; band < NumberOfBands; band++)
                        pixels[offset++] = Component(color, band);
                }
            return pixels;
        }
        if (InterleavedBytes is { } bytes)
        {
            for (var row = y; row < y + height; row++)
            {
                var index = checked(row * scanlineStride + x * pixelStride);
                if (numberOfBands == 3)
                {
                    int red = bandOffsets[0], green = bandOffsets[1], blue = bandOffsets[2];
                    for (var column = 0; column < width; column++, index += pixelStride, offset += 3)
                    {
                        pixels[offset] = unchecked((byte)bytes[index + red]);
                        pixels[offset + 1] = unchecked((byte)bytes[index + green]);
                        pixels[offset + 2] = unchecked((byte)bytes[index + blue]);
                    }
                    continue;
                }
                for (var column = 0; column < width; column++, index += pixelStride)
                    foreach (var bandOffset in bandOffsets)
                        pixels[offset++] = unchecked((byte)bytes[index + bandOffset]);
            }
            return pixels;
        }
        if (bitMasks is not null)
        {
            var packed = (int[])storage!;
            for (var row = y; row < y + height; row++)
            {
                foreach (var pixel in packed.AsSpan(row * scanlineStride + x, width))
                    for (var band = 0; band < bitMasks.Length; band++)
                        pixels[offset++] = unchecked((int)(((uint)pixel & (uint)bitMasks[band]) >> bitShifts![band]));
            }
            return pixels;
        }
        for (var row = y; row < y + height; row++)
        {
            for (var column = x; column < x + width; column++)
            {
                for (var band = 0; band < NumberOfBands; band++)
                {
                    pixels[offset++] = GetComponent(column, row, band);
                }
            }
        }
        return pixels;
    }

    // The byte array of a raster holding one byte a sample, else null.
    private byte[]? InterleavedBytes => packedPixelBits == 0 ? storage as byte[] : null;

    // Managed samples back this raster: an array-backed raster or a bitmap
    // view whose storage GetByteData/GetUShortData materialized.
    internal bool HasSampleStorage => storage is not null;

    // Reads row y's samples from managed storage, band-interleaved exactly as
    // GetPixels returns them. Callers check HasSampleStorage.
    internal void ReadRowSamples(int y, int[] samples)
    {
        if ((uint)y >= (uint)height || samples.Length < width * numberOfBands)
            throw new IndexOutOfRangeException();
        var rowStart = y * scanlineStride;
        if (packedPixelBits != 0)
        {
            var packed = (byte[])storage!;
            var mask = (1 << packedPixelBits) - 1;
            for (var x = 0; x < width; x++)
            {
                var bitOffset = x * packedPixelBits;
                samples[x] = unchecked((byte)packed[rowStart + (bitOffset >> 3)]) >>
                    (8 - packedPixelBits - (bitOffset & 7)) & mask;
            }
            return;
        }
        var offset = 0;
        if (bitMasks is not null)
        {
            var pixels = (int[])storage!;
            for (var x = 0; x < width; x++)
            {
                var pixel = unchecked((uint)pixels[rowStart + x]);
                for (var band = 0; band < numberOfBands; band++)
                    samples[offset++] = unchecked((int)((pixel & (uint)bitMasks[band]) >> bitShifts![band]));
            }
            return;
        }
        switch (storage)
        {
            case byte[] bytes:
                for (var x = 0; x < width; x++, rowStart += pixelStride)
                    for (var band = 0; band < numberOfBands; band++)
                        samples[offset++] = unchecked((byte)bytes[rowStart + bandOffsets[band]]);
                return;
            case short[] words:
                for (var x = 0; x < width; x++, rowStart += pixelStride)
                    for (var band = 0; band < numberOfBands; band++)
                        samples[offset++] = unchecked((ushort)words[rowStart + bandOffsets[band]]);
                return;
            case int[] integers:
                for (var x = 0; x < width; x++, rowStart += pixelStride)
                    for (var band = 0; band < numberOfBands; band++)
                        samples[offset++] = integers[rowStart + bandOffsets[band]];
                return;
            default:
                throw new InvalidOperationException("Raster does not use array-backed storage.");
        }
    }

    public object GetDataElements(
        int x,
        int y,
        int width,
        int height,
        object? output)
    {
        ValidateRegion(x, y, width, height);
        if (bitmap is not null && TransferType == DrawingHelpers.DATA_BUFFER_TYPE_INT)
        {
            var values = output as int[] ?? new int[checked(width * height)];
            if (values.Length < width * height) throw new IndexOutOfRangeException();
            var offset = 0;
            var pixels = view!;
            var bgr = imageType == DrawingHelpers.TYPE_INT_BGR;
            var alphaMask = imageType == DrawingHelpers.TYPE_INT_ARGB ||
                            pixels.AlphaType != SKAlphaType.Opaque
                ? 0xff000000u
                : 0u;
            for (var row = y; row < y + height; row++)
            {
                for (var column = x; column < x + width; column++)
                {
                    var color = pixels.Get(column, row);
                    values[offset++] = bgr
                        ? color.Red | color.Green << 8 | color.Blue << 16
                        : unchecked((int)(((uint)color.Alpha << 24 & alphaMask) |
                                          (uint)color.Red << 16 |
                                          (uint)color.Green << 8 |
                                          color.Blue));
                }
            }
            return values;
        }

        if (bitMasks is not null)
        {
            var packed = output as int[] ?? new int[checked(width * height)];
            if (packed.Length < width * height) throw new IndexOutOfRangeException();
            var data = (int[])storage!;
            for (var row = 0; row < height; row++)
                Array.Copy(data, (y + row) * scanlineStride + x, packed, row * width, width);
            return packed;
        }

        var length = checked(width * height * NumberOfBands);
        if (TransferType == DrawingHelpers.DATA_BUFFER_TYPE_USHORT)
        {
            var words = output as short[] ?? new short[length];
            if (words.Length < length) throw new IndexOutOfRangeException();
            var wordOffset = 0;
            for (var row = y; row < y + height; row++)
            {
                for (var column = x; column < x + width; column++)
                {
                    for (var band = 0; band < NumberOfBands; band++)
                    {
                        words[wordOffset++] = unchecked((short)GetComponent(column, row, band));
                    }
                }
            }
            return words;
        }

        if (TransferType == DrawingHelpers.DATA_BUFFER_TYPE_INT)
        {
            var values = output as int[] ?? new int[length];
            if (values.Length < length) throw new IndexOutOfRangeException();
            var valueOffset = 0;
            for (var row = y; row < y + height; row++)
            {
                for (var column = x; column < x + width; column++)
                {
                    for (var band = 0; band < NumberOfBands; band++)
                    {
                        values[valueOffset++] = GetComponent(column, row, band);
                    }
                }
            }
            return values;
        }

        var bytes = output as byte[] ?? new byte[length];
        if (bytes.Length < length) throw new IndexOutOfRangeException();
        var byteOffset = 0;
        if (view is not null && storage is null)
        {
            for (var row = y; row < y + height; row++)
            {
                for (var column = x; column < x + width; column++)
                {
                    var color = view.Get(column, row);
                    for (var band = 0; band < NumberOfBands; band++)
                        bytes[byteOffset++] = unchecked((byte)Component(color, band));
                }
            }
            return bytes;
        }
        for (var row = y; row < y + height; row++)
        {
            for (var column = x; column < x + width; column++)
            {
                for (var band = 0; band < NumberOfBands; band++)
                {
                    bytes[byteOffset++] = unchecked((byte)GetComponent(column, row, band));
                }
            }
        }
        return bytes;
    }

    public object GetDataElements(int x, int y, object? output) =>
        GetDataElements(x, y, 1, 1, output);

    public void SetPixels(int x, int y, int width, int height, int[] pixels)
    {
        ArgumentNullException.ThrowIfNull(pixels);
        ValidateRegion(x, y, width, height);
        if (pixels.Length < width * height * NumberOfBands) throw new IndexOutOfRangeException();
        var offset = 0;
        if (bitmap is not null && storage is null)
        {
            using var access = new PixelAccess(bitmap);
            if (NumberOfBands switch
                {
                    4 => access.TrySetPixels(x, y, width, height, pixels),
                    3 => access.TrySetOpaquePixels(x, y, width, height, pixels),
                    1 => access.TrySetSamples(x, y, width, height, 0, pixels),
                    _ => false
                })
                return;
            for (var row = y; row < y + height; row++)
                for (var column = x; column < x + width; column++)
                {
                    access.Set(column, row, PixelColor(pixels, offset));
                    offset += NumberOfBands;
                }
            return;
        }
        if (InterleavedBytes is { } bytes)
        {
            for (var row = y; row < y + height; row++)
            {
                var index = checked(row * scanlineStride + x * pixelStride);
                if (numberOfBands == 3)
                {
                    int red = bandOffsets[0], green = bandOffsets[1], blue = bandOffsets[2];
                    for (var column = 0; column < width; column++, index += pixelStride, offset += 3)
                    {
                        bytes[index + red] = unchecked((byte)pixels[offset]);
                        bytes[index + green] = unchecked((byte)pixels[offset + 1]);
                        bytes[index + blue] = unchecked((byte)pixels[offset + 2]);
                    }
                    continue;
                }
                for (var column = 0; column < width; column++, index += pixelStride)
                    foreach (var bandOffset in bandOffsets)
                        bytes[index + bandOffset] = unchecked((byte)pixels[offset++]);
            }
            return;
        }
        if (bitMasks is not null)
        {
            var packed = (int[])storage!;
            for (var row = y; row < y + height; row++)
            {
                foreach (ref var pixel in packed.AsSpan(row * scanlineStride + x, width))
                {
                    var value = pixel;
                    for (var band = 0; band < bitMasks.Length; band++)
                    {
                        var mask = bitMasks[band];
                        value = value & ~mask | pixels[offset++] << bitShifts![band] & mask;
                    }
                    pixel = value;
                }
            }
            return;
        }
        for (var row = y; row < y + height; row++)
        {
            for (var column = x; column < x + width; column++)
            {
                for (var band = 0; band < NumberOfBands; band++)
                {
                    SetComponent(column, row, band, pixels[offset++]);
                }
            }
        }
    }

    public void SetDataElements(int x, int y, object values)
    {
        ArgumentNullException.ThrowIfNull(values);
        ValidateRegion(x, y, 1, 1);
        if (bitmap is not null &&
            TransferType == DrawingHelpers.DATA_BUFFER_TYPE_INT &&
            values is int[] packed)
        {
            if (packed.Length == 0) throw new IndexOutOfRangeException();
            if (imageType == DrawingHelpers.TYPE_INT_BGR)
            {
                // The element GetDataElements packs: 0x00BBGGRR.
                var element = packed[0];
                view!.Set(x, y, new SKColor(
                    unchecked((byte)element),
                    unchecked((byte)(element >> 8)),
                    unchecked((byte)(element >> 16))));
                return;
            }
            SetStorageElement(y * Width + x, packed[0]);
            return;
        }

        if (bitmap is not null && storage is null)
        {
            var length = values switch
            {
                byte[] bytes => bytes.Length,
                short[] words => words.Length,
                int[] integers => integers.Length,
                _ => 0
            };
            if (length < NumberOfBands)
                throw new ArgumentException("Raster data elements do not match its transfer type.");
            byte Value(int band) => values switch
            {
                byte[] bytes => unchecked((byte)bytes[band]),
                short[] words => unchecked((byte)words[band]),
                int[] integers => unchecked((byte)integers[band]),
                _ => throw new ArgumentException("Unsupported raster data elements.")
            };
            var red = Value(0);
            view!.Set(x, y, NumberOfBands == 1
                ? new SKColor(red, red, red)
                : new SKColor(red, Value(1), Value(2), NumberOfBands == 4 ? Value(3) : (byte)255));
            return;
        }

        if (bitMasks is not null)
        {
            if (values is not int[] packedValues)
                throw new ArgumentException("Raster data elements do not match its transfer type.");
            if (packedValues.Length == 0) throw new IndexOutOfRangeException();
            ((int[])storage!)[y * scanlineStride + x] = packedValues[0];
            return;
        }

        switch (values)
        {
            case byte[] bytes when bytes.Length >= NumberOfBands:
                for (var band = 0; band < NumberOfBands; band++)
                    SetComponent(x, y, band, unchecked((byte)bytes[band]));
                return;
            case short[] words when words.Length >= NumberOfBands:
                for (var band = 0; band < NumberOfBands; band++)
                    SetComponent(x, y, band, unchecked((ushort)words[band]));
                return;
            case int[] integers when integers.Length >= NumberOfBands:
                for (var band = 0; band < NumberOfBands; band++)
                    SetComponent(x, y, band, integers[band]);
                return;
            default:
                throw new ArgumentException("Raster data elements do not match its transfer type.");
        }
    }

    public void SetPixel(int x, int y, int[] values)
    {
        ArgumentNullException.ThrowIfNull(values);
        ValidateRegion(x, y, 1, 1);
        if (values.Length < NumberOfBands) throw new IndexOutOfRangeException();
        if (bitmap is not null && storage is null)
        {
            view!.Set(x, y, PixelColor(values, 0));
            return;
        }
        for (var band = 0; band < NumberOfBands; band++)
            SetComponent(x, y, band, values[band]);
    }

    private SKColor PixelColor(int[] values, int offset) =>
        NumberOfBands == 1
            ? new SKColor(unchecked((byte)values[offset]), unchecked((byte)values[offset]), unchecked((byte)values[offset]))
            : new SKColor(unchecked((byte)values[offset]), unchecked((byte)values[offset + 1]),
                unchecked((byte)values[offset + 2]), NumberOfBands == 4 ? unchecked((byte)values[offset + 3]) : (byte)255);

    public int[] GetPixel(int x, int y, int[]? values)
    {
        ValidateRegion(x, y, 1, 1);
        values ??= new int[NumberOfBands];
        if (values.Length < NumberOfBands) throw new IndexOutOfRangeException();
        if (bitmap is not null && storage is null)
        {
            var color = view!.Get(x, y);
            for (var band = 0; band < NumberOfBands; band++)
                values[band] = Component(color, band);
        }
        else
            for (var band = 0; band < NumberOfBands; band++)
                values[band] = GetComponent(x, y, band);
        return values;
    }

    public float[] GetPixel(int x, int y, float[]? values)
    {
        ValidateRegion(x, y, 1, 1);
        values ??= new float[NumberOfBands];
        if (values.Length < NumberOfBands) throw new IndexOutOfRangeException();
        if (bitmap is not null && storage is null)
        {
            var color = view!.Get(x, y);
            for (var band = 0; band < NumberOfBands; band++)
                values[band] = Component(color, band);
        }
        else
            for (var band = 0; band < NumberOfBands; band++)
                values[band] = GetComponent(x, y, band);
        return values;
    }

    public void SetPixel(int x, int y, float[] values)
    {
        ArgumentNullException.ThrowIfNull(values);
        ValidateRegion(x, y, 1, 1);
        if (values.Length < NumberOfBands) throw new IndexOutOfRangeException();
        if (bitmap is not null && storage is null)
        {
            var red = unchecked((byte)(int)values[0]);
            view!.Set(x, y, NumberOfBands == 1
                ? new SKColor(red, red, red)
                : new SKColor(red, unchecked((byte)(int)values[1]), unchecked((byte)(int)values[2]),
                    NumberOfBands == 4 ? unchecked((byte)(int)values[3]) : (byte)255));
            return;
        }
        for (var band = 0; band < NumberOfBands; band++)
            SetComponent(x, y, band, (int)values[band]);
    }

    internal int GetStorageElement(int index)
    {
        if ((uint)index >= (uint)StorageSize) throw new IndexOutOfRangeException();
        if (storage is byte[] bytes) return unchecked((byte)bytes[index]);
        if (storage is short[] words) return unchecked((ushort)words[index]);
        if (storage is int[] integers) return integers[index];
        var color = view!.Get(index % width, index / width);
        return NumberOfBands == 1
            ? color.Red
            : unchecked((int)((uint)color.Alpha << 24 |
                              (uint)color.Red << 16 |
                              (uint)color.Green << 8 |
                              color.Blue));
    }

    internal void SetStorageElement(int index, int value)
    {
        if ((uint)index >= (uint)StorageSize) throw new IndexOutOfRangeException();
        if (storage is not null)
        {
            SetStoredValue(index, value);
            return;
        }

        var x = index % width;
        var y = index / width;
        if (NumberOfBands == 1)
        {
            var gray = unchecked((byte)value);
            view!.Set(x, y, new SKColor(gray, gray, gray));
            return;
        }
        view!.Set(
            x,
            y,
            new SKColor(
                unchecked((byte)(value >> 16)),
                unchecked((byte)(value >> 8)),
                unchecked((byte)value),
                unchecked((byte)(value >> 24))));
    }

    private int GetComponent(int x, int y, int band)
    {
        if ((uint)band >= (uint)NumberOfBands) throw new IndexOutOfRangeException();
        if (packedPixelBits != 0)
        {
            var bitOffset = x * packedPixelBits;
            var index = y * scanlineStride + bitOffset / 8;
            var shift = 8 - packedPixelBits - bitOffset % 8;
            var mask = (1 << packedPixelBits) - 1;
            return unchecked((byte)((byte[])storage!)[index]) >> shift & mask;
        }
        if (bitMasks is not null)
        {
            return unchecked((int)(
                ((uint)((int[])storage!)[y * scanlineStride + x] & (uint)bitMasks[band]) >>
                bitShifts![band]));
        }
        return storage is not null
            ? GetStorageElement(StorageIndex(x, y, band))
            : Component(view!.Get(x, y), band);
    }

    private void SetComponent(int x, int y, int band, int value)
    {
        if ((uint)band >= (uint)NumberOfBands) throw new IndexOutOfRangeException();
        if (packedPixelBits != 0)
        {
            var bytes = (byte[])storage!;
            var bitOffset = x * packedPixelBits;
            var index = y * scanlineStride + bitOffset / 8;
            var shift = 8 - packedPixelBits - bitOffset % 8;
            var componentMask = (1 << packedPixelBits) - 1;
            var mask = componentMask << shift;
            var current = unchecked((byte)bytes[index]);
            bytes[index] = unchecked(
                (byte)(current & ~mask | (value & componentMask) << shift));
            return;
        }
        if (bitMasks is not null)
        {
            var data = (int[])storage!;
            var index = y * scanlineStride + x;
            var bandMask = bitMasks[band];
            data[index] = data[index] & ~bandMask | value << bitShifts![band] & bandMask;
            return;
        }
        if (storage is not null)
        {
            SetStoredValue(StorageIndex(x, y, band), value);
            return;
        }
        view!.Set(x, y, WithComponent(view.Get(x, y), band, value));
    }

    private int StorageIndex(int x, int y, int band) =>
        checked(y * scanlineStride + x * pixelStride + bandOffsets[band]);

    private void SetStoredValue(int index, int value)
    {
        switch (storage)
        {
            case byte[] bytes:
                bytes[index] = unchecked((byte)value);
                break;
            case short[] words:
                words[index] = unchecked((short)value);
                break;
            case int[] integers:
                integers[index] = value;
                break;
            default:
                throw new InvalidOperationException("Raster does not use array-backed storage.");
        }
    }

    // The array holding a live view's image pixels when it is what getData()
    // returns (int- and byte-backed images), marked as handed out.
    private Array? ExposedPixelArray()
    {
        if (storage is not null || bitmap is null) return null;
        Array? pixels = TransferType == DrawingHelpers.DATA_BUFFER_TYPE_INT
            ? bitmap.IntPixels
            : TransferType == DrawingHelpers.DATA_BUFFER_TYPE_BYTE && NumberOfBands == 1
                ? bitmap.BytePixels
                : null;
        return pixels;
    }

    // DataBufferByte.getData(). A view of a byte-backed bitmap (Java's
    // TYPE_BYTE_GRAY images) returns the bitmap's pixels. Any other bitmap
    // view's samples move into a managed array once; for an image's retained
    // raster that array becomes the image's storage, as in Java
    // (DrawingHelpers.ExposeSamples).
    internal byte[] ByteData {
    get {
          if (TransferType == DrawingHelpers.DATA_BUFFER_TYPE_BYTE &&
              ExposedPixelArray() is byte[] pixels)
              return pixels;
          if (storage is null)
          {
              MaterializeStorage(DrawingHelpers.DATA_BUFFER_TYPE_BYTE);
              if (storage is byte[] samples) DrawingHelpers.ExposeSamples(bitmap!, this, samples);
          }
          return storage as byte[]
              ?? throw new InvalidOperationException("Raster is not byte-backed.");
      }
  }

    // DataBufferInt.getData(): the int storage itself. An array-backed raster
    // returns its array, and a view of an int-backed bitmap (Java's
    // TYPE_INT_RGB and TYPE_INT_ARGB images) the bitmap's pixels. Any other
    // bitmap's pixels are not packed ints Java code can address, so its data
    // elements are read once, in bulk, into a detached array.
    internal int[] GetIntData()
    {
        if (storage is int[] integers) return integers;
        if (storage is not null || bitmap is null ||
            TransferType != DrawingHelpers.DATA_BUFFER_TYPE_INT)
            throw new InvalidOperationException("Raster is not int-backed.");
        if (bitmap.IntPixels is { } pixels)
        {
            return pixels;
        }
        var elements = new int[StorageSize];
        using var access = new PixelAccess(bitmap);
        var index = 0;
        for (var y = 0; y < Height; y++)
        {
            for (var x = 0; x < Width; x++)
            {
                var color = access.Get(x, y);
                elements[index++] = NumberOfBands == 1
                    ? color.Red
                    : unchecked((int)((uint)color.Alpha << 24 | (uint)color.Red << 16 |
                                      (uint)color.Green << 8 | color.Blue));
            }
        }
        return elements;
    }

    internal short[] UShortData {
    get {
          if (storage is null) MaterializeStorage(DrawingHelpers.DATA_BUFFER_TYPE_USHORT);
          return storage as short[]
              ?? throw new InvalidOperationException("Raster is not unsigned-short-backed.");
      }
  }

    private void MaterializeStorage(int dataType)
    {
        if (bitmap is null || TransferType != dataType)
            throw new InvalidOperationException("Raster storage type does not match.");
        storage = dataType == DrawingHelpers.DATA_BUFFER_TYPE_BYTE
            ? new byte[checked(Width * Height * NumberOfBands)]
            : new short[checked(Width * Height * NumberOfBands)];
        using var access = new PixelAccess(bitmap);
        if (storage is byte[] samples &&
            access.TryCopyComponents(Width, Height, samples, bandOffsets))
            return;
        for (var y = 0; y < Height; y++)
        {
            for (var x = 0; x < Width; x++)
            {
                var color = access.Get(x, y);
                for (var band = 0; band < NumberOfBands; band++)
                {
                    SetStoredValue(StorageIndex(x, y, band), Component(color, band));
                }
            }
        }
    }

    private int Component(SKColor color, int band) =>
        NumberOfBands == 1 ? color.Red :
        band switch
        {
            0 => color.Red,
            1 => color.Green,
            2 => color.Blue,
            3 => color.Alpha,
            _ => throw new IndexOutOfRangeException()
        };

    private SKColor WithComponent(SKColor color, int band, int value)
    {
        var component = unchecked((byte)value);
        if (NumberOfBands == 1)
        {
            return new SKColor(component, component, component);
        }
        var alpha = NumberOfBands == 3 ? byte.MaxValue : color.Alpha;
        return band switch
        {
            0 => new SKColor(component, color.Green, color.Blue, alpha),
            1 => new SKColor(color.Red, component, color.Blue, alpha),
            2 => new SKColor(color.Red, color.Green, component, alpha),
            3 => new SKColor(color.Red, color.Green, color.Blue, component),
            _ => throw new IndexOutOfRangeException()
        };
    }

    private void ValidateRegion(int x, int y, int width, int height)
    {
        if (x < 0 || y < 0 || width < 0 || height < 0 ||
            x > Width - width || y > Height - height)
        {
            throw new IndexOutOfRangeException();
        }
    }
}
