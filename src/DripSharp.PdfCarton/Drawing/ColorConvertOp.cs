// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

#nullable enable

using System;
using System.Runtime.InteropServices;
using DripSharp.PdfCarton.Imaging;
using DripSharp.Runtime;
using SkiaSharp;

namespace DripSharp.PdfCarton.Drawing;

#pragma warning disable CS0618 // SKPath stays mutable while a path is built.

sealed class ColorConvertOp {
    readonly ColorSpace? destinationColorSpace;

    // The constructor's spaces, which Java converts every colour through
    // between the source and destination images' spaces.
    readonly ColorSpace[] spaces = Array.Empty<ColorSpace>();

    // Java's op holds ICC profiles when it was given only ICC spaces (all
    // but public-override subclasses) and a list of spaces otherwise.
    readonly bool hasProfiles;
    readonly bool hasCustomSpaces;

    public ColorConvertOp() { }

    public ColorConvertOp(ColorSpace sourceColorSpace, ColorSpace destinationColorSpace) {
        ArgumentNullException.ThrowIfNull(sourceColorSpace);
        this.destinationColorSpace =
            destinationColorSpace ?? throw new ArgumentNullException(nameof(destinationColorSpace));
        spaces = [sourceColorSpace, destinationColorSpace];
        hasCustomSpaces = sourceColorSpace.OverridesArrayConversions
            || destinationColorSpace.OverridesArrayConversions;
        hasProfiles = !hasCustomSpaces;
    }

    public ColorConvertOp(ColorSpace destinationColorSpace) {
        this.destinationColorSpace =
            destinationColorSpace ?? throw new ArgumentNullException(nameof(destinationColorSpace));
        spaces = [destinationColorSpace];
        hasCustomSpaces = destinationColorSpace.OverridesArrayConversions;
        hasProfiles = !hasCustomSpaces;
    }

    public Bitmap Filter(Bitmap source, Bitmap? destination) {
        ArgumentNullException.ThrowIfNull(source);
        if (destination is not null) {
            return Convert(source, destination);
        }

        var colorSpace = destinationColorSpace ?? DrawingHelpers.GetColorModel(source).ColorSpace;
        var colorModel = new ColorModel(colorSpace, false, DrawingHelpers.DATA_BUFFER_TYPE_BYTE);
        var raster = colorModel.CreateCompatibleWritableRaster(source.Width, source.Height);
        // Convert ends with SetImageData, which renders the pixels, so the
        // new image skips CreateImage's eager render.
        var created = DrawingHelpers.CreateDeferredImage(colorModel, raster, false, null);
        return Convert(source, created);
    }

