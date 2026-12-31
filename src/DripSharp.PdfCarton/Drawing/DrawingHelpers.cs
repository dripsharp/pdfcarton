// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

#nullable enable

using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using DripSharp.Runtime;
using SkiaSharp;

namespace DripSharp.PdfCarton.Drawing;

#pragma warning disable CS0618 // SKPath stays mutable while a path is built.

static class DrawingHelpers {
    internal const int SCALE_SMOOTH = 4;
    internal const int TYPE_TRANSLATION = 1;
    internal const int TYPE_UNIFORM_SCALE = 2;
    internal const int TYPE_GENERAL_SCALE = 4;
    internal const int TYPE_MASK_SCALE = TYPE_UNIFORM_SCALE | TYPE_GENERAL_SCALE;
    internal const int TYPE_GENERAL_ROTATION = 16;
    internal const int TYPE_GENERAL_TRANSFORM = 32;
    internal const int TYPE_FLIP = 64;
    internal const int TYPE_CUSTOM = 0;
    internal const int TYPE_INT_RGB = 1;
    internal const int TYPE_INT_ARGB = 2;
    internal const int TYPE_INT_BGR = 4;
    internal const int TYPE_3BYTE_BGR = 5;
    internal const int TYPE_4BYTE_ABGR = 6;
    internal const int TYPE_BYTE_GRAY = 10;
    internal const int TYPE_BYTE_BINARY = 12;
    internal const int DATA_BUFFER_TYPE_BYTE = 0;
    internal const int DATA_BUFFER_TYPE_USHORT = 1;
    internal const int DATA_BUFFER_TYPE_SHORT = 2;
    internal const int DATA_BUFFER_TYPE_INT = 3;

    sealed class ImageMetadata {
        internal ImageMetadata(
            int type,
            ColorModel? colorModel = null,
            Raster? raster = null,
            SampleModel? sampleModel = null,
            int? transparency = null
        ) {
            Type = type;
            ColorModel = colorModel;
            Raster = raster;
            SampleModel = sampleModel;
            Transparency = transparency;
        }

        internal int Type { get; }
        internal ColorModel? ColorModel { get; }
        internal Raster? Raster { get; }
        internal SampleModel? SampleModel { get; }
        internal int? Transparency { get; }

        // Set by CreateDeferredImage: the native pixels have not been rendered
        // from Raster yet. Read and cleared under a lock on this instance.
        internal bool NativePending { get; set; }

        // Set by CreateDeferredImage and ExposeSamples: Raster is managed
        // storage the native pixels are rendered from, not a view of them, so
        // native drawing must be copied back into it (BeginNativeDrawing).
        internal bool DetachedRaster { get; set; }

        // A detached raster's view of the native pixels it renders to,
        // created on first use under a lock on this instance.
        internal BitmapView? NativeView;

        // Set by ExposeSamples: Raster's exposed sample array, and a copy of
        // the samples the native pixels show (MarkRendered keeps it current).
        // Used under a lock on this instance.
        internal byte[]? ExposedSamples;
        internal byte[]? RenderedSamples;

        // Without ColorModel or Transparency (a decoded image, whose decoder
        // colour model is unknown), the transparency classified from the
        // pixels on first use; 0 until then. Written under a lock on this
        // instance.
        internal int PixelTransparency;
    }

    // Bitmap -> metadata with atomic replacement. netstandard2.0's
    // ConditionalWeakTable has no AddOrUpdate, and Remove-then-Add races: a
    // concurrent Add throws and readers briefly see no entry.
    sealed class ImageMetadataTable {
        sealed class Entry {
            internal ImageMetadata? Metadata;
        }

        static readonly ConditionalWeakTable<Bitmap, Entry>.CreateValueCallback CreateEntry =
            _ => new Entry();
        readonly ConditionalWeakTable<Bitmap, Entry> entries = new();

        internal bool TryGetValue(Bitmap bitmap, out ImageMetadata metadata) {
            metadata = entries.TryGetValue(bitmap, out var entry)
                ? Volatile.Read(ref entry.Metadata)!
                : null!;
            return metadata is not null;
        }

        internal void Set(Bitmap bitmap, ImageMetadata metadata) =>
            Volatile.Write(ref entries.GetValue(bitmap, CreateEntry).Metadata, metadata);

        // Installs metadata only if the bitmap's entry is still expected.
        internal bool TryReplace(Bitmap bitmap, ImageMetadata? expected, ImageMetadata metadata) =>
            ReferenceEquals(
                Interlocked.CompareExchange(
                    ref entries.GetValue(bitmap, CreateEntry).Metadata,
                    metadata,
                    expected
                ),
                expected
            );
    }

    static readonly ImageMetadataTable ImageMetadataByBitmap = new();
    static readonly Lazy<IccProfile> StandardSrgbProfile = new(CreateSrgbProfile);

    // Apache PDFBox's bundled sRGB.icc, gzip-compressed for a compact authored
    // runtime representation. Upstream SHA-256:
    // bfb1c597bf5bf922bca57de556b972695e2ff60de305b43dc98c91f4d4154497.
    const string StandardSrgbProfileGzipBase64 = """
        H4sIAAAAAAACA+2ZV1BUWRrHz72dEw3dTZOhyUmihAYk5yQ5igp0N5kWmhwURQZHYAQRkaQIIgo44OgQZBQVUQyIggIq6jQyCCjj4CgmVJbGB7dqq/Zpd1+2/w/3/uo7p+537q1TdX9VBwAZfAIrMQXWByCRm8rzdbZjBIeEMjD3ARaQABFQADqClZLk6efkD1YjmAv+Je/GASS439MRjOedJcUUf9AxPDrr8ujNZMtm8O9DZCdy2QBAtFWOY3NSWKu8c5Vj2IlsQX1OwBmpSakAwN6rTOOtLnCV2QKO/MaZAo7+xiVrc/x97Vf5KABYYvQa408JOHKNKT0CZsXwEgGQHlidr8JK4q0+X1rQS/HbGtYiKngfRjSHy+FFpHLYDPCfzj/1QqWsfnzwX8r/qo9g73yjN5ZrewKiV32vbasAgPkKAETZ95rKYQDIuwHo6vteizwOQHcZAJJPWWm89G815NraAR6QAQ1IAXmgDDSADjAEpsAC2ABH4Aa8gD8IAVsAC8SARMADGSAX7AKFoBiUgYOgBtSDJtAC2sEZ0A3Og8vgGrgF7oIxMAn4YAa8BIvgHViGIAgDkSAqJAUpQKqQNmQIMSEryBHygHyhECgcioa4UBqUC+2GiqFyqAZqgFqgX6Bz0GXoBjQCPYSmoHnob+gTjICJMA2Wg9VgPZgJ28LusD+8GY6Gk+FsuADeB1fBjfApuAu+DN+Cx2A+/BJeQgAEAUFHKCJ0EEyEPcILEYqIQvAQOxBFiEpEI6Id0YsYRNxD8BELiI9INJKKZCB1kBZIF2QAkoVMRu5AliBrkCeRXcgB5D3kFHIR+RVFQsmitFHmKFdUMCoalYEqRFWimlGdqKuoMdQM6h0ajaaj1dGmaBd0CDoOnYMuQR9Gd6AvoUfQ0+glDAYjhdHGWGK8MBGYVEwhphpzCnMRM4qZwXzAErAKWEOsEzYUy8XmYyuxrdg+7Ch2FruME8Wp4sxxXjg2LgtXimvC9eLu4GZwy3gxvDreEu+Pj8Pvwlfh2/FX8Y/xbwgEghLBjOBDiCXsJFQRThOuE6YIH4kUohbRnhhGTCPuI54gXiI+JL4hkUhqJBtSKCmVtI/UQrpCekr6IEIV0RVxFWGL5InUinSJjIq8IuPIqmRb8hZyNrmSfJZ8h7wgihNVE7UXjRDdIVorek50QnRJjCpmIOYllihWItYqdkNsjoKhqFEcKWxKAeUY5QplmoqgKlPtqSzqbmoT9Sp1hoamqdNcaXG0YtrPtGHaojhF3Eg8UDxTvFb8gjifjqCr0V3pCfRS+hn6OP2ThJyErQRHYq9Eu8SoxHtJGUkbSY5kkWSH5JjkJymGlKNUvNR+qW6pJ9JIaS1pH+kM6SPSV6UXZGgyFjIsmSKZMzKPZGFZLVlf2RzZY7JDskty8nLOckly1XJX5Bbk6fI28nHyFfJ98vMKVAUrhViFCoWLCi8Y4gxbRgKjijHAWFSUVXRRTFNsUBxWXFZSVwpQylfqUHqijFdmKkcpVyj3Ky+qKKh4quSqtKk8UsWpMlVjVA+pDqq+V1NXC1Lbo9atNqcuqe6qnq3epv5Yg6RhrZGs0ahxXxOtydSM1zyseVcL1jLWitGq1bqjDWubaMdqH9YeWYdaZ7aOu65x3YQOUcdWJ12nTWdKl67roZuv2637Sk9FL1Rvv96g3ld9Y/0E/Sb9SQOKgZtBvkGvwd+GWoYsw1rD++tJ653W563vWf/aSNuIY3TE6IEx1djTeI9xv/EXE1MTnkm7ybypimm4aZ3pBJPG9GaWMK+boczszPLMzpt9NDcxTzU/Y/6XhY5FvEWrxdwG9Q2cDU0bpi2VLCMsGyz5VgyrcKujVnxrResI60brZzbKNmybZptZW03bONtTtq/s9O14dp127+3N7bfbX3JAODg7FDkMO1IcAxxrHJ86KTlFO7U5LTobO+c4X3JBubi77HeZcJVzZbm2uC66mbptdxtwJ7r7ude4P/PQ8uB59HrCnm6eBzwfb1TdyN3Y7QW8XL0OeD3xVvdO9v7NB+3j7VPr89zXwDfXd9CP6rfVr9Xvnb+df6n/ZIBGQFpAfyA5MCywJfB9kENQeRA/WC94e/CtEOmQ2JCeUExoYGhz6NImx00HN82EGYcVho1vVt+cufnGFuktCVsubCVvjdh6NhwVHhTeGv45wiuiMWIp0jWyLnKRZc86xHrJtmFXsOc5lpxyzmyUZVR51Fy0ZfSB6PkY65jKmIVY+9ia2NdxLnH1ce/jveJPxK8kBCV0JGITwxPPcSnceO7ANvltmdtGkrSTCpP4yebJB5MXee685hQoZXNKTypt9Sc9lKaR9kPaVLpVem36h4zAjLOZYpnczKEsray9WbPZTtnHc5A5rJz+XMXcXblT2223N+yAdkTu6M9TzivIm9npvPPkLvyu+F238/Xzy/Pf7g7a3VsgV7CzYPoH5x/aCkUKeYUTeyz21P+I/DH2x+G96/dW7/1axC66WaxfXFn8uYRVcvMng5+qflrZF7VvuNSk9EgZuoxbNr7fev/JcrHy7PLpA54HuioYFUUVbw9uPXij0qiy/hD+UNohfpVHVU+1SnVZ9eeamJqxWrvajjrZur117w+zD48esTnSXi9XX1z/6Wjs0QcNzg1djWqNlcfQx9KPPW8KbBo8zjze0izdXNz85QT3BP+k78mBFtOWllbZ1tI2uC2tbf5U2Km7Pzv83NOu097QQe8oPg1Op51+8Uv4L+Nn3M/0n2Webf9V9de6TmpnURfUldW12B3Tze8J6Rk553auv9eit/M33d9OnFc8X3tB/EJpH76voG/lYvbFpUtJlxYuR1+e7t/aP3kl+Mr9AZ+B4avuV69fc7p2ZdB28OJ1y+vnb5jfOHeTebP7lsmtriHjoc7bxrc7h02Gu+6Y3um5a3a3d2TDSN+o9ejlew73rt13vX9rbOPYyHjA+IOJsAn+A/aDuYcJD18/Sn+0PLnzMepx0RPRJ5VPZZ82/q75ewffhH9hymFq6Jnfs8lp1vTLP1L++DxT8Jz0vHJWYbZlznDu/LzT/N0Xm17MvEx6ubxQ+KfYn3WvNF79+pfNX0OLwYszr3mvV/4ueSP15sRbo7f9S95LT98lvlt+X/RB6sPJj8yPg5+CPs0uZ3zGfK76ovml96v718criSsrQhcQuoDQBYQuIHQBoQsIXUDoAkIXELqA0AWELiB0AaELCF3g/9gF1s5xVoMQXI5NAOCfA4DHbQCqawBQiwKAHJbKyUwVjHK3MVjbkrJ4sdExqesYaSkcRhSPw0nIAvh/AHXlhbUKGwAA
        """;

    internal static Bitmap ReadImage(JavaFile file) => ReadImage(file.OpenFileInfo());

    internal static Bitmap ReadImage(FileInfo file) {
        ArgumentNullException.ThrowIfNull(file);
        try {
            return DecodeImage(File.ReadAllBytes(file.FullName));
        } catch (IOException error) when (error is not LimitExceededException) {
            throw new IOException($"Unsupported or invalid image: {file.FullName}", error);
        }
    }

    internal static Bitmap ReadImage(Stream stream) {
        ArgumentNullException.ThrowIfNull(stream);
        using var encoded = new MemoryStream();
        stream.CopyTo(encoded);
        return DecodeImage(encoded.ToArray());
    }

