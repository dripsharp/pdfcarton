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

internal sealed class LookupTable
{
    private readonly byte[] values;

    public LookupTable(int offset, byte[] values)
    {
        if (offset < 0) throw new ArgumentOutOfRangeException(nameof(offset));
        ArgumentNullException.ThrowIfNull(values);
        if (values.Length == 0)
            throw new ArgumentException("Lookup table cannot be empty.", nameof(values));
        Offset = offset;
        this.values = (byte[])values.Clone();
    }

    private int Offset { get; }

    internal byte Lookup(byte value)
    {
        var index = value - Offset;
        if ((uint)index >= (uint)values.Length)
            throw new ArgumentException(
                $"Image sample {value} is outside the lookup table.");
        return unchecked((byte)values[index]);
    }
}

internal sealed class LookupOp
{
    private readonly LookupTable table;

    public LookupOp(
        LookupTable table,
        RenderingHints? renderingHints)
    {
        this.table = table ??
            throw new ArgumentNullException(nameof(table));
        _ = renderingHints;
    }

    public Bitmap Filter(Bitmap source, Bitmap destination)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(destination);
        if (source.Width != destination.Width ||
            source.Height != destination.Height)
        {
            throw new ArgumentException(
                "Source and destination image dimensions must match.");
        }
        using var input = new PixelAccess(source);
        using var output = new PixelAccess(destination);
        for (var y = 0; y < source.Height; y++)
        {
            for (var x = 0; x < source.Width; x++)
            {
                var color = input.Get(x, y);
                output.Set(
                    x,
                    y,
                    new SKColor(
                        table.Lookup(color.Red),
                        table.Lookup(color.Green),
                        table.Lookup(color.Blue),
                        color.Alpha));
            }
        }
        return destination;
    }
}
