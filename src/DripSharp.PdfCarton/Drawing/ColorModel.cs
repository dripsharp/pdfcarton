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

public class ColorModel
{
    private readonly int imageType;
    private readonly ColorSpace? explicitColorSpace;
    private readonly bool? explicitAlpha;
    private readonly int? explicitTransparency;
    private readonly int explicitDataType;
    private readonly int? explicitPixelSize;
    private readonly int[]? explicitComponentBits;
    private readonly int[]? explicitMasks;

    internal ColorModel(int imageType, int? transparency = null)
    {
        this.imageType = imageType;
        explicitTransparency = transparency;
        ColorSpace = DrawingHelpers.GetColorSpace(
            imageType == DrawingHelpers.TYPE_BYTE_GRAY
                ? ColorSpace.CS_GRAY
                : ColorSpace.CS_sRGB);
        if (imageType == DrawingHelpers.TYPE_BYTE_BINARY)
            Palette = [SKColors.Black, SKColors.White];
    }

    internal ColorModel(
        ColorSpace colorSpace,
        bool hasAlpha,
        int dataType)
        : this(colorSpace, hasAlpha, dataType, null, null)
    {
    }

    internal ColorModel(
        ColorSpace colorSpace,
        bool hasAlpha,
        int dataType,
        int[]? componentBits)
        : this(colorSpace, hasAlpha, dataType, componentBits, null)
    {
    }

    internal ColorModel(
        ColorSpace colorSpace,
        bool hasAlpha,
        int dataType,
        int[]? componentBits,
        int? transparency)
    {
        imageType = DrawingHelpers.TYPE_CUSTOM;
        explicitColorSpace = colorSpace ??
            throw new ArgumentNullException(nameof(colorSpace));
        explicitAlpha = hasAlpha;
        explicitTransparency = transparency;
        explicitDataType = dataType;
        if (componentBits is not null)
        {
            if (componentBits.Length !=
                    colorSpace.NumberOfComponents + (hasAlpha ? 1 : 0) ||
                componentBits.Any(bits => bits is < 1 or > 31))
            {
                throw new ArgumentException(
                    "Component bit depths must describe every color and alpha component.",
                    nameof(componentBits));
            }
            explicitComponentBits = (int[])componentBits.Clone();
        }
        ColorSpace = colorSpace;
    }

    internal ColorModel(
        ColorSpace colorSpace,
        bool hasAlpha,
        int dataType,
        int[] masks,
        bool packed)
        : this(colorSpace, hasAlpha, dataType, null, null)
    {
        ArgumentNullException.ThrowIfNull(masks);
        if (!packed || masks.Length != NumberOfComponents ||
            masks.Any(mask => mask == 0))
        {
            throw new ArgumentException(
                "Packed masks must describe every color and alpha component.",
                nameof(masks));
        }
        explicitMasks = (int[])masks.Clone();
    }

    internal ColorModel(
        int pixelBits,
        int mapSize,
        byte[] red,
        byte[] green,
        byte[] blue)
        : this(pixelBits, mapSize, red, green, blue, null)
    {
    }

    // Java's IndexColorModel: pixels of more than eight bits are stored as
    // unsigned shorts. With alpha, the model is OPAQUE when every entry is
    // opaque, BITMASK when every entry is opaque or fully transparent, and
    // TRANSLUCENT otherwise; it has alpha unless it is OPAQUE.
    internal ColorModel(
        int pixelBits,
        int mapSize,
        byte[] red,
        byte[] green,
        byte[] blue,
        byte[]? alpha)
    {
        if (pixelBits is <= 0 or > 16)
            throw new ArgumentOutOfRangeException(nameof(pixelBits));
        if (mapSize <= 0 ||
            red.Length < mapSize ||
            green.Length < mapSize ||
            blue.Length < mapSize ||
            alpha is not null && alpha.Length < mapSize)
        {
            throw new ArgumentException(
                "The indexed color arrays must contain every palette entry.");
        }

        imageType = DrawingHelpers.TYPE_CUSTOM;
        explicitColorSpace = DrawingHelpers.GetColorSpace(ColorSpace.CS_sRGB);
        explicitDataType = pixelBits > 8
            ? DrawingHelpers.DATA_BUFFER_TYPE_USHORT
            : DrawingHelpers.DATA_BUFFER_TYPE_BYTE;
        explicitPixelSize = pixelBits;
        ColorSpace = explicitColorSpace;
        Palette = new SKColor[mapSize];
        var transparency = Drawing.Transparency.OPAQUE;
        for (var index = 0; index < mapSize; index++)
        {
            var entryAlpha = alpha is null ? byte.MaxValue : unchecked((byte)alpha[index]);
            if (entryAlpha is not byte.MaxValue)
                transparency = entryAlpha is 0 && transparency != Drawing.Transparency.TRANSLUCENT
                    ? Drawing.Transparency.BITMASK
                    : Drawing.Transparency.TRANSLUCENT;
            Palette[index] = new SKColor(
                unchecked((byte)red[index]),
                unchecked((byte)green[index]),
                unchecked((byte)blue[index]),
                entryAlpha);
        }
        explicitAlpha = transparency != Drawing.Transparency.OPAQUE;
        explicitTransparency = transparency;
    }

