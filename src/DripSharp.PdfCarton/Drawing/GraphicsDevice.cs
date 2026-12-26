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

internal sealed class DisplayMode
{
    internal DisplayMode(int bitDepth)
    {
        BitDepth = bitDepth;
    }

    private int BitDepth { get; }
    public int GetBitDepth() => BitDepth;
}

internal sealed class GraphicsDevice
{
    public const int TYPE_RASTER_SCREEN = 0;
    public const int TYPE_PRINTER = 1;

    private readonly DisplayMode displayMode;

    internal GraphicsDevice(int bitDepth)
    {
        displayMode = new DisplayMode(bitDepth);
    }

    public DisplayMode GetDisplayMode() => displayMode;
    public new int GetType() => TYPE_RASTER_SCREEN;
}

internal sealed class GraphicsConfiguration
{
    private readonly GraphicsDevice device;

    internal GraphicsConfiguration(int bitDepth)
    {
        device = new GraphicsDevice(bitDepth);
    }

    public GraphicsDevice GetDevice() => device;
}

internal sealed class GraphicsFont
{
    public GraphicsFont(float size = 12f) => Size = size;
    public float Size { get; }
}
