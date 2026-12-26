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
using DripSharp.PdfCarton.Imaging;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Drawing;

#pragma warning disable CS0618 // SKPath stays mutable while a path is built.

public class ColorSpace
{
    public const int CS_sRGB = 1000;
    public const int CS_CIEXYZ = 1001;
    public const int CS_GRAY = 1003;
    public const int TYPE_RGB = 5;
    public const int TYPE_GRAY = 6;
    public const int TYPE_CMYK = 9;

    private readonly int type;
    private readonly int numberOfComponents;

    internal ColorSpace(int kind)
        : this(
            kind,
            kind switch
            {
                CS_sRGB => TYPE_RGB,
                CS_GRAY => TYPE_GRAY,
                CS_CIEXYZ => 0,
                TYPE_CMYK => TYPE_CMYK,
                _ => throw new InvalidOperationException("Unknown color space.")
            },
            kind switch
            {
                CS_GRAY => 1,
                TYPE_CMYK => 4,
                _ => 3
            })
    {
    }

    protected internal ColorSpace(int kind, int type, int numberOfComponents)
    {
        if (numberOfComponents is < 1 or > 15)
            throw new ArgumentOutOfRangeException(nameof(numberOfComponents));
        Kind = kind;
        this.type = type;
        this.numberOfComponents = numberOfComponents;
    }

    internal int Kind { get; }
    public int Type => type;
    public int NumberOfComponents => numberOfComponents;
    public bool IsSrgb => Kind == CS_sRGB;

    // The array overloads are the Java-shaped API and delegate to the span
    // overloads, which hold each space's conversion. Per-pixel callers use the
    // span overloads, which write into caller-owned buffers and allocate nothing.
    public virtual float[] ToRgb(float[] components)
    {
        ArgumentNullException.ThrowIfNull(components);
        var rgb = new float[3];
        ToRgb(components, rgb);
        return rgb;
    }

    public virtual float[] FromRgb(float[] rgb)
    {
        ArgumentNullException.ThrowIfNull(rgb);
        Span<float> buffer = stackalloc float[MaximumComponents];
        var count = FromRgb(rgb, buffer);
        return buffer.Slice(0, count).ToArray();
    }

    // Color spaces have at most fifteen components; FromRgb span callers pass
    // an output buffer of at least this length.
    internal const int MaximumComponents = IccProfileData.MaximumComponents;

    private int arrayOverrides = -1;

    // A subclass outside this assembly can only override the public array
    // methods. Per-pixel callers use these entry points, which take the
    // allocation-free span path unless such an override must be honored.
    internal void ConvertToRgb(ReadOnlySpan<float> components, Span<float> rgb)
    {
        if (!OverridesArrayConversions)
        {
            ToRgb(components, rgb);
            return;
        }
        var result = ToRgb(components.ToArray());
        if (result.Length < 3)
            throw new ArgumentException("The color space returned fewer than three RGB components.");
        result.AsSpan(0, 3).CopyTo(rgb);
    }

    internal int ConvertFromRgb(ReadOnlySpan<float> rgb, Span<float> output)
    {
        if (!OverridesArrayConversions) return FromRgb(rgb, output);
        var result = FromRgb(rgb.ToArray());
        result.AsSpan().CopyTo(output);
        return result.Length;
    }

    internal bool OverridesArrayConversions
    {
        get
        {
            if (arrayOverrides < 0)
            {
                var type = GetType();
                var overrides = false;
                foreach (var name in new[] { nameof(ToRgb), nameof(FromRgb), nameof(ToCieXyz), nameof(FromCieXyz) })
                    overrides |= type.GetMethod(name, new[] { typeof(float[]) })!.DeclaringType !=
                        typeof(ColorSpace);
                arrayOverrides = overrides ? 1 : 0;
            }
            return arrayOverrides == 1;
        }
    }

    // CS_CIEXYZ holds D50-relative XYZ (the ICC PCS), as Java's does, with
    // components from 0 to 1 + 32767/32768.
    private const float AlmostTwo = 1f + 32767f / 32768f;