    internal SKColor[]? Palette { get; }
    internal int RasterBandCount =>
        Palette is not null || explicitMasks is not null
            ? 1
            : NumberOfComponents;

    public int PixelSize => imageType switch
    {
        DrawingHelpers.TYPE_CUSTOM when explicitPixelSize.HasValue =>
            explicitPixelSize.Value,
        DrawingHelpers.TYPE_CUSTOM when explicitComponentBits is not null =>
            explicitComponentBits.Sum(),
        DrawingHelpers.TYPE_CUSTOM =>
            NumberOfComponents * (explicitDataType ==
                DrawingHelpers.DATA_BUFFER_TYPE_USHORT ? 16 : 8),
        DrawingHelpers.TYPE_BYTE_BINARY => 1,
        DrawingHelpers.TYPE_BYTE_GRAY => 8,
        DrawingHelpers.TYPE_3BYTE_BGR => 24,
        _ => 32
    };

    public bool HasAlpha =>
        explicitAlpha ??
        explicitTransparency is Drawing.Transparency.BITMASK or
            Drawing.Transparency.TRANSLUCENT ||
        imageType is DrawingHelpers.TYPE_INT_ARGB or DrawingHelpers.TYPE_4BYTE_ABGR;
    public int Transparency => explicitTransparency ??
        (HasAlpha
            ? Drawing.Transparency.TRANSLUCENT
            : Drawing.Transparency.OPAQUE);
    public int NumberOfComponents => NumberOfColorComponents + (HasAlpha ? 1 : 0);
    public int NumberOfColorComponents =>
        explicitColorSpace?.NumberOfComponents ??
        (imageType == DrawingHelpers.TYPE_BYTE_GRAY ? 1 : 3);
    public ColorSpace ColorSpace { get; }
    // The space Java2D's drawing loops treat this model's pixels as in: the
    // native pixels are rendered from samples through it, and drawn pixels
    // become samples through it. ColorSpace, except that the loops store and
    // draw a TYPE_BYTE_GRAY sample as sRGB-encoded gray, though its
    // ColorSpace (getRGB, setRGB, getDataElements) is the linear CS_GRAY.
    internal ColorSpace DrawingSpace =>
        IsImageTypeModel && imageType == DrawingHelpers.TYPE_BYTE_GRAY
            ? DrawingHelpers.EncodedGrayColorSpace
            : ColorSpace;
    internal int ImageType => imageType;
    // The model GetRaster/GetColorModel derive from a bitmap's image type.
    internal bool IsImageTypeModel =>
        explicitColorSpace is null && Palette is null && explicitMasks is null;
    private bool IsIntImageType =>
        imageType is DrawingHelpers.TYPE_INT_RGB or
            DrawingHelpers.TYPE_INT_ARGB or
            DrawingHelpers.TYPE_INT_BGR;

    private double[]? componentMaxima;

