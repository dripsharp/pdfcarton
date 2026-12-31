// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0
#nullable enable
using System;
using DripSharp.PdfCarton;

namespace DripSharp.Runtime.Codecs.Jbig2;

/// <summary>
/// Decodes arithmetic-coded pixels, either from scratch (T.88 6.2) or as changes to
/// another image (6.3). Each pixel's context is made of pixels decoded before it.
/// </summary>
static class RegionDecoder {
    // The context for the bit that says a row repeats the one above, by template.
    static readonly int[] RepeatContext = [0x9B25, 0x0795, 0x00E5, 0x0195];

    // Where the movable context pixels normally are, as x, y pairs, and their bits.
    static readonly byte[][] UsualPixels = [
        [3, 0xFF, 0xFD, 0xFF, 2, 0xFE, 0xFE, 0xFE],
        [3, 0xFF],
        [2, 0xFF],
        [2, 0xFF],
    ];
    static readonly int[][] MovableBits = [
        [4, 10, 11, 15],
        [3],
        [2],
        [4],
    ];

    // What a row takes, however short, in pixels decoded.
    const int RowWork = 8;

    // Refining a pixel takes longer than decoding one.
    const int RefinementWork = 2;

    /// <summary>What decoding an image takes, for <see cref="Jbig2Memory.Work" />.</summary>
    internal static long WorkFor(int width, int height) => ((long)width + RowWork) * height;

    /// <summary>How many contexts a template needs.</summary>
    internal static int ContextCount(int template) => template switch {
        0 => 1 << 16,
        1 => 1 << 13,
        _ => 1 << 10,
    };

    internal static int RefinementContextCount(int template) => template == 0 ? 1 << 13 : 1 << 10;

    /// <summary>Reads the positions of the movable context pixels.</summary>
    internal static byte[] ReadMovablePixels(Jbig2Reader reader, int template) {
        var pixels = new byte[UsualPixels[template].Length];
        for (var i = 0; i < pixels.Length; i++) {
            pixels[i] = (byte)reader.ReadSignedByte();
        }
        return pixels;
    }

    internal static Jbig2Bitmap Decode(
        Jbig2Memory memory,
        ArithmeticDecoder decoder,
        byte[] contexts,
        int template,
        byte[] movablePixels,
        int width,
        int height,
        bool repeatsRows = false,
        Jbig2Bitmap? skip = null
    ) {
        var bitmap = new Jbig2Bitmap(memory, width, height);
        memory.Work(WorkFor(width, height));
        var usual = UsualPixels[template];
        // Bits of the context that do not come from the usual places.
        var moved = 0;
        for (var i = 0; i < MovableBits[template].Length; i++) {
            if (movablePixels[2 * i] != usual[2 * i] || movablePixels[2 * i + 1] != usual[2 * i + 1]) {
                moved |= 1 << MovableBits[template][i];
            }
        }

        // A context is some pixels from two rows up, then from the row above, then
        // from this row. For each: how many pixels, and how far right of x they reach.
        var (count2, right2, count1, right1, count0) = template switch {
            0 => (5, 2, 7, 3, 4),
            1 => (4, 2, 6, 3, 3),
            2 => (3, 1, 5, 2, 2),
            _ => (0, 0, 6, 2, 4),
        };
        var (mask2, mask1, mask0) = ((1 << count2) - 1, (1 << count1) - 1, (1 << count0) - 1);
        var data = bitmap.Data;
        var stride = bitmap.Stride;
        var repeats = false;
        for (var y = 0; y < height; y++) {
            PageBudget.Check();
            if (repeatsRows) {
                repeats ^= decoder.DecodeBit(contexts, RepeatContext[template]) == 1;
                if (repeats) {
                    if (y > 0) {
                        bitmap.CopyRow(y - 1, y);
                    }
                    continue;
                }
            }
            int row2 = 0, row1 = 0, row0 = 0;
            for (var x = 0; x < right2; x++) {
                row2 = row2 << 1 | bitmap.GetPixel(x, y - 2);
            }
            for (var x = 0; x < right1; x++) {
                row1 = row1 << 1 | bitmap.GetPixel(x, y - 1);
            }
            var row = y * stride;
            for (var x = 0; x < width; x++) {
                var ahead = x + right2;
                if (count2 > 0) {
                    row2 = (row2 << 1
                            | (y > 1 && ahead < width
                                    ? data[row - 2 * stride + (ahead >> 3)] >> (7 - (ahead & 7)) & 1
                                    : 0
                            )
                        ) & mask2;
                }
                ahead = x + right1;
                row1 = (row1 << 1
                        | (y > 0 && ahead < width
                                ? data[row - stride + (ahead >> 3)] >> (7 - (ahead & 7)) & 1
                                : 0
                        )
                    ) & mask1;
                var pixel = 0;
                if (skip == null || skip.GetPixel(x, y) == 0) {
                    var context = (row2 << count1 | row1) << count0 | row0;
                    if (moved != 0) {
                        context &= ~moved;
                        for (var i = 0; i < MovableBits[template].Length; i++) {
                            if ((moved >> MovableBits[template][i] & 1) != 0) {
                                context |= bitmap.GetPixel(
                                        x + (sbyte)movablePixels[2 * i],
                                        y + (sbyte)movablePixels[2 * i + 1]
                                    ) << MovableBits[template][i];
                            }
                        }
                    }
                    pixel = decoder.DecodeBit(contexts, context);
                    if (pixel == 1) {
                        data[row + (x >> 3)] |= (byte)(0x80 >> (x & 7));
                    }
                }
                row0 = (row0 << 1 | pixel) & mask0;
            }
        }
        return bitmap;
    }

