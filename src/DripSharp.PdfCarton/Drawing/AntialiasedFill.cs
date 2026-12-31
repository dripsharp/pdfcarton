// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

#nullable enable

using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using SkiaSharp;

namespace DripSharp.PdfCarton.Drawing;

#pragma warning disable CS0618 // SKPath stays mutable while a path is built.

// The coverage Java 2D gives an antialiased fill of a path (any shape but an
// axis-aligned Rectangle2D, whose coverage is its exact area as in Skia), and
// so of an antialiased BasicStroke's outline. Inferred from black-box probes
// of OpenJDK 25 filling paths with opaque black on TYPE_INT_ARGB images and
// reading the alpha back; no JDK source was read:
// - Sliding a horizontal edge down a pixel in 1/256 pixel steps changes the
//   alpha in 8 steps, at offsets 1/16 + k/8: each pixel row is sampled on 8
//   subscanlines at y = row + (2k + 1)/16, and a subscanline is inside an
//   edge from its top (included) to its bottom (excluded).
// - Sliding a vertical edge in 1/2048 pixel steps changes the alpha by one
//   every 1/256 pixel, at offsets (k + 1/2)/256 (a half rounds down): along
//   a subscanline the inside spans start and end at the crossing x rounded
//   to 1/256 pixel, and each pixel gets the exact length of span it holds.
// - With T the sum of a pixel's span lengths over its 8 subscanlines in
//   1/256 pixel (0..2048), the alpha is (255 T + 512) / 2048 rounded down:
//   fitted on edges giving 1..8 subscanlines and every 1/256 position.
// This matched Java exactly, every pixel, on 400 random self-intersecting
// polygons (non-zero winding). Curves are cut into lines first: a quadratic
// into n equal parameter steps, n the least power of two with
// 4 (|x0 - 2x1 + x2| + |y0 - 2y1 + y2|) <= n^2 (fitted on 320 random
// quadratics, all exact). A cubic is stepped adaptively, halving the step
// while the second difference ahead exceeds a pixel (summed over the axes)
// and doubling it while that falls below a quarter (the third difference
// bounded too); this matched about half of 100 random cubics exactly and the
// rest within a few pixels.
static class AntialiasedFill {
    const int Subscanlines = 8;

    // The most cells summed at once (rows of a larger mask go in bands; one
    // row takes what it needs), the edges visited between two looks at the
    // page's time, and the largest scratch arrays and mask buffer kept for
    // the next Mask on a thread.
    const int BandCells = 1 << 14;
    const int VisitsPerCheck = 1 << 16;
    const int KeptScratchLength = 1 << 16;

    // For each cell of a band's rows, how much more cover it has than the cell
    // on its left, in 1/256 pixel summed over the row's subscanlines. All 0
    // between bands; not kept when a mask is given up halfway.
    [ThreadStatic]
    static int[]? changes;

    // Rows with this many cells, more than most glyphs have, are searched for
    // runs of cells alike, between the lines of a border or a table, say.
    const int WideRow = 64;

    [ThreadStatic]
    static Edge[]? edges;

    // For each subscanline, one more than the index of the first edge that
    // starts there and continues no other (Edge.Next has the others), or 0.
    [ThreadStatic]
    static int[]? startingEdges;

    // The edges that cross a subscanline, from left to right, and where.
    [ThreadStatic]
    static int[]? activeEdges;

    [ThreadStatic]
    static double[]? activeXs;

    [ThreadStatic]
    static SKPoint[]? verbPoints;

    // A mask buffer free for the next Mask on this thread (a nested fill,
    // drawn while another mask is out, takes a new one).
    [ThreadStatic]
    static byte[]? spareMask;

    // The same for a page-sized one, for as long as the collector leaves it.
    [ThreadStatic]
    static WeakReference<byte[]?>? spareLargeMask;

    // A line of the outline; its subscanlines are those of FirstSample until
    // EndSample (indices from bounds' top). It is one that crosses any.
    struct Edge {
        public double X0, Y0, Slope;
        public int Winding, FirstSample, EndSample, Next;
    }