    // SKBitmap.Decode(Stream) into an image: an unpremultiplied source
    // decodes premultiplied, in the codec's colour type. ImageReader, which
    // calls it, checks the image's size and scans first.
    internal static Bitmap? DecodeStream(Stream stream) {
        using var codec = SKCodec.Create(stream);
        if (codec is null) {
            return null;
        }
        var source = codec.Info;
        var info = new SKImageInfo(
            source.Width,
            source.Height,
            source.ColorType,
            source.AlphaType == SKAlphaType.Unpremul ? SKAlphaType.Premul : source.AlphaType
        );
        var bitmap = new Bitmap(info);
        SKCodecResult result;
        using (var lease = bitmap.Lease())
            result = codec.GetPixels(info, lease.Bitmap.GetPixels());
        return result is SKCodecResult.Success or SKCodecResult.IncompleteInput ? bitmap : null;
    }

    internal static Bitmap DecodeImage(byte[] encoded, int imageIndex = 0) {
        if (imageIndex < 0) {
            throw new IndexOutOfRangeException("Image index must not be negative.");
        }
        var sixteenBitPng = DecodeSixteenBitPng(encoded);
        if (sixteenBitPng is not null) {
            if (imageIndex == 0) {
                return sixteenBitPng;
            }
            throw new IndexOutOfRangeException("This image stream exposes a single image.");
        }
        Bitmap? bitmap;
        if (IsTiff(encoded)) {
            bitmap = DecodeTiff(encoded, imageIndex);
        } else {
            if (imageIndex != 0) {
                throw new IndexOutOfRangeException("This image stream exposes a single image.");
            }
            try {
                bitmap = DecodeSkia(encoded);
            } catch (ArgumentNullException) {
                bitmap = null;
            }
        }
        if (bitmap is null) {
            throw new IOException("Unsupported or invalid image stream.");
        }
        if (!IsTiff(encoded)) {
            RegisterDecodedImageType(
                bitmap,
                IsGif(encoded) ? InferGifImageType(encoded) : InferImageType(bitmap),
                encoded
            );
        }
        return bitmap;
    }

    // Java's PNG reader gives a PNG with an alpha channel (colour type 4 or
    // 6) a TRANSLUCENT colour model whatever its alpha samples; other decoded
    // images are classified from their pixels on first use.
    internal static void RegisterDecodedImageType(Bitmap bitmap, int type, byte[] encoded) {
        ReadOnlySpan<byte> png = [137, 80, 78, 71, 13, 10, 26, 10];
        if (encoded.Length > 25
            && encoded.AsSpan(0, png.Length).SequenceEqual(png)
            && encoded[25] is 4 or 6
            && bitmap.AlphaType != SKAlphaType.Opaque
        ) {
            ImageMetadataByBitmap.Set(
                bitmap,
                new ImageMetadata(type, transparency: Transparency.TRANSLUCENT)
            );
            return;
        }
        RegisterImageType(bitmap, type);
    }

    static Bitmap? DecodeSixteenBitPng(byte[] encoded) {
        ReadOnlySpan<byte> signature = [137, 80, 78, 71, 13, 10, 26, 10];
        if (encoded.Length < 33 || !encoded.AsSpan(0, signature.Length).SequenceEqual(signature)) {
            return null;
        }

        static uint ReadUInt32(byte[] bytes, int offset) =>
            BinaryPrimitives.ReadUInt32BigEndian(bytes.AsSpan(offset, 4));
        static int ReadInt32(byte[] bytes, int offset) => checked((int)ReadUInt32(bytes, offset));

        var width = 0;
        var height = 0;
        var componentCount = 0;
        using var compressed = new MemoryStream();
        for (var offset = 8; offset + 12 <= encoded.Length; ) {
            var length = ReadInt32(encoded, offset);
            var dataOffset = checked(offset + 8);
            var nextOffset = checked(dataOffset + length + 4);
            if (length < 0 || nextOffset > encoded.Length) {
                throw new IOException("Invalid PNG chunk length.");
            }
            var chunkType = encoded.AsSpan(offset + 4, 4);
            if (chunkType.SequenceEqual("IHDR"u8)) {
                if (length != 13) {
                    throw new IOException("Invalid PNG image header.");
                }
                PdfCartonSettings.CheckImageSize(
                    ReadUInt32(encoded, dataOffset),
                    ReadUInt32(encoded, dataOffset + 4)
                );
                width = ReadInt32(encoded, dataOffset);
                height = ReadInt32(encoded, dataOffset + 4);
                if (encoded[dataOffset + 8] != 16) {
                    return null;
                }
                componentCount = encoded[dataOffset + 9] switch {
                    2 => 3,
                    6 => 4,
                    _ => 0,
                };
                if (componentCount == 0) {
                    return null;
                }
                if (encoded[dataOffset + 10] != 0
                    || encoded[dataOffset + 11] != 0
                    || encoded[dataOffset + 12] != 0
                ) {
                    return null;
                }
            } else if (chunkType.SequenceEqual("IDAT"u8)) {
                compressed.Write(encoded, dataOffset, length);
            } else if (chunkType.SequenceEqual("IEND"u8)) {
                break;
            }
            offset = nextOffset;
        }
        if (width <= 0 || height <= 0 || componentCount == 0 || compressed.Length == 0) {
            throw new IOException("Incomplete 16-bit PNG image.");
        }

        var compressedBytes = compressed.ToArray();
        if (compressedBytes.Length < 6
            || (compressedBytes[0] & 0x0f) != 8
            || ((compressedBytes[0] << 8) + compressedBytes[1]) % 31 != 0
            || (compressedBytes[1] & 0x20) != 0
        ) {
            throw new IOException("Invalid PNG zlib stream.");
        }
        var bytesPerPixel = checked(componentCount * 2);
        var rowLength = checked(width * bytesPerPixel);
        var expectedLength = checked((rowLength + 1) * height);
        using var inflated = new MemoryStream();
        using (var deflateSource =
            new MemoryStream(compressedBytes, 2, compressedBytes.Length - 6, writable: false)
        )
        using (var zlib = new DeflateStream(deflateSource, CompressionMode.Decompress, leaveOpen: false)) {
            // A few megabytes can inflate to gigabytes, whatever the size in the header.
            var buffer = new byte[81920];
            int read;
            while ((read = zlib.Read(buffer, 0, buffer.Length)) > 0) {
                if (read > expectedLength - inflated.Length) {
                    throw new IOException("Unexpected 16-bit PNG scanline length.");
                }
                inflated.Write(buffer, 0, read);
            }
        }
        var filtered = inflated.ToArray();
        var expectedAdler = (uint)compressedBytes[^4] << 24
            | (uint)compressedBytes[^3] << 16
            | (uint)compressedBytes[^2] << 8
            | compressedBytes[^1];
        if (Adler32(filtered) != expectedAdler) {
            throw new IOException("PNG zlib checksum does not match its image data.");
        }
        if (filtered.Length != expectedLength) {
            throw new IOException("Unexpected 16-bit PNG scanline length.");
        }

        var raster = new Raster(DATA_BUFFER_TYPE_USHORT, width, height, componentCount);
        var previous = new byte[rowLength];
        var current = new byte[rowLength];
        var sourceOffset = 0;
        var pixel = new short[componentCount];
        for (var y = 0; y < height; y++) {
            var filter = filtered[sourceOffset++];
            Array.Copy(filtered, sourceOffset, current, 0, rowLength);
            sourceOffset += rowLength;
            UnfilterPngRow(current, previous, bytesPerPixel, filter);
            for (var x = 0; x < width; x++) {
                var pixelOffset = x * bytesPerPixel;
                for (var component = 0; component < componentCount; component++) {
                    var componentOffset = pixelOffset + component * 2;
                    pixel[component] = (short)(ushort)(
                        current[componentOffset] << 8 | current[componentOffset + 1]
                    );
                }
                raster.SetDataElements(x, y, pixel);
            }
            (previous, current) = (current, previous);
        }

        var hasAlpha = componentCount == 4;
        var colorModel = new ColorModel(
            GetColorSpace(ColorSpace.CS_sRGB),
            hasAlpha,
            DATA_BUFFER_TYPE_USHORT,
            Enumerable.Repeat(16, componentCount).ToArray(),
            hasAlpha ? Transparency.TRANSLUCENT : Transparency.OPAQUE
        );
        return CreateImage(colorModel, raster, false, null);
    }

    static uint Adler32(byte[] value) {
        const uint modulus = 65521;
        uint first = 1;
        uint second = 0;
        foreach (var item in value) {
            first = (first + item) % modulus;
            second = (second + first) % modulus;
        }
        return second << 16 | first;
    }

    static void UnfilterPngRow(byte[] current, byte[] previous, int bytesPerPixel, byte filter) {
        for (var index = 0; index < current.Length; index++) {
            var left = index >= bytesPerPixel ? current[index - bytesPerPixel] : 0;
            var above = previous[index];
            var upperLeft = index >= bytesPerPixel ? previous[index - bytesPerPixel] : 0;
            var predictor = filter switch {
                0 => 0,
                1 => left,
                2 => above,
                3 => (left + above) / 2,
                4 => PngPaeth(left, above, upperLeft),
                _ => throw new IOException("Unsupported PNG scanline filter."),
            };
            current[index] = (byte)(current[index] + predictor);
        }
    }

    static int PngPaeth(int left, int above, int upperLeft) {
        var estimate = left + above - upperLeft;
        var leftDistance = Math.Abs(estimate - left);
        var aboveDistance = Math.Abs(estimate - above);
        var upperLeftDistance = Math.Abs(estimate - upperLeft);
        return leftDistance <= aboveDistance && leftDistance <= upperLeftDistance
            ? left
            : aboveDistance <= upperLeftDistance
                ? above
                : upperLeft;
    }

    static bool IsGif(byte[] encoded) => encoded.Length >= 13
        && encoded[0] == (byte)'G'
        && encoded[1] == (byte)'I'
        && encoded[2] == (byte)'F'
        && encoded[3] == (byte)'8'
        && encoded[5] == (byte)'a';

    static int InferGifImageType(byte[] encoded) {
        var packedFields = encoded[10];
        var hasGlobalColorTable = (packedFields & 0x80) != 0;
        var paletteSize = hasGlobalColorTable ? 1 << ((packedFields & 0x07) + 1) : 0;
        return paletteSize == 2 ? TYPE_BYTE_BINARY : TYPE_CUSTOM;
    }

    static Bitmap? DecodeSkia(byte[] encoded) {
        using var data = SKData.CreateCopy(encoded);
        using var codec = SKCodec.Create(data);
        if (codec is null) {
            return null;
        }
        var source = codec.Info;
        PdfCartonSettings.CheckImageSize(source.Width, source.Height);
        if (codec.EncodedFormat == SKEncodedImageFormat.Jpeg) {
            PdfCartonJpegSamples.CheckScans(encoded, source.Width, source.Height);
        }
        var info = new SKImageInfo(
            source.Width,
            source.Height,
            source.ColorType == SKColorType.Gray8 ? SKColorType.Gray8 : SKColorType.Bgra8888,
            source.AlphaType == SKAlphaType.Opaque ? SKAlphaType.Opaque : SKAlphaType.Unpremul
        );
        // Without a destination colour space Skia decodes the stored colours
        // unconverted, as it did into the source's own space.
        var bitmap = new Bitmap(info);
        SKCodecResult result;
        using (var lease = bitmap.Lease())
            result = codec.GetPixels(info, lease.Bitmap.GetPixels());
        return result is SKCodecResult.Success or SKCodecResult.IncompleteInput ? bitmap : null;
    }

    static bool IsTiff(byte[] encoded) => encoded.Length >= 4
        && ((encoded[0] == (byte)'I'
                && encoded[1] == (byte)'I'
                && encoded[2] == 42
                && encoded[3] == 0
            )
            || (encoded[0] == (byte)'M'
                && encoded[1] == (byte)'M'
                && encoded[2] == 0
                && encoded[3] == 42
            )
        );