    // The source is read only through its raster, so a CreateImage source
    // is never rendered natively.
    Bitmap Convert(Bitmap source, Bitmap destination) {
        var sourceRaster = DrawingHelpers.GetRaster(source);
        var width = sourceRaster.Width;
        var height = sourceRaster.Height;
        if (width != destination.Width || height != destination.Height) {
            throw new ArgumentException("Source and destination image dimensions must match.");
        }
        var sourceColorModel = DrawingHelpers.GetColorModel(source);
        var destinationColorModel = DrawingHelpers.GetColorModel(destination);
        var destinationRaster = DrawingHelpers.GetRaster(destination);
        var sourceCount = sourceColorModel.NumberOfComponents;
        var sourceAlphaIndex = sourceColorModel.NumberOfColorComponents;
        var sourceColorSpace = sourceColorModel.ColorSpace;
        var destinationColorSpace = destinationColorModel.ColorSpace;
        var destinationColorCount = destinationColorModel.NumberOfColorComponents;
        var destinationHasAlpha = destinationColorModel.HasAlpha;
        // Java converts through the constructor's spaces in turn. An op of
        // ICC spaces runs one profile transform from the source's profile
        // to the destination's, leaving out a first or last space with the
        // profile that image already has; an op given a public-override
        // space passes each colour through every space's fromCIEXYZ and
        // toCIEXYZ.
        var start = 0;
        var stop = spaces.Length;
        if (hasProfiles && SameProfile(sourceColorSpace, spaces[0])) {
            start++;
        }
        if (hasProfiles && stop > start && SameProfile(destinationColorSpace, spaces[stop - 1])) {
            stop--;
        }
        // With no space left between two images sharing one profile, Java
        // draws the source onto the destination as Graphics2D.drawImage
        // does: through 8-bit sRGB (clipping a wide gamut), compositing the
        // source's alpha over the destination's pixels.
        if (start >= stop && !hasCustomSpaces && SameProfile(sourceColorSpace, destinationColorSpace)) {
            return DrawOver(
                destination,
                sourceColorModel,
                sourceRaster,
                destinationColorModel,
                destinationRaster
            );
        }
        // Java renders relative colorimetric when the source's profile is an
        // output profile and perceptually otherwise, whatever the op's
        // profiles are (perceptually when the source is a public-override
        // space); an op given a public-override space, or one without
        // profiles converting such a space, goes through toCIEXYZ and
        // fromCIEXYZ, which are colorimetric.
        var throughCieXyz = hasCustomSpaces
            || !hasProfiles
                && (sourceColorSpace.OverridesArrayConversions
                    || destinationColorSpace.OverridesArrayConversions
                );
        var colorimetric = throughCieXyz
            || sourceColorSpace is IccColorSpace icc
                && !icc.IsSrgb
                && icc.Profile.ProfileClass == IccProfile.CLASS_OUTPUT;
        // Each pixel is read once into a reused row buffer and converted once
        // through the D50 PCS, as Java's profile-to-profile transform does,
        // without allocating.
        var sourceRow = new float[checked(width * sourceCount)];
        int[]? sourceSamples = null;
        object? sourcePixel = null;
        object? destinationPixel = null;
        var destinationComponents = new float[destinationColorModel.NumberOfComponents];
        Span<float> xyz = stackalloc float[3];
        Span<float> converted = stackalloc float[ColorSpace.MaximumComponents];
        Span<float> intermediate = stackalloc float[ColorSpace.MaximumComponents];
        // When the destination raster is the bitmap's own live pixel view under
        // its image-type model, the converted components go straight to the
        // native pixels: the per-pixel raster writes and the final re-render
        // would store exactly these bytes.
        var direct =
            DrawingHelpers.RendersAsStored(destination, destinationColorModel, destinationRaster);
        var output = direct ? new PixelAccess(destination) : default;
        // A public-override space is asked about every pixel, as in Java.
        var known = direct
            && !throughCieXyz
            && sourceCount <= KnownColors.MaximumComponents
            && !sourceColorSpace.OverridesArrayConversions
            && !destinationColorSpace.OverridesArrayConversions
                ? new KnownColors((long)width * height >= 1 << 20 ? 13 : 9)
                : null;
        try {
            if (known is not null && sourceColorModel.ReadsByteSamples(sourceRaster)) {
                ConvertBytes(
                    sourceColorModel,
                    sourceRaster,
                    destinationColorModel,
                    ref output,
                    start,
                    stop,
                    colorimetric
                );
                DrawingHelpers.SetImageData(destination, destinationRaster);
                return destination;
            }
            for (var y = 0; y < height; y++) {
                sourceColorModel.GetNormalizedRow(
                    sourceRaster,
                    y,
                    sourceRow,
                    ref sourceSamples,
                    ref sourcePixel
                );
                for (var x = 0; x < width; x++) {
                    var sourceComponents =
                        new ReadOnlySpan<float>(sourceRow, x * sourceCount, sourceCount);
                    var slot = 0;
                    if (known is not null) {
                        slot = known.Find(sourceComponents, out var color);
                        if (slot < 0) {
                            output.Set(x, y, color);
                            continue;
                        }
                    }
                    ToXyz(sourceColorSpace, sourceComponents, xyz, colorimetric, throughCieXyz);
                    for (var index = start; index < stop; index++) {
                        var space = spaces[index];
                        var count = FromXyz(space, xyz, intermediate, colorimetric, throughCieXyz);
                        ToXyz(
                            space,
                            intermediate.Slice(0, count),
                            xyz,
                            colorimetric,
                            throughCieXyz
                        );
                    }
                    var convertedCount =
                        FromXyz(destinationColorSpace, xyz, converted, colorimetric, throughCieXyz);
                    if (convertedCount < destinationColorCount) {
                        throw new ArgumentException(
                            "The converted color has fewer components than the destination."
                        );
                    }
                    var alpha = !destinationHasAlpha
                        ? 1f
                        : sourceColorModel.HasAlpha
                            ? sourceComponents[sourceAlphaIndex]
                            : 1f;
                    if (direct) {
                        var first = DrawingHelpers.ComponentByte(converted[0]);
                        var color = destinationColorCount == 1
                            ? new SKColor(first, first, first)
                            : new SKColor(
                                first,
                                DrawingHelpers.ComponentByte(converted[1]),
                                DrawingHelpers.ComponentByte(converted[2]),
                                destinationHasAlpha
                                    ? DrawingHelpers.ComponentByte(alpha)
                                    : byte.MaxValue
                            );
                        output.Set(x, y, color);
                        known?.Keep(slot, sourceComponents, color);
                        continue;
                    }
                    converted.Slice(0, destinationColorCount).CopyTo(destinationComponents);
                    if (destinationHasAlpha) {
                        destinationComponents[destinationColorCount] = alpha;
                    }
                    destinationPixel = destinationColorModel.GetDataElements(
                        destinationComponents,
                        0,
                        destinationPixel
                    );
                    destinationRaster.SetDataElements(x, y, destinationPixel);
                }
            }
        } finally {
            if (direct) {
                output.Dispose();
            }
        }
        DrawingHelpers.SetImageData(destination, destinationRaster);
        return destination;
    }

