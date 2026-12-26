// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

#nullable enable

using System;
using System.Collections.Generic;
using SkiaSharp;

namespace DripSharp.PdfCarton.Drawing;

#pragma warning disable CS0618 // SKPath stays mutable while a path is built.

// The pixels Java 2D covers when it fills a shape without antialiasing. The
// rules were inferred from black-box Java 2D probes (OpenJDK 25 filling
// shapes on BufferedImages while edges, transforms, strokes, colours and
// composites varied) and checked against Java on random polygons:
// - A rectangle (Rectangle2D) under a transform that keeps it axis-aligned
//   covers device pixels [floor(lo + b), floor(hi + b)) on each axis, where
//   b = 1/4 when an opaque colour is drawn with an opaque SRC_OVER composite
//   and 0 otherwise.
// - Other shapes, drawn with that opaque colour and composite while the
//   current BasicStroke is at most one device pixel wide, cover the pixels
//   whose top-left corner lies inside, after device coordinates are truncated
//   to 1/1024 pixel.
// - Otherwise each device point v moves to floor(v + 1/4) + 1/4 and the shape
//   covers the pixels whose centre lies inside.
// - Curves are first cut into lines by Java's own flattening, which differs
//   between the two sampling rules (FlattenCorner, FlattenCentre).
// A sample on a left or top edge is inside and one on a right or bottom edge
// is not. Skia's aliased rasterizer takes pixel centres in (lo, hi] instead
// and snaps sloped edges to 1/64 pixel, so only shapes made of horizontal and
// vertical lines go to it directly; the scanline spans of any other shape are
// computed here and Skia fills them as integer rectangles. Samples exactly on,
// or within about 1/300 pixel of, a sloped edge can still differ from Java,
// whose edge arithmetic is not exact.
static class AliasedFill {
    // Whether a BasicStroke of this width is at most one device pixel wide
    // under the transform's largest scale (its largest singular value). The
    // allowance covers the float rounding of the transform's entries.
    internal static bool IsThin(float width, SKMatrix transform) {
        double a = transform.ScaleX, b = transform.SkewX, c = transform.SkewY, d = transform.ScaleY;
        var sum = a * a + b * b + c * c + d * d;
        var determinant = a * d - b * c;
        var largest = (sum + Math.Sqrt(Math.Max(0, sum * sum - 4 * determinant * determinant))) / 2;
        return (double)width * width * largest <= 1 + 1e-7;
    }

    // Whether the transform maps axis-aligned rectangles to axis-aligned
    // rectangles: it scales and translates, possibly swapping the axes.
    internal static bool IsAxisAligned(SKMatrix transform) => transform.Persp0 == 0
        && transform.Persp1 == 0
        && ((transform.SkewX == 0 && transform.SkewY == 0)
            || (transform.ScaleX == 0 && transform.ScaleY == 0)
        );

    // Java 2D clips (Graphics2D.setClip, clip and clipRect) are never
    // antialiased. Black-box probes of Java 25 (setClip or clip on
    // BufferedImages, then a whole-image fill, while shapes, transforms and
    // rendering hints varied) show two rules:
    // - A Rectangle2D that the transform keeps axis-aligned keeps the device
    //   pixels whose centre lies in [lo, hi) on each axis; one with no area
    //   keeps none. Intersected with another such rectangle it stays one.
    // - Any other shape keeps exactly the pixels its aliased translucent fill
    //   covers (the centre rule above, with points moved to floor(v + 1/4) +
    //   1/4), which matched Java on 700 random polygons and curves under
    //   random transforms, antialiasing on or off.
    // Graphics2D.clip's intersections are described at
    // Graphics2D.IntersectClip.