    // The Java 2D coverage of a device-space path within bounds, one byte a
    // pixel in rows of bounds' width from its top-left corner, or null when
    // the path covers no pixel there. The buffer may be longer than the
    // mask; it is handed back with Return once drawn. Inverse fill types are
    // not handled.
    // Between the subscanlines where edges start or end, the same edges cross
    // each subscanline, and in the same order if the first and the last agree
    // on it. So the edges that bound the spans are found once for all of
    // those subscanlines, and each adds its crossings, their x in 1/256
    // pixel, on its own. Where edges cross or touch, one subscanline is taken
    // at a time. A page fills thousands of glyphs at most, too few for tiered
    // compilation to reach these loops, so they are optimized from the first
    // call (512 is MethodImplOptions.AggressiveOptimization, which
    // netstandard2.0 lacks).
    [MethodImpl((MethodImplOptions)512)]
    internal static byte[]? Mask(SKPath devicePath, SKRectI bounds) {
        if (bounds.IsEmpty) {
            return null;
        }
        using var iterator = devicePath.CreateRawIterator();
        var segments = new SkiaSegments(iterator);
        return Mask(ref segments, devicePath.FillType == SKPathFillType.EvenOdd, bounds);
    }

    // The same for a managed path's device segments (Path2D.DeviceSegments).
    [MethodImpl((MethodImplOptions)512)]
    internal static byte[]? Mask(
        byte[] types,
        int typeCount,
        SKPoint[] points,
        bool evenOdd,
        SKRectI bounds
    ) {
        if (bounds.IsEmpty) {
            return null;
        }
        var segments = new ManagedSegments(types, typeCount, points);
        return Mask(ref segments, evenOdd, bounds);
    }

    [MethodImpl((MethodImplOptions)512)]
    static byte[]? Mask<T>(ref T segments, bool evenOdd, SKRectI bounds)
        where T : struct, ISegments {
        int top = bounds.Top, bottom = bounds.Bottom, left = bounds.Left, right = bounds.Right;
        var count = Flatten(ref segments, top, bottom, out var reach);
        if (count < 2) {
            return null;
        }
        try {
            return Scan(edges!, count, reach, evenOdd, top, left, right - left, bottom - top);
        } finally {
            // A large path's scratch does not outlive it.
            if (startingEdges?.Length > KeptScratchLength) {
                startingEdges = null;
            }
            if (edges?.Length > KeptScratchLength) {
                edges = null;
            }
            if (activeEdges?.Length > KeptScratchLength) {
                activeEdges = null;
                activeXs = null;
            }
            if (changes?.Length > KeptScratchLength) {
                changes = null;
            }
        }
    }