    // Convert's loop for up to four byte samples a pixel, as nearly every image
    // has. A pixel is then one 32-bit number, looked up among the colours
    // converted lately before anything is computed for it.
    void ConvertBytes(
        ColorModel sourceColorModel,
        Raster sourceRaster,
        ColorModel destinationColorModel,
        ref PixelAccess output,
        int start,
        int stop,
        bool colorimetric
    ) {
        int width = sourceRaster.Width, height = sourceRaster.Height;
        var count = sourceColorModel.NumberOfComponents;
        var colorCount = destinationColorModel.NumberOfColorComponents;
        var alphaIndex = destinationColorModel.HasAlpha && sourceColorModel.HasAlpha
            ? sourceColorModel.NumberOfColorComponents
            : -1;
        var sourceColorSpace = sourceColorModel.ColorSpace;
        var destinationColorSpace = destinationColorModel.ColorSpace;
        var samples = new int[checked(width * count)];
        var row = new SKColor[width];
        var pixels = (long)width * height;
        var bits = pixels >= 1 << 18
            ? 15
            : pixels >= 1 << 14
                ? 12
                : 8;
        // The source samples above the colour; 0 is an empty slot.
        var known = new ulong[1 << bits];
        var normalized = ColorModel.NormalizedBytes;
        var toSrgb = destinationColorSpace.IsSrgb && colorCount == 3 && start >= stop;
        Span<float> components = stackalloc float[KnownColors.MaximumComponents];
        components = components.Slice(0, count);
        Span<float> xyz = stackalloc float[3];
        Span<float> converted = stackalloc float[ColorSpace.MaximumComponents];
        Span<float> intermediate = stackalloc float[ColorSpace.MaximumComponents];
        for (var y = 0; y < height; y++) {
            sourceRaster.GetPixels(0, y, width, 1, samples);
            for (int x = 0, offset = 0; x < width; x++, offset += count) {
                var key = 0u;
                for (var index = offset; index < offset + count; index++) {
                    key = key << 8 | (uint)samples[index];
                }
                var slot = (int)((key * 2654435769u) >> (32 - bits));
                var kept = known[slot];
                if ((uint)(kept >> 32) == key && (uint)kept != 0) {
                    row[x] = new SKColor((uint)kept);
                    continue;
                }
                for (var index = 0; index < count; index++) {
                    components[index] = normalized[samples[offset + index]];
                }
                sourceColorSpace.ConvertToXyz(components, xyz, colorimetric);
                if (toSrgb) {
                    var srgb = IccProfileData.XyzD50ToSrgbBytes(
                        xyz[0],
                        xyz[1],
                        xyz[2],
                        alphaIndex < 0
                            ? byte.MaxValue
                            : DrawingHelpers.ComponentByte(components[alphaIndex])
                    );
                    row[x] = srgb;
                    known[slot] = (ulong)key << 32 | (uint)srgb;
                    continue;
                }
                for (var index = start; index < stop; index++) {
                    var used = FromXyz(spaces[index], xyz, intermediate, colorimetric, false);
                    ToXyz(spaces[index], intermediate.Slice(0, used), xyz, colorimetric, false);
                }
                if (destinationColorSpace.ConvertFromXyz(xyz, converted, colorimetric) < colorCount) {
                    throw new ArgumentException(
                        "The converted color has fewer components than the destination."
                    );
                }
                var first = DrawingHelpers.ComponentByte(converted[0]);
                var color = colorCount == 1
                    ? new SKColor(first, first, first)
                    : new SKColor(
                        first,
                        DrawingHelpers.ComponentByte(converted[1]),
                        DrawingHelpers.ComponentByte(converted[2]),
                        alphaIndex < 0
                            ? byte.MaxValue
                            : DrawingHelpers.ComponentByte(components[alphaIndex])
                    );
                row[x] = color;
                known[slot] = (ulong)key << 32 | (uint)color;
            }
            output.SetRow(y, row);
        }
    }

