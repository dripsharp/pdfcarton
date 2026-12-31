// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0
#nullable enable
using System;
using System.IO;
using DripSharp.PdfCarton;

namespace DripSharp.Runtime.Codecs.Jbig2;

/// <summary>How a region is drawn onto what is already there (T.88 7.4.1.5).</summary>
enum CombinationOperator {
    Or,
    And,
    Xor,
    Xnor,
    Replace,
}

/// <summary>A 1-bit image. Rows are packed from the high bit; 1 is black.</summary>
sealed class Jbig2Bitmap {
    // What drawing any image takes, however small, in pixels decoded.
    const int DrawWork = 4;

    internal readonly int Width;
    internal readonly int Stride;

    /// <summary>How many results of segments have this image; see <see cref="Jbig2Decoder" />.</summary>
    internal int Holders;

    internal Jbig2Bitmap(Jbig2Memory memory, int width, int height) {
        CheckSize(width, height);
        memory.Take(Jbig2Memory.BitmapSize(width, height));
        Width = width;
        Height = height;
        Stride = (int)(((long)width + 7) / 8);
        Data = new byte[Stride * height];
    }

    internal int Height { get; private set; }

    /// <summary>The rows, and after <see cref="Grow" /> maybe some more below them.</summary>
    internal byte[] Data { get; private set; }

    /// <summary>What the image counts for in <see cref="Jbig2Memory" />.</summary>
    internal long Size => Jbig2Memory.BitmapSize(0, 0) + Data.Length;

    /// <summary>Throws when an image, or the grid of a halftone, is too large.</summary>
    internal static void CheckSize(int width, int height) {
        if (width < 0 || height < 0 || (long)width * height > int.MaxValue) {
            throw new IOException($"JBIG2 image has an unsupported size of {width}x{height}.");
        }
        PdfCartonSettings.CheckImageSize(width, height);
    }

    /// <summary>The pixel, or 0 outside the image.</summary>
    internal int GetPixel(int x, int y) => (uint)x >= (uint)Width || (uint)y >= (uint)Height
        ? 0
        : Data[y * Stride + (x >> 3)] >> (7 - (x & 7)) & 1;

    internal void SetPixel(int x, int y) => Data[y * Stride + (x >> 3)] |= (byte)(0x80 >> (x & 7));

    /// <summary>Sets part of a row, up to but not including the last column.</summary>
    internal void SetPixels(int y, int from, int to) {
        while (from < to && ((from & 7) != 0 || to - from < 8)) {
            SetPixel(from++, y);
        }
        for (; to - from >= 8; from += 8) {
            Data[y * Stride + (from >> 3)] = 0xff;
        }
        while (from < to) {
            SetPixel(from++, y);
        }
    }

    internal void Fill(bool black) => Fill(black, 0);

    /// <summary>
    /// Adds rows of the given colour, which must be the same each time. A file can add a row
    /// at a time, so this makes room for twice as many as there were, up to the largest image.
    /// </summary>
    internal void Grow(Jbig2Memory memory, int height, bool black) {
        if (height <= Height) {
            return;
        }
        CheckSize(Width, height);
        if ((long)Stride * height > Data.Length) {
            var most =
                Math.Min(PdfCartonSettings.MaxImagePixels ?? int.MaxValue, int.MaxValue) / Width;
            var rows = (int)Math.Max(height, Math.Min(2L * Height, most));
            memory.Take(Jbig2Memory.BitmapSize(Width, rows));
            var data = Data;
            var filled = data.Length;
            Array.Resize(ref data, checked(Stride * rows));
            Data = data;
            Fill(black, filled);
        }
        Height = height;
    }

    /// <summary>Drops what <see cref="Grow" /> left below the last row.</summary>
    internal void Trim() {
        if (Data.Length != Stride * Height) {
            var data = Data;
            Array.Resize(ref data, Stride * Height);
            Data = data;
        }
    }

    void Fill(bool black, int from) {
        var value = (byte)(black ? 0xff : 0);
        for (var i = from; i < Data.Length; i++) {
            Data[i] = value;
        }
    }

    internal void CopyRow(int from, int to) =>
        Buffer.BlockCopy(Data, from * Stride, Data, to * Stride, Stride);

    internal Jbig2Bitmap Extract(Jbig2Memory memory, int x, int y, int width, int height) {
        var result = new Jbig2Bitmap(memory, width, height);
        result.Draw(memory, this, -(long)x, -(long)y, CombinationOperator.Replace);
        return result;
    }

    /// <summary>Draws another image with its top left corner at (x, y).</summary>
    internal void Draw(
        Jbig2Memory memory,
        Jbig2Bitmap source,
        long x,
        long y,
        CombinationOperator combination
    ) {
        var left = (int)Math.Max(0, x);
        var right = (int)Math.Min(Width, x + source.Width);
        var top = (int)Math.Max(0, y);
        var bottom = (int)Math.Min(Height, y + source.Height);
        if (left >= right || top >= bottom) {
            memory.Work(DrawWork);
            return;
        }
        var firstByte = left >> 3;
        var lastByte = (right - 1) >> 3;
        memory.Work(DrawWork + (long)(bottom - top) * (lastByte - firstByte + 1));
        var firstMask = 0xff >> (left & 7);
        var lastMask = 0xff << (7 - ((right - 1) & 7)) & 0xff;
        for (var row = top; row < bottom; row++) {
            var sourceRow = (int)(row - y) * source.Stride;
            var target = row * Stride;
            for (var i = firstByte; i <= lastByte; i++) {
                var mask = (i == firstByte ? firstMask : 0xff) & (i == lastByte ? lastMask : 0xff);
                var bits = source.EightPixels(sourceRow, i * 8L - x);
                var old = Data[target + i];
                var drawn = combination switch {
                    CombinationOperator.Or => old | bits,
                    CombinationOperator.And => old & bits,
                    CombinationOperator.Xor => old ^ bits,
                    CombinationOperator.Xnor => ~(old ^ bits),
                    _ => bits,
                };
                Data[target + i] = (byte)(old & ~mask | drawn & mask);
            }
        }
    }

    // Eight pixels of a row starting at any x; those outside the row can be anything.
    int EightPixels(int row, long x) {
        var index = (int)(x >> 3);
        var shift = (int)(x & 7);
        var high = index >= 0 && index < Stride ? Data[row + index] : 0;
        if (shift == 0) {
            return high;
        }
        var low = index + 1 >= 0 && index + 1 < Stride ? Data[row + index + 1] : 0;
        return (high << 8 | low) >> (8 - shift) & 0xff;
    }
}
