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

namespace DripSharp.PdfCarton.Imaging;

#pragma warning disable CS0618 // SKPath stays mutable while a path is built.

internal static class ImageIO
{
    internal static ImageInputStream CreateImageInputStream(object source) =>
        source switch
        {
            Stream stream => new ImageInputStream(stream),
            JavaFile file => OpenImageInputStream(file.OpenFileInfo()),
            FileInfo file => OpenImageInputStream(file),
            _ => throw new ArgumentException(
                "Image input must be a readable stream or file.",
                nameof(source))
        };

    private static ImageInputStream OpenImageInputStream(FileInfo file)
    {
        ArgumentNullException.ThrowIfNull(file);
        using var stream = file.OpenRead();
        return new ImageInputStream(stream);
    }

    internal static ImageOutputStream CreateImageOutputStream(object destination) =>
        destination switch
        {
            Stream stream => new ImageOutputStream(stream),
            _ => throw new ArgumentException(
                "Image output must be a writable stream.",
                nameof(destination))
        };

    internal static JavaIterator<ImageReader> GetImageReadersByFormatName(
        string formatName)
    {
        ArgumentNullException.ThrowIfNull(formatName);
        var supported =
            formatName.Equals("JPEG", StringComparison.OrdinalIgnoreCase) ||
            formatName.Equals("JPG", StringComparison.OrdinalIgnoreCase) ||
            ImageCodecs.Supports(formatName);
        return JavaCompat.Iterator(
            supported
                ? new[] { new ImageReader(formatName) }
                : Array.Empty<ImageReader>());
    }

    internal static JavaIterator<ImageWriter> GetImageWritersBySuffix(
        string suffix)
    {
        ArgumentNullException.ThrowIfNull(suffix);
        return JavaCompat.Iterator(
            suffix.Equals("JPEG", StringComparison.OrdinalIgnoreCase) ||
            suffix.Equals("JPG", StringComparison.OrdinalIgnoreCase)
                ? new[] { new ImageWriter("JPEG") }
                : Array.Empty<ImageWriter>());
    }
}