    [MethodImpl((MethodImplOptions)512)]
    static byte[]? Scan(
        Edge[] list,
        int count,
        double reach,
        bool evenOdd,
        int top,
        int left,
        int width,
        int height
    ) {
        var samples = height * Subscanlines;
        var starting = startingEdges = Grow(startingEdges, samples);
        Array.Clear(starting, 0, samples);
        for (var index = 0; index < count; index++) {
            ref var edge = ref list[index];
            // An edge going on where its neighbour ends takes its place then.
            var before = index - edge.Winding;
            if (before < 0
                || before >= count
                || list[before].Winding != edge.Winding
                || list[before].EndSample != edge.FirstSample
            ) {
                edge.Next = starting[edge.FirstSample];
                starting[edge.FirstSample] = index + 1;
            }
        }
        // Far more than the rounding errors of two edges' x.
        var apart = reach * 1e-9;
        var active = activeEdges = Grow(activeEdges, count);
        var xs = activeXs = Grow(activeXs, count);
        var stride = width + 2;
        var bandRows = Math.Min(height, Math.Max(1, BandCells / stride));
        var changes = Grow(AntialiasedFill.changes, stride * bandRows);
        AntialiasedFill.changes = null;
        var size = checked(width * height);
        byte[] mask;
        if (spareMask is { } spare && spare.Length >= size) {
            mask = spare;
            spareMask = null;
        } else if (size > KeptScratchLength
            && spareLargeMask is { } reference
            && reference.TryGetTarget(out var large)
            && large is not null
            && large.Length >= size
        ) {
            mask = large;
            reference.SetTarget(null);
        } else {
            mask = new byte[size];
        }
        Array.Clear(mask, 0, size);
        double minimum = left * 256.0, maximum = (left + width) * 256.0;
        var any = 0;
        int activeCount = 0, nextStart = 0, visits = 0;
        for (var bandTop = 0; bandTop < height; bandTop += bandRows) {
            PageBudget.Check();
            var bandBottom = Math.Min(height, bandTop + bandRows);
            var endSample = bandBottom * Subscanlines;
            var touched = false;
            for (var sample = bandTop * Subscanlines; sample < endSample; ) {
                if (sample == nextStart) {
                    for (var next = starting[sample]; next != 0; next = list[next - 1].Next) {
                        active[activeCount++] = next - 1;
                    }
                    do {
                        nextStart++;
                    } while (nextStart < samples && starting[nextStart] == 0);
                }
                // The same edges cross the subscanlines from sample to until.
                // Many edges take few subscanlines at once: each adds a crossing
                // for every one, and the page's time is looked at in between.
                var until = Math.Min(
                    Math.Min(nextStart, endSample),
                    sample + Math.Max(1, VisitsPerCheck / Math.Max(1, activeCount))
                );
                visits += activeCount * (until - sample);
                if (visits > VisitsPerCheck) {
                    PageBudget.Check();
                    visits = 0;
                }
                var y = SampleY(top, sample);
                var previous = double.NegativeInfinity;
                var sorted = true;
                var balance = 0;
                for (var index = 0; index < activeCount; index++) {
                    ref var edge = ref list[active[index]];
                    if (edge.EndSample < until) {
                        until = edge.EndSample;
                    }
                    var x = edge.X0 + (y - edge.Y0) * edge.Slope;
                    xs[index] = x;
                    sorted &= x >= previous;
                    previous = x;
                    balance += edge.Winding;
                }
                if (balance != 0) {
                    // An outline cut at a point that is not a number. Which
                    // spans then have an end depends on the order of crossings
                    // at the same place: the ones going up first.
                    until = sample + 1;
                    sorted = false;
                    for (var index = 0; index < activeCount; index++) {
                        xs[index] = Quantize(xs[index], minimum, maximum)
                            + list[active[index]].Winding * 0.25;
                    }
                }
                if (!sorted) {
                    SortCrossings(xs, active, activeCount);
                }
                if (until - sample > 1
                    && !StayInOrder(list, active, xs, activeCount, SampleY(top, until - 1), apart)
                ) {
                    until = sample + 1;
                }
                int winding = 0, kept = 0, opening = 0;
                for (var index = 0; index < activeCount; index++) {
                    ref var edge = ref list[active[index]];
                    var wasInside = evenOdd ? (winding & 1) != 0 : winding != 0;
                    winding += edge.Winding;
                    var inside = evenOdd ? (winding & 1) != 0 : winding != 0;
                    if (inside != wasInside) {
                        touched = true;
                        opening = active[index];
                        AddCrossings(
                            ref edge,
                            inside ? 1 : -1,
                            sample,
                            until,
                            y,
                            minimum,
                            maximum,
                            changes,
                            bandTop,
                            stride
                        );
                    }
                    if (edge.EndSample > until) {
                        active[kept++] = active[index];
                        continue;
                    }
                    var after = active[index] + edge.Winding;
                    if (after >= 0
                        && after < count
                        && list[after].Winding == edge.Winding
                        && list[after].FirstSample == until
                    ) {
                        active[kept++] = after;
                    }
                }
                activeCount = kept;
                if (evenOdd ? (winding & 1) != 0 : winding != 0) {
                    // A span without an end covers nothing.
                    AddCrossings(
                        ref list[opening],
                        -1,
                        sample,
                        until,
                        y,
                        minimum,
                        maximum,
                        changes,
                        bandTop,
                        stride
                    );
                }
                sample = until;
            }
            if (!touched) {
                continue;
            }
            for (var row = bandTop; row < bandBottom; row++) {
                int cell = row * width, offset = (row - bandTop) * stride;
                if (width > WideRow) {
                    any |= ResolveWide(mask.AsSpan(cell, width), changes, offset);
                } else {
                    var run = 0;
                    for (var end = cell + width; cell < end; cell++, offset++) {
                        run += changes[offset];
                        changes[offset] = 0;
                        any |= run;
                        mask[cell] = (byte)((run * 255 + 512) >> 11);
                    }
                    offset -= width;
                }
                // A crossing at the right side, or left of it.
                changes[offset + width] = changes[offset + width + 1] = 0;
            }
        }
        AntialiasedFill.changes = changes;
        if (any == 0) {
            Return(mask);
            return null;
        }
        return mask;
    }

