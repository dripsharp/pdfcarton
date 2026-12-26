// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

#nullable enable

using System;
using System.Runtime.InteropServices;
using System.Threading;
using SkiaSharp;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Drawing;

#pragma warning disable CS0618 // SKPath stays mutable while a path is built.

// java.awt.geom.Area: a path with double precision whose intersections Skia
// computes (AreaIntersection) on Skia copies made for the operation.
// new Area(shape) copies the shape's segments, as Java does.
public sealed class Area : Path2D
{
    public Area()
        : base(WIND_NON_ZERO, 20, doublePrecision: true)
    {
    }

    internal Area(Path2D shape)
        : base(shape, doublePrecision: true, share: true)
    {
    }

    // The result replaces this area's segments. Skia intersects small paths
    // and makes its even-odd result the nonzero one an Area has, with its
    // holes reversed; larger ones are clipped (AreaIntersection).
    public void Intersect(Area other)
    {
        ArgumentNullException.ThrowIfNull(other);
        using var first = ToSKPath();
        using var second = ReferenceEquals(other, this) ? null : other.ToSKPath();
        using var result = new SKPath();
        if (!AreaIntersection.Intersect(first, second ?? first, result))
            throw new InvalidOperationException("Unable to intersect paths.");
        ReadFrom(result);
    }

    public override bool Equals(object? value)
    {
        if (ReferenceEquals(this, value)) return true;
        if (value is not Area other) return false;
        using var first = ToSKPath();
        using var second = other.ToSKPath();
        using var difference = new SKPath();
        return first.Op(second, SKPathOp.Xor, difference) && difference.IsEmpty;
    }

    public override int GetHashCode() => Bounds.GetHashCode();
}
