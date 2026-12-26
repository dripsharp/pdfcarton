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

internal class SampleModel
{
    internal SampleModel()
    {
    }
}

internal sealed class MultiPixelPackedSampleModel : SampleModel
{
    internal MultiPixelPackedSampleModel(int pixelBitStride) =>
        PixelBitStride = pixelBitStride;

    public int PixelBitStride { get; }
}