    static Bitmap DecodeTiff(byte[] encoded, int imageIndex) {
        var littleEndian = encoded[0] == (byte)'I';
        ushort U16(int offset) {
            if ((uint)offset > encoded.Length - 2) {
                throw new IOException("Truncated TIFF field.");
            }
            return littleEndian
                ? (ushort)(encoded[offset] | encoded[offset + 1] << 8)
                : (ushort)(encoded[offset] << 8 | encoded[offset + 1]);
        }
        uint U32(int offset) {
            if ((uint)offset > encoded.Length - 4) {
                throw new IOException("Truncated TIFF field.");
            }
            return littleEndian
                ? (uint)(encoded[offset]
                    | encoded[offset + 1] << 8
                    | encoded[offset + 2] << 16
                    | encoded[offset + 3] << 24
                )
                : (uint)(encoded[offset] << 24
                    | encoded[offset + 1] << 16
                    | encoded[offset + 2] << 8
                    | encoded[offset + 3]
                );
        }

        var ifdOffset = checked((int)U32(4));
        for (var currentIndex = 0; currentIndex < imageIndex; currentIndex++) {
            var currentEntryCount = U16(ifdOffset);
            var nextOffsetLocation = checked(ifdOffset + 2 + currentEntryCount * 12);
            var nextIfdOffset = U32(nextOffsetLocation);
            if (nextIfdOffset == 0) {
                throw new IndexOutOfRangeException($"TIFF image index {imageIndex} does not exist.");
            }
            ifdOffset = checked((int)nextIfdOffset);
        }
        var entryCount = U16(ifdOffset);
        var tags = new Dictionary<ushort, uint[]>();
        for (var index = 0; index < entryCount; index++) {
            var entry = checked(ifdOffset + 2 + index * 12);
            var tag = U16(entry);
            var type = U16(entry + 2);
            var count = U32(entry + 4);
            var elementSize = type switch {
                1 => 1,
                3 => 2,
                4 => 4,
                _ => 0,
            };
            // Tags can share their values, so only those that are used are kept.
            if (elementSize == 0
                || tag
                    is not (
                        256
                        or 257
                        or 258
                        or 259
                        or 262
                        or 266
                        or 273
                        or 277
                        or 278
                        or 279
                        or 284
                        or 292
                        or 293
                        or 317
                    )
            ) {
                continue;
            }
            var byteCount = (long)count * elementSize;
            var valueOffset = byteCount <= 4 ? entry + 8 : checked((int)U32(entry + 8));
            if (byteCount > encoded.Length - valueOffset) {
                throw new IOException("Truncated TIFF field.");
            }
            var values = new uint[count];
            for (var valueIndex = 0; valueIndex < count; valueIndex++) {
                var offset = valueOffset + valueIndex * elementSize;
                values[valueIndex] = type switch {
                    1 => encoded[offset],
                    3 => U16(offset),
                    _ => U32(offset),
                };
            }
            tags[tag] = values;
        }

        uint Required(ushort tag) => tags.TryGetValue(tag, out var values) && values.Length != 0
            ? values[0]
            : throw new IOException($"Required TIFF tag {tag} is missing.");
        uint Optional(ushort tag, uint fallback) =>
            tags.TryGetValue(tag, out var values) && values.Length != 0 ? values[0] : fallback;

        PdfCartonSettings.CheckImageSize(Required(256), Required(257));
        var width = checked((int)Required(256));
        var height = checked((int)Required(257));
        var bits = tags.TryGetValue(258, out var bitValues) ? bitValues : new uint[] { 1 };
        var compression = Optional(259, 1);
        var photometric = Optional(262, 1);
        var fillOrder = Optional(266, 1);
        var samples = checked((int)Optional(277, 1));
        var rowsPerStrip = checked((int)Optional(278, (uint)height));
        var planar = Optional(284, 1);
        var predictor = Optional(317, 1);
        var t4Options = Optional(292, 0);
        var t6Options = Optional(293, 0);
        if (width <= 0
            || height <= 0
            || rowsPerStrip <= 0
            || planar != 1
            || bits.Length != samples
            || bits.Any(value => value != bits[0])
            || bits[0] is not 1 and not 8
            || samples is not 1 and not 3 and not 4
            || compression is not 1 and not 2 and not 3 and not 4 and not 5
            || fillOrder is not 1 and not 2
            || (compression is 2 or 3 or 4 && (bits[0] != 1 || samples != 1))
        ) {
            throw new IOException("Unsupported TIFF pixel layout.");
        }
        if (!tags.TryGetValue(273, out var stripOffsets)
            || !tags.TryGetValue(279, out var stripByteCounts)
            || stripOffsets.Length != stripByteCounts.Length
        ) {
            throw new IOException("Invalid TIFF strip table.");
        }

        var rowBytes = checked((width * samples * (int)bits[0] + 7) / 8);
        var pixels = new byte[checked(rowBytes * height)];
        var destinationOffset = 0;
        for (var strip = 0; strip < stripOffsets.Length; strip++) {
            var offset = checked((int)stripOffsets[strip]);
            var count = checked((int)stripByteCounts[strip]);
            if (offset < 0 || count < 0 || offset > encoded.Length - count) {
                throw new IOException("Truncated TIFF strip.");
            }
            var packed = encoded.AsSpan(offset, count).ToArray();
            var rows = Math.Min(rowsPerStrip, height - strip * rowsPerStrip);
            var required = checked(rows * rowBytes);
            if (fillOrder == 2) {
                for (var byteIndex = 0; byteIndex < packed.Length; byteIndex++) {
                    packed[byteIndex] = ReverseBits(packed[byteIndex]);
                }
            }
            var unpacked = compression switch {
                2 or 3 or 4 => DecodeTiffCcitt(
                    packed,
                    width,
                    rows,
                    checked((int)compression),
                    compression == 3 ? t4Options : t6Options
                ),
                5 => DecodeTiffLzw(packed, required),
                _ => packed,
            };
            if (unpacked.Length < required) {
                throw new IOException("Truncated TIFF pixel strip.");
            }
            Buffer.BlockCopy(unpacked, 0, pixels, destinationOffset, required);
            destinationOffset += required;
        }
        if (destinationOffset < pixels.Length) {
            throw new IOException("Incomplete TIFF image.");
        }

        if (predictor == 2 && bits[0] == 8) {
            for (var y = 0; y < height; y++) {
                var row = y * rowBytes;
                for (var x = samples; x < rowBytes; x++) {
                    pixels[row + x] = (byte)(pixels[row + x] + pixels[row + x - samples]);
                }
            }
        } else if (predictor != 1) {
            throw new IOException("Unsupported TIFF predictor.");
        }

        var imageType = bits[0] == 1
            ? TYPE_BYTE_BINARY
            : samples == 1
                ? TYPE_BYTE_GRAY
                : samples == 4
                    ? TYPE_4BYTE_ABGR
                    : TYPE_3BYTE_BGR;
        var result = CreateBitmap(width, height, imageType);
        using var output = new PixelAccess(result);
        for (var y = 0; y < height; y++) {
            for (var x = 0; x < width; x++) {
                byte red;
                byte green;
                byte blue;
                byte alpha = 255;
                if (bits[0] == 1) {
                    var set = (pixels[y * rowBytes + x / 8] & (1 << (7 - x % 8))) != 0;
                    var value = (byte)(set ^ (photometric == 0) ? 255 : 0);
                    red = green = blue = value;
                } else {
                    var pixel = y * rowBytes + x * samples;
                    if (samples == 1) {
                        var value = pixels[pixel];
                        if (photometric == 0) {
                            value = (byte)(255 - value);
                        }
                        red = green = blue = value;
                    } else {
                        red = pixels[pixel];
                        green = pixels[pixel + 1];
                        blue = pixels[pixel + 2];
                        if (samples == 4) {
                            alpha = pixels[pixel + 3];
                        }
                    }
                }
                output.Set(x, y, new SKColor(red, green, blue, alpha));
            }
        }
        return result;
    }

    static byte ReverseBits(byte value) {
        value = (byte)((value >> 4) | (value << 4));
        value = (byte)(((value & 0xcc) >> 2) | ((value & 0x33) << 2));
        return (byte)(((value & 0xaa) >> 1) | ((value & 0x55) << 1));
    }

    static byte[] DecodeTiffCcitt(
        byte[] encoded,
        int width,
        int rows,
        int compression,
        uint options
    ) {
        var rowBytes = checked((width + 7) / 8);
        var result = new byte[checked(rowBytes * rows)];
        using var source = new MemoryStream(encoded, writable: false);
        using var decoder = new DripSharp.PdfCarton.Filters.CCITTFaxDecoderStream(
            source,
            width,
            compression,
            options,
            byteAligned: false
        );
        var offset = 0;
        while (offset < result.Length) {
            var read = decoder.Read(result, offset, result.Length - offset);
            if (read <= 0) {
                throw new IOException("Truncated TIFF CCITT strip.");
            }
            offset += read;
        }
        return result;
    }

    // Stops at the bytes that the strip needs: a code of 12 bits can stand for 4 KB.
    static byte[] DecodeTiffLzw(byte[] encoded, int required) {
        var dictionary = new byte[4096][];
        var nextCode = 258;
        var codeWidth = 9;
        void Reset() {
            Array.Clear(dictionary, 0, dictionary.Length);
            for (var value = 0; value < 256; value++) {
                dictionary[value] = [(byte)value];
            }
            nextCode = 258;
            codeWidth = 9;
        }
        var bitOffset = 0;
        int ReadCode() {
            if (bitOffset + codeWidth > encoded.Length * 8) {
                return -1;
            }
            var code = 0;
            for (var bit = 0; bit < codeWidth; bit++, bitOffset++) {
                code = code << 1 | (encoded[bitOffset / 8] >> (7 - bitOffset % 8) & 1);
            }
            return code;
        }
        static byte[] Extend(byte[] prefix, byte value) {
            var result = new byte[prefix.Length + 1];
            Buffer.BlockCopy(prefix, 0, result, 0, prefix.Length);
            result[^1] = value;
            return result;
        }

        Reset();
        using var output = new MemoryStream();
        byte[]? previous = null;
        while (output.Length < required) {
            var code = ReadCode();
            if (code < 0 || code == 257) {
                break;
            }
            if (code == 256) {
                Reset();
                previous = null;
                continue;
            }
            byte[] entry;
            if (code < nextCode && dictionary[code] is not null) {
                entry = dictionary[code];
            } else if (code == nextCode && previous is not null) {
                entry = Extend(previous, previous[0]);
            } else {
                throw new IOException("Invalid TIFF LZW code.");
            }
            output.Write(entry, 0, entry.Length);
            if (previous is not null && nextCode < dictionary.Length) {
                dictionary[nextCode++] = Extend(previous, entry[0]);
                if (codeWidth < 12 && nextCode == (1 << codeWidth) - 1) {
                    codeWidth++;
                }
            }
            previous = entry;
        }
        return output.ToArray();
    }

    internal static Bitmap ScaleImage(Bitmap source, int width, int height, int hints) {
        ArgumentNullException.ThrowIfNull(source);
        if (width < 0 && height < 0) {
            throw new ArgumentException("At least one scaled image dimension must be positive.");
        }
        if (width < 0) {
            width = Math.Max(1, (int)Math.Round(source.Width * (double)height / source.Height));
        }
        if (height < 0) {
            height = Math.Max(1, (int)Math.Round(source.Height * (double)width / source.Width));
        }
        if (width == 0 || height == 0) {
            throw new ArgumentException("Scaled image dimensions cannot be zero.");
        }

        if (hints == SCALE_SMOOTH) {
            return AreaAverageImage(source, width, height);
        }
        var destination =
            new Bitmap(new SKImageInfo(width, height, source.ColorType, source.AlphaType));
        BitmapView.Publish(source);
        using var destinationLease = destination.Lease();
        var canvas = destinationLease.Canvas;
        using var paint = new SKPaint();
        using var image = DrawableImage(source, destinationLease.Bitmap);
        canvas.DrawImage(image!, new SKRect(0, 0, width, height), SKSamplingOptions.Default, paint);
        return destination;
    }

    // getScaledInstance(SCALE_SMOOTH) averages areas (black-box probes of
    // Java 25 against random opaque and translucent images, 1-bit to
    // 32-bit, scaled up and down): a destination pixel is the mean of the
    // source rectangle it covers, partly covered source pixels weighted by
    // the covered fraction and colours by their alpha, each channel rounded
    // to nearest. A gray source stays gray; anything else becomes 32-bit.
    static Bitmap AreaAverageImage(Bitmap source, int width, int height) {
        EnsureNativePixels(source);
        int sourceWidth = source.Width, sourceHeight = source.Height;
        var gray = source.ColorType == SKColorType.Gray8;
        var opaque = gray || source.AlphaType == SKAlphaType.Opaque;
        var converted = gray
            || source.ColorType == SKColorType.Bgra8888 && source.AlphaType != SKAlphaType.Premul
                ? null
                : ConvertedForReading(source);
        try {
            var destination = new Bitmap(
                new SKImageInfo(
                    width,
                    height,
                    gray ? SKColorType.Gray8 : SKColorType.Bgra8888,
                    opaque ? SKAlphaType.Opaque : SKAlphaType.Unpremul
                )
            );
            var input = converted is null ? source.PixelSpan : converted.GetPixelSpan();
            var output = destination.PixelSpan;
            int inputRowBytes = converted?.RowBytes ?? source.RowBytes,
                outputRowBytes = destination.RowBytes;
            var channels = gray ? 1 : 4;
            var columns = AreaWeights(sourceWidth, width);
            var rows = AreaWeights(sourceHeight, height);
            var area = (double)sourceWidth / width * sourceHeight / height;
            // Per destination row: the weighted sum of horizontally averaged
            // source rows, in premultiplied (alpha-weighted) channels.
            var sum = new double[width * channels];
            var filtered = new double[width * channels];
            var filteredRow = -1;
            for (var y = 0; y < height; y++) {
                Array.Clear(sum, 0, sum.Length);
                foreach (var (row, rowWeight) in rows[y]) {
                    if (row != filteredRow) {
                        FilterRow(
                            input.Slice(row * inputRowBytes),
                            columns,
                            channels,
                            opaque,
                            filtered
                        );
                        filteredRow = row;
                    }
                    for (var i = 0; i < sum.Length; i++) {
                        sum[i] += filtered[i] * rowWeight;
                    }
                }
                var target = output.Slice(y * outputRowBytes);
                for (var x = 0; x < width; x++) {
                    var at = x * channels;
                    if (gray) {
                        target[x] = RoundChannel(sum[at] / area);
                        continue;
                    }
                    if (opaque) {
                        target[at] = RoundChannel(sum[at] / area);
                        target[at + 1] = RoundChannel(sum[at + 1] / area);
                        target[at + 2] = RoundChannel(sum[at + 2] / area);
                        target[at + 3] = byte.MaxValue;
                        continue;
                    }
                    var alpha = sum[at + 3];
                    target[at + 3] = RoundChannel(alpha / area);
                    for (var c = 0; c < 3; c++) {
                        target[at + c] = alpha > 0 ? RoundChannel(sum[at + c] / alpha) : (byte)0;
                    }
                }
            }
            return destination;
        } finally {
            converted?.Dispose();
        }
    }

    static SKBitmap ConvertedForReading(Bitmap source) {
        var converted = new NativeBitmap(
            new SKImageInfo(source.Width, source.Height, SKColorType.Bgra8888, SKAlphaType.Unpremul)
        );
        using var lease = source.Lease();
        using var from = lease.Bitmap.PeekPixels();
        using var to = converted.PeekPixels();
        if (from is null || to is null || !from.ReadPixels(to)) {
            converted.Dispose();
            throw new InvalidOperationException("Unable to read the image's pixels.");
        }
        GC.KeepAlive(source);
        return converted;
    }

