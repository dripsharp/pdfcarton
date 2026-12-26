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

// What Java's Path2D, Area and AffineTransform do, for paths of any shape.
internal static class PathHelpers
{
    internal static SKMatrix Translation(double x, double y) =>
        SKMatrix.CreateTranslation((float)x, (float)y);

    internal static bool IsDefaultMatrix(SKMatrix matrix) =>
        matrix.ScaleX == 0 &&
        matrix.SkewX == 0 &&
        matrix.TransX == 0 &&
        matrix.SkewY == 0 &&
        matrix.ScaleY == 0 &&
        matrix.TransY == 0 &&
        matrix.Persp0 == 0 &&
        matrix.Persp1 == 0 &&
        matrix.Persp2 == 0;

    // Path2D.getCurrentPoint: null for an empty path, else the last point,
    // or after a close the start of the closed subpath.
    internal static Point2D? CurrentPoint(Path2D path) =>
        path.TryGetCurrentPoint(out var x, out var y) ? new Point2D(x, y) : null;

    internal static PathIterator PathIterator(Path2D path, object? transform) =>
        new(path, transform);

    // Shape.getPathIterator: paths and areas are iterated in place.
    internal static PathIterator ShapePathIterator(object shape, object? transform) =>
        new(ToJavaPath(shape), transform);

    internal static void Close(Path2D path) => path.ClosePath();

    // Path2D.reset.
    internal static void ResetPath(Path2D path) => path.Reset();

    // Path2D.clone: a path of the same precision.
    internal static Path2D ClonePath(Path2D path) =>
        new(path, path.IsDoublePrecision);

    internal static void SetWindingRule(Path2D path, int windingRule) =>
        path.SetWindingRule(windingRule);

    internal static void TransformPath(Path2D path, SKMatrix transform)
    {
        ArgumentNullException.ThrowIfNull(path);
        path.Transform(transform);
    }

    // AffineTransform.createTransformedShape: a path that reads the shape's
    // segments through the transform (Path2D), so a glyph outline drawn
    // once per glyph shown is never copied.
    internal static Path2D CreateTransformedShape(SKMatrix transform, object shape)
    {
        ArgumentNullException.ThrowIfNull(shape);
        return new Path2D(ToJavaPath(shape), transform);
    }

    // The shape as a managed path to read: a path as it is, any other shape
    // copied.
    internal static Path2D ToJavaPath(object shape)
    {
        ArgumentNullException.ThrowIfNull(shape);
        if (shape is Path2D path) return path;
        if (shape is Ellipse ellipse) return ellipse.ToJavaPath();
        var result = new Path2D(Path2D.WIND_NON_ZERO, 5, doublePrecision: true);
        if (shape is SKRect or SKRectI)
        {
            var rectangle = shape is SKRectI i ? new SKRect(i.Left, i.Top, i.Right, i.Bottom) : (SKRect)shape;
            // The rectangle's corners as SKPath.AddRect adds them.
            result.MoveTo(rectangle.Left, rectangle.Top);
            result.LineTo(rectangle.Right, rectangle.Top);
            result.LineTo(rectangle.Right, rectangle.Bottom);
            result.LineTo(rectangle.Left, rectangle.Bottom);
            result.ClosePath();
            return result;
        }
        if (shape is SKPath skiaPath)
        {
            result.ReadFrom(skiaPath);
            return result;
        }
        throw new ArgumentException("Unsupported Java shape.", nameof(shape));
    }

    // new GeneralPath().
    internal static Path2D CreatePath() => new();

    internal static Path2D CreatePath(int windingRule, int initialCapacity) =>
        new(windingRule, initialCapacity, doublePrecision: false);

    // new GeneralPath(shape): a float copy.
    internal static Path2D CreatePath(object shape) =>
        new(ToJavaPath(shape), doublePrecision: false);

    // new Path2D.Double(shape).
    internal static Path2D CreateDoublePath(object shape) =>
        new(ToJavaPath(shape), doublePrecision: true);

    // new Area(shape).
    internal static Area CreateArea(object shape) => new(ToJavaPath(shape));

    internal static void AddPath(Path2D path, PathIterator addition) =>
        path.Append(addition, connect: false);

    internal static void AppendPath(Path2D path, object shape, bool connect) =>
        path.Append(ShapePathIterator(shape, null), connect);

    internal static void AppendPath(Path2D path, PathIterator addition, bool connect) =>
        path.Append(addition, connect);

    internal static void MoveTo(Path2D path, double x, double y) => path.MoveTo(x, y);

    internal static void LineTo(Path2D path, double x, double y) => path.LineTo(x, y);

    internal static void QuadTo(Path2D path, double x1, double y1, double x2, double y2) =>
        path.QuadTo(x1, y1, x2, y2);

    internal static void CurveTo(
        Path2D path,
        double x1,
        double y1,
        double x2,
        double y2,
        double x3,
        double y3) =>
        path.CurveTo(x1, y1, x2, y2, x3, y3);
}
