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

internal sealed class ImageMetadata
{
    private readonly int componentCount;
    private readonly int? adobeTransform;
    private XmlElement? standardRoot;
    private XmlElement? jpegRoot;

    internal ImageMetadata(byte[] encoded)
    {
        ArgumentNullException.ThrowIfNull(encoded);
        (componentCount, adobeTransform) = ReadJpegMetadata(encoded);
    }

    internal ImageMetadata(int componentCount)
    {
        if (componentCount <= 0)
            throw new ArgumentOutOfRangeException(nameof(componentCount));
        this.componentCount = componentCount;
    }

    public XmlNode GetAsTree(string formatName)
    {
        ArgumentNullException.ThrowIfNull(formatName);
        if (formatName.Equals("javax_imageio_1.0", StringComparison.Ordinal))
        {
            if (standardRoot is not null) return standardRoot;
            var document = new XmlDocument();
            var root = document.CreateElement("javax_imageio_1.0");
            document.AppendChild(root);
            var chroma = document.CreateElement("Chroma");
            root.AppendChild(chroma);
            var channels = document.CreateElement("NumChannels");
            channels.SetAttribute(
                "value",
                componentCount.ToString(System.Globalization.CultureInfo.InvariantCulture));
            chroma.AppendChild(channels);
            standardRoot = root;
            return standardRoot;
        }
        if (formatName.Equals(
                "javax_imageio_jpeg_image_1.0",
                StringComparison.Ordinal))
        {
            if (jpegRoot is not null) return jpegRoot;
            var document = new XmlDocument();
            var root = document.CreateElement("javax_imageio_jpeg_image_1.0");
            document.AppendChild(root);
            var jpegVariety = document.CreateElement("JPEGvariety");
            root.AppendChild(jpegVariety);
            var app0Jfif = document.CreateElement("app0JFIF");
            app0Jfif.SetAttribute("resUnits", "0");
            app0Jfif.SetAttribute("Xdensity", "1");
            app0Jfif.SetAttribute("Ydensity", "1");
            jpegVariety.AppendChild(app0Jfif);
            var markerSequence = document.CreateElement("markerSequence");
            root.AppendChild(markerSequence);
            var startOfFrame = document.CreateElement("sof");
            startOfFrame.SetAttribute(
                "numFrameComponents",
                componentCount.ToString(System.Globalization.CultureInfo.InvariantCulture));
            markerSequence.AppendChild(startOfFrame);
            if (adobeTransform.HasValue)
            {
                var app14Adobe = document.CreateElement("app14Adobe");
                app14Adobe.SetAttribute(
                    "transform",
                    adobeTransform.Value.ToString(
                        System.Globalization.CultureInfo.InvariantCulture));
                markerSequence.AppendChild(app14Adobe);
            }
            jpegRoot = root;
            return jpegRoot;
        }
        throw new ArgumentException(
            $"Unsupported image metadata format `{formatName}`.",
            nameof(formatName));
    }

    internal int? JpegDensity
    {
        get
        {
            var root = GetAsTree("javax_imageio_jpeg_image_1.0");
            if (root is not XmlElement element) return null;
            var node = element.GetElementsByTagName("app0JFIF")
                .OfType<XmlElement>()
                .FirstOrDefault();
            if (node is null ||
                !string.Equals(node.GetAttribute("resUnits"), "1", StringComparison.Ordinal) ||
                !int.TryParse(
                    node.GetAttribute("Xdensity"),
                    System.Globalization.NumberStyles.Integer,
                    System.Globalization.CultureInfo.InvariantCulture,
                    out var density))
            {
                return null;
            }
            return JavaCompat.Clamp(density, 1, ushort.MaxValue);
        }
    }

    internal int ComponentCount => componentCount;
    internal int? AdobeTransform => adobeTransform;

    private static (int Components, int? AdobeTransform) ReadJpegMetadata(
        byte[] encoded)
    {
        var components = 0;
        int? transform = null;
        for (var offset = 0; offset + 3 < encoded.Length;)
        {
            if (encoded[offset] != 0xff)
            {
                offset++;
                continue;
            }
            while (offset < encoded.Length && encoded[offset] == 0xff) offset++;
            if (offset >= encoded.Length) break;
            var marker = encoded[offset++];
            if (marker is 0xd8 or 0xd9 || marker is >= 0xd0 and <= 0xd7)
                continue;
            if (offset + 1 >= encoded.Length) break;
            var length = encoded[offset] << 8 | encoded[offset + 1];
            if (length < 2 || offset + length > encoded.Length) break;
            var payload = offset + 2;
            if (IsStartOfFrame(marker) && length >= 8)
                components = encoded[payload + 5];
            if (marker == 0xee &&
                length >= 14 &&
                encoded.AsSpan(payload, 5).SequenceEqual("Adobe"u8))
            {
                transform = encoded[payload + 11];
            }
            offset += length;
        }
        return (components, transform);
    }

    private static bool IsStartOfFrame(byte marker) =>
        marker is >= 0xc0 and <= 0xcf &&
        marker is not 0xc4 and not 0xc8 and not 0xcc;
}