    // The colours converted lately, by their source components: a page or a
    // drawing repeats a few, and even a photo repeats many.
    sealed class KnownColors(int bits) {
        readonly ulong[] first = new ulong[1 << bits];
        readonly ulong[] second = new ulong[1 << bits];

        // The colour, above a bit that tells a kept one from an empty slot.
        readonly ulong[] colors = new ulong[1 << bits];

        internal const int MaximumComponents = 4;

        // -1 and the colour, or the slot to keep it in once converted.
        internal int Find(ReadOnlySpan<float> components, out SKColor color) {
            Key(components, out var low, out var high);
            var slot = (int)(((low * 0x9E3779B97F4A7C15) ^ (high * 0xC2B2AE3D27D4EB4F)) >> (64 - bits));
            var kept = colors[slot];
            color = new SKColor((uint)(kept >> 1));
            return kept != 0 && first[slot] == low && second[slot] == high ? -1 : slot;
        }

        internal void Keep(int slot, ReadOnlySpan<float> components, SKColor color) {
            Key(components, out first[slot], out second[slot]);
            colors[slot] = (ulong)(uint)color << 1 | 1;
        }

        static void Key(ReadOnlySpan<float> components, out ulong low, out ulong high) {
            var bits = MemoryMarshal.Cast<float, uint>(components);
            low = bits[0];
            high = 0;
            if (bits.Length > 1) {
                low |= (ulong)bits[1] << 32;
            }
            if (bits.Length > 2) {
                high = bits[2];
            }
            if (bits.Length > 3) {
                high |= (ulong)bits[3] << 32;
            }
        }
    }

