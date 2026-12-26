#nullable enable
using System.Collections.Generic;

namespace DripSharp.PdfCarton.Text;

/// <summary>
/// The places on a page where one piece of text was drawn, used to skip text
/// that is drawn again on (almost) the same place. Java PDFBox keeps a tree of
/// trees here and creates views of them for every glyph; this keeps the points
/// in order in arrays, and looking one up allocates nothing.
/// </summary>
internal sealed class GlyphPositions
{
    private const int MaxChunk = 256;

    // Ordered by x, then y, over all chunks. No chunk is empty.
    private readonly List<Chunk> chunks = new(1);

    /// <summary>
    /// Whether there is a point with x - tolerance ≤ px &lt; x + tolerance, and the same for y.
    /// </summary>
    internal bool HasNear(float x, float y, float tolerance)
    {
        float left = x - tolerance;
        float right = x + tolerance;
        float bottom = y - tolerance;
        float top = y + tolerance;
        // Also false for NaN.
        if (!(left < right) || !(bottom < top) || chunks.Count == 0)
            return false;
        Find(left, float.NegativeInfinity, out int chunk, out int index);
        while (chunk < chunks.Count)
        {
            Point point = chunks[chunk].Points[index];
            if (!(point.X < right))
                return false;
            if (point.Y < bottom || float.IsNaN(point.Y))
            {
                float column = point.X;
                Find(column, bottom, out chunk, out index);
                if (chunk == chunks.Count)
                    return false;
                point = chunks[chunk].Points[index];
                if (point.X != column)
                    continue;
            }
            if (point.Y < top)
                return true;
            // Every other point with this x is too high as well.
            float passed = point.X;
            Next(ref chunk, ref index);
            if (chunk < chunks.Count && chunks[chunk].Points[index].X == passed)
            {
                Find(passed, float.PositiveInfinity, out chunk, out index);
                while (chunk < chunks.Count && chunks[chunk].Points[index].X == passed)
                    Next(ref chunk, ref index);
            }
        }
        return false;
    }

    /// <summary>Forgets every point but keeps the first array for new ones.</summary>
    internal void Clear()
    {
        if (chunks.Count > 1)
            chunks.RemoveRange(1, chunks.Count - 1);
        if (chunks.Count == 1)
            chunks[0].Count = 0;
    }

    internal void Add(float x, float y)
    {
        var point = new Point(x, y);
        if (chunks.Count == 0)
            chunks.Add(new Chunk(4));
        Find(x, y, out int chunkIndex, out int index);
        if (chunkIndex == chunks.Count)
        {
            chunkIndex--;
            index = chunks[chunkIndex].Count;
        }
        Chunk chunk = chunks[chunkIndex];
        if (index < chunk.Count && chunk.Points[index].CompareTo(x, y) == 0)
            return;
        if (chunk.Count == MaxChunk)
        {
            var upper = new Chunk(MaxChunk) { Count = MaxChunk / 2 };
            System.Array.Copy(chunk.Points, MaxChunk / 2, upper.Points, 0, MaxChunk / 2);
            chunk.Count = MaxChunk / 2;
            chunks.Insert(chunkIndex + 1, upper);
            if (index > MaxChunk / 2)
            {
                chunk = upper;
                index -= MaxChunk / 2;
            }
        }
        else if (chunk.Count == chunk.Points.Length)
        {
            System.Array.Resize(ref chunk.Points, chunk.Count * 2);
        }
        if (index < chunk.Count)
            System.Array.Copy(chunk.Points, index, chunk.Points, index + 1, chunk.Count - index);
        chunk.Points[index] = point;
        chunk.Count++;
    }

    // The first point at or after (x, y). After the last one, chunk is chunks.Count.
    private void Find(float x, float y, out int chunk, out int index)
    {
        int low = 0;
        int high = chunks.Count;
        while (low < high)
        {
            int middle = (low + high) >> 1;
            Chunk candidate = chunks[middle];
            if (candidate.Count == 0 || candidate.Points[candidate.Count - 1].CompareTo(x, y) < 0)
                low = middle + 1;
            else
                high = middle;
        }
        chunk = low;
        index = 0;
        if (chunk == chunks.Count)
            return;
        Point[] points = chunks[chunk].Points;
        high = chunks[chunk].Count;
        while (index < high)
        {
            int middle = (index + high) >> 1;
            if (points[middle].CompareTo(x, y) < 0)
                index = middle + 1;
            else
                high = middle;
        }
    }

    private void Next(ref int chunk, ref int index)
    {
        if (++index < chunks[chunk].Count)
            return;
        chunk++;
        index = 0;
    }

    private sealed class Chunk
    {
        internal Point[] Points;
        internal int Count;

        internal Chunk(int capacity) => Points = new Point[capacity];
    }

    private readonly struct Point
    {
        internal readonly float X;
        internal readonly float Y;

        internal Point(float x, float y)
        {
            X = x;
            Y = y;
        }

        internal int CompareTo(float x, float y)
        {
            int result = X.CompareTo(x);
            return result != 0 ? result : Y.CompareTo(y);
        }
    }
}