    // Writes the normalized components of raster row y into components
    // (Width * NumberOfComponents values), producing exactly what
    // GetNormalizedComponents returns for each pixel. The scratch arguments
    // are reused across rows so a full-image pass allocates nothing per pixel.
    internal void GetNormalizedRow(
        Raster raster,
        int y,
        float[] components,
        ref int[]? samples,
        ref object? pixel)
    {
        var width = raster.Width;
        var count = NumberOfComponents;
        if (components.Length < checked(width * count))
            throw new IndexOutOfRangeException();
        if (ReadsComponentSamples(raster))
        {
            var length = width * count;
            if (samples is null || samples.Length < length) samples = new int[length];
            raster.GetPixels(0, y, width, 1, samples);
            var maxima = componentMaxima ??= ComponentMaxima();
            var clampSamples = raster.TransferType == DrawingHelpers.DATA_BUFFER_TYPE_INT;
            if (ReadsByteSamples(raster))
            {
                // A byte raster's samples are 0 to 255.
                var normalized = NormalizedBytes;
                for (var index = 0; index < length; index++)
                    components[index] = normalized[samples[index] & 255];
                return;
            }
            for (int index = 0, component = 0; index < length; index++)
            {
                var value = samples[index] / maxima[component];
                if (++component == count) component = 0;
                components[index] = clampSamples
                    ? (float)JavaCompat.Clamp(value, 0d, 1d)
                    : (float)value;
            }
            return;
        }
        if (ReadsForeignPackedSamples(raster))
        {
            // Another INT layout's packed raster: its bands are still red,
            // green, blue (and alpha), which Java's setData copies as samples.
            var bands = raster.NumberOfBands;
            if (samples is null || samples.Length < width * bands) samples = new int[width * bands];
            raster.ReadRowSamples(y, samples);
            for (var x = 0; x < width; x++)
                for (var component = 0; component < count; component++)
                    components[x * count + component] = samples[x * bands + component] / 255f;
            return;
        }
        for (var x = 0; x < width; x++)
        {
            pixel = raster.GetDataElements(x, y, 1, 1, pixel);
            GetNormalizedComponents(pixel, components, x * count);
        }
    }

    // True when a pixel's components are its samples / 255.
    internal bool ReadsByteSamples(Raster raster) =>
        ReadsComponentSamples(raster) &&
        raster.TransferType == DrawingHelpers.DATA_BUFFER_TYPE_BYTE &&
        Array.TrueForAll(componentMaxima ??= ComponentMaxima(), maximum => maximum == 255d);

    internal static readonly float[] NormalizedBytes = MakeNormalizedBytes();

    // True when GetPixels gives what GetRed, GetGreen, GetBlue and GetAlpha do.
    internal bool ReadsSrgbSamples(Raster raster) =>
        raster.NumberOfBands == 4 && NumberOfComponents == 4 && HasAlpha &&
        ColorSpace.IsSrgb && !ColorSpace.OverridesArrayConversions &&
        (ReadsByteSamples(raster) ||
         IsImageTypeModel && imageType == DrawingHelpers.TYPE_INT_ARGB &&
         (raster.IsLiveIntArgbView || raster.HasBitMasks(PackedMasks(imageType))));

    private static float[] MakeNormalizedBytes()
    {
        var values = new float[256];
        for (var value = 0; value < values.Length; value++) values[value] = (float)(value / 255d);
        return values;
    }

    // INT image types decode a data element as one packed int, so their
    // component (non-packed) rasters are read as samples.
    private bool ReadsComponentSamples(Raster raster) =>
        Palette is null && explicitMasks is null &&
        imageType != DrawingHelpers.TYPE_BYTE_BINARY &&
        raster.HasArrayStorage &&
        raster.PackedPixelBits == 0 &&
        !raster.IsSinglePixelPacked &&
        raster.NumberOfBands == NumberOfComponents;

    // Another INT layout's packed raster: its bands are still red, green,
    // blue (and alpha), which Java's setData copies as samples.
    private bool ReadsForeignPackedSamples(Raster raster) =>
        IsIntImageType && raster.IsSinglePixelPacked &&
        raster.NumberOfBands >= NumberOfComponents &&
        !raster.HasBitMasks(PackedMasks(imageType).AsSpan(0, NumberOfComponents));

