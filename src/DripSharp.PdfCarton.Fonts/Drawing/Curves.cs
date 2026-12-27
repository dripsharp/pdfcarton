// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

#nullable enable

using System;
using SkiaSharp;

namespace DripSharp.PdfCarton.Drawing;

#pragma warning disable CS0618 // SKPath stays mutable while a path is built.

// Paths of Java 2D's curved shapes, as their PathIterators report them.
static class Curves {
    // The distance of a quarter ellipse's control points from its ends, in radii.
    internal const double Control = 0.5522847498307933;

    internal static void CubicTo(
        SKPath path,
        double x1,
        double y1,
        double x2,
        double y2,
        double x3,
        double y3
    ) => path.CubicTo((float)x1, (float)y1, (float)x2, (float)y2, (float)x3, (float)y3);

    // RoundRectangle2D: arcs of min(width, |arcWidth|) by min(height,
    // |arcHeight|), from the top of the left side, downward first; a negative
    // size has no path.
    internal static SKPath RoundRectangle(
        double x,
        double y,
        double width,
        double height,
        double arcWidth,
        double arcHeight
    ) {
        var path = new SKPath();
        if (width < 0 || height < 0) {
            return path;
        }
        var rx = Math.Min(width, Math.Abs(arcWidth)) / 2;
        var ry = Math.Min(height, Math.Abs(arcHeight)) / 2;
        double right = x + width, bottom = y + height, kx = rx * Control, ky = ry * Control;
        path.MoveTo((float)x, (float)(y + ry));
        path.LineTo((float)x, (float)(bottom - ry));
        CubicTo(path, x, bottom - ry + ky, x + rx - kx, bottom, x + rx, bottom);
        path.LineTo((float)(right - rx), (float)bottom);
        CubicTo(path, right - rx + kx, bottom, right, bottom - ry + ky, right, bottom - ry);
        path.LineTo((float)right, (float)(y + ry));
        CubicTo(path, right, y + ry - ky, right - rx + kx, y, right - rx, y);
        path.LineTo((float)(x + rx), (float)y);
        CubicTo(path, x + rx - kx, y, x, y + ry - ky, x, y + ry);
        path.Close();
        return path;
    }
}