    // The device rectangle of a Rectangle2D (SKRect) or Rectangle (SKRectI)
    // that the transform keeps axis-aligned, or an empty one when it has no
    // area. False for any other shape or transform.
    internal static bool TryDeviceRectangle(
        object shape,
        SKMatrix transform,
        out double left,
        out double top,
        out double right,
        out double bottom
    ) {
        left = top = right = bottom = 0;
        if (shape is not (SKRect or SKRectI)) {
            return false;
        }
        var rectangle = shape is SKRect r ? r : (SKRect)(SKRectI)shape;
        if (!(rectangle.Width > 0 && rectangle.Height > 0)) {
            return true;
        }
        if (!IsAxisAligned(transform)) {
            return false;
        }
        var (x0, y0) = Map(transform, rectangle.Left, rectangle.Top);
        var (x1, y1) = Map(transform, rectangle.Right, rectangle.Bottom);
        left = Math.Min(x0, x1);
        top = Math.Min(y0, y1);
        right = Math.Max(x0, x1);
        bottom = Math.Max(y0, y1);
        return true;
    }

    // The pixels a rectangular clip keeps (see TryDeviceRectangle), within bounds.
    internal static SKPath ClipRectangle(
        double left,
        double top,
        double right,
        double bottom,
        SKRect bounds
    ) {
        var result = new SKPath();
        var x0 = Math.Max(bounds.Left, Math.Ceiling(left - 0.5));
        var y0 = Math.Max(bounds.Top, Math.Ceiling(top - 0.5));
        var x1 = Math.Min(bounds.Right, Math.Ceiling(right - 0.5));
        var y1 = Math.Min(bounds.Bottom, Math.Ceiling(bottom - 0.5));
        if (x0 < x1 && y0 < y1) {
            result.AddRect(new SKRect((float)x0, (float)y0, (float)x1, (float)y1));
        }
        return result;
    }

    // The pixels a clip to any other shape keeps, within bounds, as a path
    // whose aliased Skia coverage is exactly those pixels.
    internal static SKPath ClipRegion(object shape, SKMatrix transform, SKRect bounds) {
        using var devicePath = DevicePath(
            shape,
            transform,
            copiesOpaqueColor: false,
            thinStroke: false,
            bounds,
            out var rectilinear
        );
        // Rectilinear points lie at a quarter past a pixel boundary, never on
        // a pixel centre, so Skia's own sampling agrees with Java's.
        return rectilinear ? new SKPath(devicePath) : Spans(devicePath, bounds);
    }