    // The color RenderRaster stores for the raster's pixel (x, y): the
    // components GetNormalizedRow reads for it, converted as RenderedColor
    // converts them. The scratch arguments are reused across calls, so a
    // caller that keeps them allocates nothing per pixel.
    internal SKColor RenderedColorAt(
        Raster raster,
        int x,
        int y,
        ref int[]? samples,
        ref object? pixel)
    {
        var count = NumberOfComponents;
        Span<float> components = stackalloc float[MaximumPixelComponents];
        var pixelComponents = components.Slice(0, count);
        if (ReadsComponentSamples(raster))
        {
            if (samples is null || samples.Length < count) samples = new int[MaximumPixelComponents];
            raster.GetPixel(x, y, samples);
            var maxima = componentMaxima ??= ComponentMaxima();
            var clampSamples = raster.TransferType == DrawingHelpers.DATA_BUFFER_TYPE_INT;
            for (var index = 0; index < count; index++)
            {
                var value = samples[index] / maxima[index];
                pixelComponents[index] = clampSamples
                    ? (float)JavaCompat.Clamp(value, 0d, 1d)
                    : (float)value;
            }
        }
        else if (ReadsForeignPackedSamples(raster))
        {
            var bands = raster.NumberOfBands;
            if (samples is null || samples.Length < bands) samples = new int[Math.Max(bands, MaximumPixelComponents)];
            raster.GetPixel(x, y, samples);
            for (var component = 0; component < count; component++)
                pixelComponents[component] = samples[component] / 255f;
        }
        else
        {
            pixel = raster.GetDataElements(x, y, pixel);
            WriteNormalizedComponents(pixel, pixelComponents);
        }
        Span<float> rgb = stackalloc float[3];
        DrawingSpace.ConvertToRgb(pixelComponents, rgb);
        return new SKColor(
            DrawingHelpers.ComponentByte(rgb[0]),
            DrawingHelpers.ComponentByte(rgb[1]),
            DrawingHelpers.ComponentByte(rgb[2]),
            HasAlpha
                ? DrawingHelpers.ComponentByte(pixelComponents[NumberOfColorComponents])
                : byte.MaxValue);
    }

    // Java's ColorModel.getRGB(Object): getAlpha, getRed, getGreen and
    // getBlue packed as 0xAARRGGBB, from one conversion of the pixel.
    internal int GetRgb(object pixel)
    {
        Span<float> components = stackalloc float[MaximumPixelComponents];
        var count = NumberOfComponents;
        var pixelComponents = components.Slice(0, count);
        WriteNormalizedComponents(pixel, pixelComponents);
        Span<float> rgb = stackalloc float[3];
        ColorSpace.ConvertToRgb(pixelComponents, rgb);
        static uint Channel(float value) =>
            (uint)(int)JavaCompat.Round(JavaCompat.Clamp(value, 0f, 1f) * 255f);
        var alpha = HasAlpha ? Channel(pixelComponents[NumberOfColorComponents]) : 255u;
        return unchecked((int)(alpha << 24 | Channel(rgb[0]) << 16 | Channel(rgb[1]) << 8 |
                               Channel(rgb[2])));
    }

    // Java's ColorModel.getDataElements(int rgb, Object pixel): the color
    // converted from sRGB into this model's space, its alpha appended when
    // the model has one. The scratch arguments are reused across calls.
    internal object GetDataElements(int argb, ref float[]? components, object? pixel) =>
        GetDataElements(argb, ColorSpace, ref components, pixel);

    // The data elements Java2D's drawing loops store for a drawn colour.
    internal object GetDrawnDataElements(int argb, ref float[]? components, object? pixel) =>
        GetDataElements(argb, DrawingSpace, ref components, pixel);

    private object GetDataElements(
        int argb,
        ColorSpace colorSpace,
        ref float[]? components,
        object? pixel)
    {
        Span<float> rgb = stackalloc float[3];
        rgb[0] = unchecked((byte)(argb >> 16)) / 255f;
        rgb[1] = unchecked((byte)(argb >> 8)) / 255f;
        rgb[2] = unchecked((byte)argb) / 255f;
        if (components is null || components.Length < MaximumPixelComponents)
            components = new float[MaximumPixelComponents];
        var colorCount = NumberOfColorComponents;
        Span<float> converted = stackalloc float[MaximumPixelComponents];
        if (colorSpace.ConvertFromRgb(rgb, converted) < colorCount)
            throw new ArgumentException("The color space returned fewer components than the color model has.");
        converted.Slice(0, colorCount).CopyTo(components);
        if (HasAlpha)
            components[colorCount] = unchecked((byte)(argb >> 24)) / 255f;
        return GetDataElements(components, 0, pixel);
    }

    private double[] ComponentMaxima()
    {
        var maxima = new double[NumberOfComponents];
        for (var component = 0; component < maxima.Length; component++)
        {
            maxima[component] = explicitComponentBits is null
                ? explicitDataType == DrawingHelpers.DATA_BUFFER_TYPE_USHORT
                    ? 65535d
                    : 255d
                : Math.Pow(2d, explicitComponentBits[component]) - 1d;
        }
        return maxima;
    }