    // Whether edges in order of their x in xs, on an earlier subscanline, have
    // the same order at y and on every subscanline between, as straight lines
    // do that are apart at both ends.
    [MethodImpl((MethodImplOptions)512)]
    static bool StayInOrder(
        Edge[] list,
        int[] active,
        double[] xs,
        int count,
        double y,
        double apart
    ) {
        var before = double.NegativeInfinity;
        for (var index = 0; index < count; index++) {
            ref var edge = ref list[active[index]];
            var x = edge.X0 + (y - edge.Y0) * edge.Slope;
            if (!(x - before > apart) || index > 0 && !(xs[index] - xs[index - 1] > apart)) {
                return false;
            }
            before = x;
        }
        return true;
    }

    // Adds an edge's crossings of the subscanlines from sample, at y, to until,
    // where spans start (direction 1) or end (-1): the cell a crossing is in
    // changes by its part right of the crossing, the next cell by the rest.
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    static void AddCrossings(
        ref Edge edge,
        int direction,
        int sample,
        int until,
        double y,
        double minimum,
        double maximum,
        int[] changes,
        int bandTop,
        int stride
    ) {
        var origin = (int)minimum;
        double fromX = edge.X0, fromY = edge.Y0, slope = edge.Slope;
        if (slope == 0) {
            var crossing = Quantize(fromX, minimum, maximum) - origin;
            while (sample < until) {
                var rowEnd = Math.Min(until, (sample | (Subscanlines - 1)) + 1);
                var cell = ((sample >> 3) - bandTop) * stride + (crossing >> 8);
                var change = (rowEnd - sample) * direction;
                changes[cell] += change * (256 - (crossing & 255));
                changes[cell + 1] += change * (crossing & 255);
                sample = rowEnd;
            }
            return;
        }
        // Sums of sixteenths, which a double holds exactly.
        for (; sample < until; sample++, y += 1.0 / Subscanlines) {
            var crossing = Quantize(fromX + (y - fromY) * slope, minimum, maximum) - origin;
            var cell = ((sample >> 3) - bandTop) * stride + (crossing >> 8);
            changes[cell] += direction * (256 - (crossing & 255));
            changes[cell + 1] += direction * (crossing & 255);
        }
    }

    // Turns the changes of a row's cells into bytes and clears them, as Scan
    // does for a narrow row, but the cells between two edges, which are alike,
    // at once.
    [MethodImpl((MethodImplOptions)512)]
    static int ResolveWide(Span<byte> cells, int[] changes, int offset) {
        int run = 0, any = 0;
        for (var x = 0; x < cells.Length; ) {
            if (changes[offset + x] != 0) {
                run += changes[offset + x];
                changes[offset + x] = 0;
                any |= run;
                cells[x] = (byte)((run * 255 + 512) >> 11);
                x++;
                continue;
            }
            var end = x + 1;
            while (end <= cells.Length - Vector<int>.Count
                && Vector.EqualsAll(new Vector<int>(changes, offset + end), Vector<int>.Zero)
            ) {
                end += Vector<int>.Count;
            }
            if (run != 0) {
                cells.Slice(x, end - x).Fill((byte)((run * 255 + 512) >> 11));
            }
            x = end;
        }
        return any;
    }

    // The y of a subscanline, counted from the top row's first.
    static double SampleY(int top, int sample) =>
        top + (sample >> 3) + (2 * (sample & (Subscanlines - 1)) + 1) / (2.0 * Subscanlines);

    // The first of the samples subscanlines whose y is y or below.
    static int FirstSampleFrom(double y, int top, int samples) {
        var estimate = (y - top) * Subscanlines - 0.5;
        var sample = estimate <= 0
            ? 0
            : estimate >= samples
                ? samples
                : (int)Math.Ceiling(estimate);
        while (sample > 0 && SampleY(top, sample - 1) >= y) {
            sample--;
        }
        while (sample < samples && SampleY(top, sample) < y) {
            sample++;
        }
        return sample;
    }

    // Gives back a buffer Mask returned, for a later Mask on this thread to
    // reuse; the collector may take a page-sized one first.
    internal static void Return(byte[] mask) {
        if (mask.Length > KeptScratchLength) {
            (spareLargeMask ??= new WeakReference<byte[]?>(null)).SetTarget(mask);
        } else if (spareMask is null || spareMask.Length < mask.Length) {
            spareMask = mask;
        }
    }

