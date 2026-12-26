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

public interface IStroke
{
    object CreateStrokedShape(object shape);
}

internal sealed class StrokeAdapter : IStroke
{
    private readonly Func<object, object> createStrokedShape;

    internal StrokeAdapter(Func<object, object> createStrokedShape) =>
        this.createStrokedShape = createStrokedShape ??
            throw new ArgumentNullException(nameof(createStrokedShape));

    public object CreateStrokedShape(object shape) => createStrokedShape(shape);
}

public sealed class BasicStroke : IStroke
{
    public const int CAP_BUTT = 0;
    public const int CAP_ROUND = 1;
    public const int CAP_SQUARE = 2;
    public const int JOIN_MITER = 0;
    public const int JOIN_ROUND = 1;
    public const int JOIN_BEVEL = 2;

    public BasicStroke(float width)
        : this(width, CAP_SQUARE, JOIN_MITER, 10f, null, 0f)
    {
    }

    public BasicStroke(
        float width,
        int endCap,
        int lineJoin,
        float miterLimit,
        float[]? dashArray,
        float dashPhase)
    {
        if (width < 0) throw new ArgumentException("Line width cannot be negative.");
        if (endCap is < CAP_BUTT or > CAP_SQUARE)
            throw new ArgumentException("Invalid line cap.");
        if (lineJoin is < JOIN_MITER or > JOIN_BEVEL)
            throw new ArgumentException("Invalid line join.");
        if (lineJoin == JOIN_MITER && miterLimit < 1)
            throw new ArgumentException("Miter limit must be at least one.");
        if (dashPhase < 0)
            throw new ArgumentException("Dash phase cannot be negative.");
        if (dashArray is { Length: 0 })
            throw new ArgumentException("Dash array cannot be empty.");
        if (dashArray is not null &&
            (dashArray.Any(value => value < 0) || dashArray.All(value => value == 0)))
        {
            throw new ArgumentException(
                "Dash elements must be non-negative and at least one must be positive.");
        }

        Width = width;
        EndCap = endCap;
        LineJoin = lineJoin;
        MiterLimit = miterLimit;
        DashArray = dashArray is null ? null : (float[])dashArray.Clone();
        DashPhase = dashPhase;
    }

    public float Width { get; }
    public int EndCap { get; }
    public int LineJoin { get; }
    public float MiterLimit { get; }
    public float[]? DashArray { get; }
    public float DashPhase { get; }
    public object CreateStrokedShape(object shape)
    {
        using var path = DrawingHelpers.BorrowPath(shape);
        using var paint = CreateSkiaPaint();
        using var outline = paint.GetFillPath(path.Path);
        var result = new Path2D(Path2D.WIND_NON_ZERO, outline?.VerbCount ?? 0, doublePrecision: false);
        if (outline is not null) result.ReadFrom(outline);
        return result;
    }

    internal SKPaint CreateSkiaPaint()
    {
        var paint = new SKPaint
        {
            IsStroke = true,
            StrokeWidth = Width,
            StrokeCap = EndCap switch
            {
                CAP_BUTT => SKStrokeCap.Butt,
                CAP_ROUND => SKStrokeCap.Round,
                _ => SKStrokeCap.Square
            },
            StrokeJoin = LineJoin switch
            {
                JOIN_ROUND => SKStrokeJoin.Round,
                JOIN_BEVEL => SKStrokeJoin.Bevel,
                _ => SKStrokeJoin.Miter
            },
            StrokeMiter = MiterLimit
        };
        if (DashArray is { Length: > 0 })
        {
            var intervals = DashArray.Length % 2 == 0
                ? (float[])DashArray.Clone()
                : DashArray.Concat(DashArray).ToArray();
            using var pathEffect =
                SKPathEffect.CreateDash(intervals, DashPhase);
            paint.PathEffect = pathEffect;
        }
        return paint;
    }
}