    // Java's ICC_ColorSpace hands LittleCMS each component as the 16-bit
    // sample (short)((value - min) * 65535 / (max - min) + 0.5f), read back
    // unsigned, so values outside the range wrap around rather than clamp.
    private static float Sample16(float value, float min, float max)
    {
        var scaled = (value - min) * (65535f / (max - min)) + 0.5f;
        var narrowed = float.IsNaN(scaled) ? 0
            : scaled >= int.MaxValue ? int.MaxValue
            : scaled <= int.MinValue ? int.MinValue
            : (int)scaled;
        return (narrowed & 0xffff) / 65535f * (max - min) + min;
    }

    // A LittleCMS 16-bit result read back as Java does (saturated).
    private static float Result16(float value, float min, float max) =>
        (float)Math.Floor(JavaCompat.Clamp((value - min) / (max - min), 0f, 1f) * 65535f + 0.5f) /
        65535f * (max - min) + min;

    private static float CieXyzSample(float value) => Sample16(value, 0f, AlmostTwo);

    // CS_GRAY is Java's linear gray. These are ComponentColorModel's
    // conversions for it: sRGB8ToLinearRGB16 (Math.round to 16 bits) and
    // linearRGB8TosRGB8, in Java's float arithmetic.
    private static float Linear16(float srgb)
    {
        var linear = srgb <= 0.04045f
            ? srgb / 12.92f
            : (float)Math.Pow((srgb + 0.055f) / 1.055f, 2.4);
        return (float)Math.Floor(linear * 65535f + 0.5f);
    }

    private static float SrgbFromLinear(float linear) =>
        linear <= 0.0031308f
            ? linear * 12.92f
            : 1.055f * (float)Math.Pow(linear, 1f / 2.4f) - 0.055f;

    // ColorModel.SeparableColorCount relies on the gray and RGB cases
    // converting each component on its own.
    internal virtual void ToRgb(ReadOnlySpan<float> components, Span<float> rgb)
    {
        if (components.Length < NumberOfComponents)
            throw new ArgumentException("The component array is too short.", nameof(components));
        if (Kind == CS_CIEXYZ)
        {
            IccProfileData.XyzD50ToSrgb(
                CieXyzSample(components[0]),
                CieXyzSample(components[1]),
                CieXyzSample(components[2]),
                rgb);
            return;
        }
        static float Clamp(float value) => JavaCompat.Clamp(value, 0f, 1f);
        if (Kind == CS_GRAY)
        {
            rgb[0] = rgb[1] = rgb[2] = SrgbFromLinear(Clamp(components[0]));
            return;
        }
        switch (Type)
        {
            case TYPE_GRAY:
                var gray = Clamp(components[0]);
                rgb[0] = gray;
                rgb[1] = gray;
                rgb[2] = gray;
                return;
            case TYPE_CMYK:
                var black = Clamp(components[3]);
                rgb[0] = 1f - Math.Min(1f, Clamp(components[0]) + black);
                rgb[1] = 1f - Math.Min(1f, Clamp(components[1]) + black);
                rgb[2] = 1f - Math.Min(1f, Clamp(components[2]) + black);
                return;
            default:
                rgb[0] = Clamp(components[0]);
                rgb[1] = Clamp(components.Length > 1 ? components[1] : components[0]);
                rgb[2] = Clamp(components.Length > 2 ? components[2] : components[0]);
                return;
        }
    }

