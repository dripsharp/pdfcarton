// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0
#nullable enable
using System;
using System.IO;
using DripSharp.PdfCarton;
using DripSharp.PdfCarton.Filters;

namespace DripSharp.Runtime.Codecs.Jbig2;

/// <summary>Reads images coded like Group 4 faxes (ITU-T T.6), as T.88 6.2.6 uses them.</summary>
static class MmrDecoder {
    const int LongestRunCode = 13;

    // Run length by code, with a leading 1 bit marking the code's length, or -1.
    static readonly short[] BlackRuns =
        Runs(CCITTFaxDecoderStream.BLACK_CODES, CCITTFaxDecoderStream.BLACK_RUN_LENGTHS, 2);
    static readonly short[] WhiteRuns =
        Runs(CCITTFaxDecoderStream.WhiteCodes, CCITTFaxDecoderStream.WhiteRunLengths, 4);

    static short[] Runs(short[][] codes, short[][] lengths, int shortest) {
        var runs = new short[1 << (LongestRunCode + 1)];
        for (var i = 0; i < runs.Length; i++) {
            runs[i] = -1;
        }
        for (var i = 0; i < codes.Length; i++)
        for (var j = 0; j < codes[i].Length; j++) {
            runs[1 << (i + shortest) | (ushort)codes[i][j]] = lengths[i][j];
        }
        return runs;
    }

    const int Horizontal = int.MaxValue;
    const int Pass = int.MinValue;

    /// <summary>Decodes an image and leaves the reader at the byte after it.</summary>
    internal static Jbig2Bitmap Decode(
        Jbig2Memory memory,
        Jbig2Reader reader,
        int width,
        int height
    ) {
        var bitmap = new Jbig2Bitmap(memory, width, height);
        // Pixels are set eight at a time, and each code takes a bit of the data at least.
        memory.Work(RegionDecoder.WorkFor(width / 8, height));
        // The columns where the colour changes on the row above and on this one. Rows
        // start white, so changes at even indexes are to black.
        var rowLength = width + 5L;
        if (rowLength > CCITTFaxDecoderStream.LongestArray) {
            throw new IOException($"JBIG2 fax image is too wide: {width}.");
        }
        // Without rows, the size of the bitmap does not limit the width.
        var rowBytes = 2 * sizeof(int) * rowLength;
        memory.Take(rowBytes);
        var above = new int[rowLength];
        var changes = new int[rowLength];
        above[0] = above[1] = above[2] = width;
        for (var y = 0; y < height; y++) {
            PageBudget.Check();
            var count = 0;
            var black = false;
            var next = 0;
            // The names a0, b1 and b2 are T.6's. A row starts just left of its first pixel.
            var a0 = -1;
            while (a0 < width) {
                // b1 is the first change above, right of a0, to the other colour.
                next = Math.Max(0, next - 1);
                while (above[next] < width && (above[next] <= a0 || (next & 1) != (black ? 1 : 0))) {
                    next++;
                }
                var b1 = above[next];
                var from = Math.Max(a0, 0);
                if (count + 5 > changes.Length) {
                    throw new IOException("JBIG2 data has too many fax codes in a row.");
                }
                switch (ReadMode(reader)) {
                    case Pass:
                        a0 = b1 < width ? above[next + 1] : width;
                        if (black) {
                            bitmap.SetPixels(y, from, a0);
                        }
                        break;
                    case Horizontal:
                        var middle = (long)from + ReadRun(reader, black);
                        var end = middle + ReadRun(reader, !black);
                        if (end > width) {
                            throw new IOException("JBIG2 data has a fax run that is too long.");
                        }
                        bitmap.SetPixels(
                            y,
                            black ? from : (int)middle,
                            black ? (int)middle : (int)end
                        );
                        changes[count++] = (int)middle;
                        changes[count++] = a0 = (int)end;
                        break;
                    case var offset:
                        a0 = b1 + offset;
                        if (a0 < from || a0 > width) {
                            throw new IOException("JBIG2 data has a fax code outside its row.");
                        }
                        if (black) {
                            bitmap.SetPixels(y, from, a0);
                        }
                        changes[count++] = a0;
                        black = !black;
                        break;
                }
            }
            changes[count] = changes[count + 1] = changes[count + 2] = width;
            (above, changes) = (changes, above);
        }
        // An end-of-block code (000000000001 twice) may follow the last row.
        if (reader.PeekBits(24) == 0x001001) {
            reader.ReadBits(24);
        }
        reader.Align();
        memory.Release(rowBytes);
        return bitmap;
    }

    // Horizontal, Pass, or where this row's change is relative to b1.
    static int ReadMode(Jbig2Reader reader) {
        if (reader.ReadBit() == 1) {
            return 0;
        }
        if (reader.ReadBit() == 1) {
            return reader.ReadBit() == 1 ? 1 : -1;
        }
        if (reader.ReadBit() == 1) {
            return Horizontal;
        }
        if (reader.ReadBit() == 1) {
            return Pass;
        }
        if (reader.ReadBit() == 1) {
            return reader.ReadBit() == 1 ? 2 : -2;
        }
        if (reader.ReadBit() == 1) {
            return reader.ReadBit() == 1 ? 3 : -3;
        }
        throw new IOException("JBIG2 data has an unknown fax code.");
    }

    static int ReadRun(Jbig2Reader reader, bool black) {
        var runs = black ? BlackRuns : WhiteRuns;
        var total = 0;
        while (true) {
            var code = 1;
            int run;
            do {
                code = code << 1 | reader.ReadBit();
                if (code >= runs.Length) {
                    throw new IOException("JBIG2 data has an unknown fax run.");
                }
                run = runs[code];
            } while (run < 0);
            total += run;
            if (run < 64) {
                return total;
            }
            if (total > int.MaxValue / 2) {
                throw new IOException("JBIG2 data has an invalid fax run.");
            }
        }
    }
}
