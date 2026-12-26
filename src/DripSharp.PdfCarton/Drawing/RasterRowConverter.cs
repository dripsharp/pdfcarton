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

// Converts rows of raster samples (as Raster.ReadRowSamples returns them)
// to the colors RenderRaster stores, through tables built by
// ColorModel.CreateRowConverter.
internal sealed class RasterRowConverter
{
    internal const int Indexed = 0;
    internal const int GrayBands = 1;
    internal const int RgbBands = 2;

    private readonly int mode;
    private readonly SKColor[] table;
    private readonly int bands;
    private readonly bool hasAlpha;
    private readonly ColorModel? colorModel;
    private readonly Func<int, object>? element;

    // Band tables: entry s holds each channel rendered from sample s in that
    // channel's band (gray from band 0); alpha comes from the last band.
    internal RasterRowConverter(int mode, SKColor[] table, int bands, bool hasAlpha)
    {
        this.mode = mode;
        this.table = table;
        this.bands = bands;
        this.hasAlpha = hasAlpha;
    }

    internal RasterRowConverter(ColorModel colorModel, SKColor[] table, Func<int, object> element)
    {
        mode = Indexed;
        this.table = table;
        bands = 1;
        this.colorModel = colorModel;
        this.element = element;
    }

    internal void Convert(int[] samples, Span<SKColor> row)
    {
        switch (mode)
        {
            case Indexed:
                for (var x = 0; x < row.Length; x++)
                {
                    var sample = samples[x];
                    row[x] = (uint)sample < (uint)table.Length
                        ? table[sample]
                        : colorModel!.RenderedColor(element!(sample));
                }
                return;
            case GrayBands:
                for (int x = 0, offset = 0; x < row.Length; x++, offset += bands)
                {
                    var gray = table[samples[offset]].Red;
                    row[x] = new SKColor(
                        gray,
                        gray,
                        gray,
                        hasAlpha ? table[samples[offset + 1]].Alpha : byte.MaxValue);
                }
                return;
            default:
                for (int x = 0, offset = 0; x < row.Length; x++, offset += bands)
                {
                    row[x] = new SKColor(
                        table[samples[offset]].Red,
                        table[samples[offset + 1]].Green,
                        table[samples[offset + 2]].Blue,
                        hasAlpha ? table[samples[offset + 3]].Alpha : byte.MaxValue);
                }
                return;
        }
    }
}