    // Writes the converted components into output (at least
    // MaximumComponents long) and returns how many were written.
    internal virtual int FromRgb(ReadOnlySpan<float> rgb, Span<float> output)
    {
        if (rgb.Length < 3)
            throw new ArgumentException("RGB input must have three components.", nameof(rgb));
        if (Kind == CS_CIEXYZ)
        {
            IccProfileData.SrgbToXyzD50(rgb, out output[0], out output[1], out output[2]);
            return 3;
        }
        var red = JavaCompat.Clamp(rgb[0], 0f, 1f);
        var green = JavaCompat.Clamp(rgb[1], 0f, 1f);
        var blue = JavaCompat.Clamp(rgb[2], 0f, 1f);
        if (Kind == CS_GRAY)
        {
            // ComponentColorModel.getDataElements for linear gray.
            output[0] = (0.2125f * Linear16(red) + 0.7154f * Linear16(green) +
                         0.0721f * Linear16(blue)) / 65535f;
            return 1;
        }
        if (Type == TYPE_GRAY)
        {
            // Java2D's ByteGray loops: (77 R + 150 G + 29 B + 128) / 256.
            output[0] = (red * 77f + green * 150f + blue * 29f) / 256f;
            return 1;
        }
        if (Type != TYPE_CMYK)
        {
            var count = NumberOfComponents;
            output.Slice(0, count).Clear();
            if (count > 0) output[0] = red;
            if (count > 1) output[1] = green;
            if (count > 2) output[2] = blue;
            return count;
        }
        var black = 1f - Math.Max(red, Math.Max(green, blue));
        if (black >= 1f)
        {
            output[0] = 0f;
            output[1] = 0f;
            output[2] = 0f;
            output[3] = 1f;
            return 4;
        }
        var scale = 1f - black;
        output[0] = (1f - red - black) / scale;
        output[1] = (1f - green - black) / scale;
        output[2] = (1f - blue - black) / scale;
        output[3] = black;
        return 4;
    }

    // The colour's D50-relative XYZ (the ICC PCS), unquantized. Spaces with no
    // profile of their own convert through sRGB; colorimetric makes an ICC
    // profile use its relative colorimetric transform, as Java's toCIEXYZ and
    // fromCIEXYZ do, rather than its perceptual one.
    internal virtual void ToXyz(ReadOnlySpan<float> components, Span<float> xyz, bool colorimetric = false)
    {
        if (components.Length < NumberOfComponents)
            throw new ArgumentException("The component array is too short.", nameof(components));
        if (Kind == CS_CIEXYZ)
        {
            components.Slice(0, 3).CopyTo(xyz);
            return;
        }
        if (Kind == CS_GRAY)
        {
            // LittleCMS's gray-to-PCS: the linear gray times the D50 white.
            var gray = JavaCompat.Clamp(components[0], 0f, 1f);
            xyz[0] = gray * 0.9642f;
            xyz[1] = gray;
            xyz[2] = gray * 0.8249f;
            return;
        }
        Span<float> rgb = stackalloc float[3];
        ConvertToRgb(components, rgb);
        IccProfileData.SrgbToXyzD50(rgb, out xyz[0], out xyz[1], out xyz[2]);
    }

    // Writes the components of a D50-relative XYZ colour into output (at
    // least MaximumComponents long) and returns how many were written.
    internal virtual int FromXyz(ReadOnlySpan<float> xyz, Span<float> output, bool colorimetric = false)
    {
        if (xyz.Length < 3)
            throw new ArgumentException("XYZ input must have three components.", nameof(xyz));
        if (Kind == CS_CIEXYZ)
        {
            xyz.Slice(0, 3).CopyTo(output);
            return 3;
        }
        if (Kind == CS_GRAY)
        {
            // LittleCMS's PCS-to-gray keeps Y.
            output[0] = JavaCompat.Clamp(xyz[1], 0f, 1f);
            return 1;
        }
        Span<float> rgb = stackalloc float[3];
        IccProfileData.XyzD50ToSrgb(xyz[0], xyz[1], xyz[2], rgb);
        return ConvertFromRgb(rgb, output);
    }

    internal void ConvertToXyz(ReadOnlySpan<float> components, Span<float> xyz, bool colorimetric)
    {
        if (!OverridesArrayConversions)
        {
            ToXyz(components, xyz, colorimetric);
            return;
        }
        var result = ToCieXyz(components.ToArray());
        if (result.Length < 3)
            throw new ArgumentException("The color space returned fewer than three XYZ components.");
        result.AsSpan(0, 3).CopyTo(xyz);
    }

    internal int ConvertFromXyz(ReadOnlySpan<float> xyz, Span<float> output, bool colorimetric)
    {
        if (!OverridesArrayConversions) return FromXyz(xyz, output, colorimetric);
        var result = FromCieXyz(xyz.ToArray());
        result.AsSpan().CopyTo(output);
        return result.Length;
    }