    public Raster CreateCompatibleWritableRaster(int width, int height)
    {
        if (imageType == DrawingHelpers.TYPE_BYTE_BINARY)
            return Raster.Packed(width, height, 1);
        if (Palette is not null)
        {
            if (explicitPixelSize is 1 or 2 or 4)
                return Raster.Packed(width, height, explicitPixelSize.Value);
            return new Raster(
                explicitPixelSize > 8
                    ? DrawingHelpers.DATA_BUFFER_TYPE_USHORT
                    : DrawingHelpers.DATA_BUFFER_TYPE_BYTE,
                width,
                height,
                1);
        }
        if (explicitColorSpace is null && explicitMasks is null &&
            imageType is DrawingHelpers.TYPE_INT_RGB or
                DrawingHelpers.TYPE_INT_ARGB or
                DrawingHelpers.TYPE_INT_BGR)
        {
            // Java's DirectColorModel packs a pixel into one int, in the
            // layout GetDataElements and GetNormalizedComponents use.
            return Raster.SinglePixelPacked(
                width,
                height,
                PackedMasks(imageType).AsSpan(0, NumberOfComponents).ToArray());
        }
        var dataType = explicitColorSpace is not null
            ? explicitDataType
            : DrawingHelpers.DATA_BUFFER_TYPE_BYTE;
        return new Raster(dataType, width, height, NumberOfComponents);
    }

    public float[] GetNormalizedComponents(
        object pixel,
        float[]? components,
        int offset)
    {
        ArgumentNullException.ThrowIfNull(pixel);
        if (offset < 0) throw new ArgumentOutOfRangeException(nameof(offset));
        components ??= new float[offset + NumberOfComponents];
        if (components.Length < offset + NumberOfComponents)
            throw new IndexOutOfRangeException();
        WriteNormalizedComponents(pixel, components.AsSpan(offset, NumberOfComponents));
        return components;
    }

    // Color spaces have at most fifteen components, plus alpha.
    private const int MaximumPixelComponents = ColorSpace.MaximumComponents + 1;

    // Writes GetNormalizedComponents' values for pixel into components, which
    // holds exactly NumberOfComponents values.
    private void WriteNormalizedComponents(object pixel, Span<float> components)
    {
        ArgumentNullException.ThrowIfNull(pixel);
        const int offset = 0;
        if (Palette is not null)
        {
            var paletteIndex = pixel switch
            {
                byte[] bytes when bytes.Length > 0 => unchecked((byte)bytes[0]),
                short[] words when words.Length > 0 => unchecked((ushort)words[0]),
                int[] values when values.Length > 0 => values[0],
                _ => throw new ArgumentException(
                    "Indexed pixel storage does not contain an index.",
                    nameof(pixel))
            };
            if ((uint)paletteIndex >= (uint)Palette.Length)
                throw new ArgumentException(
                    $"Palette index {paletteIndex} is outside the color map.",
                    nameof(pixel));
            var color = Palette[paletteIndex];
            components[offset] = color.Red / 255f;
            components[offset + 1] = color.Green / 255f;
            components[offset + 2] = color.Blue / 255f;
            if (HasAlpha)
                components[offset + NumberOfColorComponents] = color.Alpha / 255f;
            return;
        }


        if (explicitMasks is not null &&
            pixel is int[] masked && masked.Length > 0)
        {
            var packedValue = unchecked((uint)masked[0]);
            for (var component = 0; component < explicitMasks.Length; component++)
            {
                var mask = unchecked((uint)explicitMasks[component]);
                var shift = JavaCompat.TrailingZeroCount(mask);
                var maximum = mask >> shift;
                components[offset + component] =
                    ((packedValue & mask) >> shift) / (float)maximum;
            }
            return;
        }

        // Like Java's DirectColorModel, the packed pixel is element zero of
        // any int[] (callers reuse larger buffers).
        if (pixel is int[] packed && packed.Length > 0 && IsIntImageType)
        {
            var value = packed[0];
            if (imageType == DrawingHelpers.TYPE_INT_BGR)
            {
                components[offset] = (value & 0xff) / 255f;
                components[offset + 1] = ((value >> 8) & 0xff) / 255f;
                components[offset + 2] = ((value >> 16) & 0xff) / 255f;
            }
            else
            {
                components[offset] = ((value >> 16) & 0xff) / 255f;
                components[offset + 1] = ((value >> 8) & 0xff) / 255f;
                components[offset + 2] = (value & 0xff) / 255f;
            }
            if (HasAlpha)
                components[offset + NumberOfColorComponents] =
                    ((value >> 24) & 0xff) / 255f;
            return;
        }

        for (var component = 0; component < NumberOfComponents; component++)
        {
            var maximum = imageType == DrawingHelpers.TYPE_BYTE_BINARY
                ? 1d
                : explicitComponentBits is null
                ? explicitDataType == DrawingHelpers.DATA_BUFFER_TYPE_USHORT
                    ? 65535d
                    : 255d
                : Math.Pow(2d, explicitComponentBits[component]) - 1d;
            components[offset + component] = pixel switch
            {
                byte[] bytes when component < bytes.Length =>
                    (float)(unchecked((byte)bytes[component]) / maximum),
                short[] words when component < words.Length =>
                    (float)(unchecked((ushort)words[component]) / maximum),
                int[] values when component < values.Length =>
                    (float)JavaCompat.Clamp(values[component] / maximum, 0d, 1d),
                _ => throw new ArgumentException(
                    "Pixel storage does not match the color model.",
                    nameof(pixel))
            };
        }
    }