    // For each destination pixel along one axis, the source pixels its
    // span [i * s / d, (i + 1) * s / d) overlaps and the overlapped length.
    static (int Index, double Weight)[][] AreaWeights(int sourceLength, int destinationLength) {
        var weights = new (int, double)[destinationLength][];
        var step = (double)sourceLength / destinationLength;
        var list = new List<(int, double)>();
        for (var i = 0; i < destinationLength; i++) {
            double start = i * step, end = (i + 1) * step;
            list.Clear();
            var last = Math.Min(sourceLength, (int)Math.Ceiling(end));
            for (var j = (int)Math.Floor(start); j < last; j++) {
                var overlap = Math.Min(end, j + 1) - Math.Max(start, j);
                if (overlap > 0) {
                    list.Add((j, overlap));
                }
            }
            weights[i] = list.ToArray();
        }
        return weights;
    }

    // One source row averaged horizontally; colour channels of a
    // translucent row are weighted by alpha, which is the fourth channel.
    // Only the first and last source pixels of a span can be partly covered,
    // so the ones between are summed as integers.
    static void FilterRow(
        ReadOnlySpan<byte> row,
        (int Index, double Weight)[][] columns,
        int channels,
        bool opaque,
        double[] filtered
    ) {
        for (var x = 0; x < columns.Length; x++) {
            var span = columns[x];
            double c0 = 0, c1 = 0, c2 = 0, c3 = 0;
            AddPartlyCovered(row, span[0]);
            if (span.Length > 1) {
                AddPartlyCovered(row, span[span.Length - 1]);
            }
            if (span.Length > 2) {
                var covered = row.Slice(span[1].Index * channels, (span.Length - 2) * channels);
                long s0 = 0, s1 = 0, s2 = 0, s3 = 0;
                if (channels == 1) {
                    foreach (var value in covered) {
                        s0 += value;
                    }
                } else if (opaque) {
                    foreach (var pixel in MemoryMarshal.Cast<byte, uint>(covered)) {
                        s0 += pixel & 0xff;
                        s1 += (pixel >> 8) & 0xff;
                        s2 += (pixel >> 16) & 0xff;
                    }
                } else {
                    foreach (var pixel in MemoryMarshal.Cast<byte, uint>(covered)) {
                        var alpha = pixel >> 24;
                        s0 += (pixel & 0xff) * alpha;
                        s1 += ((pixel >> 8) & 0xff) * alpha;
                        s2 += ((pixel >> 16) & 0xff) * alpha;
                        s3 += alpha;
                    }
                }
                c0 += s0;
                c1 += s1;
                c2 += s2;
                c3 += s3;
            }
            var to = x * channels;
            filtered[to] = c0;
            if (channels == 1) {
                continue;
            }
            filtered[to + 1] = c1;
            filtered[to + 2] = c2;
            filtered[to + 3] = c3;

            void AddPartlyCovered(ReadOnlySpan<byte> source, (int Index, double Weight) pixel) {
                var at = pixel.Index * channels;
                if (channels == 1) {
                    c0 += source[at] * pixel.Weight;
                    return;
                }
                var weight = opaque ? pixel.Weight : source[at + 3] * pixel.Weight;
                c0 += source[at] * weight;
                c1 += source[at + 1] * weight;
                c2 += source[at + 2] * weight;
                c3 += opaque ? 0 : weight;
            }
        }
    }

    static byte RoundChannel(double value) {
        var rounded = Math.Floor(value + 0.5);
        return (byte)(rounded <= 0
                ? 0
                : rounded >= 255
                    ? 255
                    : rounded
        );
    }

    internal static void SetImageIoUseCache(bool useCache) {
        // Skia decodes directly from the supplied stream and does not use
        // ImageIO's optional on-disk cache.
        _ = useCache;
    }

    // new BufferedImage(width, height, type). TYPE_INT_RGB and TYPE_INT_ARGB
    // images keep their pixels in the int array DataBufferInt.getData()
    // returns, and TYPE_BYTE_GRAY images in the byte array
    // DataBufferByte.getData() returns, as in Java.
    internal static Bitmap CreateBitmap(int width, int height, int type) =>
        CreateBitmap(width, height, type, intBacked: true);

    // A compat-internal intermediate whose storage no Java code holds (its
    // pixels are not exposed as the data buffer array).
    internal static Bitmap CreateIntermediate(int width, int height, int type) =>
        CreateBitmap(width, height, type, intBacked: false);

    // An image for a caller that starts by painting all of it, so it is not
    // filled with Java's initial opaque black first.
    internal static Bitmap CreateUnpaintedBitmap(int width, int height, int type) =>
        CreateBitmap(width, height, type, intBacked: true, erase: false);

    static Bitmap CreateBitmap(int width, int height, int type, bool intBacked, bool erase = true) {
        if (width <= 0 || height <= 0) {
            throw new ArgumentException("Bitmap dimensions must be positive.");
        }

        var colorType =
            type is TYPE_BYTE_GRAY or TYPE_BYTE_BINARY ? SKColorType.Gray8 : SKColorType.Bgra8888;
        var alphaType =
            type is TYPE_INT_ARGB or TYPE_4BYTE_ABGR ? SKAlphaType.Unpremul : SKAlphaType.Opaque;
        var info = new SKImageInfo(width, height, colorType, alphaType);
        var bitmap = new Bitmap(info, tracked: intBacked) {
            IntBacked = intBacked && type is TYPE_INT_RGB or TYPE_INT_ARGB && BitConverter.IsLittleEndian,
            ByteBacked = intBacked && type == TYPE_BYTE_GRAY,
        };
        if (erase) {
            bitmap.Erase(alphaType == SKAlphaType.Opaque ? SKColors.Black : SKColors.Transparent);
        }
        // As in Java, the type fixes the colour model and so the
        // transparency: no later call reads the pixels to classify it.
        ImageMetadataByBitmap.Set(bitmap, new ImageMetadata(type, new ColorModel(type)));
        return bitmap;
    }

    internal static int GetImageType(Bitmap bitmap) {
        ArgumentNullException.ThrowIfNull(bitmap);
        return ImageMetadataByBitmap.TryGetValue(bitmap, out var metadata)
            ? metadata.Type
            : InferImageType(bitmap);
    }

    internal static Raster GetRaster(Bitmap bitmap) {
        ArgumentNullException.ThrowIfNull(bitmap);
        while (true) {
            ImageMetadataByBitmap.TryGetValue(bitmap, out var metadata);
            if (metadata?.Raster is { } retained) {
                return retained;
            }
            var imageType = metadata?.Type ?? InferImageType(bitmap);
            var raster =
                imageType == TYPE_BYTE_BINARY ? Raster.BinarySnapshot(bitmap) : new Raster(bitmap);
            if (imageType is TYPE_BYTE_BINARY or TYPE_CUSTOM) {
                return raster;
            }
            var colorModel = metadata?.ColorModel
                ?? new ColorModel(imageType, metadata?.Transparency ?? GetTransparency(bitmap));
            var updated = new ImageMetadata(
                imageType,
                colorModel,
                raster,
                metadata?.SampleModel,
                metadata?.Transparency
            );
            // On a lost race, use the type or raster another thread installed.
            if (ImageMetadataByBitmap.TryReplace(bitmap, metadata, updated)) {
                return raster;
            }
        }
    }

    internal static bool HasManagedImageData(Bitmap bitmap) {
        ArgumentNullException.ThrowIfNull(bitmap);
        return ImageMetadataByBitmap.TryGetValue(bitmap, out var metadata)
            && metadata.Raster is not null
            && metadata.ColorModel is not null;
    }

    internal static Raster GetImageData(Bitmap bitmap) {
        ArgumentNullException.ThrowIfNull(bitmap);
        if (ImageMetadataByBitmap.TryGetValue(bitmap, out var metadata) && metadata.Raster is not null) {
            return metadata.Raster.DeepCopy();
        }
        return GetImageType(bitmap) == TYPE_BYTE_BINARY
            ? Raster.BinarySnapshot(bitmap)
            : new Raster(bitmap).DeepCopy();
    }

    // BufferedImage.getTransparency(): the colour model's transparency, so
    // pixels are never read for an image with a colour model, which
    // CreateBitmap gives every new BufferedImage (Java's TYPE_INT_ARGB and
    // TYPE_4BYTE_ABGR are TRANSLUCENT whatever they hold), nor for a foreign
    // bitmap, whose inferred type is TYPE_INT_ARGB. Only a decoded image
    // registered without a colour model, as a GIF or paletted PNG, whose
    // Java IndexColorModel is BITMASK when every alpha is 0 or 255, is
    // classified from its pixels, once.
    internal static int GetTransparency(Bitmap bitmap) {
        ArgumentNullException.ThrowIfNull(bitmap);
        ImageMetadataByBitmap.TryGetValue(bitmap, out var metadata);
        if (metadata?.Transparency is { } transparency) {
            return transparency;
        }
        if (metadata?.ColorModel is { } colorModel) {
            return colorModel.Transparency;
        }
        if (bitmap.AlphaType == SKAlphaType.Opaque) {
            return Transparency.OPAQUE;
        }
        return metadata is null ? Transparency.TRANSLUCENT : PixelTransparency(bitmap, metadata);
    }

    static int PixelTransparency(Bitmap bitmap, ImageMetadata metadata) {
        var known = Volatile.Read(ref metadata.PixelTransparency);
        if (known != 0) {
            return known;
        }
        lock (metadata) {
            known = metadata.PixelTransparency;
            if (known != 0) {
                return known;
            }
            var classified = Transparency.BITMASK;
            using (var access = new PixelAccess(bitmap)) {
                for (var y = 0; y < bitmap.Height && classified == Transparency.BITMASK; y++)
                for (var x = 0; x < bitmap.Width; x++) {
                    if (access.Get(x, y).Alpha is not 0 and not byte.MaxValue) {
                        classified = Transparency.TRANSLUCENT;
                        break;
                    }
                }
            }
            Volatile.Write(ref metadata.PixelTransparency, classified);
            return classified;
        }
    }

    internal static ColorModel GetColorModel(Bitmap bitmap) {
        ArgumentNullException.ThrowIfNull(bitmap);
        return ImageMetadataByBitmap.TryGetValue(bitmap, out var metadata)
            && metadata.ColorModel is not null
                ? metadata.ColorModel
                : new ColorModel(
                    GetImageType(bitmap),
                    metadata?.Transparency ?? GetTransparency(bitmap)
                );
    }

    internal static SampleModel GetSampleModel(Bitmap bitmap) {
        ArgumentNullException.ThrowIfNull(bitmap);
        if (ImageMetadataByBitmap.TryGetValue(bitmap, out var metadata)
            && metadata.SampleModel is not null
        ) {
            return metadata.SampleModel;
        }
        return GetImageType(bitmap) == TYPE_BYTE_BINARY
            ? new MultiPixelPackedSampleModel(1)
            : new SampleModel();
    }

    internal static Raster? GetAlphaRaster(Bitmap bitmap) {
        ArgumentNullException.ThrowIfNull(bitmap);
        // An indexed model's alpha is in its colour map, not in a band, so
        // like Java it has no alpha raster.
        var colorModel = GetColorModel(bitmap);
        if (!colorModel.HasAlpha || colorModel.Palette is not null) {
            return null;
        }
        EnsureNativePixels(bitmap);
        var raster = new Raster(DATA_BUFFER_TYPE_BYTE, bitmap.Width, bitmap.Height, 1);
        if (bitmap.ColorType is SKColorType.Bgra8888 or SKColorType.Rgba8888) {
            // Alpha is the fourth byte of every pixel, premultiplied or not.
            var alpha = raster.ByteData;
            var pixels = bitmap.PixelSpan;
            var rowBytes = bitmap.RowBytes;
            var opaque = bitmap.AlphaType == SKAlphaType.Opaque;
            for (var y = 0; y < bitmap.Height; y++) {
                var input = pixels.Slice(y * rowBytes, bitmap.Width * 4);
                var output = alpha.AsSpan(y * bitmap.Width, bitmap.Width);
                for (var x = 0; x < output.Length; x++) {
                    output[x] = opaque ? byte.MaxValue : input[x * 4 + 3];
                }
            }
            GC.KeepAlive(bitmap);
            return raster;
        }
        using var access = new PixelAccess(bitmap);
        var sample = new int[1];
        for (var y = 0; y < bitmap.Height; y++) {
            for (var x = 0; x < bitmap.Width; x++) {
                sample[0] = access.Get(x, y).Alpha;
                raster.SetPixel(x, y, sample);
            }
        }
        return raster;
    }

    internal static void SetImageData(Bitmap bitmap, Raster raster) {
        ArgumentNullException.ThrowIfNull(bitmap);
        ArgumentNullException.ThrowIfNull(raster);
        if (bitmap.Width != raster.Width || bitmap.Height != raster.Height) {
            throw new ArgumentException(
                "Raster dimensions must match the destination image.",
                nameof(raster)
            );
        }
        if (ImageMetadataByBitmap.TryGetValue(bitmap, out var metadata)
            && metadata.Raster is not null
            && metadata.ColorModel is not null
        ) {
            var retainedRaster = metadata.Raster;
            if (!ReferenceEquals(retainedRaster, raster)) {
                if (retainedRaster.NumberOfBands != raster.NumberOfBands) {
                    throw new ArgumentException(
                        "Raster band count must match the destination image.",
                        nameof(raster)
                    );
                }
                var row = new int[checked(bitmap.Width * raster.NumberOfBands)];
                for (var y = 0; y < bitmap.Height; y++) {
                    retainedRaster.SetPixels(
                        0,
                        y,
                        bitmap.Width,
                        1,
                        raster.GetPixels(0, y, bitmap.Width, 1, row)
                    );
                }
            }
            RenderRetainedRaster(bitmap, metadata);
            return;
        }
        var colorModel = new ColorModel(GetImageType(bitmap));
        RenderRaster(bitmap, colorModel, raster);
    }