    // Java's toCIEXYZ and fromCIEXYZ pass the colour and the XYZ result
    // through LittleCMS's 16-bit samples; this keeps that quantization.
    public virtual float[] ToCieXyz(float[] components)
    {
        ArgumentNullException.ThrowIfNull(components);
        if (components.Length < NumberOfComponents)
            throw new ArgumentException("The component array is too short.", nameof(components));
        Span<float> samples = stackalloc float[NumberOfComponents];
        for (var index = 0; index < samples.Length; index++)
            samples[index] = Sample16(components[index], GetMinValue(index), GetMaxValue(index));
        var xyz = new float[3];
        ToXyz(samples, xyz, colorimetric: true);
        for (var index = 0; index < 3; index++)
            xyz[index] = Result16(xyz[index], 0f, AlmostTwo);
        return xyz;
    }

    public virtual float[] FromCieXyz(float[] xyz)
    {
        ArgumentNullException.ThrowIfNull(xyz);
        if (xyz.Length < 3)
            throw new ArgumentException("XYZ input must have three components.", nameof(xyz));
        Span<float> samples = stackalloc float[3];
        for (var index = 0; index < 3; index++)
            samples[index] = CieXyzSample(xyz[index]);
        Span<float> output = stackalloc float[MaximumComponents];
        var result = new float[FromXyz(samples, output, colorimetric: true)];
        for (var index = 0; index < result.Length; index++)
            result[index] = Result16(output[index], GetMinValue(index), GetMaxValue(index));
        return result;
    }

    public virtual float GetMinValue(int component)
    {
        ValidateComponent(component);
        return 0f;
    }

    public virtual float GetMaxValue(int component)
    {
        ValidateComponent(component);
        return Kind == CS_CIEXYZ ? AlmostTwo : 1f;
    }

    private void ValidateComponent(int component)
    {
        if (component < 0 || component >= NumberOfComponents)
            throw new ArgumentOutOfRangeException(nameof(component));
    }
}

internal sealed class IccColorSpace : ColorSpace
{
    internal IccColorSpace(int kind, IccProfile profile)
        : base(
            kind,
            (profile ?? throw new ArgumentNullException(nameof(profile)))
                .GetColorSpaceType(),
            profile.NumberOfComponents) => Profile = profile;

    public IccColorSpace(IccProfile profile)
        : base(
            profile is not null &&
                DrawingHelpers.IsStandardSrgbProfile(profile)
                ? CS_sRGB
                : 0,
            (profile ?? throw new ArgumentNullException(nameof(profile)))
                .GetColorSpaceType(),
            profile.NumberOfComponents)
    {
        Profile = profile;
    }

    public IccProfile Profile { get; }

    internal override void ToRgb(ReadOnlySpan<float> components, Span<float> rgb)
    {
        if (IsSrgb) base.ToRgb(components, rgb);
        else Profile.ToRgb(components, rgb);
    }

    internal override int FromRgb(ReadOnlySpan<float> rgb, Span<float> output) =>
        IsSrgb ? base.FromRgb(rgb, output) : Profile.FromRgb(rgb, output);

    internal override void ToXyz(ReadOnlySpan<float> components, Span<float> xyz, bool colorimetric = false)
    {
        if (IsSrgb) base.ToXyz(components, xyz);
        else Profile.Data.ToXyzD50(components, out xyz[0], out xyz[1], out xyz[2], colorimetric);
    }

    internal override int FromXyz(ReadOnlySpan<float> xyz, Span<float> output, bool colorimetric = false) =>
        IsSrgb
            ? base.FromXyz(xyz, output)
            : Profile.Data.FromXyzD50(xyz[0], xyz[1], xyz[2], output, colorimetric);

    public override float GetMinValue(int component)
    {
        ValidateComponent(component);
        return 0f;
    }

    public override float GetMaxValue(int component)
    {
        ValidateComponent(component);
        return 1f;
    }

    private void ValidateComponent(int component)
    {
        if (component < 0 || component >= NumberOfComponents)
            throw new ArgumentOutOfRangeException(nameof(component));
    }
}
