// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0
#nullable enable
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace DripSharp.Runtime.Codecs.Jbig2;

/// <summary>A table of Huffman-coded number ranges (T.88 Annex B).</summary>
sealed class HuffmanTable {
    enum Kind {
        Normal,
        Lower,
        OutOfBand,
    }

    readonly struct Line(int low, int prefixLength, int rangeLength, Kind kind = Kind.Normal) {
        internal readonly int Low = low;
        internal readonly int PrefixLength = prefixLength;
        internal readonly int RangeLength = rangeLength;
        internal readonly Kind Kind = kind;
    }

    // A line, and what reading and sorting it needs.
    const int LineSize = 48;

    // The object, and an array element for each of up to 256 prefix lengths.
    const int TableObjects = 4096;

    // Lines by prefix length and then code. The codes of one length are consecutive.
    readonly Line[] lines;
    readonly int[] firstCode;
    readonly int[] firstLine;

    HuffmanTable(IEnumerable<Line> all) {
        lines =
            all.Where(line => line.PrefixLength > 0).OrderBy(line => line.PrefixLength).ToArray();
        var longest = lines.Length == 0 ? 0 : lines[lines.Length - 1].PrefixLength;
        firstCode = new int[longest + 2];
        firstLine = new int[longest + 2];
        var code = 0;
        var index = 0;
        for (var length = 1; length <= longest; length++) {
            code <<= 1;
            firstCode[length] = code;
            firstLine[length] = index;
            while (index < lines.Length && lines[index].PrefixLength == length) {
                index++;
                code++;
            }
        }
        firstLine[longest + 1] = index;
    }

    /// <summary>What a custom table counts for in <see cref="Jbig2Memory" />.</summary>
    internal long Size => SizeFor(lines.Length);

    internal static long SizeFor(int count) => TableObjects + (long)count * LineSize;

    /// <summary>A table where symbol i has a code of lengths[i] bits, or none if that is 0.</summary>
    internal static HuffmanTable FromLengths(IReadOnlyList<int> lengths) =>
        new(lengths.Select((length, i) => new Line(i, length, 0)));

    /// <summary>A table where every number has a code of the same length: itself.</summary>
    internal static HuffmanTable FixedLength(int length) =>
        new([new Line(0, 1, length - 1), new Line(1 << (length - 1), 1, length - 1)]);

    /// <summary>Reads a custom table segment (B.2).</summary>
    internal static HuffmanTable Read(Jbig2Memory memory, Jbig2Reader reader) {
        var flags = reader.ReadByte();
        var prefixBits = (flags >> 1 & 7) + 1;
        var rangeBits = (flags >> 4 & 7) + 1;
        var low = reader.ReadInt32();
        var high = reader.ReadInt32();
        var result = new List<Line>();
        // The last three lines do not depend on the range.
        memory.Take(SizeFor(3));
        long current = low;
        while (current < high) {
            var prefixLength = reader.ReadBits(prefixBits);
            var rangeLength = reader.ReadBits(rangeBits);
            if (rangeLength > 32) {
                throw new IOException("JBIG2 Huffman table has an invalid range.");
            }
            memory.Take(LineSize);
            result.Add(new Line((int)current, prefixLength, rangeLength));
            current += 1L << rangeLength;
        }
        result.Add(new Line(low - 1, reader.ReadBits(prefixBits), 32, Kind.Lower));
        result.Add(new Line(high, reader.ReadBits(prefixBits), 32));
        if ((flags & 1) != 0) {
            result.Add(new Line(0, reader.ReadBits(prefixBits), 0, Kind.OutOfBand));
        }
        return new HuffmanTable(result);
    }

    /// <summary>Decodes a number, or null for "out of band".</summary>
    internal int? Decode(Jbig2Reader reader) {
        var code = 0;
        for (var length = 1; length < firstCode.Length - 1; length++) {
            code = code << 1 | reader.ReadBit();
            var index = firstLine[length] + code - firstCode[length];
            if (index >= firstLine[length + 1]) {
                continue;
            }
            var line = lines[index];
            return line.Kind switch {
                Kind.OutOfBand => null,
                Kind.Lower => line.Low - reader.ReadBits(line.RangeLength),
                _ => line.Low + reader.ReadBits(line.RangeLength),
            };
        }
        throw new IOException("JBIG2 data has an invalid Huffman code.");
    }

    static Line Lower(int low, int prefixLength) => new(low, prefixLength, 32, Kind.Lower);

    static Line OutOfBand(int prefixLength) => new(0, prefixLength, 0, Kind.OutOfBand);

