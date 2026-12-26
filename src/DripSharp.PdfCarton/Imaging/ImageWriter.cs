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
using DripSharp.PdfCarton.Drawing;

namespace DripSharp.PdfCarton.Imaging;

#pragma warning disable CS0618 // SKPath stays mutable while a path is built.

internal sealed class ImageWriteParam
{
    public const int MODE_EXPLICIT = 2;

    internal int CompressionMode { get; private set; }
    internal float CompressionQuality { get; private set; } = 0.75f;

    public void SetCompressionMode(int mode)
    {
        if (mode != MODE_EXPLICIT)
            throw new ArgumentException(
                "Only explicit JPEG compression is supported.",
                nameof(mode));
        CompressionMode = mode;
    }

    public void SetCompressionQuality(float quality)
    {
        if (quality is < 0 or > 1 || float.IsNaN(quality))
            throw new ArgumentException(
                "Compression quality must be between zero and one.",
                nameof(quality));
        if (CompressionMode != MODE_EXPLICIT)
            throw new InvalidOperationException(
                "Compression mode must be explicit before setting quality.");
        CompressionQuality = quality;
    }
}

internal sealed class ImageTypeSpecifier
{
    public ImageTypeSpecifier(Bitmap renderedImage)
    {
        Image = renderedImage ??
            throw new ArgumentNullException(nameof(renderedImage));
    }

    internal Bitmap Image { get; }
}

internal sealed class IioImage
{
    public IioImage(
        Bitmap renderedImage,
        object? thumbnails,
        ImageMetadata? metadata)
    {
        RenderedImage = renderedImage ??
            throw new ArgumentNullException(nameof(renderedImage));
        _ = thumbnails;
        _ = metadata;
    }

    internal Bitmap RenderedImage { get; }
}

internal sealed class ImageWriter : IDisposable
{
    private readonly string formatName;
    private ImageOutputStream? output;

    internal ImageWriter(string formatName) => this.formatName = formatName;

    public ImageWriteParam GetDefaultWriteParam() => new();

    public void SetOutput(object destination)
    {
        output = destination as ImageOutputStream ??
            throw new ArgumentException(
                "ImageWriter output must be an ImageOutputStream.",
                nameof(destination));
    }

    public ImageMetadata GetDefaultImageMetadata(
        ImageTypeSpecifier imageType,
        ImageWriteParam parameters)
    {
        ArgumentNullException.ThrowIfNull(imageType);
        ArgumentNullException.ThrowIfNull(parameters);
        return new ImageMetadata(
            DrawingHelpers.GetColorModel(imageType.Image).NumberOfColorComponents);
    }

    public void Write(
        ImageMetadata metadata,
        IioImage image,
        ImageWriteParam parameters)
    {
        ArgumentNullException.ThrowIfNull(metadata);
        ArgumentNullException.ThrowIfNull(image);
        ArgumentNullException.ThrowIfNull(parameters);
        if (!formatName.Equals("JPEG", StringComparison.OrdinalIgnoreCase))
            throw new IOException($"Unsupported image output format `{formatName}`.");
        var destination = output ??
            throw new InvalidOperationException("No image output has been assigned.");
        var quality = (int)Math.Round(
            parameters.CompressionQuality * 100,
            MidpointRounding.AwayFromZero);
        BitmapView.Publish(image.RenderedImage);
        byte[] bytes;
        try
        {
            bytes = image.RenderedImage.Encode(SKEncodedImageFormat.Jpeg, quality);
        }
        catch (InvalidOperationException error)
        {
            throw new IOException("Skia failed to encode the JPEG image.", error);
        }
        if (metadata.JpegDensity is { } density)
            SetJfifDensity(bytes, density);
        destination.Destination.Write(bytes, 0, bytes.Length);
    }

    public void Dispose()
    {
        output = null;
    }

    private static void SetJfifDensity(byte[] encoded, int density)
    {
        for (var offset = 0; offset + 15 < encoded.Length; offset++)
        {
            if (encoded[offset] != 0xff || encoded[offset + 1] != 0xe0)
                continue;
            var payload = offset + 4;
            if (!encoded.AsSpan(payload, 5).SequenceEqual("JFIF\0"u8))
                continue;
            encoded[payload + 7] = 1;
            encoded[payload + 8] = (byte)(density >> 8);
            encoded[payload + 9] = (byte)density;
            encoded[payload + 10] = (byte)(density >> 8);
            encoded[payload + 11] = (byte)density;
            return;
        }
    }
}