    // The shape in device space, placed for Draw. Rectilinear device paths
    // (horizontal and vertical lines only) are drawn directly. Any other
    // shape comes back as lines, its curves flattened as Java 2D flattens
    // them (FlattenCurve); parts of a curve wholly outside cull, the device
    // clip, become chords, which cross the visible rows the same way.
    internal static SKPath DevicePath(
        object shape,
        SKMatrix transform,
        bool copiesOpaqueColor,
        bool thinStroke,
        SKRect cull,
        out bool rectilinear
    ) {
        rectilinear = true;
        if (IsAxisAligned(transform) && shape is SKRect or SKRectI) {
            var rectangle = shape is SKRect r ? r : (SKRect)(SKRectI)shape;
            var result = new SKPath();
            if (!(rectangle.Width > 0 && rectangle.Height > 0)) {
                return result;
            }
            var bias = copiesOpaqueColor ? 0.25 : 0;
            var (x0, y0) = Map(transform, rectangle.Left, rectangle.Top);
            var (x1, y1) = Map(transform, rectangle.Right, rectangle.Bottom);
            result.AddRect(
                new SKRect(
                    (float)Math.Floor(Math.Min(x0, x1) + bias),
                    (float)Math.Floor(Math.Min(y0, y1) + bias),
                    (float)Math.Floor(Math.Max(x0, x1) + bias),
                    (float)Math.Floor(Math.Max(y0, y1) + bias)
                )
            );
            return result;
        }

        // Points snap to Java's grid first: to 1/1024 pixel at corners, or
        // else to the pixel at a quarter offset, where a curve's control
        // points move with its ends (a quadratic's by their mean). Only then
        // is rectilinearity decided.
        var corner = copiesOpaqueColor && thinStroke;
        var straight = true;
        using var lease = DrawingHelpers.BorrowPath(shape);
        var verbs = new List<(SKPathVerb Verb, int First)>();
        var snapped = new List<(double X, double Y)>();
        using (var iterator = lease.Path.CreateRawIterator()) {
            var points = new SKPoint[4];
            SKPathVerb verb;
            var start = 0;
            // How far snapping moved the current point and the subpath's start.
            (double X, double Y) moved = default, startMoved = default;
            while ((verb = iterator.Next(points)) != SKPathVerb.Done) {
                switch (verb) {
                    case SKPathVerb.Move:
                        CheckImplicitClose(start);
                        start = snapped.Count;
                        verbs.Add((verb, snapped.Count));
                        moved = startMoved = AddEnd(points[0]);
                        break;
                    case SKPathVerb.Line:
                        var previous = snapped.Count > 0 ? snapped[snapped.Count - 1] : default;
                        verbs.Add((verb, snapped.Count));
                        moved = AddEnd(points[1]);
                        CheckLine(previous, snapped[snapped.Count - 1]);
                        break;
                    case SKPathVerb.Quad:
                        AddCurve([points[1]], points[2]);
                        break;
                    case SKPathVerb.Conic:
                        // Java has no conics; a Skia-made arc is followed as quadratics.
                        var quads = SKPath.ConvertConicToQuads(
                            points[0],
                            points[1],
                            points[2],
                            iterator.ConicWeight(),
                            2
                        );
                        for (var index = 1; index + 1 < quads.Length; index += 2) {
                            AddCurve([quads[index]], quads[index + 1]);
                        }
                        break;
                    case SKPathVerb.Cubic:
                        AddCurve([points[1], points[2]], points[3]);
                        break;
                    case SKPathVerb.Close:
                        if (snapped.Count > start) {
                            CheckLine(snapped[snapped.Count - 1], snapped[start]);
                        }
                        verbs.Add((verb, snapped.Count));
                        moved = startMoved;
                        break;
                }
            }
            CheckImplicitClose(start);

            (double X, double Y) AddEnd(SKPoint point) {
                var (x, y) = Map(transform, point.X, point.Y);
                var (snappedX, snappedY) = Snap(x, y);
                snapped.Add((snappedX, snappedY));
                return (snappedX - x, snappedY - y);
            }

            void AddCurve(SKPoint[] controls, SKPoint end) {
                straight = false;
                verbs.Add((controls.Length == 1 ? SKPathVerb.Quad : SKPathVerb.Cubic, snapped.Count));
                var (endX, endY) = Map(transform, end.X, end.Y);
                var endSnapped = Snap(endX, endY);
                (double X, double Y) endMoved = (endSnapped.X - endX, endSnapped.Y - endY);
                for (var index = 0; index < controls.Length; index++) {
                    var (x, y) = Map(transform, controls[index].X, controls[index].Y);
                    var shift = controls.Length == 1
                        ? ((moved.X + endMoved.X) / 2, (moved.Y + endMoved.Y) / 2)
                        : index == 0
                            ? moved
                            : endMoved;
                    snapped.Add(corner ? Snap(x, y) : (x + shift.Item1, y + shift.Item2));
                }
                snapped.Add(endSnapped);
                moved = endMoved;
            }
        }

        (double X, double Y) Snap(double x, double y) => corner
            ? (Math.Floor(x * 1024) / 1024, Math.Floor(y * 1024) / 1024)
            : (Math.Floor(x + 0.25) + 0.25, Math.Floor(y + 0.25) + 0.25);

        void CheckLine((double X, double Y) from, (double X, double Y) to) {
            if (from.X != to.X && from.Y != to.Y) {
                straight = false;
            }
        }

        // A fill closes an open subpath with a line back to its start.
        void CheckImplicitClose(int subpathStart) {
            if (snapped.Count > subpathStart) {
                CheckLine(snapped[subpathStart], snapped[snapped.Count - 1]);
            }
        }

        // The result samples pixel centres. Skia covers pixel i when its
        // centre lies in (lo, hi], so for it a corner coordinate t = j / 1024
        // becomes the multiple of 1/64 s = (ceil(64 t) + 31) / 64, which holds
        // that exactly when t <= i < t' for the other edge (and rounds to
        // itself at 1/64). The span computation takes s = t + 1/2.
        var direct = rectilinear = straight;
        var offset = corner ? 0.5 : 0;
        var device = new SKPath { FillType = lease.Path.FillType };
        var flattened = new List<(double X, double Y)>();
        (double X, double Y) current = default, subpathStart = default;
        foreach (var (verb, first) in verbs) {
            switch (verb) {
                case SKPathVerb.Move:
                    device.MoveTo(Point(snapped[first]));
                    current = subpathStart = snapped[first];
                    break;
                case SKPathVerb.Line:
                    device.LineTo(Point(snapped[first]));
                    current = snapped[first];
                    break;
                case SKPathVerb.Quad or SKPathVerb.Cubic:
                    var curve = new (double X, double Y)[verb == SKPathVerb.Quad ? 3 : 4];
                    curve[0] = current;
                    for (var index = 1; index < curve.Length; index++) {
                        curve[index] = snapped[first + index - 1];
                    }
                    flattened.Clear();
                    FlattenCurve(curve, corner, cull, flattened);
                    foreach (var point in flattened) {
                        device.LineTo(Point(point));
                    }
                    current = curve[curve.Length - 1];
                    break;
                case SKPathVerb.Close:
                    device.Close();
                    current = subpathStart;
                    break;
            }
        }
        return device;

        SKPoint Point((double X, double Y) point) => corner && direct
            ? new SKPoint(
                (float)((Math.Ceiling(point.X * 64) + 31) / 64),
                (float)((Math.Ceiling(point.Y * 64) + 31) / 64)
            )
            : new SKPoint((float)(point.X + offset), (float)(point.Y + offset));
    }