    // Blends an opaque colour (0xAARRGGBB) through a Mask of bounds into the
    // BGRA pixels of an opaque image, exactly as Skia's raster pipeline does
    // on x64: a channel becomes round(colour * coverage / 255) +
    // ((pixel * (255 - coverage) + 255) >> 8) (all 2^24 combinations agree).
    [MethodImpl((MethodImplOptions)512)]
    internal static void Blend(
        Span<byte> pixels,
        int rowBytes,
        byte[] mask,
        SKRectI bounds,
        uint color
    ) {
        var width = bounds.Width;
        // Bytes in memory are blue, green, red, alpha.
        var stored = BitConverter.IsLittleEndian
            ? color
            : System.Buffers.Binary.BinaryPrimitives.ReverseEndianness(color);
        for (var row = 0; row < bounds.Height; row++) {
            var coverage = new ReadOnlySpan<byte>(mask, row * width, width);
            var target = MemoryMarshal.Cast<byte, uint>(
                pixels.Slice((bounds.Top + row) * rowBytes + bounds.Left * 4, width * 4)
            );
            if (width >= WideRow) {
                BlendWide(target, coverage, color, stored);
                continue;
            }
            for (var x = 0; x < coverage.Length && x < target.Length; x++) {
                uint alpha = coverage[x];
                if (alpha == 0) {
                    continue;
                }
                target[x] = alpha == 255 ? stored : Blended(target[x], alpha, color);
            }
        }
    }

    // Blend for a row with runs of uncovered or fully covered cells.
    [MethodImpl((MethodImplOptions)512)]
    static void BlendWide(Span<uint> target, ReadOnlySpan<byte> coverage, uint color, uint stored) {
        for (var x = 0; x < coverage.Length; ) {
            uint alpha = coverage[x];
            if (alpha is not 0 and not 255) {
                target[x] = Blended(target[x], alpha, color);
                x++;
                continue;
            }
            var eight = alpha == 0 ? 0 : ulong.MaxValue;
            var end = x + 1;
            while (end <= coverage.Length - 8 && MemoryMarshal.Read<ulong>(coverage.Slice(end)) == eight) {
                end += 8;
            }
            if (alpha == 255) {
                target.Slice(x, end - x).Fill(stored);
            }
            x = end;
        }
    }

    // A stored pixel under coverage alpha of color (see Blend). Two channels
    // are computed at a time, each in 16 bits.
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    static uint Blended(uint storedPixel, uint alpha, uint color) {
        const uint lanes = 0x00ff00ff;
        uint redBlue = color & lanes, green = (color >> 8) & 0xff;
        var pixel = BitConverter.IsLittleEndian
            ? storedPixel
            : System.Buffers.Binary.BinaryPrimitives.ReverseEndianness(storedPixel);
        var rest = 255 - alpha;
        var overRedBlue = redBlue * alpha + 0x00800080;
        overRedBlue = ((overRedBlue + ((overRedBlue >> 8) & lanes)) >> 8) & lanes;
        var overGreen = green * alpha + 0x80;
        overGreen = (overGreen + (overGreen >> 8)) >> 8;
        var underRedBlue = (((pixel & lanes) * rest + lanes) >> 8) & lanes;
        var underGreen = (((pixel >> 8) & 0xff) * rest + 0xff) >> 8;
        var blended = 0xff000000 | (overRedBlue + underRedBlue) | ((overGreen + underGreen) << 8);
        return BitConverter.IsLittleEndian
            ? blended
            : System.Buffers.Binary.BinaryPrimitives.ReverseEndianness(blended);
    }

    // Blends a gray through a Mask of bounds into a TYPE_BYTE_GRAY image, exactly
    // as Skia does: round((gray * coverage + pixel * (255 - coverage)) / 255)
    // (all 2^24 combinations agree).
    [MethodImpl((MethodImplOptions)512)]
    internal static void BlendGray(
        byte[] pixels,
        int rowBytes,
        byte[] mask,
        SKRectI bounds,
        int gray
    ) {
        var width = bounds.Width;
        for (var row = 0; row < bounds.Height; row++) {
            var coverage = new ReadOnlySpan<byte>(mask, row * width, width);
            var target = new Span<byte>(pixels, (bounds.Top + row) * rowBytes + bounds.Left, width);
            for (var x = 0; x < coverage.Length && x < target.Length; x++) {
                int alpha = coverage[x];
                if (alpha == 0) {
                    x += width >= WideRow ? Uncovered(coverage.Slice(x + 1)) : 0;
                    continue;
                }
                var sum = gray * alpha + target[x] * (255 - alpha) + 128;
                target[x] = (byte)((sum + (sum >> 8)) >> 8);
            }
        }
    }

