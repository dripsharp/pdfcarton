// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0
#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using DripSharp.PdfCarton;

namespace DripSharp.Runtime.Codecs.Jbig2;

/// <summary>
/// Decodes the first page of a JBIG2 image (ITU-T T.88), from a PDF or a file of its
/// own. Numbers in comments are the standard's sections.
/// </summary>
sealed class Jbig2Decoder {
    static readonly byte[] FileSignature = [0x97, 0x4A, 0x42, 0x32, 0x0D, 0x0A, 0x1A, 0x0A];

    const int UnknownSize = -1;

    // The objects of a segment, and for each segment it refers to a number and a result.
    const int SegmentObjects = 80;
    const int ReferenceSize = 16;

    // What is remembered about a segment that others can refer to.
    const int ResultEntry = 100;

    // For each symbol of a Huffman-coded text region, the length of its code and the code.
    const int SymbolCodeSize = 64;

    sealed class Segment {
        internal int Number;
        internal int Type;
        internal int Page;
        internal int[] Referred = [];
        internal int Length;
        internal int Start;
    }

    readonly struct Region {
        internal readonly int Width;
        internal readonly int Height;
        internal readonly int X;
        internal readonly int Y;
        internal readonly CombinationOperator Combination;

        // 7.4.1
        internal Region(Jbig2Reader reader) {
            Width = reader.ReadSize();
            Height = reader.ReadSize();
            X = reader.ReadInt32();
            Y = reader.ReadInt32();
            var flags = reader.ReadByte();
            if ((flags & 7) > (int)CombinationOperator.Replace) {
                throw new IOException("JBIG2 region has an unknown combination operator.");
            }
            Combination = (CombinationOperator)(flags & 7);
        }
    }

    readonly byte[] data;
    readonly Jbig2Memory memory = new();

    // What each segment made: a dictionary, a table or an image that is not on the page.
    // It is here until the last segment that refers to it.
    readonly Dictionary<int, object> results = [];

    // The position of that last segment, or -1 if no segment refers to it.
    readonly Dictionary<int, int> lastUses = [];
    Jbig2Bitmap? page;
    int pageNumber;
    bool pageDefault;
    bool heightUnknown;

    Jbig2Decoder(byte[] data) => this.data = data;

    internal static Jbig2Bitmap Decode(byte[] data) => new Jbig2Decoder(data).Decode();

    Jbig2Bitmap Decode() {
        FindLastUses();
        var position = 0;
        foreach (var segment in ReadPageSegments()) {
            var result = Process(segment);
            foreach (var number in segment.Referred) {
                if (lastUses.TryGetValue(number, out var last) && last == position) {
                    Drop(number);
                }
            }
            if (result != null) {
                Keep(result);
                // One that nothing uses still counts: a file could have any number of them.
                if (lastUses[segment.Number] > position) {
                    Drop(segment.Number);
                    results[segment.Number] = result;
                }
            }
            memory.EndSegment();
            position++;
        }
        page?.Trim();
        return page ?? throw new IOException("JBIG2 image has no page.");
    }

    void FindLastUses() {
        var position = 0;
        foreach (var segment in ReadPageSegments()) {
            foreach (var number in segment.Referred) {
                if (lastUses.ContainsKey(number)) {
                    lastUses[number] = position;
                }
            }
            if (segment.Type is 0 or 4 or 16 or 20 or 36 or 40 or 53
                && !lastUses.ContainsKey(segment.Number)
            ) {
                memory.Take(ResultEntry);
                memory.Keep(ResultEntry);
                lastUses.Add(segment.Number, -1);
            }
            memory.EndSegment();
            position++;
        }
    }

    // A dictionary can export the symbols of another, so an image counts until no result has it.
    void Keep(object result) {
        memory.Keep(SizeWithoutBitmaps(result));
        foreach (var bitmap in BitmapsOf(result)) {
            if (bitmap.Holders++ == 0) {
                memory.Keep(bitmap.Size);
            }
        }
    }

    void Drop(int number) {
        if (!results.TryGetValue(number, out var result)) {
            return;
        }
        results.Remove(number);
        memory.Keep(-SizeWithoutBitmaps(result));
        foreach (var bitmap in BitmapsOf(result)) {
            if (--bitmap.Holders == 0) {
                memory.Keep(-bitmap.Size);
            }
        }
    }

    static long SizeWithoutBitmaps(object result) => result switch {
        SymbolDictionary dictionary => dictionary.Size,
        HuffmanTable table => table.Size,
        _ => 0,
    };