    public object GetDataElements(float[] components, int offset, object? pixel)
    {
        ArgumentNullException.ThrowIfNull(components);
        if (offset < 0 || components.Length < offset + NumberOfComponents)
            throw new IndexOutOfRangeException();
        static int ByteValue(float value) =>
            (int)JavaCompat.Round(JavaCompat.Clamp(value, 0f, 1f) * 255f);

        if (Palette is not null)
        {
            var red = ByteValue(components[offset]);
            var green = ByteValue(components[offset + 1]);
            var blue = ByteValue(components[offset + 2]);
            var closestIndex = 0;
            var closestDistance = long.MaxValue;
            for (var index = 0; index < Palette.Length; index++)
            {
                var candidate = Palette[index];
                var redDistance = red - candidate.Red;
                var greenDistance = green - candidate.Green;
                var blueDistance = blue - candidate.Blue;
                var distance =
                    (long)redDistance * redDistance +
                    (long)greenDistance * greenDistance +
                    (long)blueDistance * blueDistance;
                if (distance >= closestDistance) continue;
                closestDistance = distance;
                closestIndex = index;
            }
            if (explicitPixelSize > 8)
            {
                var wide = pixel as short[] ?? new short[1];
                if (wide.Length == 0) throw new IndexOutOfRangeException();
                wide[0] = unchecked((short)closestIndex);
                return wide;
            }
            var indexed = pixel as byte[] ?? new byte[1];
            if (indexed.Length == 0) throw new IndexOutOfRangeException();
            indexed[0] = unchecked((byte)closestIndex);
            return indexed;
        }


        if (explicitMasks is not null)
        {
            uint packedValue = 0;
            for (var component = 0; component < explicitMasks.Length; component++)
            {
                var mask = unchecked((uint)explicitMasks[component]);
                var shift = JavaCompat.TrailingZeroCount(mask);
                var maximum = mask >> shift;
                var value = (uint)JavaCompat.Round(
                    JavaCompat.Clamp(components[offset + component], 0f, 1f) * maximum);
                packedValue |= value << shift & mask;
            }
            var masked = pixel as int[] ?? new int[1];
            if (masked.Length == 0) throw new IndexOutOfRangeException();
            masked[0] = unchecked((int)packedValue);
            return masked;
        }

        if (imageType is DrawingHelpers.TYPE_INT_RGB or
            DrawingHelpers.TYPE_INT_ARGB or
            DrawingHelpers.TYPE_INT_BGR)
        {
            var red = ByteValue(components[offset]);
            var green = ByteValue(components[offset + 1]);
            var blue = ByteValue(components[offset + 2]);
            var alpha = HasAlpha
                ? ByteValue(components[offset + NumberOfColorComponents])
                : 0;
            var packed = pixel as int[] ?? new int[1];
            if (packed.Length == 0) throw new IndexOutOfRangeException();
            packed[0] = imageType == DrawingHelpers.TYPE_INT_BGR
                ? red | green << 8 | blue << 16
                : unchecked((int)((uint)alpha << 24 |
                                  (uint)red << 16 |
                                  (uint)green << 8 |
                                  (uint)blue));
            return packed;
        }