    // Blends as a table says: at coverage * 256 + pixel, what to store.
    [MethodImpl((MethodImplOptions)512)]
    internal static void BlendGray(
        byte[] pixels,
        int rowBytes,
        byte[] mask,
        SKRectI bounds,
        byte[] blends
    ) {
        var width = bounds.Width;
        for (var row = 0; row < bounds.Height; row++) {
            var coverage = new ReadOnlySpan<byte>(mask, row * width, width);
            var target = new Span<byte>(pixels, (bounds.Top + row) * rowBytes + bounds.Left, width);
            for (var x = 0; x < coverage.Length && x < target.Length; x++) {
                int alpha = coverage[x];
                if (alpha == 0) {
                    x += width >= WideRow ? Uncovered(coverage.Slice(x + 1)) : 0;
                    continue;
                }
                target[x] = blends[alpha << 8 | target[x]];
            }
        }
    }

    // A number of cells at the start of coverage that are zero, eight at a time.
    static int Uncovered(ReadOnlySpan<byte> coverage) {
        var count = 0;
        while (count <= coverage.Length - 8 && MemoryMarshal.Read<ulong>(coverage.Slice(count)) == 0) {
            count += 8;
        }
        return count;
    }

    // Draws a Mask of bounds' size placed at bounds' top-left corner on a
    // canvas whose matrix maps device coordinates (an offset at most): its
    // alpha is the coverage of the paint's colour or shader.
    internal static void Draw(SKCanvas canvas, byte[] mask, SKRectI bounds, SKPaint paint) {
        var pinned = GCHandle.Alloc(mask, GCHandleType.Pinned);
        var shader = paint.Shader;
        // Skia evaluates the shader of an alpha-only image in the image's own
        // coordinates, so a device-space shader (a texture paint's) would move
        // with the mask's corner; its local matrix moves it back.
        using var placed =
            shader?.WithLocalMatrix(SKMatrix.CreateTranslation(-bounds.Left, -bounds.Top));
        try {
            var info = new SKImageInfo(
                bounds.Width,
                bounds.Height,
                SKColorType.Alpha8,
                SKAlphaType.Premul
            );
            using var image = SKImage.FromPixels(info, pinned.AddrOfPinnedObject(), bounds.Width);
            if (placed is not null) {
                paint.Shader = placed;
            }
            canvas.DrawImage(image, bounds.Left, bounds.Top, paint);
        } finally {
            if (placed is not null) {
                paint.Shader = shader;
            }
            pinned.Free();
        }
    }

    // The crossing x in 1/256 pixel, a half rounding down, kept within the mask.
    static int Quantize(double x, double minimum, double maximum) {
        var scaled = x * 256 - 0.5;
        if (scaled < minimum) {
            scaled = minimum;
        } else if (scaled > maximum) {
            scaled = maximum;
        }
        // Math.Ceiling, which .NET Framework calls out for: the bounds are
        // whole, and the sign bit is set when the cast rounded down.
        var whole = (int)scaled;
        return whole - (int)(BitConverter.DoubleToInt64Bits(whole - scaled) >> 63);
    }

    // Insertion sort for the few crossings of most subscanlines; a path
    // with many edges on one (a long zigzag, say) is sorted in n log n.
    static void SortCrossings(double[] xs, int[] active, int count) {
        if (count > 32) {
            Array.Sort(xs, active, 0, count);
            return;
        }
        for (var index = 1; index < count; index++) {
            double x = xs[index];
            var edge = active[index];
            var position = index - 1;
            while (position >= 0 && xs[position] > x) {
                xs[position + 1] = xs[position];
                active[position + 1] = active[position];
                position--;
            }
            xs[position + 1] = x;
            active[position + 1] = edge;
        }
    }

    static T[] Grow<T>(T[]? array, int length) => array is not null && array.Length >= length
        ? array
        : new T[Math.Max(length, (array?.Length ?? 16) * 2)];

    // Segments as a Skia raw iterator reads them: the points of a line,
    // quadratic or cubic start with its first point.
    internal interface ISegments {
        SKPathVerb Next(SKPoint[] points);
        float ConicWeight();
    }

