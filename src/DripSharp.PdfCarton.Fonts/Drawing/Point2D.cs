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

public class Point2D
{
    public Point2D(double x, double y)
    {
        X = x;
        Y = y;
    }

    public virtual double X { get; protected set; }
    public virtual double Y { get; protected set; }

    public virtual void SetLocation(Point2D point)
    {
        ArgumentNullException.ThrowIfNull(point);
        X = point.X;
        Y = point.Y;
    }

    public virtual void SetLocation(double x, double y)
    {
        X = x;
        Y = y;
    }

    public double Distance(Point2D point)
    {
        ArgumentNullException.ThrowIfNull(point);
        var dx = X - point.X;
        var dy = Y - point.Y;
        return Math.Sqrt(dx * dx + dy * dy);
    }
}

internal class PixelPoint : Point2D, IEquatable<PixelPoint>
{
    public PixelPoint(int x, int y)
        : base(x, y)
    {
        IntX = x;
        IntY = y;
    }

    public int IntX { get; set; }
    public int IntY { get; set; }
    public override double X
    {
        get => IntX;
        protected set => IntX = RoundCoordinate(value);
    }
    public override double Y
    {
        get => IntY;
        protected set => IntY = RoundCoordinate(value);
    }

    public override void SetLocation(Point2D point)
    {
        ArgumentNullException.ThrowIfNull(point);
        SetLocation(point.X, point.Y);
    }

    public override void SetLocation(double x, double y)
    {
        IntX = RoundCoordinate(x);
        IntY = RoundCoordinate(y);
    }

    public bool Equals(PixelPoint? other) =>
        other is not null && IntX == other.IntX && IntY == other.IntY;

    public override bool Equals(object? other) =>
        other is PixelPoint point && Equals(point);

    public override int GetHashCode() => unchecked(IntX * 397 ^ IntY);

    private static int RoundCoordinate(double value) =>
        checked((int)Math.Floor(value + 0.5d));
}