    /// <summary>The standard tables. Standard[1] is Table B.1.</summary>
    internal static readonly HuffmanTable[] Standard = [
        new([]),
        new([new(0, 1, 4), new(16, 2, 8), new(272, 3, 16), new(65808, 3, 32)]),
        new([
            new(0, 1, 0),
            new(1, 2, 0),
            new(2, 3, 0),
            new(3, 4, 3),
            new(11, 5, 6),
            new(75, 6, 32),
            OutOfBand(6),
        ]),
        new([
            new(-256, 8, 8),
            new(0, 1, 0),
            new(1, 2, 0),
            new(2, 3, 0),
            new(3, 4, 3),
            new(11, 5, 6),
            Lower(-257, 8),
            new(75, 7, 32),
            OutOfBand(6),
        ]),
        new([
            new(1, 1, 0),
            new(2, 2, 0),
            new(3, 3, 0),
            new(4, 4, 3),
            new(12, 5, 6),
            new(76, 5, 32),
        ]),
        new([
            new(-255, 7, 8),
            new(1, 1, 0),
            new(2, 2, 0),
            new(3, 3, 0),
            new(4, 4, 3),
            new(12, 5, 6),
            Lower(-256, 7),
            new(76, 6, 32),
        ]),
        new([
            new(-2048, 5, 10),
            new(-1024, 4, 9),
            new(-512, 4, 8),
            new(-256, 4, 7),
            new(-128, 5, 6),
            new(-64, 5, 5),
            new(-32, 4, 5),
            new(0, 2, 7),
            new(128, 3, 7),
            new(256, 3, 8),
            new(512, 4, 9),
            new(1024, 4, 10),
            Lower(-2049, 6),
            new(2048, 6, 32),
        ]),
        new([
            new(-1024, 4, 9),
            new(-512, 3, 8),
            new(-256, 4, 7),
            new(-128, 5, 6),
            new(-64, 5, 5),
            new(-32, 4, 5),
            new(0, 4, 5),
            new(32, 5, 5),
            new(64, 5, 6),
            new(128, 4, 7),
            new(256, 3, 8),
            new(512, 3, 9),
            new(1024, 3, 10),
            Lower(-1025, 5),
            new(2048, 5, 32),
        ]),
        new([
            new(-15, 8, 3),
            new(-7, 9, 1),
            new(-5, 8, 1),
            new(-3, 9, 0),
            new(-2, 7, 0),
            new(-1, 4, 0),
            new(0, 2, 1),
            new(2, 5, 0),
            new(3, 6, 0),
            new(4, 3, 4),
            new(20, 6, 1),
            new(22, 4, 4),
            new(38, 4, 5),
            new(70, 5, 6),
            new(134, 5, 7),
            new(262, 6, 7),
            new(390, 7, 8),
            new(646, 6, 10),
            Lower(-16, 9),
            new(1670, 9, 32),
            OutOfBand(2),
        ]),
        new([
            new(-31, 8, 4),
            new(-15, 9, 2),
            new(-11, 8, 2),
            new(-7, 9, 1),
            new(-5, 7, 1),
            new(-3, 4, 1),
            new(-1, 3, 1),
            new(1, 3, 1),
            new(3, 5, 1),
            new(5, 6, 1),
            new(7, 3, 5),
            new(39, 6, 2),
            new(43, 4, 5),
            new(75, 4, 6),
            new(139, 5, 7),
            new(267, 5, 8),
            new(523, 6, 8),
            new(779, 7, 9),
            new(1291, 6, 11),
            Lower(-32, 9),
            new(3339, 9, 32),
            OutOfBand(2),
        ]),
        new([
            new(-21, 7, 4),
            new(-5, 8, 0),
            new(-4, 7, 0),
            new(-3, 5, 0),
            new(-2, 2, 2),
            new(2, 5, 0),
            new(3, 6, 0),
            new(4, 7, 0),
            new(5, 8, 0),
            new(6, 2, 6),
            new(70, 5, 5),
            new(102, 6, 5),
            new(134, 6, 6),
            new(198, 6, 7),
            new(326, 6, 8),
            new(582, 6, 9),
            new(1094, 6, 10),
            new(2118, 7, 11),
            Lower(-22, 8),
            new(4166, 8, 32),
            OutOfBand(2),
        ]),
        new([
            new(1, 1, 0),
            new(2, 2, 1),
            new(4, 4, 0),
            new(5, 4, 1),
            new(7, 5, 1),
            new(9, 5, 2),
            new(13, 6, 2),
            new(17, 7, 2),
            new(21, 7, 3),
            new(29, 7, 4),
            new(45, 7, 5),
            new(77, 7, 6),
            new(141, 7, 32),
        ]),
        new([
            new(1, 1, 0),
            new(2, 2, 0),
            new(3, 3, 1),
            new(5, 5, 0),
            new(6, 5, 1),
            new(8, 6, 1),
            new(10, 7, 0),
            new(11, 7, 1),
            new(13, 7, 2),
            new(17, 7, 3),
            new(25, 7, 4),
            new(41, 8, 5),
            new(73, 8, 32),
        ]),
        new([
            new(1, 1, 0),
            new(2, 3, 0),
            new(3, 4, 0),
            new(4, 5, 0),
            new(5, 4, 1),
            new(7, 3, 3),
            new(15, 6, 1),
            new(17, 6, 2),
            new(21, 6, 3),
            new(29, 6, 4),
            new(45, 6, 5),
            new(77, 7, 6),
            new(141, 7, 32),
        ]),
        new([new(-2, 3, 0), new(-1, 3, 0), new(0, 1, 0), new(1, 3, 0), new(2, 3, 0)]),
        new([
            new(-24, 7, 4),
            new(-8, 6, 2),
            new(-4, 5, 1),
            new(-2, 4, 0),
            new(-1, 3, 0),
            new(0, 1, 0),
            new(1, 3, 0),
            new(2, 4, 0),
            new(3, 5, 1),
            new(5, 6, 2),
            new(9, 7, 4),
            Lower(-25, 7),
            new(25, 7, 32),
        ]),
    ];
}
