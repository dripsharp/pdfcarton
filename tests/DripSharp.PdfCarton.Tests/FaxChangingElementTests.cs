// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

using System.Diagnostics;
using System.Text;
using DripSharp.PdfCarton.Filters;
using Xunit;

namespace DripSharp.PdfCarton.Tests;

// The search of a fax decoder for the next change in the row above.
public sealed class FaxChangingElementTests {
    const string V0 = "1";
    const string VL3 = "0000010";
    const string Pass = "0001";

    // From 3 columns to the left of the change above to 3 to the right.
    static readonly string[] VerticalCodes = [VL3, "000010", "010", V0, "011", "000011", "0000011"];

    // No change of the first row is right of the current column in the second, so each code searched
    // all or half of the first row. That took about a minute.
    [Theory]
    [InlineData(VL3, Pass, VL3)]
    [InlineData(VL3, V0, Pass)]
    [InlineData(VL3, Pass, Pass)]
    public void ManyCodesWithNoChangeToTheirRightAreDecodedInLinearTime(
        string firstRow,
        string endOfFirstRow,
        string secondRow
    ) {
        const int count = 500_000;
        TimeDecoding(firstRow, endOfFirstRow, secondRow, 1000);

        var time = TimeDecoding(firstRow, endOfFirstRow, secondRow, count);

        Assert.InRange(time.TotalSeconds, 0, 20);
    }

    static TimeSpan TimeDecoding(string firstRow, string end, string secondRow, int count) {
        const int columns = 8_000_000;
        var bits = new StringBuilder();
        bits.Insert(0, firstRow, count).Append(end).Append(V0);
        for (var i = 0; i < count; i++) {
            bits.Append(secondRow);
        }
        var data = Pack(bits);
        var watch = Stopwatch.StartNew();
        Decode(data, columns, 2);
        return watch.Elapsed;
    }

    // The changes of these rows jump back and forth. The codes are picked, and the pixels worked
    // out, with a search of the whole row above.
    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    public void RowsWithUnorderedChangesAreDecodedAsWithAFullSearch(uint seed) {
        const int columns = 2000;
        const int rows = 200;
        var random = seed;
        int Next(int count) {
            random = random * 1664525 + 1013904223;
            return (int)((random >> 16) % count);
        }
        var bits = new StringBuilder();
        var expected = new byte[columns / 8 * rows];
        List<int> above = [];
        for (var row = 0; row < rows; row++) {
            List<int> changes = [];
            var length = Next(600);
            var column = 0;
            var white = true;
            var last = 0;
            var refused = 0;
            while (column < columns) {
                var start = (last & -2) + (white ? 0 : 1);
                start = start > 2 ? start - 2 : start;
                var found = start;
                if (column != 0) {
                    while (found < above.Count && above[found] <= column) {
                        found += 2;
                    }
                    found = found < above.Count ? found : -1;
                }
                var kind = Next(12);
                var shift = kind < 7 ? kind - 3 : 0;
                var reached = kind switch {
                    < 9 => (found >= 0 && found < above.Count ? above[found] : columns) + shift,
                    9 => found + 1 < above.Count ? above[found + 1] : columns,
                    _ => column + 5,
                };
                // Near their end, most rows go back until they have enough changes.
                if (reached >= columns && changes.Count < length && refused < 50) {
                    refused++;
                    continue;
                }
                refused = 0;
                if (column != 0 && found >= 0 && kind < 10) {
                    last = found;
                }
                if (kind < 9) {
                    bits.Append(VerticalCodes[shift + 3]);
                    changes.Add(reached);
                    white = !white;
                } else if (kind == 9) {
                    bits.Append(Pass);
                } else {
                    // A white and a black run of 2 and 3, or a black and a white one of 3 and 2.
                    bits.Append("001").Append(white ? "0111" + "10" : "10" + "0111");
                    changes.Add(column + (white ? 2 : 3));
                    changes.Add(reached);
                }
                column = reached;
            }
            Paint(changes, expected.AsSpan(columns / 8 * row, columns / 8));
            above = changes;
        }

        Assert.Equal(expected, Decode(Pack(bits), columns, rows));
    }

    static void Paint(List<int> changes, Span<byte> row) {
        var painted = 0;
        for (var i = 0; i <= changes.Count; i++) {
            var end = i < changes.Count ? Math.Min(changes[i], row.Length * 8) : row.Length * 8;
            for (; painted < end; painted++) {
                if (i % 2 == 1) {
                    row[painted / 8] |= (byte)(0x80 >> (painted % 8));
                }
            }
        }
    }

    static byte[] Decode(byte[] data, int columns, int rows) {
        using var fax = new CCITTFaxDecoderStream(
            new MemoryStream(data),
            columns,
            TIFFExtension.CompressionCcittT6,
            0,
            false
        );
        var decoded = new byte[(columns + 7) / 8 * rows];
        for (var i = 0; i < decoded.Length; ) {
            i += fax.ReadBytes(decoded, i, decoded.Length - i);
        }
        return decoded;
    }

    static byte[] Pack(StringBuilder bits) {
        var text = bits.ToString();
        var data = new byte[(text.Length + 7) / 8];
        for (var i = 0; i < text.Length; i++) {
            if (text[i] == '1') {
                data[i / 8] |= (byte)(0x80 >> (i % 8));
            }
        }
        return data;
    }
}