    // Draws a DevicePath on a canvas whose matrix maps device coordinates.
    internal static void Draw(SKCanvas canvas, SKPath devicePath, SKPaint paint, bool rectilinear) {
        if (rectilinear) {
            canvas.DrawPath(devicePath, paint);
            return;
        }
        using var spans = Spans(devicePath, canvas.LocalClipBounds);
        canvas.DrawPath(spans, paint);
    }

    // The path Draw draws for any canvas whose clip lies within clip:
    // devicePath itself when rectilinear, else its pixel runs within clip,
    // whole-pixel rectangles that a smaller clip only cuts. Null when it is
    // devicePath itself.
    internal static SKPath? DrawnPath(SKPath devicePath, bool rectilinear, SKRect clip) =>
        rectilinear ? null : Spans(devicePath, clip);

    // The pixels whose centres lie inside the path (lines only, as
    // DevicePath makes it), left and top edges included, as one integer
    // rectangle per run, within the clip.
    static SKPath Spans(SKPath path, SKRect clip) {
        var edges = new List<(double X0, double Y0, double X1, double Y1, int Winding)>();
        Edges(path, edges);
        var inverse = path.FillType is SKPathFillType.InverseWinding or SKPathFillType.InverseEvenOdd;
        var evenOdd = path.FillType is SKPathFillType.EvenOdd or SKPathFillType.InverseEvenOdd;
        var bounds = path.Bounds;
        var clipLeft = (int)Math.Floor(clip.Left);
        var clipRight = (int)Math.Ceiling(clip.Right);
        var firstRow = (int)Math.Floor(inverse ? clip.Top : Math.Max(clip.Top, bounds.Top - 1));
        var lastRow =
            (int)Math.Ceiling(inverse ? clip.Bottom : Math.Min(clip.Bottom, bounds.Bottom + 1));
        // Edges by first row, then an active list per row.
        edges.Sort((a, b) => a.Y0.CompareTo(b.Y0));
        var active = new List<int>();
        var crossings = new List<(double X, int Winding)>();
        var next = 0;
        var result = new SKPath();
        for (var row = firstRow; row < lastRow; row++) {
            var y = row + 0.5;
            while (next < edges.Count && edges[next].Y0 <= y) {
                active.Add(next++);
            }
            crossings.Clear();
            for (var index = active.Count - 1; index >= 0; index--) {
                var edge = edges[active[index]];
                if (edge.Y1 <= y) {
                    active.RemoveAt(index);
                    continue;
                }
                crossings.Add(
                    (
                        edge.X0 + (y - edge.Y0) * (edge.X1 - edge.X0) / (edge.Y1 - edge.Y0),
                        edge.Winding
                    )
                );
            }
            crossings.Sort((a, b) => a.X.CompareTo(b.X));
            // Pixel i is inside when its centre i + 1/2 lies at or after the
            // crossing that enters and before the one that leaves.
            var winding = 0;
            var runStart = inverse ? (double?)clipLeft + 0.5 : null;
            foreach (var (x, edgeWinding) in crossings) {
                var wasInside = (evenOdd ? winding & 1 : winding) != 0;
                winding += edgeWinding;
                var isInside = (evenOdd ? winding & 1 : winding) != 0;
                if (isInside == wasInside) {
                    continue;
                }
                if (isInside != inverse) {
                    runStart = x;
                } else if (runStart is double start) {
                    AddRun(start, x);
                    runStart = null;
                }
            }
            if (runStart is double open) {
                AddRun(open, clipRight + 0.5);
            }

            void AddRun(double from, double to) {
                var left = Math.Max(clipLeft, Math.Ceiling(from - 0.5));
                var right = Math.Min(clipRight, Math.Ceiling(to - 0.5));
                if (left < right) {
                    result.AddRect(new SKRect((float)left, row, (float)right, row + 1));
                }
            }
        }
        return result;
    }