    // Re-renders a bitmap's retained raster. A live view of the bitmap's own
    // pixels under its image-type model already holds the rendered result.
    static void RenderRetainedRaster(Bitmap bitmap, ImageMetadata metadata) {
        // A deferred render draws the same raster.
        if (bitmap.RunPendingRender()) {
            return;
        }
        lock (metadata) {
            if (!RendersAsStored(bitmap, metadata.ColorModel!, metadata.Raster!)) {
                RenderRaster(bitmap, metadata.ColorModel!, metadata.Raster!);
            }
            metadata.NativePending = false;
            metadata.ExposedSamples?.CopyTo(metadata.RenderedSamples!, 0);
        }
    }

    // True when raster is the bitmap's live pixel view and model is the image-
    // type model of a format whose round trip through it is exact, so
    // rendering the raster would rewrite every native pixel unchanged.
    internal static bool RendersAsStored(Bitmap bitmap, ColorModel colorModel, Raster raster) {
        if (!raster.IsLiveViewOf(bitmap) || !colorModel.IsImageTypeModel) {
            return false;
        }
        if (bitmap.ColorType == SKColorType.Gray8) {
            return colorModel.ImageType == TYPE_BYTE_GRAY && !colorModel.HasAlpha;
        }
        if (bitmap.ColorType != SKColorType.Bgra8888) {
            return false;
        }
        return colorModel.ImageType switch {
            TYPE_INT_RGB or TYPE_3BYTE_BGR => bitmap.AlphaType == SKAlphaType.Opaque
                && !colorModel.HasAlpha,
            TYPE_INT_ARGB or TYPE_4BYTE_ABGR => bitmap.AlphaType == SKAlphaType.Unpremul
                && colorModel.HasAlpha,
            _ => false,
        };
    }

    // Renders every pixel through the color model once: components are read a
    // row at a time into reused buffers and converted with one ToRgb per pixel.
    static void RenderRaster(Bitmap bitmap, ColorModel colorModel, Raster raster) {
        if (TryRenderSampleRows(bitmap, colorModel, raster)) {
            return;
        }
        float[]? components = null;
        int[]? samples = null;
        object? pixel = null;
        var output = new PixelAccess(bitmap);
        RenderRasterPixels(
            ref output,
            bitmap.Width,
            bitmap.Height,
            colorModel,
            raster,
            ref components,
            ref samples,
            ref pixel
        );
    }

    // RenderRaster's conversion of each pixel, with buffers a caller may reuse.
    static void RenderRasterPixels(
        ref PixelAccess output,
        int width,
        int height,
        ColorModel colorModel,
        Raster raster,
        ref float[]? components,
        ref int[]? samples,
        ref object? pixel
    ) {
        var count = colorModel.NumberOfComponents;
        var alphaIndex = colorModel.NumberOfColorComponents;
        var hasAlpha = colorModel.HasAlpha;
        var colorSpace = colorModel.DrawingSpace;
        if (components is null || components.Length < checked(width * count)) {
            components = new float[checked(width * count)];
        }
        Span<float> rgb = stackalloc float[3];
        for (var y = 0; y < height; y++) {
            colorModel.GetNormalizedRow(raster, y, components, ref samples, ref pixel);
            for (var x = 0; x < width; x++) {
                var pixelComponents = new ReadOnlySpan<float>(components, x * count, count);
                colorSpace.ConvertToRgb(pixelComponents, rgb);
                output.Set(
                    x,
                    y,
                    new SKColor(
                        ComponentByte(rgb[0]),
                        ComponentByte(rgb[1]),
                        ComponentByte(rgb[2]),
                        hasAlpha ? ComponentByte(pixelComponents[alphaIndex]) : byte.MaxValue
                    )
                );
            }
        }
    }

    // Bulk rows for managed samples whose rendered colors come from per-sample
    // tables (indexed, gray, sRGB and packed INT models): no per-pixel color
    // conversion, and whole rows written to the native pixels at once.
    internal static bool TryRenderSampleRows(Bitmap bitmap, ColorModel colorModel, Raster raster) {
        if (raster.Width != bitmap.Width || raster.Height != bitmap.Height) {
            return false;
        }
        var converter = colorModel.CreateRowConverter(raster);
        if (converter is null) {
            return false;
        }
        var samples = new int[checked(raster.Width * raster.NumberOfBands)];
        var row = new SKColor[raster.Width];
        using var output = new PixelAccess(bitmap);
        for (var y = 0; y < raster.Height; y++) {
            raster.ReadRowSamples(y, samples);
            converter.Convert(samples, row);
            output.SetRow(y, row);
        }
        return true;
    }

    internal static byte ComponentByte(float value) =>
        (byte)(int)JavaCompat.Round(JavaCompat.Clamp(value, 0f, 1f) * 255f);

    // Copies a paint tile (straight BGRA pixels compat owns) into an
    // INT_ARGB image of its size, made anew only when image is null or of
    // another size, for a custom composite to read through its raster.
    internal static Bitmap CopyTile(SKBitmap tile, Bitmap? image) {
        if (image is null || image.Width != tile.Width || image.Height != tile.Height) {
            image = CreateIntermediate(tile.Width, tile.Height, TYPE_INT_ARGB);
        }
        var rowLength = tile.Width * 4;
        var from = tile.GetPixelSpan();
        var to = image.PixelSpan;
        for (var y = 0; y < tile.Height; y++) {
            from.Slice(y * tile.RowBytes, rowLength)
                .CopyTo(to.Slice(y * image.RowBytes, rowLength));
        }
        GC.KeepAlive(tile);
        return image;
    }

    // Renders a paint context's rasters, one tile after another, each into a
    // bitmap of its size and alpha type as CreateImage(colorModel, raster,
    // false, null) renders it, keeping the row converter (whose tables cost
    // a colour conversion per sample value) and the buffers from tile to tile.
    internal sealed class PaintRasterRenderer {
        ColorModel? colorModel;
        (bool, bool, int, int, int, bool) layout;
        RasterRowConverter? converter;
        int[]? samples;
        SKColor[]? row;
        float[]? components;
        object? pixel;

        internal void Render(SKBitmap bitmap, ColorModel model, Raster raster) {
            ArgumentNullException.ThrowIfNull(model);
            ArgumentNullException.ThrowIfNull(raster);
            if (raster.NumberOfBands != model.RasterBandCount) {
                throw new ArgumentException(
                    "Raster band count does not match the color model.",
                    nameof(raster)
                );
            }
            // What CreateRowConverter reads of the raster.
            var rasterLayout = (
                raster.HasSampleStorage,
                raster.IsSinglePixelPacked,
                raster.NumberOfBands,
                raster.TransferType,
                raster.PackedPixelBits,
                (long)raster.Width * raster.Height >= 65536
            );
            if (!ReferenceEquals(model, colorModel) || rasterLayout != layout) {
                colorModel = model;
                layout = rasterLayout;
                converter = model.CreateRowConverter(raster);
                pixel = null;
            }
            if (converter is null) {
                var pixels = new PixelAccess(bitmap);
                RenderRasterPixels(
                    ref pixels,
                    bitmap.Width,
                    bitmap.Height,
                    model,
                    raster,
                    ref components,
                    ref samples,
                    ref pixel
                );
                return;
            }
            var width = raster.Width;
            if (samples is null || samples.Length < width * raster.NumberOfBands) {
                samples = new int[width * raster.NumberOfBands];
            }
            if (row is null || row.Length < width) {
                row = new SKColor[width];
            }
            var colors = row.AsSpan(0, width);
            using var output = new PixelAccess(bitmap);
            for (var y = 0; y < raster.Height; y++) {
                raster.ReadRowSamples(y, samples);
                converter.Convert(samples, colors);
                output.SetRow(y, colors);
            }
        }
    }

    internal static Bitmap CreateImage(
        ColorModel colorModel,
        Raster raster,
        bool isRasterPremultiplied,
        object? properties
    ) {
        // The image may leave compat, so its pixels are rendered when they are
        // first used, by whoever uses them; an image only read through its
        // raster (a ColorConvertOp source) is never rendered.
        var bitmap = CreateDeferredImage(colorModel, raster, isRasterPremultiplied, properties);
        RenderOnFirstNativeUse(bitmap);
        return bitmap;
    }

    // Leaves a deferred image's render (CreateDeferredImage, a codec's
    // deferred read) to the first use of its pixels (Bitmap.Storage),
    // by compat or by a caller outside PdfCarton; any other image's pending
    // raster writes are rendered now, as EnsureNativePixels does.
    internal static void RenderOnFirstNativeUse(Bitmap bitmap) {
        if (ImageMetadataByBitmap.TryGetValue(bitmap, out var metadata) && metadata.Raster is not null) {
            lock (metadata) {
                if (metadata.NativePending) {
                    bitmap.RenderOnFirstUse(metadata, RenderPendingPixels);
                    return;
                }
            }
        }
        EnsureNativePixels(bitmap);
    }

    // BufferedImage.getWidth() and getHeight().
    internal static int GetImageWidth(Bitmap image) => image.Width;

    internal static int GetImageHeight(Bitmap image) => image.Height;

    // CreateImage for an image only compat code uses, through its retained
    // raster or after EnsureNativePixels: its native pixels are rendered
    // only by EnsureNativePixels.
    internal static Bitmap CreateDeferredImage(
        ColorModel colorModel,
        Raster raster,
        bool isRasterPremultiplied,
        object? _
    ) {
        ArgumentNullException.ThrowIfNull(colorModel);
        ArgumentNullException.ThrowIfNull(raster);
        var expectedBands = colorModel.RasterBandCount;
        if (raster.NumberOfBands != expectedBands) {
            throw new ArgumentException(
                "Raster band count does not match the color model.",
                nameof(raster)
            );
        }
        var bitmap = new Bitmap(
            new SKImageInfo(
                raster.Width,
                raster.Height,
                SKColorType.Bgra8888,
                colorModel.HasAlpha
                    ? isRasterPremultiplied
                        ? SKAlphaType.Premul
                        : SKAlphaType.Unpremul
                    : SKAlphaType.Opaque
            )
        );
        var sampleModel = raster.PackedPixelBits == 0
            ? new SampleModel()
            : new MultiPixelPackedSampleModel(raster.PackedPixelBits);
        ImageMetadataByBitmap.Set(
            bitmap,
            new ImageMetadata(TYPE_CUSTOM, colorModel, raster, sampleModel) {
                NativePending = true,
                DetachedRaster = true,
            }
        );
        return bitmap;
    }

    // True when bitmap is a CreateImage image, or one whose samples getData
    // exposed, whose retained raster is its Java storage: drawing surfaces
    // bracket native drawing into it with BeginNativeDrawing and compose
    // custom composites into the raster.
    internal static bool TracksNativeDrawing(Bitmap bitmap) =>
        ImageMetadataByBitmap.TryGetValue(bitmap, out var metadata) && metadata.DetachedRaster;

    // DataBufferByte.getData() moved the samples of raster, bitmap's retained
    // view, into samples. In Java that array is the image's storage, so from
    // now on it is, as a CreateImage raster is (DetachedRaster): native
    // drawing is copied into it, and every Publish renders the samples
    // written through the array since the last one (RenderChangedSamples).
    internal static void ExposeSamples(Bitmap bitmap, Raster raster, byte[] samples) {
        if (!ImageMetadataByBitmap.TryGetValue(bitmap, out var metadata)
            || !ReferenceEquals(metadata.Raster, raster)
            || metadata.ColorModel is null
        ) {
            return;
        }
        lock (metadata) {
            metadata.ExposedSamples = samples;
            metadata.RenderedSamples = (byte[])samples.Clone();
            metadata.DetachedRaster = true;
        }
        BitmapView.SetRefresh(bitmap, () => RenderChangedSamples(bitmap, raster));
    }

    // Records that native pixel (x, y) shows its exposed samples, after a
    // compat write rendered them. Called under a lock on metadata.
    static void MarkRendered(ImageMetadata metadata, int x, int y) {
        if (metadata.RenderedSamples is not { } rendered) {
            return;
        }
        var bands = metadata.Raster!.NumberOfBands;
        var start = (y * metadata.Raster.Width + x) * bands;
        Array.Copy(metadata.ExposedSamples!, start, rendered, start, bands);
    }

    // Renders, and only renders, the pixels whose samples differ from those
    // the native pixels show, so native drawing the samples never saw
    // survives. Equal rows cost one vectorized comparison, and the writes go
    // through a cached native view: no per-pixel native call.
    static void RenderChangedSamples(Bitmap bitmap, Raster raster) {
        if (!ImageMetadataByBitmap.TryGetValue(bitmap, out var metadata)
            || !ReferenceEquals(metadata.Raster, raster)
        ) {
            return;
        }
        lock (metadata) {
            // Pixels not rendered yet (nor allocated) are rendered from the
            // raster, samples included, on first use.
            if (metadata.NativePending
                || metadata.ExposedSamples is not { } samples
                || metadata.RenderedSamples is not { } published
            ) {
                return;
            }
            var colorModel = metadata.ColorModel!;
            var bands = raster.NumberOfBands;
            var rowLength = raster.Width * bands;
            BitmapView? view = null;
            int[]? pixelSamples = null;
            object? pixel = null;
            for (var y = 0; y < raster.Height; y++) {
                var row = samples.AsSpan(y * rowLength, rowLength);
                var shown = published.AsSpan(y * rowLength, rowLength);
                if (row.SequenceEqual(shown)) {
                    continue;
                }
                view ??= NativeView(bitmap, metadata);
                for (int x = 0, start = 0; x < raster.Width; x++, start += bands) {
                    var sample = row.Slice(start, bands);
                    if (sample.SequenceEqual(shown.Slice(start, bands))) {
                        continue;
                    }
                    sample.CopyTo(shown.Slice(start, bands));
                    view.Set(
                        x,
                        y,
                        colorModel.RenderedColorAt(raster, x, y, ref pixelSamples, ref pixel)
                    );
                }
            }
        }
    }