    static IReadOnlyList<Jbig2Bitmap> BitmapsOf(object result) => result switch {
        SymbolDictionary dictionary => dictionary.Symbols,
        List<Jbig2Bitmap> patterns => patterns,
        Jbig2Bitmap bitmap => [bitmap],
        _ => [],
    };

    // The segments up to the end of the first page.
    IEnumerable<Segment> ReadPageSegments() {
        int? number = null;
        foreach (var segment in ReadSegments()) {
            // 49 and 51: end of the page and of the file.
            if (segment.Type == 51 || segment.Type == 49 && segment.Page == number) {
                yield break;
            }
            if (segment.Type == 48) {
                number ??= segment.Page;
            }
            yield return segment;
        }
    }

    IEnumerable<Segment> ReadSegments() {
        var reader = new Jbig2Reader(data, 0, data.Length);
        var sequential = true;
        if (data.Length > FileSignature.Length
            && data.Take(FileSignature.Length).SequenceEqual(FileSignature)
        ) {
            reader.Skip(FileSignature.Length);
            var flags = reader.ReadByte();
            sequential = (flags & 1) != 0;
            if ((flags & 2) == 0) {
                reader.Skip(4);
            }
        }
        if (sequential) {
            // 11 bytes is the shortest header.
            while (reader.Remaining >= 11) {
                var segment = ReadHeader(reader);
                Locate(segment, reader);
                yield return segment;
            }
            yield break;
        }
        var segments = new List<Segment>();
        do segments.Add(ReadHeader(reader));
        while (segments[segments.Count - 1].Type != 51 && reader.Remaining >= 11);
        memory.Keep(segments.Sum(segment => SizeOf(segment.Referred.Length)));
        foreach (var segment in segments) {
            Locate(segment, reader);
            yield return segment;
        }
    }

    static long SizeOf(int referred) => SegmentObjects + (long)referred * ReferenceSize;

    // 7.2
    Segment ReadHeader(Jbig2Reader reader) {
        PageBudget.Check();
        var segment = new Segment { Number = reader.ReadInt32() };
        var flags = reader.ReadByte();
        segment.Type = flags & 0x3f;
        // The number of segments referred to: three bits, or 29 if those are all set.
        var first = reader.ReadByte();
        var count = first >> 5;
        if (count == 7) {
            count = (first & 31) << 24 | reader.ReadByte() << 16 | reader.ReadUInt16();
            reader.Skip((count + 8) / 8);
        }
        if (count > reader.Remaining) {
            throw new IOException("JBIG2 segment refers to too many others.");
        }
        memory.Take(SizeOf(count));
        segment.Referred = new int[count];
        for (var i = 0; i < count; i++) {
            segment.Referred[i] = (uint)segment.Number <= 256
                ? reader.ReadByte()
                : (uint)segment.Number <= 65536
                    ? reader.ReadUInt16()
                    : reader.ReadInt32();
        }
        segment.Page = (flags & 0x40) != 0 ? reader.ReadInt32() : reader.ReadByte();
        segment.Length = reader.ReadInt32();
        return segment;
    }

    void Locate(Segment segment, Jbig2Reader reader) {
        segment.Start = reader.Position;
        if (segment.Length == UnknownSize) {
            segment.Length = FindLength(segment);
        }
        // Some writers get the last length wrong, so take what there is.
        if (segment.Length < 0 || segment.Length > reader.Remaining) {
            segment.Length = reader.Remaining;
        }
        reader.Skip(segment.Length);
    }

    // 7.2.7: only a generic region can have an unknown length. It then ends with a
    // marker and its number of rows.
    int FindLength(Segment segment) {
        const int flagsOffset = 17;
        if (segment.Type != 38 || segment.Start + flagsOffset >= data.Length) {
            throw new IOException("JBIG2 segment has no length.");
        }
        var mmr = (data[segment.Start + flagsOffset] & 1) != 0;
        var (first, second) = mmr ? (0, 0) : (0xff, 0xac);
        for (var i = segment.Start + flagsOffset + 1; i + 6 <= data.Length; i++) {
            if (data[i] == first && data[i + 1] == second) {
                return i + 6 - segment.Start;
            }
        }
        throw new IOException("JBIG2 segment has no end.");
    }

