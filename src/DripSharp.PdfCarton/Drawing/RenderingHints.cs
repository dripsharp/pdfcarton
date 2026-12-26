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

public sealed class RenderingHints : Dictionary<object, object>
{
    public static readonly object KEY_INTERPOLATION = new();
    public static readonly object VALUE_INTERPOLATION_NEAREST_NEIGHBOR = new();
    public static readonly object VALUE_INTERPOLATION_BILINEAR = new();
    public static readonly object VALUE_INTERPOLATION_BICUBIC = new();
    public static readonly object KEY_RENDERING = new();
    public static readonly object VALUE_RENDER_DEFAULT = new();
    public static readonly object VALUE_RENDER_QUALITY = new();
    public static readonly object KEY_ANTIALIASING = new();
    public static readonly object VALUE_ANTIALIAS_OFF = new();
    public static readonly object VALUE_ANTIALIAS_ON = new();
    public static readonly object KEY_STROKE_CONTROL = new();
    public static readonly object VALUE_STROKE_DEFAULT = new();
    public static readonly object VALUE_STROKE_NORMALIZE = new();
    public static readonly object VALUE_STROKE_PURE = new();

    public RenderingHints(object? initialValues)
    {
        if (initialValues is IEnumerable<KeyValuePair<object, object>> values)
        {
            foreach (var pair in values)
                this[pair.Key] = pair.Value;
        }
    }

    public object? Put(object key, object value)
    {
        TryGetValue(key, out var previous);
        this[key] = value;
        return previous;
    }
}