    // Starts a native (Skia) draw into bounds of a CreateImage image. In Java
    // the raster is the image's only storage, so disposing the result copies
    // every pixel the draw changed into the retained raster, converted into
    // its colour model as SetRgb converts a colour, and renders those pixels
    // back from the raster as SetRgb renders them. Pixels the draw left
    // alone keep their samples, including raster writes not yet rendered.
    // Null for other images. The native pixels are rendered first, so a
    // later deferred render cannot overwrite the drawing.
    internal static IDisposable? BeginNativeDrawing(Bitmap bitmap, SKRectI bounds) {
        if (!ImageMetadataByBitmap.TryGetValue(bitmap, out var metadata) || !metadata.DetachedRaster) {
            return null;
        }
        bounds.Intersect(new SKRectI(0, 0, bitmap.Width, bitmap.Height));
        if (bounds.IsEmpty) {
            return null;
        }
        EnsureNativePixels(bitmap);
        lock (metadata) {
            var view = NativeView(bitmap, metadata);
            var before = new uint[checked(bounds.Width * bounds.Height)];
            var index = 0;
            for (var y = bounds.Top; y < bounds.Bottom; y++)
            for (var x = bounds.Left; x < bounds.Right; x++) {
                before[index++] = (uint)view.Get(x, y);
            }
            return new NativeDrawing(bitmap, metadata, bounds, before);
        }
    }

    sealed class NativeDrawing(Bitmap bitmap, ImageMetadata metadata, SKRectI bounds, uint[] before)
        : IDisposable {
        int disposed;

        public void Dispose() {
            if (Interlocked.Exchange(ref disposed, 1) != 0) {
                return;
            }
            lock (metadata) {
                var raster = metadata.Raster!;
                var colorModel = metadata.ColorModel!;
                var view = NativeView(bitmap, metadata);
                float[]? components = null;
                object? element = null;
                int[]? samples = null;
                object? pixel = null;
                var index = 0;
                for (var y = bounds.Top; y < bounds.Bottom; y++) {
                    for (var x = bounds.Left; x < bounds.Right; x++) {
                        var drawn = view.Get(x, y);
                        if ((uint)drawn == before[index++]) {
                            continue;
                        }
                        element =
                            colorModel.GetDrawnDataElements(ToArgb(drawn), ref components, element);
                        raster.SetDataElements(x, y, element);
                        // The native pixel shows the stored sample, as Java
                        // draws the image from its raster: a colour drawn
                        // into a gray image is gray.
                        view.Set(
                            x,
                            y,
                            colorModel.RenderedColorAt(raster, x, y, ref samples, ref pixel)
                        );
                        MarkRendered(metadata, x, y);
                    }
                }
            }
        }
    }

    // A detached raster's view of its image's pixels, made once. Called under
    // a lock on metadata.
    static BitmapView NativeView(Bitmap bitmap, ImageMetadata metadata) {
        var view = metadata.NativeView;
        if (view is null) {
            metadata.NativeView = view = new BitmapView(bitmap);
        }
        return view;
    }

    // A CreateImage image's retained raster; null for other images. Custom
    // composites read and write the image through it (SetDetachedRasterRegion),
    // as Java composes into the image's raster.
    internal static Raster? GetDetachedRaster(Bitmap bitmap) => ImageMetadataByBitmap.TryGetValue(
            bitmap,
            out var metadata
        ) && metadata.DetachedRaster
            ? metadata.Raster
            : null;

    // Copies region's samples into a CreateImage image's retained raster at
    // (x, y) and renders those pixels, and only those, natively.
    internal static void SetDetachedRasterRegion(Bitmap bitmap, int x, int y, Raster region) {
        if (!ImageMetadataByBitmap.TryGetValue(bitmap, out var metadata) || !metadata.DetachedRaster) {
            throw new InvalidOperationException("The image has no retained raster.");
        }
        lock (metadata) {
            var raster = metadata.Raster!;
            var colorModel = metadata.ColorModel!;
            var width = region.Width;
            var row = new int[checked(width * region.NumberOfBands)];
            for (var line = 0; line < region.Height; line++) {
                raster.SetPixels(x, y + line, width, 1, region.GetPixels(0, line, width, 1, row));
            }
            if (metadata.NativePending) {
                return;
            }
            var view = NativeView(bitmap, metadata);
            int[]? samples = null;
            object? pixel = null;
            for (var line = y; line < y + region.Height; line++)
            for (var column = x; column < x + width; column++) {
                view.Set(
                    column,
                    line,
                    colorModel.RenderedColorAt(raster, column, line, ref samples, ref pixel)
                );
                MarkRendered(metadata, column, line);
            }
        }
    }

    internal static bool IsNativePending(Bitmap bitmap) {
        if (!ImageMetadataByBitmap.TryGetValue(bitmap, out var metadata)) {
            return false;
        }
        lock (metadata)
            return metadata.NativePending;
    }

    // Renders a deferred image's native pixels from its retained raster once,
    // and publishes raster writes to Skia. Compat draws call it first.
    internal static void EnsureNativePixels(Bitmap bitmap) {
        BitmapView.Publish(bitmap);
        if (bitmap.RunPendingRender()) {
            return;
        }
        RenderPendingPixels(bitmap);
    }

    static void RenderPendingPixels(Bitmap bitmap) {
        if (!ImageMetadataByBitmap.TryGetValue(bitmap, out var metadata)) {
            return;
        }
        lock (metadata) {
            if (!metadata.NativePending) {
                return;
            }
            RenderRaster(bitmap, metadata.ColorModel!, metadata.Raster!);
            if (metadata.ExposedSamples is { } exposed) {
                Array.Copy(exposed, metadata.RenderedSamples!, exposed.Length);
            }
            metadata.NativePending = false;
        }
    }

    static readonly SKImageRasterReleaseDelegate KeepSourceAlive = (_, _) => { };

    // An image's pixel array pinned while a Skia image wraps it.
    sealed class PinnedImagePixels(Array pixels) {
        GCHandle handle = GCHandle.Alloc(pixels, GCHandleType.Pinned);
        int released;

        internal IntPtr Address => handle.AddrOfPinnedObject();

        internal void Release() {
            if (Interlocked.Exchange(ref released, 1) == 0) {
                handle.Free();
            }
        }
    }

    static readonly SKImageRasterReleaseDelegate ReleasePinnedImage =
        (_, context) => ((PinnedImagePixels)context).Release();

    // SKCanvas.DrawBitmap and SKBitmap.ToShader go through an image that
    // copies all of a mutable bitmap's pixels, however little is drawn. A
    // raster canvas reads them only while it draws, so for one this Skia
    // image wraps the image's pinned pixels instead, and unpins them when it
    // (and any shader made from it) is released, which compat does before
    // the call returns. rasterTarget is the Skia bitmap of the canvas: null
    // for a canvas that may record or defer, which, like a source sharing the
    // target's pixels, gets a copy.
    internal static SKImage? DrawableImage(Bitmap source, SKBitmap? rasterTarget) {
        var pinned = new PinnedImagePixels(source.Storage);
        try {
            using var pixmap = new SKPixmap(source.Info, pinned.Address, source.RowBytes);
            if (rasterTarget is not null
                && !Overlaps((long)pinned.Address, source.ByteCount, rasterTarget)
            ) {
                var wrapping = pinned;
                pinned = null;
                // Skia releases the pin when the image is released.
                var view = SKImage.FromPixels(pixmap, ReleasePinnedImage, wrapping);
                if (view is not null) {
                    return view;
                }
                wrapping.Release();
                pinned = new PinnedImagePixels(source.Storage);
                using var copied = new SKPixmap(source.Info, pinned.Address, source.RowBytes);
                return CountedCopy(copied);
            }
            return CountedCopy(pixmap);
        } finally {
            pinned?.Release();
        }
    }

    // An image of a copy of pixmap whose pixels are a NativeBitmap's,
    // so they stay counted in NativeBytes until Skia releases them (a
    // recording canvas or a shader may keep the image past the call).
    static SKImage? CountedCopy(SKPixmap pixmap) {
        using var copy = new NativeBitmap(pixmap.Info);
        using (var target = copy.PeekPixels())
            if (!pixmap.ReadPixels(target)) {
                return null;
            }
        copy.SetImmutable();
        // An immutable bitmap's image shares its pixels.
        return SKImage.FromBitmap(copy);
    }

    // A Skia bitmap compat made itself (a snapshot or tile), as above.
    internal static SKImage? DrawableImage(SKBitmap source, SKBitmap? rasterTarget) {
        if (rasterTarget is not null
            && !Overlaps((long)source.GetPixels(), source.ByteCount, rasterTarget)
        ) {
            using var pixmap = source.PeekPixels();
            if (pixmap is not null && SKImage.FromPixels(pixmap, KeepSourceAlive, source) is { } view) {
                return view;
            }
        }
        using var pixels = source.PeekPixels();
        return pixels is null ? null : CountedCopy(pixels);
    }

    static bool Overlaps(long start, long length, SKBitmap target) {
        var other = (long)target.GetPixels();
        var shares =
            start != 0 && other != 0 && start < other + target.ByteCount && other < start + length;
        GC.KeepAlive(target);
        return shares;
    }

    // Per-thread scratch for one-pixel GetRgb/SetRgb, which Java allocates
    // per call. Data-element buffers hold the most bands or components any
    // raster or color model has; callers read and write only their prefix.
    static class RgbScratch {
        const int ElementLength = ColorSpace.MaximumComponents + 1;

        [ThreadStatic]
        static byte[]? bytes;

        [ThreadStatic]
        static short[]? words;

        [ThreadStatic]
        static int[]? ints;

        [ThreadStatic]
        internal static float[]? Components;

        [ThreadStatic]
        internal static int[]? Samples;

        // A data-element buffer of the raster's transfer type; a color model
        // whose elements have another type allocates its own, as without one.
        internal static object Element(Raster raster) => raster.TransferType switch {
            DATA_BUFFER_TYPE_USHORT => words ??= new short[ElementLength],
            DATA_BUFFER_TYPE_INT => ints ??= new int[ElementLength],
            _ => bytes ??= new byte[ElementLength],
        };
    }

    internal static int GetRgb(Bitmap bitmap, int x, int y) {
        ArgumentNullException.ThrowIfNull(bitmap);
        if (ImageMetadataByBitmap.TryGetValue(bitmap, out var metadata)
            && metadata.Raster is not null
            && metadata.ColorModel is not null
        ) {
            var raster = metadata.Raster;
            return metadata.ColorModel.GetRgb(
                raster.GetDataElements(x, y, RgbScratch.Element(raster))
            );
        }
        var color = PixelAccess.Read(bitmap, x, y);
        return IsByteGray(bitmap) ? ByteGrayRgbTable[color.Red] : ToArgb(color);
    }

    // A TYPE_BYTE_GRAY bitmap whose native pixels are its samples.
    static bool IsByteGray(Bitmap bitmap) =>
        bitmap.ColorType == SKColorType.Gray8 && GetImageType(bitmap) == TYPE_BYTE_GRAY;

    // getRGB of each TYPE_BYTE_GRAY sample value, built on first use.
    static int[]? byteGrayRgbTable;

    static int[] ByteGrayRgbTable => byteGrayRgbTable ??= BuildByteGrayRgbTable();

    static int[] BuildByteGrayRgbTable() {
        var table = new int[256];
        for (var sample = 0; sample < table.Length; sample++) {
            table[sample] = ByteGrayRgb((byte)sample);
        }
        return table;
    }

    // getRGB of a TYPE_BYTE_GRAY sample: Java's linear CS_GRAY colour model.
    static int ByteGrayRgb(byte sample) {
        Span<float> gray = stackalloc float[1];
        Span<float> rgb = stackalloc float[3];
        gray[0] = sample / 255f;
        GrayColorSpace.ToRgb(gray, rgb);
        return unchecked((int)0xff000000) | ComponentByte(rgb[0]) * 0x010101;
    }

    internal static int[] GetRgb(
        Bitmap bitmap,
        int x,
        int y,
        int width,
        int height,
        int[]? values,
        int offset,
        int scansize
    ) {
        ArgumentNullException.ThrowIfNull(bitmap);
        values ??= new int[checked(offset + (height - 1) * scansize + width)];
        if (ImageMetadataByBitmap.TryGetValue(bitmap, out var metadata)
            && metadata.Raster is not null
            && metadata.ColorModel is not null
        ) {
            // Like Java's getRGB, one data-element buffer serves every pixel.
            var raster = metadata.Raster;
            var colorModel = metadata.ColorModel;
            object? pixel = null;
            for (var row = 0; row < height; row++) {
                for (var column = 0; column < width; column++) {
                    pixel = raster.GetDataElements(x + column, y + row, pixel);
                    values[offset + row * scansize + column] = colorModel.GetRgb(pixel);
                }
            }
            return values;
        }
        // The native pixels: resolve their format, stride and address once for
        // the region, then convert each pixel exactly as GetRgb(bitmap, x, y).
        var byteGray = bitmap.ColorType == SKColorType.Gray8
            && (metadata?.Type ?? InferImageType(bitmap)) == TYPE_BYTE_GRAY;
        var grayTable = byteGray ? ByteGrayRgbTable : null;
        using var pixels = new PixelAccess(bitmap);
        for (var row = 0; row < height; row++) {
            var start = offset + row * scansize;
            if (pixels.TryGetArgbRow(x, y + row, width, values, start, grayTable)) {
                continue;
            }
            for (var column = 0; column < width; column++) {
                var color = pixels.Get(x + column, y + row);
                values[start + column] = grayTable is not null ? grayTable[color.Red] : ToArgb(color);
            }
        }
        return values;
    }