    // Returns what later segments can refer to, if it makes that.
    object? Process(Segment segment) {
        var reader = new Jbig2Reader(data, segment.Start, segment.Start + segment.Length);
        if (segment.Type != 48 && segment.Page != 0 && page != null && segment.Page != pageNumber) {
            return null;
        }
        switch (segment.Type) {
            case 0:
                return SymbolDictionary.Read(
                    memory,
                    reader,
                    Referred<SymbolDictionary>(segment),
                    CustomTables(segment)
                );
            case 4 or 6 or 7:
                return Finish(
                    segment,
                    new Region(reader),
                    region => ReadText(segment, reader, region)
                );
            case 16:
                return ReadPatterns(reader);
            case 20 or 22 or 23:
                return Finish(
                    segment,
                    new Region(reader),
                    region => ReadHalftone(segment, reader, region)
                );
            case 36 or 38 or 39:
                return Finish(segment, new Region(reader), region => ReadGeneric(reader, region));
            case 40 or 42 or 43:
                return Finish(
                    segment,
                    new Region(reader),
                    region => ReadRefinement(segment, reader, region)
                );
            case 48 when page == null:
                ReadPage(segment, reader);
                break;
            case 50 when heightUnknown:
                GrowPage((long)(uint)reader.ReadInt32() + 1);
                break;
            case 53:
                return HuffmanTable.Read(memory, reader);
            // The rest, such as comments and colour profiles, do not affect the pixels.
        }
        return null;
    }

    List<T> Referred<T>(Segment segment) => segment.Referred
        .Select(number => results.TryGetValue(number, out var result) ? result : null)
        .OfType<T>()
        .ToList();

    IEnumerator<HuffmanTable> CustomTables(Segment segment) =>
        Referred<HuffmanTable>(segment).GetEnumerator();

    /// <summary>
    /// The table for a number in a segment's flags: a standard one, or else the
    /// next custom one that the segment refers to.
    /// </summary>
    internal static HuffmanTable ChooseTable(
        int choice,
        int[] standard,
        IEnumerator<HuffmanTable> custom
    ) {
        if (choice < standard.Length) {
            return HuffmanTable.Standard[standard[choice]];
        }
        return custom.MoveNext()
            ? custom.Current
            : throw new IOException("JBIG2 segment is missing a Huffman table.");
    }

    // Draws an immediate region, and returns an intermediate one for later segments.
    Jbig2Bitmap? Finish(Segment segment, Region region, Func<Region, Jbig2Bitmap> read) {
        var bitmap = read(region);
        if (segment.Type is 4 or 20 or 36 or 40) {
            return bitmap;
        }
        if (page == null) {
            throw new IOException("JBIG2 region comes before its page.");
        }
        if (heightUnknown) {
            GrowPage((long)region.Y + bitmap.Height);
        }
        page.Draw(memory, bitmap, region.X, region.Y, region.Combination);
        return null;
    }

    // 7.4.8
    void ReadPage(Segment segment, Jbig2Reader reader) {
        var width = reader.ReadSize();
        var height = reader.ReadInt32();
        reader.Skip(8);
        var flags = reader.ReadByte();
        pageDefault = (flags & 4) != 0;
        pageNumber = segment.Page;
        heightUnknown = height == UnknownSize;
        page = new Jbig2Bitmap(memory, width, heightUnknown ? 0 : height);
        memory.Keep(page.Size);
        if (pageDefault) {
            page.Fill(true);
        }
    }

    void GrowPage(long height) {
        if (page == null || height <= page.Height) {
            return;
        }
        var oldSize = page.Size;
        page.Grow(memory, (int)Math.Min(height, int.MaxValue), pageDefault);
        memory.Keep(page.Size - oldSize);
    }

    // 7.4.6
    Jbig2Bitmap ReadGeneric(Jbig2Reader reader, Region region) {
        var flags = reader.ReadByte();
        if ((flags & 1) != 0) {
            return MmrDecoder.Decode(memory, reader, region.Width, region.Height);
        }
        if ((flags & 0x10) != 0) {
            throw new IOException("JBIG2 extended templates are not supported.");
        }
        var template = flags >> 1 & 3;
        var pixels = RegionDecoder.ReadMovablePixels(reader, template);
        return RegionDecoder.Decode(
            memory,
            new ArithmeticDecoder(reader),
            new byte[RegionDecoder.ContextCount(template)],
            template,
            pixels,
            region.Width,
            region.Height,
            repeatsRows: (flags & 8) != 0
        );
    }

    // 7.4.7
    Jbig2Bitmap ReadRefinement(Segment segment, Jbig2Reader reader, Region region) {
        var flags = reader.ReadByte();
        var template = flags & 1;
        var pixels = RegionDecoder.ReadRefinementPixels(reader, template);
        // Without an image to refine, it is this part of the page.
        var reference = Referred<Jbig2Bitmap>(segment).FirstOrDefault()
            ?? page?.Extract(memory, region.X, region.Y, region.Width, region.Height)
            ?? throw new IOException("JBIG2 refinement has nothing to refine.");
        return RegionDecoder.Refine(
            memory,
            new ArithmeticDecoder(reader),
            new byte[RegionDecoder.RefinementContextCount(template)],
            template,
            pixels,
            region.Width,
            region.Height,
            reference,
            0,
            0,
            predictsRows: (flags & 2) != 0
        );
    }