    readonly struct SkiaSegments(SKPath.RawIterator iterator) : ISegments {
        public SKPathVerb Next(SKPoint[] points) => iterator.Next(points);

        public float ConicWeight() => iterator.ConicWeight();
    }

    // A managed path's segments read as the Skia path the same calls would
    // have built: a segment after a close starts with a move to the closed
    // subpath's start, as Skia inserts one.
    struct ManagedSegments(byte[] types, int typeCount, SKPoint[] points) : ISegments {
        int segment;
        int point;
        SKPoint current;
        SKPoint start;
        bool closed;

        public SKPathVerb Next(SKPoint[] output) {
            if (segment >= typeCount) {
                return SKPathVerb.Done;
            }
            var type = types[segment];
            if (closed && type != Path2D.MoveSegment && type != Path2D.CloseSegment) {
                closed = false;
                output[0] = start;
                return SKPathVerb.Move;
            }
            segment++;
            output[0] = current;
            switch (type) {
                case Path2D.MoveSegment:
                    closed = false;
                    current = start = output[0] = points[point++];
                    return SKPathVerb.Move;
                case Path2D.LineSegment:
                    current = output[1] = points[point++];
                    return SKPathVerb.Line;
                case Path2D.QuadSegment:
                    output[1] = points[point++];
                    current = output[2] = points[point++];
                    return SKPathVerb.Quad;
                case Path2D.CubicSegment:
                    output[1] = points[point++];
                    output[2] = points[point++];
                    current = output[3] = points[point++];
                    return SKPathVerb.Cubic;
                default:
                    closed = true;
                    current = start;
                    return SKPathVerb.Close;
            }
        }

        public float ConicWeight() => 1;
    }