    internal static void SetRgb(Bitmap bitmap, int x, int y, int argb) {
        ArgumentNullException.ThrowIfNull(bitmap);
        if (ImageMetadataByBitmap.TryGetValue(bitmap, out var metadata)
            && metadata.Raster is not null
            && metadata.ColorModel is not null
        ) {
            // Java: raster.setDataElements(x, y, colorModel.getDataElements(rgb, null)).
            var colorModel = metadata.ColorModel;
            var raster = metadata.Raster;
            var scratch = RgbScratch.Element(raster);
            var pixel = colorModel.GetDataElements(argb, ref RgbScratch.Components, scratch);
            var element = scratch;
            if (!metadata.DetachedRaster) {
                // A live view of the bitmap's own pixels writes the native
                // pixel itself; otherwise (an INT_BGR view, or a view whose
                // samples were materialized) render the one written pixel.
                raster.SetDataElements(x, y, pixel);
                if (!RendersAsStored(bitmap, colorModel, raster)) {
                    PixelAccess.Write(
                        bitmap,
                        x,
                        y,
                        colorModel.RenderedColorAt(
                            raster,
                            x,
                            y,
                            ref RgbScratch.Samples,
                            ref element
                        )
                    );
                }
                return;
            }
            lock (metadata) {
                raster.SetDataElements(x, y, pixel);
                // A deferred image renders the whole raster on first draw.
                if (metadata.NativePending) {
                    return;
                }
                NativeView(bitmap, metadata)
                    .Set(
                        x,
                        y,
                        colorModel.RenderedColorAt(
                            raster,
                            x,
                            y,
                            ref RgbScratch.Samples,
                            ref element
                        )
                    );
                MarkRendered(metadata, x, y);
            }
            return;
        }
        if (IsByteGray(bitmap)) {
            // Java's linear CS_GRAY getDataElements.
            Span<float> rgb = stackalloc float[3];
            Span<float> gray = stackalloc float[ColorSpace.MaximumComponents];
            rgb[0] = (byte)(argb >> 16) / 255f;
            rgb[1] = (byte)(argb >> 8) / 255f;
            rgb[2] = (byte)argb / 255f;
            GrayColorSpace.FromRgb(rgb, gray);
            var sample = ComponentByte(gray[0]);
            PixelAccess.Write(bitmap, x, y, new SKColor(sample, sample, sample));
            return;
        }
        var color = FromArgb(argb);
        if (ImageMetadataByBitmap.TryGetValue(bitmap, out var imageMetadata)
            && imageMetadata.Transparency == Transparency.BITMASK
        ) {
            color = color.WithAlpha(color.Alpha < 128 ? byte.MinValue : byte.MaxValue);
        }
        PixelAccess.Write(bitmap, x, y, color);
    }

    internal static Bitmap CreateCompatibleImage(int width, int height, int transparency) {
        if (transparency
            is not Transparency.OPAQUE
                and not Transparency.BITMASK
                and not Transparency.TRANSLUCENT
        ) {
            throw new ArgumentException("Invalid transparency constant.", nameof(transparency));
        }
        var bitmap = new Bitmap(
            new SKImageInfo(
                width,
                height,
                SKColorType.Bgra8888,
                transparency == Transparency.OPAQUE ? SKAlphaType.Opaque : SKAlphaType.Unpremul
            )
        );
        ImageMetadataByBitmap.Set(
            bitmap,
            new ImageMetadata(
                transparency == Transparency.BITMASK
                    ? TYPE_CUSTOM
                    : transparency == Transparency.OPAQUE
                        ? TYPE_INT_RGB
                        : TYPE_INT_ARGB,
                colorModel: transparency == Transparency.BITMASK
                    ? new ColorModel(
                        GetColorSpace(ColorSpace.CS_sRGB),
                        true,
                        DATA_BUFFER_TYPE_BYTE,
                        null,
                        transparency
                    )
                    : null,
                transparency: transparency
            )
        );
        return bitmap;
    }

    static int ToArgb(SKColor color) =>
        (int)(
            (uint)color.Alpha << 24 | (uint)color.Red << 16 | (uint)color.Green << 8 | color.Blue
        );

    static SKColor FromArgb(int argb) =>
        new((byte)(argb >> 16), (byte)(argb >> 8), (byte)argb, (byte)(argb >> 24));

    internal static Graphics2D CreateGraphics(Bitmap bitmap) => new(bitmap);

    internal static Raster CreateBandedRaster(
        int dataType,
        int width,
        int height,
        int bands,
        PixelPoint origin
    ) {
        if (origin.IntX != 0 || origin.IntY != 0) {
            throw new ArgumentException("Only zero-origin banded rasters are supported.");
        }
        return new Raster(dataType, width, height, bands);
    }

    internal static Raster CreateInterleavedRaster(
        int dataType,
        int width,
        int height,
        int bands,
        PixelPoint origin
    ) => CreateBandedRaster(dataType, width, height, bands, origin);

    internal static Raster CreateInterleavedRaster(
        DataBuffer buffer,
        int width,
        int height,
        int scanlineStride,
        int pixelStride,
        int[] bandOffsets,
        PixelPoint origin
    ) {
        if (origin.IntX != 0 || origin.IntY != 0) {
            throw new ArgumentException("Only zero-origin interleaved rasters are supported.");
        }
        return new Raster(buffer, width, height, scanlineStride, pixelStride, bandOffsets);
    }

    internal static IccProfile GetIccProfile(int colorSpace) {
        if (colorSpace != ColorSpace.CS_sRGB) {
            throw new ArgumentException("Only the standard sRGB ICC profile is available by identifier.");
        }
        return StandardSrgbProfile.Value;
    }

    internal static bool IsStandardSrgbProfile(IccProfile profile) {
        ArgumentNullException.ThrowIfNull(profile);
        return profile.GetData().AsSpan().SequenceEqual(StandardSrgbProfile.Value.GetData());
    }

    static IccProfile CreateSrgbProfile() {
        using var compressed = new MemoryStream(
            Convert.FromBase64String(StandardSrgbProfileGzipBase64),
            writable: false
        );
        using var gzip =
            new GZipStream(compressed, System.IO.Compression.CompressionMode.Decompress);
        using var profile = new MemoryStream();
        gzip.CopyTo(profile);
        return new IccProfile(profile.ToArray());
    }

    // As Java's ColorSpace.getInstance, each standard space is one shared
    // instance. Colour spaces compare by identity, so BlendComposite (and any
    // other srcColorSpace.equals(dstColorSpace) check) sees the default colour
    // models' spaces as equal and skips the CIE XYZ conversion.
    static readonly Lazy<ColorSpace> SrgbColorSpace =
        new(() => new IccColorSpace(ColorSpace.CS_sRGB, GetIccProfile(ColorSpace.CS_sRGB)));
    static readonly ColorSpace GrayColorSpace = new(ColorSpace.CS_GRAY);

    // A gray space whose component is the sRGB value itself, converted from
    // colours with Java2D's ByteGray luma.
    internal static readonly ColorSpace EncodedGrayColorSpace = new(0, ColorSpace.TYPE_GRAY, 1);

    // Java2D's ByteGray luma for Skia, which stores a colour drawn into
    // Gray8 as its BT.709 luma: the gray this filter hands it is its own luma.
    internal static readonly SKColorFilter JavaGrayLumaFilter = SKColorFilter.CreateColorMatrix([
        77f / 256f,
        150f / 256f,
        29f / 256f,
        0f,
        0f,
        77f / 256f,
        150f / 256f,
        29f / 256f,
        0f,
        0f,
        77f / 256f,
        150f / 256f,
        29f / 256f,
        0f,
        0f,
        0f,
        0f,
        0f,
        1f,
        0f,
    ]);

    // Java 2D maps a sampled colour (r, g, b) drawn into TYPE_BYTE_BINARY to
    // black exactly when (r >> 3) + (g >> 3) + (b >> 3) <= 46 (black-box
    // probes of Java 25 over all 5-bit cells, for drawImage at any scale,
    // TexturePaint and GradientPaint).
    internal static bool IsJavaBinarySampledBlack(byte red, byte green, byte blue) =>
        (red >> 3) + (green >> 3) + (blue >> 3) <= 46;

    static readonly ColorSpace CieXyzColorSpace = new(ColorSpace.CS_CIEXYZ);

    internal static ColorSpace GetColorSpace(int colorSpace) => colorSpace switch {
        ColorSpace.CS_sRGB => SrgbColorSpace.Value,
        ColorSpace.CS_GRAY => GrayColorSpace,
        ColorSpace.CS_CIEXYZ => CieXyzColorSpace,
        _ => throw new ArgumentException(
            $"Unsupported standard color-space identifier `{colorSpace}`.",
            nameof(colorSpace)
        ),
    };

    internal static ColorModel ComponentColorModel(
        ColorSpace colorSpace,
        bool hasAlpha,
        bool isAlphaPremultiplied,
        int transparency,
        int dataType
    ) {
        ArgumentNullException.ThrowIfNull(colorSpace);
        if (isAlphaPremultiplied && !hasAlpha) {
            throw new ArgumentException("A premultiplied component color model requires alpha.");
        }
        if (transparency
            is not Transparency.OPAQUE
                and not Transparency.BITMASK
                and not Transparency.TRANSLUCENT
        ) {
            throw new ArgumentException("Invalid transparency constant.");
        }
        return new ColorModel(colorSpace, hasAlpha, dataType, null, transparency);
    }

    internal static ColorModel IndexColorModel(
        int pixelBits,
        int mapSize,
        byte[] red,
        byte[] green,
        byte[] blue
    ) => new(pixelBits, mapSize, red, green, blue);

    internal static IccProfile GetIccProfile(Stream stream) {
        ArgumentNullException.ThrowIfNull(stream);
        using var buffer = new MemoryStream();
        stream.CopyTo(buffer);
        return GetIccProfile(buffer.ToArray());
    }

    internal static IccProfile GetIccProfile(byte[] data) {
        ArgumentNullException.ThrowIfNull(data);
        try {
            return new IccProfile(data);
        } catch (ArgumentException exception) {
            throw new ArgumentException("Invalid ICC Profile Data", exception);
        }
    }

    // The type of a decoded bitmap, whose colour model (and so transparency)
    // GetTransparency then classifies from its pixels once.
    internal static void RegisterImageType(Bitmap bitmap, int type) {
        ImageMetadataByBitmap.Set(bitmap, new ImageMetadata(type));
    }

    internal static int InferImageType(Bitmap bitmap) => bitmap.ColorType == SKColorType.Gray8
        ? TYPE_BYTE_GRAY
        : bitmap.AlphaType == SKAlphaType.Opaque
            ? TYPE_INT_RGB
            : TYPE_INT_ARGB;

    internal static SKMatrix Identity() => SKMatrix.CreateIdentity();

    internal static SKMatrix AffineTransform(
        double m00,
        double m10,
        double m01,
        double m11,
        double m02,
        double m12
    ) => new() {
        ScaleX = (float)m00,
        SkewY = (float)m10,
        SkewX = (float)m01,
        ScaleY = (float)m11,
        TransX = (float)m02,
        TransY = (float)m12,
        Persp0 = 0,
        Persp1 = 0,
        Persp2 = 1,
    };

    internal static SKMatrix Scale(double x, double y) => SKMatrix.CreateScale((float)x, (float)y);

    internal static SKRect Rectangle(double x, double y, double width, double height) =>
        new((float)x, (float)y, (float)(x + width), (float)(y + height));

    internal static bool RectangleContains(SKRect rectangle, double x, double y) =>
        !rectangle.IsEmpty
            && x >= rectangle.Left
            && y >= rectangle.Top
            && x < rectangle.Right
            && y < rectangle.Bottom;

    internal static void AddPoint(ref SKRect rectangle, Point2D point) {
        ArgumentNullException.ThrowIfNull(point);
        rectangle = new SKRect(
            Math.Min(rectangle.Left, (float)point.X),
            Math.Min(rectangle.Top, (float)point.Y),
            Math.Max(rectangle.Right, (float)point.X),
            Math.Max(rectangle.Bottom, (float)point.Y)
        );
    }

    internal static void IntersectRectangles(SKRect first, SKRect second, ref SKRect destination) {
        destination = new SKRect(
            Math.Max(first.Left, second.Left),
            Math.Max(first.Top, second.Top),
            Math.Min(first.Right, second.Right),
            Math.Min(first.Bottom, second.Bottom)
        );
    }

    internal static SKRectI RectangleI(int width, int height) => new(0, 0, width, height);

    internal static SKRectI RectangleI(int x, int y, int width, int height) =>
        new(x, y, checked(x + width), checked(y + height));

    internal static void ScaleInPlace(ref SKMatrix matrix, double x, double y) {
        matrix.ScaleX *= (float)x;
        matrix.SkewY *= (float)x;
        matrix.SkewX *= (float)y;
        matrix.ScaleY *= (float)y;
    }

    internal static void TranslateInPlace(ref SKMatrix matrix, double x, double y) {
        matrix.TransX += matrix.ScaleX * (float)x + matrix.SkewX * (float)y;
        matrix.TransY += matrix.SkewY * (float)x + matrix.ScaleY * (float)y;
    }

    // Swaps and negates the transform's columns, as Java does (probed), so
    // no entry picks up rounding or a 0 * infinity NaN.
    internal static void QuadrantRotateInPlace(ref SKMatrix matrix, int quadrants) {
        var normalized = ((quadrants % 4) + 4) % 4;
        float scaleX = matrix.ScaleX,
            skewX = matrix.SkewX,
            skewY = matrix.SkewY,
            scaleY = matrix.ScaleY;
        switch (normalized) {
            case 1:
                matrix.ScaleX = skewX;
                matrix.SkewY = scaleY;
                matrix.SkewX = -scaleX;
                matrix.ScaleY = -skewY;
                break;
            case 2:
                matrix.ScaleX = -scaleX;
                matrix.SkewY = -skewY;
                matrix.SkewX = -skewX;
                matrix.ScaleY = -scaleY;
                break;
            case 3:
                matrix.ScaleX = -skewX;
                matrix.SkewY = -scaleY;
                matrix.SkewX = scaleX;
                matrix.ScaleY = skewY;
                break;
        }
    }