    // 7.4.3
    Jbig2Bitmap ReadText(Segment segment, Jbig2Reader reader, Region region) {
        var flags = reader.ReadUInt16();
        var huffman = (flags & 1) != 0;
        var refines = (flags & 2) != 0;
        var refinementTemplate = flags >> 15 & 1;
        var tables = new TextRegionDecoder.HuffmanTables();
        if (huffman) {
            var choices = reader.ReadUInt16();
            var custom = CustomTables(segment);
            HuffmanTable Table(int shift, int mask, params int[] standard) =>
                ChooseTable(choices >> shift & mask, standard, custom);
            tables.FirstS = Table(0, 3, 6, 7);
            tables.DeltaS = Table(2, 3, 8, 9, 10);
            tables.DeltaT = Table(4, 3, 11, 12, 13);
            tables.RefinementWidth = Table(6, 3, 14, 15);
            tables.RefinementHeight = Table(8, 3, 14, 15);
            tables.RefinementX = Table(10, 3, 14, 15);
            tables.RefinementY = Table(12, 3, 14, 15);
            tables.RefinementSize = Table(14, 1, 1);
        }
        var refinementPixels =
            refines ? RegionDecoder.ReadRefinementPixels(reader, refinementTemplate) : [];
        var instances = reader.ReadSize();
        var dictionaries = Referred<SymbolDictionary>(segment);
        // A segment can refer to one dictionary any number of times.
        memory.Take(
            dictionaries.Sum(dictionary => (long)dictionary.Symbols.Count)
                * (Jbig2Memory.SymbolReference + (huffman ? SymbolCodeSize : 0))
        );
        var symbols = dictionaries.SelectMany(dictionary => dictionary.Symbols).ToList();
        if (huffman) {
            tables.SymbolId = ReadSymbolIdTable(reader, symbols.Count);
        }
        var arithmetic = huffman ? null : new ArithmeticDecoder(reader);
        return new TextRegionDecoder(
            memory,
            reader,
            arithmetic,
            symbols,
            TextRegionDecoder.BitsFor(symbols.Count)
        ) {
            Tables = tables,
            Instances = instances,
            Refines = refines,
            RefinementTemplate = refinementTemplate,
            RefinementPixels = refinementPixels,
            RefinementContexts =
                refines ? new byte[RegionDecoder.RefinementContextCount(refinementTemplate)] : [],
            LogStripSize = flags >> 2 & 3,
            Corner = flags >> 4 & 3,
            Transposed = (flags & 0x40) != 0,
            Combination = (CombinationOperator)(flags >> 7 & 3),
            DefaultPixel = (flags & 0x200) != 0,
            // Five bits with a sign.
            DeltaSOffset = (flags >> 10 & 31) << 27 >> 27,
        }.Decode(region.Width, region.Height);
    }

    // 7.4.3.1.7: the lengths of the symbols' codes, themselves run-length and Huffman coded.
    static HuffmanTable ReadSymbolIdTable(Jbig2Reader reader, int count) {
        var runLengths = new int[35];
        for (var i = 0; i < runLengths.Length; i++) {
            runLengths[i] = reader.ReadBits(4);
        }
        var runs = HuffmanTable.FromLengths(runLengths);
        var lengths = new List<int>(count);
        while (lengths.Count < count) {
            var code = runs.Decode(reader) ?? 0;
            var (length, repeat) = code switch {
                32 when lengths.Count > 0 => (lengths[lengths.Count - 1], reader.ReadBits(2) + 3),
                32 => throw new IOException("JBIG2 text region repeats a code length it does not have."),
                33 => (0, reader.ReadBits(3) + 3),
                34 => (0, reader.ReadBits(7) + 11),
                _ => (code, 1),
            };
            if (repeat > count - lengths.Count) {
                throw new IOException("JBIG2 text region has too many code lengths.");
            }
            for (var i = 0; i < repeat; i++) {
                lengths.Add(length);
            }
        }
        reader.Align();
        return HuffmanTable.FromLengths(lengths);
    }