    // The path's outline as lines (subpaths closed), keeping the edges that
    // cross a subscanline of [top, bottom); returns how many are in edges, and
    // the farthest x of them.
    // It and its hot local functions are optimized from the first call, as
    // Mask is.
    [MethodImpl((MethodImplOptions)512)]
    static int Flatten<T>(ref T segments, int top, int bottom, out double reach)
        where T : struct, ISegments {
        edges ??= new Edge[64];
        var count = 0;
        var points = verbPoints ??= new SKPoint[4];
        double startX = 0, startY = 0, x = 0, y = 0;
        var farthest = 0.0;
        var samples = (bottom - top) * Subscanlines;
        // The subscanline of a y, that of the last line's end.
        var sampledY = (double)top;
        var sampled = 0;
        var open = false;
        SKPathVerb verb;
        while ((verb = segments.Next(points)) != SKPathVerb.Done) {
            switch (verb) {
                case SKPathVerb.Move:
                    if (open) {
                        Line(startX, startY);
                    }
                    startX = x = points[0].X;
                    startY = y = points[0].Y;
                    open = true;
                    break;
                case SKPathVerb.Line:
                    Line(points[1].X, points[1].Y);
                    break;
                case SKPathVerb.Quad:
                    Quad(points[1].X, points[1].Y, points[2].X, points[2].Y);
                    break;
                case SKPathVerb.Conic:
                    // Java has no conics; a Skia-made arc is followed as quadratics.
                    var quads = SKPath.ConvertConicToQuads(
                        points[0],
                        points[1],
                        points[2],
                        segments.ConicWeight(),
                        2
                    );
                    for (var index = 1; index + 1 < quads.Length; index += 2) {
                        Quad(
                            quads[index].X,
                            quads[index].Y,
                            quads[index + 1].X,
                            quads[index + 1].Y
                        );
                    }
                    break;
                case SKPathVerb.Cubic:
                    Cubic(
                        points[1].X,
                        points[1].Y,
                        points[2].X,
                        points[2].Y,
                        points[3].X,
                        points[3].Y
                    );
                    break;
                case SKPathVerb.Close:
                    Line(startX, startY);
                    open = false;
                    break;
            }
        }
        if (open) {
            Line(startX, startY);
        }
        reach = farthest;
        return count;

        [MethodImpl((MethodImplOptions)512)]
        void Line(double toX, double toY) {
            double fromX = x, fromY = y;
            x = toX;
            y = toY;
            if (fromY == toY
                || double.IsNaN(fromX + fromY + toX + toY)
                || double.IsInfinity(fromX + fromY + toX + toY)
            ) {
                return;
            }
            var first = fromY == sampledY ? sampled : FirstSampleFrom(fromY, top, samples);
            var end = FirstSampleFrom(toY, top, samples);
            sampledY = toY;
            sampled = end;
            if (first == end) {
                return;
            }
            if (count == edges!.Length) {
                Array.Resize(ref edges, count * 2);
            }
            ref var edge = ref edges[count++];
            // The same numbers for a line and its reverse: from the top.
            if (first < end) {
                edge.Winding = 1;
                edge.X0 = fromX;
                edge.Y0 = fromY;
                edge.Slope = (toX - fromX) / (toY - fromY);
                edge.FirstSample = first;
                edge.EndSample = end;
            } else {
                edge.Winding = -1;
                edge.X0 = toX;
                edge.Y0 = toY;
                edge.Slope = (fromX - toX) / (fromY - toY);
                edge.FirstSample = end;
                edge.EndSample = first;
            }
            farthest = Math.Max(farthest, Math.Max(Math.Abs(fromX), Math.Abs(toX)));
        }

        [MethodImpl((MethodImplOptions)512)]
        void Quad(double x1, double y1, double x2, double y2) {
            double x0 = x, y0 = y;
            var size = Math.Abs(x0 - 2 * x1 + x2) + Math.Abs(y0 - 2 * y1 + y2);
            var steps = 1;
            while (steps < 1024 && 4 * size > (double)steps * steps) {
                steps *= 2;
            }
            for (var index = 1; index < steps; index++) {
                var t = (double)index / steps;
                var u = 1 - t;
                Line(
                    u * u * x0 + 2 * u * t * x1 + t * t * x2,
                    u * u * y0 + 2 * u * t * y1 + t * t * y2
                );
            }
            Line(x2, y2);
        }

        [MethodImpl((MethodImplOptions)512)]
        void Cubic(double x1, double y1, double x2, double y2, double x3, double y3) {
            double x0 = x, y0 = y;
            if (double.IsNaN(x0 + y0 + x1 + y1 + x2 + y2 + x3 + y3)
                || double.IsInfinity(x0 + y0 + x1 + y1 + x2 + y2 + x3 + y3)
            ) {
                Line(x3, y3);
                return;
            }
            const int unit = 1 << 16;
            // The third difference, 6 h^3 |P3 - 3P2 + 3P1 - P0|, also stays
            // within 8 px, so that a step across an inflection, whose second
            // difference can vanish, stays short. That bound left the fit on
            // random cubics unchanged.
            var third =
                6 * (Math.Abs(x3 - 3 * x2 + 3 * x1 - x0) + Math.Abs(y3 - 3 * y2 + 3 * y1 - y0));
            var level = 2;
            var position = 0;
            // The points at position, one step on and two steps on. Their
            // parameters are multiples of 1 / unit, which a double holds
            // exactly, so a point serves every step that meets it.
            var here = Point(0);
            var next = Point(unit >> level);
            var after = Point(2 * (unit >> level));
            while (position < unit) {
                while (level < 16
                    && (ThirdDifference(level) > 8 || SecondDifference(here, next, after) > 1)
                ) {
                    level++;
                    after = next;
                    next = Point(position + (unit >> level));
                }
                while (level > 0
                    && position % (unit >> (level - 1)) == 0
                    && ThirdDifference(level - 1) <= 8
                ) {
                    var further = Point(position + 2 * (unit >> (level - 1)));
                    if (!(SecondDifference(here, after, further) < 0.25)) {
                        break;
                    }
                    level--;
                    next = after;
                    after = further;
                }
                position += unit >> level;
                if (position >= unit) {
                    Line(x3, y3);
                    return;
                }
                Line(next.X, next.Y);
                here = next;
                next = after;
                after = Point(position + 2 * (unit >> level));
            }

            double ThirdDifference(int stepLevel) {
                var h = 1.0 / (1 << stepLevel);
                return third * h * h * h;
            }

            static double SecondDifference(
                (double X, double Y) a,
                (double X, double Y) b,
                (double X, double Y) c
            ) => Math.Abs(a.X - 2 * b.X + c.X) + Math.Abs(a.Y - 2 * b.Y + c.Y);

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            (double X, double Y) Point(int numerator) {
                var t = (double)numerator / unit;
                var s = 1 - t;
                double a = s * s * s, b = 3 * s * s * t, c = 3 * s * t * t, d = t * t * t;
                return (a * x0 + b * x1 + c * x2 + d * x3, a * y0 + b * y1 + c * y2 + d * y3);
            }
        }
    }
}