    /// <summary>
    /// Decodes an image as changes to a reference image, whose top left corner is at
    /// (dx, dy) in the new one.
    /// </summary>
    internal static Jbig2Bitmap Refine(
        Jbig2Memory memory,
        ArithmeticDecoder decoder,
        byte[] contexts,
        int template,
        byte[] movablePixels,
        int width,
        int height,
        Jbig2Bitmap reference,
        int dx,
        int dy,
        bool predictsRows = false
    ) {
        var bitmap = new Jbig2Bitmap(memory, width, height);
        memory.Work(WorkFor(width, height) * RefinementWork);
        var predicts = false;
        for (var y = 0; y < height; y++) {
            PageBudget.Check();
            if (predictsRows) {
                predicts ^= decoder.DecodeBit(contexts, template == 0 ? 0x100 : 0x80) == 1;
            }
            var ry = y - dy;
            for (var x = 0; x < width; x++) {
                var rx = x - dx;
                // The reference's pixels around this one, from bottom right to top left.
                var below = reference.GetPixel(rx + 1, ry + 1)
                    | reference.GetPixel(rx, ry + 1) << 1
                    | reference.GetPixel(rx - 1, ry + 1) << 2;
                var level = reference.GetPixel(rx + 1, ry)
                    | reference.GetPixel(rx, ry) << 1
                    | reference.GetPixel(rx - 1, ry) << 2;
                var over = reference.GetPixel(rx + 1, ry - 1)
                    | reference.GetPixel(rx, ry - 1) << 1
                    | reference.GetPixel(rx - 1, ry - 1) << 2;
                int pixel;
                if (predicts && below == level && level == over && level is 0 or 7) {
                    pixel = level & 1;
                } else {
                    var before = bitmap.GetPixel(x - 1, y)
                        | bitmap.GetPixel(x + 1, y - 1) << 1
                        | bitmap.GetPixel(x, y - 1) << 2;
                    var context = template == 0
                        ? before
                            | bitmap.GetPixel(
                                x + (sbyte)movablePixels[0],
                                y + (sbyte)movablePixels[1]
                            ) << 3
                            | below << 4
                            | level << 7
                            | (over & 3) << 10
                            | reference.GetPixel(
                                rx + (sbyte)movablePixels[2],
                                ry + (sbyte)movablePixels[3]
                            ) << 12
                        : before
                            | bitmap.GetPixel(x - 1, y - 1) << 3
                            | (below & 3) << 4
                            | level << 6
                            | (over >> 1 & 1) << 9;
                    pixel = decoder.DecodeBit(contexts, context);
                }
                if (pixel == 1) {
                    bitmap.SetPixel(x, y);
                }
            }
        }
        return bitmap;
    }

    /// <summary>Reads the movable pixels for <see cref="Refine" />, which only template 0 has.</summary>
    internal static byte[] ReadRefinementPixels(Jbig2Reader reader, int template) {
        var pixels = new byte[] { 0xFF, 0xFF, 0xFF, 0xFF };
        if (template == 0) {
            for (var i = 0; i < pixels.Length; i++) {
                pixels[i] = (byte)reader.ReadSignedByte();
            }
        }
        return pixels;
    }
}