    // Every destination pixel is stored again, through the colour model as
    // Java2D's drawing loops store a colour, from the source-over composite
    // of both rasters' current pixels as those loops read them.
    static Bitmap DrawOver(
        Bitmap destination,
        ColorModel sourceColorModel,
        Raster sourceRaster,
        ColorModel destinationColorModel,
        Raster destinationRaster
    ) {
        // An opaque source covers whatever was there, and its colours are stored as
        // they are in a destination that keeps 8-bit sRGB.
        if (!sourceColorModel.HasAlpha
            && destination.ColorType == SKColorType.Bgra8888
            && DrawingHelpers.RendersAsStored(destination, destinationColorModel, destinationRaster)
            && DrawingHelpers.TryRenderSampleRows(destination, sourceColorModel, sourceRaster)
        ) {
            DrawingHelpers.SetImageData(destination, destinationRaster);
            return destination;
        }
        int[]? sourceSamples = null, destinationSamples = null;
        object? sourcePixel = null, destinationPixel = null, element = null;
        float[]? components = null;
        for (var y = 0; y < destinationRaster.Height; y++) {
            for (var x = 0; x < destinationRaster.Width; x++) {
                var top = sourceColorModel.RenderedColorAt(
                    sourceRaster,
                    x,
                    y,
                    ref sourceSamples,
                    ref sourcePixel
                );
                var under = destinationColorModel.RenderedColorAt(
                    destinationRaster,
                    x,
                    y,
                    ref destinationSamples,
                    ref destinationPixel
                );
                var sourceAlpha = top.Alpha / 255f;
                var underAlpha = under.Alpha / 255f * (1f - sourceAlpha);
                var alpha = sourceAlpha + underAlpha;
                byte Channel(byte over, byte below) => alpha <= 0f
                    ? (byte)0
                    : DrawingHelpers.ComponentByte(
                        (over * sourceAlpha + below * underAlpha) / 255f / alpha
                    );
                var drawn = new SKColor(
                    Channel(top.Red, under.Red),
                    Channel(top.Green, under.Green),
                    Channel(top.Blue, under.Blue),
                    DrawingHelpers.ComponentByte(alpha)
                );
                element = destinationColorModel.GetDrawnDataElements(
                    (int)(uint)drawn,
                    ref components,
                    element
                );
                destinationRaster.SetDataElements(x, y, element);
            }
        }
        DrawingHelpers.SetImageData(destination, destinationRaster);
        return destination;
    }

    // An op converting through CIE XYZ uses every space's public toCIEXYZ
    // and fromCIEXYZ, which quantize through 16-bit samples as Java's do;
    // a profile transform converts each space's PCS values unquantized.
    static void ToXyz(
        ColorSpace space,
        ReadOnlySpan<float> components,
        Span<float> xyz,
        bool colorimetric,
        bool throughCieXyz
    ) {
        if (!throughCieXyz || space.OverridesArrayConversions) {
            space.ConvertToXyz(components, xyz, colorimetric);
        } else {
            space.ToCieXyz(components.ToArray()).AsSpan(0, 3).CopyTo(xyz);
        }
    }

    static int FromXyz(
        ColorSpace space,
        ReadOnlySpan<float> xyz,
        Span<float> output,
        bool colorimetric,
        bool throughCieXyz
    ) {
        if (!throughCieXyz || space.OverridesArrayConversions) {
            return space.ConvertFromXyz(xyz, output, colorimetric);
        }
        var result = space.FromCieXyz(xyz.ToArray());
        result.AsSpan().CopyTo(output);
        return result.Length;
    }

    // Java compares the profiles of an image's ICC space and the op's by
    // identity, not by content.
    static bool SameProfile(ColorSpace image, ColorSpace space) => !image.OverridesArrayConversions
        && (ReferenceEquals(image, space)
            || image is IccColorSpace imageIcc
                && space is IccColorSpace spaceIcc
                && ReferenceEquals(imageIcc.Profile, spaceIcc.Profile)
        );
}