    // 7.4.4: patterns are coded side by side in one image.
    List<Jbig2Bitmap> ReadPatterns(Jbig2Reader reader) {
        var flags = reader.ReadByte();
        var width = reader.ReadByte();
        var height = reader.ReadByte();
        var count = (long)reader.ReadSize() + 1;
        var template = flags >> 1 & 3;
        if (width == 0 || height == 0 || count * width > int.MaxValue) {
            throw new IOException("JBIG2 pattern dictionary has an invalid size.");
        }
        memory.Require(count * Jbig2Memory.BitmapSize(width, height));
        var all = (flags & 1) != 0
            ? MmrDecoder.Decode(memory, reader, (int)count * width, height)
            : RegionDecoder.Decode(
                memory,
                new ArithmeticDecoder(reader),
                new byte[RegionDecoder.ContextCount(template)],
                template,
                template == 0
                    ? [((byte)-width), 0, 0xFD, 0xFF, 2, 0xFE, 0xFE, 0xFE]
                    : [((byte)-width), 0],
                (int)count * width,
                height
            );
        return Enumerable
            .Range(0, (int)count)
            .Select(i => all.Extract(memory, i * width, 0, width, height))
            .ToList();
    }

    // 7.4.5
    Jbig2Bitmap ReadHalftone(Segment segment, Jbig2Reader reader, Region region) {
        var flags = reader.ReadByte();
        var mmr = (flags & 1) != 0;
        var template = flags >> 1 & 3;
        var combination = (CombinationOperator)(flags >> 4 & 7);
        if (combination > CombinationOperator.Replace) {
            throw new IOException("JBIG2 halftone has an unknown combination operator.");
        }
        var columns = reader.ReadSize();
        var rows = reader.ReadSize();
        // With a single pattern, the grid has no bitmaps that would check this.
        Jbig2Bitmap.CheckSize(columns, rows);
        // One pixel for each place in the grid, and one for each row, which may have no places.
        memory.Work(((long)columns + 1) * rows);
        long gridX = reader.ReadInt32();
        long gridY = reader.ReadInt32();
        long stepX = reader.ReadUInt16();
        long stepY = reader.ReadUInt16();
        var patterns = Referred<List<Jbig2Bitmap>>(segment).FirstOrDefault()
            ?? throw new IOException("JBIG2 halftone has no patterns.");
        // Positions have eight fractional bits.
        long X(int row, int column) => gridX + row * stepY + column * stepX >> 8;
        long Y(int row, int column) => gridY + row * stepX - column * stepY >> 8;

        var bitmap = new Jbig2Bitmap(memory, region.Width, region.Height);
        if ((flags & 0x80) != 0) {
            bitmap.Fill(true);
        }
        Jbig2Bitmap? skip = null;
        if ((flags & 8) != 0) {
            skip = new Jbig2Bitmap(memory, columns, rows);
            for (var row = 0; row < rows; row++) {
                PageBudget.Check();
                for (var column = 0; column < columns; column++) {
                    var (x, y) = (X(row, column), Y(row, column));
                    if (x + patterns[0].Width <= 0
                        || x >= region.Width
                        || y + patterns[0].Height <= 0
                        || y >= region.Height
                    ) {
                        skip.SetPixel(column, row);
                    }
                }
            }
        }

        // Annex C: pattern numbers as one image per bit, highest first, Gray coded.
        var arithmetic = mmr ? null : new ArithmeticDecoder(reader);
        var contexts = mmr ? [] : new byte[RegionDecoder.ContextCount(template)];
        byte[] pixels = template == 0
            ? [3, 0xFF, 0xFD, 0xFF, 2, 0xFE, 0xFE, 0xFE]
            : [(byte)(template == 1 ? 3 : 2), 0xFF];
        var planes = new Jbig2Bitmap[TextRegionDecoder.BitsFor(patterns.Count)];
        for (var i = 0; i < planes.Length; i++) {
            planes[i] = arithmetic == null
                ? MmrDecoder.Decode(memory, reader, columns, rows)
                : RegionDecoder.Decode(
                    memory,
                    arithmetic,
                    contexts,
                    template,
                    pixels,
                    columns,
                    rows,
                    skip: skip
                );
            if (i > 0) {
                planes[i].Draw(memory, planes[i - 1], 0, 0, CombinationOperator.Xor);
            }
        }
        for (var row = 0; row < rows; row++)
        for (var column = 0; column < columns; column++) {
            PageBudget.Check();
            var number = 0;
            foreach (var plane in planes) {
                number = number << 1 | plane.GetPixel(column, row);
            }
            bitmap.Draw(
                memory,
                patterns[Math.Min(number, patterns.Count - 1)],
                X(row, column),
                Y(row, column),
                combination
            );
        }
        return bitmap;
    }
}
