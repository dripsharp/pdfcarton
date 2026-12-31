// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

#nullable enable

using System;
using DripSharp.Runtime;
using SkiaSharp;

namespace DripSharp.PdfCarton.Drawing;

#pragma warning disable CS0618 // SKPath stays mutable while a path is built.

public sealed class Ellipse {
    // Java's FlatteningPathIterator halves each of the four curves at most 10 times. The
    // flatness of a huge ellipse would ask for more than 100 million lines.
    const int MaxFlattenedLines = 4 * 1024;

    readonly double x;
    readonly double y;
    readonly double width;
    readonly double height;

    public Ellipse(double x, double y, double width, double height) {
        this.x = x;
        this.y = y;
        this.width = width;
        this.height = height;
    }

    public double Left => x;
    public double Top => y;
    public double Width => width;
    public double Height => height;
    public double Right => x + width;
    public double Bottom => y + height;
    public double CenterX => x + width / 2;
    public double CenterY => y + height / 2;
    public bool IsEmpty => width <= 0 || height <= 0;

    internal PathIterator GetPathIterator(object? transform, double flatness) {
        if (flatness < 0) {
            throw new ArgumentException("Flatness must be non-negative.");
        }
        var radius = Math.Max(Math.Abs(width), Math.Abs(height)) / 2;
        var steps = 4;
        if (radius > 0 && flatness > 0) {
            var ratio = JavaCompat.Clamp(1 - flatness / radius, -1, 1);
            var angle = 2 * Math.Acos(ratio);
            if (angle > 0) {
                steps =
                    (int)JavaCompat.Clamp(Math.Ceiling(2 * Math.PI / angle), 4, MaxFlattenedLines);
            }
        }

        var path = new Path2D();
        for (var step = 0; step < steps; step++) {
            var angle = step * 2 * Math.PI / steps;
            var pointX = x + width / 2 + width / 2 * Math.Cos(angle);
            var pointY = y + height / 2 + height / 2 * Math.Sin(angle);
            if (step == 0) {
                path.MoveTo((float)pointX, (float)pointY);
            } else {
                path.LineTo((float)pointX, (float)pointY);
            }
        }
        path.ClosePath();
        return new PathIterator(path, transform);
    }

    // ToPath's segments as a managed path (new GeneralPath(ellipse) rounds
    // them to float, an Area keeps them).
    internal Path2D ToJavaPath() {
        var path = new Path2D(Path2D.WIND_NON_ZERO, 6, doublePrecision: true);
        if (width < 0 || height < 0) {
            return path;
        }
        double rx = width / 2,
            ry = height / 2,
            cx = x + rx,
            cy = y + ry,
            right = x + width,
            bottom = y + height;
        double kx = rx * Curves.Control, ky = ry * Curves.Control;
        path.MoveTo(right, cy);
        path.CurveTo(right, cy + ky, cx + kx, bottom, cx, bottom);
        path.CurveTo(cx - kx, bottom, x, cy + ky, x, cy);
        path.CurveTo(x, cy - ky, cx - kx, y, cx, y);
        path.CurveTo(cx + kx, y, right, cy - ky, right, cy);
        path.ClosePath();
        return path;
    }

    // The path Java's Ellipse2D iterates (read back from Java 2D's
    // PathIterator): four cubic quarters from the right end, downward on
    // screen first, with control points 0.5522847498307933 of a radius from
    // each end. A negative size has no path.
    internal SKPath ToPath() {
        var path = new SKPath();
        if (width < 0 || height < 0) {
            return path;
        }
        double rx = width / 2,
            ry = height / 2,
            cx = x + rx,
            cy = y + ry,
            right = x + width,
            bottom = y + height;
        double kx = rx * Curves.Control, ky = ry * Curves.Control;
        path.MoveTo((float)right, (float)cy);
        Curves.CubicTo(path, right, cy + ky, cx + kx, bottom, cx, bottom);
        Curves.CubicTo(path, cx - kx, bottom, x, cy + ky, x, cy);
        Curves.CubicTo(path, x, cy - ky, cx - kx, y, cx, y);
        Curves.CubicTo(path, cx + kx, y, right, cy - ky, right, cy);
        path.Close();
        return path;
    }
}