        if (explicitDataType == DrawingHelpers.DATA_BUFFER_TYPE_USHORT)
        {
            var words = pixel as short[] ?? new short[NumberOfComponents];
            if (words.Length < NumberOfComponents) throw new IndexOutOfRangeException();
            for (var component = 0; component < NumberOfComponents; component++)
            {
                var maximum = explicitComponentBits is null
                    ? 65535d
                    : Math.Pow(2d, explicitComponentBits[component]) - 1d;
                words[component] = unchecked((short)(ushort)JavaCompat.Round(
                    (float)(JavaCompat.Clamp(
                        components[offset + component],
                        0f,
                        1f) * maximum)));
            }
            return words;
        }

        if (explicitDataType == DrawingHelpers.DATA_BUFFER_TYPE_INT)
        {
            var values = pixel as int[] ?? new int[NumberOfComponents];
            if (values.Length < NumberOfComponents) throw new IndexOutOfRangeException();
            for (var component = 0; component < NumberOfComponents; component++)
            {
                var maximum = explicitComponentBits is null
                    ? 255d
                    : Math.Pow(2d, explicitComponentBits[component]) - 1d;
                values[component] = checked((int)Math.Round(
                    JavaCompat.Clamp(
                        components[offset + component],
                        0f,
                        1f) * maximum));
            }
            return values;
        }

        var bytes = pixel as byte[] ?? new byte[NumberOfComponents];
        if (bytes.Length < NumberOfComponents) throw new IndexOutOfRangeException();
        for (var component = 0; component < NumberOfComponents; component++)
        {
            var maximum = imageType == DrawingHelpers.TYPE_BYTE_BINARY
                ? 1f
                : explicitComponentBits is null
                ? 255f
                : (float)(Math.Pow(2d, explicitComponentBits[component]) - 1d);
            bytes[component] = unchecked((byte)(int)JavaCompat.Round(
                JavaCompat.Clamp(components[offset + component], 0f, 1f) * maximum));
        }
        return bytes;
    }

    public int GetRed(object pixel) => GetRgbComponent(pixel, 0);

    public int GetGreen(object pixel) => GetRgbComponent(pixel, 1);

    public int GetBlue(object pixel) => GetRgbComponent(pixel, 2);

    // The getters convert through stack buffers, so per-pixel callers such as
    // SoftMask allocate nothing (a public array override of the color space
    // still sees, and allocates, the arrays it is declared with).
    public int GetAlpha(object pixel)
    {
        Span<float> components = stackalloc float[MaximumPixelComponents];
        var count = NumberOfComponents;
        WriteNormalizedComponents(pixel, components.Slice(0, count));
        return HasAlpha
            ? (int)JavaCompat.Round(
                JavaCompat.Clamp(components[NumberOfColorComponents], 0f, 1f) * 255f)
            : 255;
    }

    private int GetRgbComponent(object pixel, int component)
    {
        Span<float> components = stackalloc float[MaximumPixelComponents];
        var count = NumberOfComponents;
        WriteNormalizedComponents(pixel, components.Slice(0, count));
        Span<float> rgb = stackalloc float[3];
        ColorSpace.ConvertToRgb(components.Slice(0, count), rgb);
        return (int)JavaCompat.Round(JavaCompat.Clamp(rgb[component], 0f, 1f) * 255f);
    }

    // The color RenderRaster stores for a data element: one ToRgb of its
    // normalized components, each channel rounded to a byte.
    internal SKColor RenderedColor(object pixel)
    {
        Span<float> components = stackalloc float[MaximumPixelComponents];
        var count = NumberOfComponents;
        var pixelComponents = components.Slice(0, count);
        WriteNormalizedComponents(pixel, pixelComponents);
        Span<float> rgb = stackalloc float[3];
        DrawingSpace.ConvertToRgb(pixelComponents, rgb);
        return new SKColor(
            DrawingHelpers.ComponentByte(rgb[0]),
            DrawingHelpers.ComponentByte(rgb[1]),
            DrawingHelpers.ComponentByte(rgb[2]),
            HasAlpha
                ? DrawingHelpers.ComponentByte(pixelComponents[NumberOfColorComponents])
                : byte.MaxValue);
    }