    // The outline of a path of lines as edges from top to bottom with their
    // winding direction; an open subpath is closed.
    static void Edges(
        SKPath path,
        List<(double X0, double Y0, double X1, double Y1, int Winding)> edges
    ) {
        using var iterator = path.CreateRawIterator();
        var points = new SKPoint[4];
        (double X, double Y) start = default, last = default;
        var open = false;
        SKPathVerb verb;
        while ((verb = iterator.Next(points)) != SKPathVerb.Done) {
            switch (verb) {
                case SKPathVerb.Move:
                    if (open) {
                        Line(last, start);
                    }
                    start = last = (points[0].X, points[0].Y);
                    open = true;
                    break;
                case SKPathVerb.Line:
                    Line(last, (points[1].X, points[1].Y));
                    break;
                case SKPathVerb.Close:
                    Line(last, start);
                    last = start;
                    open = false;
                    break;
            }
        }
        if (open) {
            Line(last, start);
        }

        void Line((double X, double Y) from, (double X, double Y) to) {
            last = to;
            if (from.Y == to.Y) {
                return;
            }
            edges.Add(from.Y < to.Y ? (from.X, from.Y, to.X, to.Y, 1) : (to.X, to.Y, from.X, from.Y, -1));
        }
    }

    // Java 2D's flattening of one snapped device-space curve (a quadratic or
    // a cubic, given by its control points), appended to output as the
    // points after its start. Inferred from black-box probes of Java 2D's
    // masks (see FlattenCorner and FlattenCentre).
    static void FlattenCurve(
        (double X, double Y)[] curve,
        bool corner,
        SKRect cull,
        List<(double X, double Y)> output
    ) {
        foreach (var (x, y) in curve) {
            if (double.IsNaN(x) || double.IsInfinity(x) || double.IsNaN(y) || double.IsInfinity(y)) {
                output.Add(curve[curve.Length - 1]);
                return;
            }
        }
        if (!corner) {
            FlattenCentre(curve, cull, output, 0);
            return;
        }
        var cuts = new List<double> { 0, 1 };
        AddExtrema(curve, point => point.X, cuts);
        AddExtrema(curve, point => point.Y, cuts);
        cuts.Sort();
        for (var index = 1; index < cuts.Count; index++) {
            double from = cuts[index - 1], to = cuts[index];
            if (to <= from) {
                continue;
            }
            var piece = to < 1 ? Split(curve, to, left: true) : curve;
            FlattenCorner(from > 0 ? Split(piece, from / to, left: false) : piece, cull, output, 0);
        }
    }