    // Java's AffineTransform.rotate gives an exact quadrant rotation when the
    // angle's sine or cosine is exactly 1 or -1 (black-box probes of Java 25:
    // rotate(toRadians(90)) yields m00 = 0, not cos(pi/2) = 6.1e-17, and so do
    // 89.99999999 and 270.0000001 degrees, whose sines round to 1 and -1, and
    // 180.0000001 degrees, whose cosine rounds to -1; 90.00001 degrees does
    // not). Strokes on /Rotate 90 and 270 pages depend on it: the residue
    // would move device points that lie on a pixel edge across it.
    internal static void RotateInPlace(ref SKMatrix matrix, double radians) {
        var exactSine = Math.Sin(radians);
        var exactCosine = Math.Cos(radians);
        if (exactSine == 1.0) {
            QuadrantRotateInPlace(ref matrix, 1);
            return;
        }
        if (exactSine == -1.0) {
            QuadrantRotateInPlace(ref matrix, 3);
            return;
        }
        if (exactCosine == -1.0) {
            QuadrantRotateInPlace(ref matrix, 2);
            return;
        }
        if (exactCosine == 1.0) {
            return;
        }
        var cosine = (float)exactCosine;
        var sine = (float)exactSine;
        var scaleX = matrix.ScaleX;
        var skewX = matrix.SkewX;
        var skewY = matrix.SkewY;
        var scaleY = matrix.ScaleY;
        matrix.ScaleX = scaleX * cosine + skewX * sine;
        matrix.SkewX = -scaleX * sine + skewX * cosine;
        matrix.SkewY = skewY * cosine + scaleY * sine;
        matrix.ScaleY = -skewY * sine + scaleY * cosine;
    }

    internal static void RotateInPlace(
        ref SKMatrix matrix,
        double radians,
        double anchorX,
        double anchorY
    ) {
        TranslateInPlace(ref matrix, anchorX, anchorY);
        RotateInPlace(ref matrix, radians);
        TranslateInPlace(ref matrix, -anchorX, -anchorY);
    }

    internal static void ShearInPlace(ref SKMatrix matrix, double x, double y) {
        var scaleX = matrix.ScaleX;
        var skewX = matrix.SkewX;
        var skewY = matrix.SkewY;
        var scaleY = matrix.ScaleY;
        matrix.ScaleX = scaleX + skewX * (float)y;
        matrix.SkewX = scaleX * (float)x + skewX;
        matrix.SkewY = skewY + scaleY * (float)y;
        matrix.ScaleY = skewY * (float)x + scaleY;
    }

    internal static void ConcatenateInPlace(ref SKMatrix matrix, SKMatrix transform) =>
        matrix = Multiply(matrix, transform);

    internal static void PreConcatenateInPlace(ref SKMatrix matrix, SKMatrix transform) =>
        matrix = Multiply(transform, matrix);

    internal static SKMatrix CreateInverse(SKMatrix matrix) {
        var determinant = matrix.ScaleX * matrix.ScaleY - matrix.SkewX * matrix.SkewY;
        if (Math.Abs(determinant) <= float.Epsilon) {
            throw new InvalidOperationException("Transform is not invertible.");
        }
        var inverseDeterminant = 1f / determinant;
        return AffineTransform(
            matrix.ScaleY * inverseDeterminant,
            -matrix.SkewY * inverseDeterminant,
            -matrix.SkewX * inverseDeterminant,
            matrix.ScaleX * inverseDeterminant,
            (matrix.SkewX * matrix.TransY - matrix.ScaleY * matrix.TransX) * inverseDeterminant,
            (matrix.SkewY * matrix.TransX - matrix.ScaleX * matrix.TransY) * inverseDeterminant
        );
    }

    static SKMatrix Multiply(SKMatrix left, SKMatrix right) => AffineTransform(
        left.ScaleX * right.ScaleX + left.SkewX * right.SkewY,
        left.SkewY * right.ScaleX + left.ScaleY * right.SkewY,
        left.ScaleX * right.SkewX + left.SkewX * right.ScaleY,
        left.SkewY * right.SkewX + left.ScaleY * right.ScaleY,
        left.ScaleX * right.TransX + left.SkewX * right.TransY + left.TransX,
        left.SkewY * right.TransX + left.ScaleY * right.TransY + left.TransY
    );

    internal static RgbColor ColorFromRgb(int rgb) => new(new SKColor((uint)rgb | 0xff000000u));

    internal static RgbColor ColorFromComponents(int red, int green, int blue) =>
        ColorFromComponents(red, green, blue, 255);

    internal static RgbColor ColorFromComponents(int red, int green, int blue, int alpha) {
        if ((uint)red > 255 || (uint)green > 255 || (uint)blue > 255 || (uint)alpha > 255) {
            throw new ArgumentException("Color components must be between 0 and 255.");
        }
        return new RgbColor(new SKColor((byte)red, (byte)green, (byte)blue, (byte)alpha));
    }

    internal static RgbColor ColorFromFractions(float red, float green, float blue) {
        static int Component(float value) {
            if (value is < 0 or > 1) {
                throw new ArgumentException("Color components must be between 0 and 1.");
            }
            return (int)(value * 255 + 0.5f);
        }

        return ColorFromComponents(Component(red), Component(green), Component(blue));
    }

    internal static float[] GetRgbColorComponents(RgbColor color, float[]? components) {
        components ??= new float[3];
        if (components.Length < 3) {
            throw new ArgumentException("RGB component array is too small.");
        }
        components[0] = color.Red / 255f;
        components[1] = color.Green / 255f;
        components[2] = color.Blue / 255f;
        return components;
    }

    internal static byte CharacterDirectionality(int codePoint) {
        var bidiClass = BidiUnicodeData.GetBiDiClass(checked((uint)codePoint));
        return bidiClass switch {
            BidiClass.LeftToRight => 0,
            BidiClass.RightToLeft => 1,
            BidiClass.ArabicLetter => 2,
            _ => 0xFF,
        };
    }

    internal static double Determinant(SKMatrix matrix) => matrix.ScaleX
            * (matrix.ScaleY * matrix.Persp2 - matrix.TransY * matrix.Persp1)
        - matrix.SkewX * (matrix.SkewY * matrix.Persp2 - matrix.TransY * matrix.Persp0)
        + matrix.TransX * (matrix.SkewY * matrix.Persp1 - matrix.ScaleY * matrix.Persp0);

    internal static void GetMatrix(SKMatrix matrix, double[] values) {
        ArgumentNullException.ThrowIfNull(values);
        if (values.Length < 4) {
            throw new IndexOutOfRangeException(
                "AffineTransform matrix array must have at least four elements."
            );
        }
        values[0] = matrix.ScaleX;
        values[1] = matrix.SkewY;
        values[2] = matrix.SkewX;
        values[3] = matrix.ScaleY;
        if (values.Length >= 6) {
            values[4] = matrix.TransX;
            values[5] = matrix.TransY;
        }
    }

    internal static bool IsIdentity(SKMatrix matrix) => matrix.ScaleX == 1
        && matrix.SkewX == 0
        && matrix.TransX == 0
        && matrix.SkewY == 0
        && matrix.ScaleY == 1
        && matrix.TransY == 0
        && matrix.Persp0 == 0
        && matrix.Persp1 == 0
        && matrix.Persp2 == 1;

    internal static int GetTransformType(SKMatrix matrix) {
        if (matrix.Persp0 != 0 || matrix.Persp1 != 0 || matrix.Persp2 != 1) {
            return TYPE_GENERAL_TRANSFORM;
        }

        var type = 0;
        if (matrix.TransX != 0 || matrix.TransY != 0) {
            type |= TYPE_TRANSLATION;
        }

        var determinant = matrix.ScaleX * matrix.ScaleY - matrix.SkewX * matrix.SkewY;
        if (determinant < 0) {
            type |= TYPE_FLIP;
        }

        if (matrix.SkewX != 0 || matrix.SkewY != 0) {
            type |= TYPE_GENERAL_ROTATION;
        } else {
            var scaleX = Math.Abs(matrix.ScaleX);
            var scaleY = Math.Abs(matrix.ScaleY);
            if (scaleX != 1 || scaleY != 1) {
                type |= scaleX == scaleY ? TYPE_UNIFORM_SCALE : TYPE_GENERAL_SCALE;
            }
        }
        return type;
    }

    internal static double ShapeCenterX(object shape) => shape switch {
        SKRect rectangle => rectangle.MidX,
        Ellipse ellipse => ellipse.CenterX,
        _ => throw new ArgumentException(
            $"Unsupported rectangular shape `{shape.GetType().FullName}`.",
            nameof(shape)
        ),
    };

    internal static double ShapeCenterY(object shape) => shape switch {
        SKRect rectangle => rectangle.MidY,
        Ellipse ellipse => ellipse.CenterY,
        _ => throw new ArgumentException(
            $"Unsupported rectangular shape `{shape.GetType().FullName}`.",
            nameof(shape)
        ),
    };

    internal static void TransformPoints(
        SKMatrix matrix,
        float[] source,
        int sourceOffset,
        float[] destination,
        int destinationOffset,
        int pointCount
    ) {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(destination);
        ArgumentOutOfRangeException.ThrowIfNegative(sourceOffset);
        ArgumentOutOfRangeException.ThrowIfNegative(destinationOffset);
        ArgumentOutOfRangeException.ThrowIfNegative(pointCount);
        var sourceEnd = checked(sourceOffset + checked(pointCount * 2));
        if (sourceEnd > source.Length) {
            throw new ArgumentOutOfRangeException(nameof(sourceOffset));
        }
        var destinationEnd = checked(destinationOffset + checked(pointCount * 2));
        if (destinationEnd > destination.Length) {
            throw new ArgumentOutOfRangeException(nameof(destinationOffset));
        }

        // In place like Java's AffineTransform.transform: a destination starting
        // inside the source is moved there first, then one forward pass.
        if (ReferenceEquals(source, destination)
            && destinationOffset > sourceOffset
            && destinationOffset < sourceEnd
        ) {
            Array.Copy(source, sourceOffset, destination, destinationOffset, pointCount * 2);
            sourceOffset = destinationOffset;
        }
        for (var point = 0; point < pointCount; point++) {
            var x = source[sourceOffset + point * 2];
            var y = source[sourceOffset + point * 2 + 1];
            destination[destinationOffset + point * 2] =
                matrix.ScaleX * x + matrix.SkewX * y + matrix.TransX;
            destination[destinationOffset + point * 2 + 1] =
                matrix.SkewY * x + matrix.ScaleY * y + matrix.TransY;
        }
    }

    internal static Point2D TransformPoint(SKMatrix matrix, Point2D source, Point2D? destination) {
        ArgumentNullException.ThrowIfNull(source);
        var x = matrix.ScaleX * source.X + matrix.SkewX * source.Y + matrix.TransX;
        var y = matrix.SkewY * source.X + matrix.ScaleY * source.Y + matrix.TransY;
        destination ??= new Point2D(x, y);
        destination.SetLocation(x, y);
        return destination;
    }

    internal static SKRect ShapeBounds(object shape) {
        if (shape is Path2D path) {
            return path.Bounds;
        }
        using var lease = BorrowPath(shape);
        return lease.Path.Bounds;
    }

    // createTransformedShape(shape).getBounds2D().
    internal static SKRect TransformedShapeBounds(SKMatrix transform, object shape) =>
        PathHelpers.CreateTransformedShape(transform, shape).Bounds;

    // The shape as a Skia path to read, not keep: an SKPath is lent as is,
    // any other shape is copied into a path the lease owns.
    internal static PathLease BorrowPath(object shape) => shape is SKPath path
        ? new PathLease(path, false)
        : shape is Path2D managed
            ? new PathLease(managed.ToSKPath(), true)
            : new PathLease(CreateSkiaPath(shape), true);

    internal readonly struct PathLease : IDisposable {
        readonly Graphics2D? returnTo;

        internal PathLease(SKPath path, bool owned, Graphics2D? returnTo = null) {
            Path = path;
            Owned = owned;
            this.returnTo = returnTo;
        }

        internal SKPath Path { get; }
        internal bool Owned { get; }

        public void Dispose() {
            if (returnTo is not null) {
                returnTo.ReturnScratchPath(Path);
            } else if (Owned) {
                Path.Dispose();
            }
        }
    }

    // A Skia path of any Java shape, which the caller owns.
    internal static SKPath CreateSkiaPath(object shape) {
        ArgumentNullException.ThrowIfNull(shape);
        if (shape is SKPath path) {
            return new SKPath(path);
        }
        if (shape is Path2D managed) {
            return managed.ToSKPath();
        }
        if (shape is Ellipse ellipse) {
            return ellipse.ToPath();
        }
        if (shape is SKRect rectangle) {
            var result = new SKPath();
            result.AddRect(rectangle);
            return result;
        }
        if (shape is SKRectI integerRectangle) {
            var result = new SKPath();
            result.AddRect(
                new SKRect(
                    integerRectangle.Left,
                    integerRectangle.Top,
                    integerRectangle.Right,
                    integerRectangle.Bottom
                )
            );
            return result;
        }
        throw new ArgumentException("Unsupported Java shape.", nameof(shape));
    }

    internal static SKRectI PathBounds(Path2D path) {
        var bounds = path.Bounds;
        return new SKRectI(
            (int)Math.Floor(bounds.Left),
            (int)Math.Floor(bounds.Top),
            (int)Math.Ceiling(bounds.Right),
            (int)Math.Ceiling(bounds.Bottom)
        );
    }
}