    // A converter from raster sample rows to rendered colors, or null when the
    // rendered color of a pixel is not a function of a single sample (index or
    // gray) or of each band separately (sRGB/gray components, packed ints).
    // Its tables hold RenderedColor results, so output is unchanged.
    internal RasterRowConverter? CreateRowConverter(Raster raster)
    {
        if (!raster.HasSampleStorage || explicitMasks is not null ||
            DrawingSpace.OverridesArrayConversions)
            return null;
        var count = NumberOfComponents;
        var bands = raster.NumberOfBands;
        if (raster.IsSinglePixelPacked)
        {
            // An INT image type reads a packed raster's red, green, blue (and
            // alpha) bands: decoded from its own layout, or copied as samples
            // from another (GetNormalizedRow).
            if (explicitColorSpace is not null || Palette is not null || !IsIntImageType ||
                SeparableColorCount(DrawingSpace) != 3 || bands < count)
                return null;
            var colors = new SKColor[256];
            var packed = new int[1];
            for (var value = 0; value < colors.Length; value++)
            {
                packed[0] = value * 0x01010101;
                colors[value] = RenderedColor(packed);
            }
            return new RasterRowConverter(RasterRowConverter.RgbBands, colors, bands, HasAlpha);
        }

        var transferType = raster.TransferType;
        var domain = raster.PackedPixelBits != 0
            ? 1 << raster.PackedPixelBits
            : transferType == DrawingHelpers.DATA_BUFFER_TYPE_BYTE
            ? 256
            : transferType == DrawingHelpers.DATA_BUFFER_TYPE_USHORT &&
                (long)raster.Width * raster.Height >= 65536
            ? 65536
            : 0;
        if (domain == 0) return null;
        // The data element GetDataElements returns for a pixel whose bands
        // all hold sample (reused: RenderedColor does not retain it).
        var words = transferType == DrawingHelpers.DATA_BUFFER_TYPE_USHORT
            ? new short[bands]
            : null;
        var bytes = new byte[bands];
        object Element(int sample)
        {
            if (words is not null)
            {
                words.AsSpan().Fill(unchecked((short)sample));
                return words;
            }
            bytes.AsSpan().Fill(unchecked((byte)sample));
            return bytes;
        }

        if (bands == 1 && (Palette is not null || count == 1))
        {
            // Indices past the palette keep the per-pixel conversion, which
            // reports them exactly as before.
            var colors = new SKColor[Palette is null ? domain : Math.Min(domain, Palette.Length)];
            for (var sample = 0; sample < colors.Length; sample++)
                colors[sample] = RenderedColor(Element(sample));
            return new RasterRowConverter(this, colors, Element);
        }

        var colorCount = SeparableColorCount(DrawingSpace);
        if (Palette is not null || bands != count ||
            colorCount == 0 || colorCount != NumberOfColorComponents)
            return null;
        // Every band carries the same sample, so each table entry holds each
        // band's own rendered channel.
        var table = new SKColor[domain];
        for (var sample = 0; sample < domain; sample++)
            table[sample] = RenderedColor(Element(sample));
        return new RasterRowConverter(
            colorCount == 1 ? RasterRowConverter.GrayBands : RasterRowConverter.RgbBands,
            table,
            bands,
            HasAlpha);
    }

    // The bit masks of an INT image type's packed pixel, alpha last.
    private static int[] PackedMasks(int imageType) =>
        imageType == DrawingHelpers.TYPE_INT_BGR
            ? [0xff, 0xff00, 0xff0000, unchecked((int)0xff000000)]
            : [0xff0000, 0xff00, 0xff, unchecked((int)0xff000000)];

    // 3 or 1 when ColorSpace.ToRgb clamps each RGB component on its own
    // or repeats the gray one; 0 for any other conversion.
    private static int SeparableColorCount(ColorSpace colorSpace)
    {
        if (colorSpace is IccColorSpace { IsSrgb: false }) return 0;
        return colorSpace.Type switch
        {
            ColorSpace.TYPE_GRAY when colorSpace.NumberOfComponents == 1 => 1,
            ColorSpace.TYPE_RGB when colorSpace.NumberOfComponents == 3 => 3,
            _ => 0
        };
    }
}
