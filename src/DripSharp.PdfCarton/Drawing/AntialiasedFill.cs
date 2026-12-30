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

    // The most crossings gathered at once (rows of a taller path go in
    // bands; one row takes what it needs), and the largest scratch arrays
    // and mask buffer kept for the next Mask on a thread.
    const int CrossingBudget = 1 << 16;
    const int KeptScratchLength = 1 << 16;

    [ThreadStatic]
    static int[]? cover;

    [ThreadStatic]
    static int[]? delta;

    // Rows with this many cells, more than most glyphs have, are searched for
    // runs of cells alike, between the lines of a border or a table, say.
    const int WideRow = 64;

    [ThreadStatic]
    static Edge[]? edges;

    [ThreadStatic]
    static int[]? sampleCounts;

    [ThreadStatic]
    static int[]? sampleStarts;

    [ThreadStatic]
    static long[]? crossings;

    [ThreadStatic]
    static int[]? edgeKeys;

    [ThreadStatic]
    static int[]? edgeOrder;

    [ThreadStatic]
    static int[]? activeEdges;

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
    // EndSample (indices from bounds' top, set by Mask).
    struct Edge {
        public double X0, Y0, X1, Y1, Slope;
        public int Winding, FirstSample, EndSample;
    }

    // The Java 2D coverage of a device-space path within bounds, one byte a
    // pixel in rows of bounds' width from its top-left corner, or null when
    // the path covers no pixel there. The buffer may be longer than the
    // mask; it is handed back with Return once drawn. Inverse fill types are
    // not handled.
    // Each edge's crossings are gathered by subscanline (a counting sort),
    // each as its x in 1/256 pixel and its direction; a subscanline's few
    // crossings are then sorted by that x. Crossings at the same quantized x
    // may come in any order: the spans between them are empty, and a span
    // they split adds up to the same cover. A page fills thousands of glyphs
    // at most, too few for tiered compilation to reach these loops, so they
    // are optimized from the first call (512 is
    // MethodImplOptions.AggressiveOptimization, which netstandard2.0 lacks).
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
        var count = Flatten(ref segments, top, bottom);
        if (count == 0) {
            return null;
        }
        try {
            return Scan(edges!, count, evenOdd, top, left, right - left, bottom - top);
        } finally {
            // A large path's scratch does not outlive it.
            if (sampleCounts?.Length > KeptScratchLength) {
                sampleCounts = null;
            }
            if (sampleStarts?.Length > KeptScratchLength) {
                sampleStarts = null;
            }
            if (crossings?.Length > CrossingBudget) {
                crossings = null;
            }
            if (edges?.Length > KeptScratchLength) {
                edges = null;
            }
            if (edgeKeys?.Length > KeptScratchLength) {
                edgeKeys = null;
            }
            if (edgeOrder?.Length > KeptScratchLength) {
                edgeOrder = null;
            }
            if (activeEdges?.Length > KeptScratchLength) {
                activeEdges = null;
            }
            if (cover?.Length > KeptScratchLength) {
                cover = null;
            }
            if (delta?.Length > KeptScratchLength) {
                delta = null;
            }
        }
    }

    [MethodImpl((MethodImplOptions)512)]
    static byte[]? Scan(
        Edge[] list,
        int count,
        bool evenOdd,
        int top,
        int left,
        int width,
        int height
    ) {
        var samples = height * Subscanlines;
        // The crossings of each subscanline, from a difference array.
        var perSample = sampleCounts = Grow(sampleCounts, samples + 1);
        Array.Clear(perSample, 0, samples + 1);
        long total = 0;
        var spanning = 0;
        for (var index = 0; index < count; index++) {
            ref var edge = ref list[index];
            edge.FirstSample = FirstSampleFrom(edge.Y0, top, samples);
            edge.EndSample = FirstSampleFrom(edge.Y1, top, samples);
            if (edge.EndSample <= edge.FirstSample) {
                continue;
            }
            perSample[edge.FirstSample]++;
            perSample[edge.EndSample]--;
            total += edge.EndSample - edge.FirstSample;
            spanning++;
        }
        if (total < 2) {
            return null;
        }
        var running = 0;
        for (var sample = 0; sample < samples; sample++) {
            running += perSample[sample];
            perSample[sample] = running;
        }
        // More crossings than the budget come in bands of rows, each from
        // the edges that reach it, taken in order of their first subscanline.
        var banded = total > CrossingBudget;
        int[]? order = null, active = null;
        if (banded) {
            var keys = edgeKeys = Grow(edgeKeys, spanning);
            order = edgeOrder = Grow(edgeOrder, spanning);
            active = activeEdges = Grow(activeEdges, spanning);
            var kept = 0;
            for (var index = 0; index < count; index++) {
                if (list[index].EndSample <= list[index].FirstSample) {
                    continue;
                }
                keys[kept] = list[index].FirstSample;
                order[kept++] = index;
            }
            Array.Sort(keys, order, 0, spanning);
        }

        var cover = AntialiasedFill.cover = Grow(AntialiasedFill.cover, width + 1);
        var delta = AntialiasedFill.delta = Grow(AntialiasedFill.delta, width + 1);
        Array.Clear(cover, 0, width + 1);
        Array.Clear(delta, 0, width + 1);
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
        var origin = left * 256;
        var any = false;
        int nextEdge = 0, activeCount = 0;
        for (var bandTop = 0; bandTop < height; ) {
            PageBudget.Check();
            // Rows [bandTop, bandBottom) whose crossings fit the budget.
            var bandTotal = RowCrossings(perSample, bandTop);
            var bandBottom = bandTop + 1;
            while (bandBottom < height) {
                var more = RowCrossings(perSample, bandBottom);
                if (bandTotal + more > CrossingBudget) {
                    break;
                }
                bandTotal += more;
                bandBottom++;
            }
            int firstSample = bandTop * Subscanlines, endSample = bandBottom * Subscanlines;
            if (bandTotal < 2) {
                bandTop = bandBottom;
                continue;
            }
            var starts = sampleStarts = Grow(sampleStarts, endSample - firstSample);
            var position = 0;
            for (var sample = firstSample; sample < endSample; sample++) {
                starts[sample - firstSample] = position;
                position += perSample[sample];
            }
            var sorted = crossings = Grow(crossings, position);
            if (!banded) {
                for (var index = 0; index < count; index++) {
                    Gather(
                        ref list[index],
                        firstSample,
                        endSample,
                        starts,
                        sorted,
                        top,
                        minimum,
                        maximum,
                        origin
                    );
                }
            } else {
                while (nextEdge < spanning && list[order![nextEdge]].FirstSample < endSample) {
                    active![activeCount++] = order[nextEdge++];
                }
                var kept = 0;
                for (var index = 0; index < activeCount; index++) {
                    ref var edge = ref list[active![index]];
                    if (edge.EndSample <= firstSample) {
                        continue;
                    }
                    active[kept++] = active[index];
                    Gather(
                        ref edge,
                        firstSample,
                        endSample,
                        starts,
                        sorted,
                        top,
                        minimum,
                        maximum,
                        origin
                    );
                }
                activeCount = kept;
            }
            // starts[i] is now where subscanline firstSample + i + 1 begins.

            for (var row = bandTop; row < bandBottom; row++) {
                // The cells this row's spans touched: the rest stay clear.
                int touchedFrom = int.MaxValue, touchedTo = -1;
                for (var sub = 0; sub < Subscanlines; sub++) {
                    var local = row * Subscanlines + sub - firstSample;
                    var first = local == 0 ? 0 : starts[local - 1];
                    var end = starts[local];
                    if (end - first < 2) {
                        continue;
                    }
                    SortCrossings(sorted, first, end);
                    var winding = 0;
                    var start = 0;
                    for (var index = first; index < end; index++) {
                        var crossing = sorted[index];
                        var wasInside = evenOdd ? (winding & 1) != 0 : winding != 0;
                        winding += (crossing & 1) != 0 ? 1 : -1;
                        var inside = evenOdd ? (winding & 1) != 0 : winding != 0;
                        if (inside == wasInside) {
                            continue;
                        }
                        if (inside) {
                            start = (int)(crossing >> 1);
                            continue;
                        }
                        int from = start, to = (int)(crossing >> 1);
                        if (to <= from) {
                            continue;
                        }
                        int firstCell = from >> 8, lastCell = to >> 8;
                        if (firstCell < touchedFrom) {
                            touchedFrom = firstCell;
                        }
                        if (lastCell > touchedTo) {
                            touchedTo = lastCell;
                        }
                        if (firstCell == lastCell) {
                            cover[firstCell] += to - from;
                            continue;
                        }
                        cover[firstCell] += 256 - (from & 255);
                        delta[firstCell + 1] += 256;
                        delta[lastCell] -= 256;
                        cover[lastCell] += to & 255;
                    }
                }
                if (touchedTo < 0) {
                    continue;
                }
                any = true;
                var last = Math.Min(touchedTo, width - 1);
                var cells = mask.AsSpan(row * width, last + 1);
                if (last - touchedFrom >= WideRow) {
                    ResolveWide(cells, touchedFrom, cover, delta);
                    // Past the last cell, a span may still have ended.
                    cover[width] = delta[width] = 0;
                } else {
                    var run = 0;
                    for (var x = touchedFrom; x < cells.Length; x++) {
                        run += delta[x];
                        cells[x] = (byte)(((run + cover[x]) * 255 + 512) >> 11);
                    }
                    Array.Clear(cover, touchedFrom, touchedTo - touchedFrom + 1);
                    Array.Clear(delta, touchedFrom, touchedTo - touchedFrom + 1);
                }
            }
            bandTop = bandBottom;
        }
        if (!any) {
            Return(mask);
            return null;
        }
        return mask;
    }

    // Turns the cover of a row's cells from start into bytes and clears it, as
    // Scan does for a narrow row, but the cells between two edges, which are
    // alike, at once.
    [MethodImpl((MethodImplOptions)512)]
    static void ResolveWide(Span<byte> cells, int start, int[] cover, int[] delta) {
        var run = 0;
        for (var x = start; x < cells.Length; ) {
            if ((delta[x] | cover[x]) != 0) {
                run += delta[x];
                cells[x] = (byte)(((run + cover[x]) * 255 + 512) >> 11);
                cover[x] = delta[x] = 0;
                x++;
                continue;
            }
            var end = x + 1;
            while (end <= cells.Length - Vector<int>.Count
                && Vector.EqualsAll(
                    new Vector<int>(delta, end) | new Vector<int>(cover, end),
                    Vector<int>.Zero
                )
            ) {
                end += Vector<int>.Count;
            }
            if (run != 0) {
                cells.Slice(x, end - x).Fill((byte)((run * 255 + 512) >> 11));
            }
            x = end;
        }
    }

    [MethodImpl((MethodImplOptions)512)]
    static long RowCrossings(int[] perSample, int row) {
        long sum = 0;
        for (var sample = row * Subscanlines; sample < (row + 1) * Subscanlines; sample++) {
            sum += perSample[sample];
        }
        return sum;
    }

    // Puts edge's crossings of subscanlines [firstSample, endSample) at
    // their subscanline's next free place in sorted, x in 1/256 pixel from
    // the mask's left side doubled, plus one going down.
    [MethodImpl((MethodImplOptions)512)]
    static void Gather(
        ref Edge edge,
        int firstSample,
        int endSample,
        int[] starts,
        long[] sorted,
        int top,
        double minimum,
        double maximum,
        int origin
    ) {
        var direction = edge.Winding > 0 ? 1L : 0L;
        var sample = Math.Max(edge.FirstSample, firstSample);
        var end = Math.Min(edge.EndSample, endSample);
        // SampleY of each: sums of sixteenths, which a double holds exactly.
        var y = SampleY(top, sample);
        double fromX = edge.X0, fromY = edge.Y0, slope = edge.Slope;
        for (sample -= firstSample, end -= firstSample; sample < end; sample++, y += 1.0 / Subscanlines) {
            var x = fromX + (y - fromY) * slope;
            sorted[starts[sample]++] =
                ((long)(Quantize(x, minimum, maximum) - origin) << 1) | direction;
        }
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
            while (end <= coverage.Length - 8
                && MemoryMarshal.Read<ulong>(coverage.Slice(end)) == eight
            ) {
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
            var target =
                new Span<byte>(pixels, (bounds.Top + row) * rowBytes + bounds.Left, width);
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
            var target =
                new Span<byte>(pixels, (bounds.Top + row) * rowBytes + bounds.Left, width);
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
        while (count <= coverage.Length - 8
            && MemoryMarshal.Read<ulong>(coverage.Slice(count)) == 0
        ) {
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
        var scaled = Math.Ceiling(x * 256 - 0.5);
        return (int)(scaled < minimum
                ? minimum
                : scaled > maximum
                    ? maximum
                    : scaled
        );
    }

    // Insertion sort for the few crossings of most subscanlines; a path
    // with many edges on one (a long zigzag, say) is sorted in n log n.
    static void SortCrossings(long[] values, int first, int end) {
        if (end - first > 32) {
            Array.Sort(values, first, end - first);
            return;
        }
        for (var index = first + 1; index < end; index++) {
            var value = values[index];
            var position = index - 1;
            while (position >= first && values[position] > value) {
                values[position + 1] = values[position];
                position--;
            }
            values[position + 1] = value;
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
    // reach the sample rows of [top, bottom); returns how many are in edges.
    // It and its hot local functions are optimized from the first call, as
    // Mask is.
    [MethodImpl((MethodImplOptions)512)]
    static int Flatten<T>(ref T segments, int top, int bottom)
        where T : struct, ISegments {
        edges ??= new Edge[64];
        var count = 0;
        var points = verbPoints ??= new SKPoint[4];
        double startX = 0, startY = 0, x = 0, y = 0;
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
            var winding = 1;
            if (fromY > toY) {
                (fromX, fromY, toX, toY) = (toX, toY, fromX, fromY);
                winding = -1;
            }
            if (toY <= top || fromY >= bottom) {
                return;
            }
            if (count == edges!.Length) {
                Array.Resize(ref edges, count * 2);
            }
            edges[count++] = new Edge {
                X0 = fromX,
                Y0 = fromY,
                X1 = toX,
                Y1 = toY,
                Slope = (toX - fromX) / (toY - fromY),
                Winding = winding,
            };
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

            [MethodImpl((MethodImplOptions)512)]
            (double X, double Y) Point(int numerator) {
                var t = (double)numerator / unit;
                var s = 1 - t;
                double a = s * s * s, b = 3 * s * s * t, c = 3 * s * t * t, d = t * t * t;
                return (a * x0 + b * x1 + c * x2 + d * x3, a * y0 + b * y1 + c * y2 + d * y3);
            }
        }
    }
}
