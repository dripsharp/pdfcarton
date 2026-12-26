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

// A java.awt.geom.PathIterator over a path's segments as Path2D's iterators
// read them: in place, one at a time, each transformed as it is read (as
// Skia maps points). It holds no native memory.
public sealed class PathIterator : IDisposable
{
    public const int WIND_EVEN_ODD = 0;
    public const int WIND_NON_ZERO = 1;
    public const int SEG_MOVETO = 0;
    public const int SEG_LINETO = 1;
    public const int SEG_QUADTO = 2;
    public const int SEG_CUBICTO = 3;
    public const int SEG_CLOSE = 4;

    private readonly Path2D source;
    private readonly int count;
    private readonly SKMatrix transform;
    private readonly bool transformed;
    private readonly SKPoint[] points = new SKPoint[3];
    private readonly double[] values = new double[6];
    private int segment;
    private int point;

    internal PathIterator(Path2D path, object? transform)
    {
        ArgumentNullException.ThrowIfNull(path);
        source = path;
        count = path.SegmentCount;
        if (transform is SKMatrix matrix && !PathHelpers.IsDefaultMatrix(matrix))
        {
            this.transform = matrix;
            transformed = true;
        }
    }

    public bool IsDone() => segment >= count;

    public void Next()
    {
        if (IsDone()) return;
        point += Path2D.PointCount(source.TypeAt(segment));
        segment++;
    }

    public int CurrentSegment(double[] coordinates)
    {
        ArgumentNullException.ThrowIfNull(coordinates);
        var length = Load(coordinates.Length);
        Array.Copy(values, coordinates, length * 2);
        return source.TypeAt(segment);
    }

    public int CurrentSegment(float[] coordinates)
    {
        ArgumentNullException.ThrowIfNull(coordinates);
        var length = Load(coordinates.Length);
        for (var index = 0; index < length * 2; index++)
            coordinates[index] = (float)values[index];
        return source.TypeAt(segment);
    }

    public int GetWindingRule() => source.WindingRule;

    public void Dispose() => segment = count;

    // The current segment's points into values: in the path's own precision,
    // or as floats once mapped.
    private int Load(int capacity)
    {
        if (IsDone()) throw new InvalidOperationException("Path iterator is exhausted.");
        var length = Path2D.PointCount(source.TypeAt(segment));
        if (capacity < length * 2)
            throw new IndexOutOfRangeException("Path coordinate array is too small.");
        if (!transformed && !source.IsMapped)
        {
            for (var index = 0; index < length * 2; index++)
                values[index] = source.CoordinateAt(point * 2 + index);
            return length;
        }
        for (var index = 0; index < length; index++)
            points[index] = source.PointAt(point + index);
        if (transformed) transform.MapPoints(points.AsSpan(0, length), points.AsSpan(0, length));
        for (var index = 0; index < length; index++)
        {
            values[index * 2] = points[index].X;
            values[index * 2 + 1] = points[index].Y;
        }
        return length;
    }
}