    // Corner sampling, measured by fitting each row's edge position (found
    // to 1/256 pixel by sliding the curve in 1/256 pixel steps) on 1200
    // random curves: Java cuts a curve at its x and y extrema, halves each
    // monotone piece while its control points span more than 256 pixels on
    // an axis, then steps through the piece starting at 1/8 of it (cubic) or
    // 1/4 (quadratic). Before each step it halves the step while the second
    // difference of the next points, h^2 B''(u + h), exceeds 4 pixels on an
    // axis, or a cubic's third difference h^3 B''' exceeds 2. The step never
    // grows again.
    static void FlattenCorner(
        (double X, double Y)[] curve,
        SKRect cull,
        List<(double X, double Y)> output,
        int depth
    ) {
        if (Outside(curve, cull)) {
            output.Add(curve[curve.Length - 1]);
            return;
        }
        double minX = double.MaxValue,
            maxX = double.MinValue,
            minY = double.MaxValue,
            maxY = double.MinValue;
        foreach (var (x, y) in curve) {
            minX = Math.Min(minX, x);
            maxX = Math.Max(maxX, x);
            minY = Math.Min(minY, y);
            maxY = Math.Max(maxY, y);
        }
        if (depth < 40 && Math.Max(maxX - minX, maxY - minY) > 256) {
            FlattenCorner(Split(curve, 0.5, left: true), cull, output, depth + 1);
            FlattenCorner(Split(curve, 0.5, left: false), cull, output, depth + 1);
            return;
        }
        const int unit = 1 << 20;
        var cubic = curve.Length == 4;
        var level = cubic ? 3 : 2;
        var position = 0;
        while (position < unit) {
            var u = (double)position / unit;
            while (level < 16 && TooCoarse(1.0 / (1 << level))) {
                level++;
            }
            position = Math.Min(unit, position + (unit >> level));
            output.Add(
                position == unit
                    ? curve[curve.Length - 1]
                    : Evaluate(curve, (double)position / unit)
            );

            bool TooCoarse(double h) {
                var (x, y) = SecondDerivative(curve, u + h);
                if (Math.Max(Math.Abs(x), Math.Abs(y)) * h * h > 4) {
                    return true;
                }
                if (!cubic) {
                    return false;
                }
                var (nextX, nextY) = SecondDerivative(curve, u + 2 * h);
                return Math.Max(Math.Abs(nextX - x), Math.Abs(nextY - y)) * h * h > 2;
            }
        }
    }

    // Centre sampling, measured by comparing whole masks of large and random
    // curves against candidate subdivisions: Java halves the curve, without
    // cutting it at its extrema, until every inner control point lies
    // within one pixel of the chord between the ends.
    static void FlattenCentre(
        (double X, double Y)[] curve,
        SKRect cull,
        List<(double X, double Y)> output,
        int depth
    ) {
        var flat = true;
        for (var index = 1; index < curve.Length - 1 && flat; index++) {
            flat = SegmentDistance(curve[index], curve[0], curve[curve.Length - 1]) <= 1;
        }
        if (flat || depth >= 24 || Outside(curve, cull)) {
            output.Add(curve[curve.Length - 1]);
            return;
        }
        FlattenCentre(Split(curve, 0.5, left: true), cull, output, depth + 1);
        FlattenCentre(Split(curve, 0.5, left: false), cull, output, depth + 1);
    }

    // Whether the control points, and so the curve, lie wholly beyond one
    // side of the clip; the piece and its chord then cross no visible row.
    static bool Outside((double X, double Y)[] curve, SKRect cull) {
        bool left = true, right = true, above = true, below = true;
        foreach (var (x, y) in curve) {
            left &= x < cull.Left - 1;
            right &= x > cull.Right + 1;
            above &= y < cull.Top - 1;
            below &= y > cull.Bottom + 1;
        }
        return left || right || above || below;
    }

    static void AddExtrema(
        (double X, double Y)[] curve,
        Func<(double X, double Y), double> axis,
        List<double> cuts
    ) {
        double p0 = axis(curve[0]), p1 = axis(curve[1]), p2 = axis(curve[2]);
        if (curve.Length == 3) {
            var denominator = p0 - 2 * p1 + p2;
            if (denominator != 0) {
                AddCut((p0 - p1) / denominator);
            }
            return;
        }
        // The derivative is a(1-t)^2 + 2b(1-t)t + ct^2 in the differences.
        double a = p1 - p0, b = p2 - p1, c = axis(curve[3]) - p2;
        double quadratic = a - 2 * b + c, linear = 2 * (b - a);
        if (Math.Abs(quadratic) < 1e-12) {
            if (Math.Abs(linear) > 1e-12) {
                AddCut(-a / linear);
            }
            return;
        }
        var discriminant = linear * linear - 4 * quadratic * a;
        if (discriminant < 0) {
            return;
        }
        var root = Math.Sqrt(discriminant);
        AddCut((-linear - root) / (2 * quadratic));
        AddCut((-linear + root) / (2 * quadratic));

        void AddCut(double t) {
            if (t > 0 && t < 1) {
                cuts.Add(t);
            }
        }
    }

    // One side of the curve split at t (de Casteljau).
    static (double X, double Y)[] Split((double X, double Y)[] curve, double t, bool left) {
        var count = curve.Length;
        var work = ((double X, double Y)[])curve.Clone();
        var result = new (double X, double Y)[count];
        for (var level = 0; level < count; level++) {
            if (left) {
                result[level] = work[0];
            } else {
                result[count - 1 - level] = work[count - 1 - level];
            }
            for (var index = 0; index < count - 1 - level; index++) {
                work[index] = (
                    work[index].X + (work[index + 1].X - work[index].X) * t,
                    work[index].Y + (work[index + 1].Y - work[index].Y) * t
                );
            }
        }
        return result;
    }

    static (double X, double Y) Evaluate((double X, double Y)[] curve, double t) {
        var work = ((double X, double Y)[])curve.Clone();
        for (var count = work.Length - 1; count > 0; count--)
        for (var index = 0; index < count; index++) {
            work[index] = (
                work[index].X + (work[index + 1].X - work[index].X) * t,
                work[index].Y + (work[index + 1].Y - work[index].Y) * t
            );
        }
        return work[0];
    }

    static (double X, double Y) SecondDerivative((double X, double Y)[] curve, double t) {
        if (curve.Length == 3) {
            return (
                2 * (curve[0].X - 2 * curve[1].X + curve[2].X),
                2 * (curve[0].Y - 2 * curve[1].Y + curve[2].Y)
            );
        }
        double ax = curve[0].X - 2 * curve[1].X + curve[2].X,
            ay = curve[0].Y - 2 * curve[1].Y + curve[2].Y;
        double bx = curve[1].X - 2 * curve[2].X + curve[3].X,
            by = curve[1].Y - 2 * curve[2].Y + curve[3].Y;
        return (6 * ((1 - t) * ax + t * bx), 6 * ((1 - t) * ay + t * by));
    }

    static double SegmentDistance(
        (double X, double Y) point,
        (double X, double Y) a,
        (double X, double Y) b
    ) {
        double dx = b.X - a.X, dy = b.Y - a.Y;
        var length = dx * dx + dy * dy;
        var t = length == 0
            ? 0
            : Math.Max(0, Math.Min(1, ((point.X - a.X) * dx + (point.Y - a.Y) * dy) / length));
        double px = a.X + t * dx - point.X, py = a.Y + t * dy - point.Y;
        return Math.Sqrt(px * px + py * py);
    }

    static (double X, double Y) Map(SKMatrix m, float x, float y) =>
        (
            (double)m.ScaleX * x + (double)m.SkewX * y + m.TransX,
            (double)m.SkewY * x + (double)m.ScaleY * y + m.TransY
        );
}
