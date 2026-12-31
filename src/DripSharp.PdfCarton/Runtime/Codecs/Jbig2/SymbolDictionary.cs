// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0
#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using DripSharp.PdfCarton;

namespace DripSharp.Runtime.Codecs.Jbig2;

/// <summary>The small images that text regions draw (T.88 6.5 and 7.4.2).</summary>
sealed class SymbolDictionary {
    // Corrupt data can hold empty height classes for ever.
    const int MaxEmptyClasses = 65536;

    const int DictionaryObjects = 256;

    internal readonly List<Jbig2Bitmap> Symbols = [];

    // Kept for a later dictionary that continues with the same adaptive state.
    byte[] pixelContexts = [];
    byte[] refinementContexts = [];

    /// <summary>What it counts for in <see cref="Jbig2Memory" />, without the symbols themselves.</summary>
    internal long Size => DictionaryObjects
        + (long)Symbols.Count * Jbig2Memory.SymbolReference
        + pixelContexts.Length
        + refinementContexts.Length;

    internal static SymbolDictionary Read(
        Jbig2Memory memory,
        Jbig2Reader reader,
        IReadOnlyList<SymbolDictionary> referred,
        IEnumerator<HuffmanTable> customTables
    ) {
        var flags = reader.ReadUInt16();
        var huffman = (flags & 1) != 0;
        var aggregates = (flags & 2) != 0;
        var template = flags >> 10 & 3;
        var refinementTemplate = flags >> 12 & 1;
        var movablePixels = huffman ? [] : RegionDecoder.ReadMovablePixels(reader, template);
        var refinementPixels =
            aggregates ? RegionDecoder.ReadRefinementPixels(reader, refinementTemplate) : [];
        var exportedCount = reader.ReadSize();
        var newCount = reader.ReadSize();

        HuffmanTable Table(int choice, params int[] standard) =>
            Jbig2Decoder.ChooseTable(choice, standard, customTables);
        var heightTable = Table(huffman ? flags >> 2 & 3 : 0, 4, 5);
        var widthTable = Table(huffman ? flags >> 4 & 3 : 0, 2, 3);
        var sizeTable = Table(huffman ? flags >> 6 & 1 : 0, 1);
        var instancesTable = Table(huffman ? flags >> 7 & 1 : 0, 1);

        var result = new SymbolDictionary();
        var total = referred.Sum(dictionary => (long)dictionary.Symbols.Count) + newCount;
        // One list of all the symbols, and one of those that are exported.
        memory.Take(total * 2 * Jbig2Memory.SymbolReference);
        memory.Require(newCount * Jbig2Memory.BitmapSize(0, 0));
        var symbols = referred.SelectMany(dictionary => dictionary.Symbols).ToList();

        if ((flags & 0x100) != 0 && referred.Count > 0) {
            var last = referred[referred.Count - 1];
            result.pixelContexts = (byte[])last.pixelContexts.Clone();
            result.refinementContexts = (byte[])last.refinementContexts.Clone();
        }
        if (!huffman && result.pixelContexts.Length != RegionDecoder.ContextCount(template)) {
            result.pixelContexts = new byte[RegionDecoder.ContextCount(template)];
        }
        if (aggregates
            && result.refinementContexts.Length
                != RegionDecoder.RefinementContextCount(refinementTemplate)
        ) {
            result.refinementContexts = new byte[RegionDecoder.RefinementContextCount(refinementTemplate)];
        }

        // There are no exported symbols yet: those are counted above.
        memory.Take(result.Size);

        var idLength = TextRegionDecoder.BitsFor(total);
        if (huffman) {
            idLength = Math.Max(1, idLength);
        }
        if (idLength > 24) {
            throw new IOException("JBIG2 symbol dictionary has too many symbols.");
        }
        var arithmetic = huffman ? null : new ArithmeticDecoder(reader);
        byte[] heightContexts = new byte[512],
            widthContexts = new byte[512],
            instancesContexts = new byte[512],
            exportContexts = new byte[512];
        int? Number(HuffmanTable table, byte[] contexts) =>
            arithmetic == null ? table.Decode(reader) : arithmetic.DecodeInteger(contexts);

        // Makes symbols from others. It sees each new symbol as it is added.
        var composer = !aggregates
            ? null
            : new TextRegionDecoder(memory, reader, arithmetic, symbols, idLength) {
                Refines = true,
                RefinementTemplate = refinementTemplate,
                RefinementPixels = refinementPixels,
                RefinementContexts = result.refinementContexts,
            };
        if (composer != null && huffman) {
            composer.Tables.SymbolId = HuffmanTable.FixedLength(idLength);
        }

        // A symbol made from only one other has a shorter form (6.5.8.2.2).
        Jbig2Bitmap RefineOne(int width, int height) {
            var numbers = composer!.Numbers;
            var id =
                arithmetic?.DecodeSymbolId(numbers.SymbolId, idLength) ?? reader.ReadBits(idLength);
            var dx = Number(HuffmanTable.Standard[15], numbers.RefinementX) ?? 0;
            var dy = Number(HuffmanTable.Standard[15], numbers.RefinementY) ?? 0;
            if (id >= symbols.Count) {
                throw new IOException("JBIG2 symbol dictionary refines a symbol it does not have yet.");
            }
            return composer.Refine(symbols[id], width, height, dx, dy);
        }

        var height = 0;
        var emptyClasses = 0;
        while (symbols.Count < total) {
            // A height class: symbols of one height, each coded by its change in width.
            height = checked(height + (Number(heightTable, heightContexts) ?? 0));
            var width = 0;
            var totalWidth = 0;
            var widths = new List<int>();
            var before = symbols.Count;
            while (Number(widthTable, widthContexts) is { } widthChange) {
                PageBudget.Check();
                if (symbols.Count + widths.Count >= total) {
                    throw new IOException("JBIG2 symbol dictionary has more symbols than it says.");
                }
                width = checked(width + widthChange);
                if (width < 0 || height < 0) {
                    throw new IOException("JBIG2 symbol has a negative size.");
                }
                if (huffman && !aggregates) {
                    widths.Add(width);
                    totalWidth = checked(totalWidth + width);
                } else if (composer == null) {
                    symbols.Add(
                        RegionDecoder.Decode(
                            memory,
                            arithmetic!,
                            result.pixelContexts,
                            template,
                            movablePixels,
                            width,
                            height
                        )
                    );
                } else {
                    composer.Instances = Number(instancesTable, instancesContexts) ?? 0;
                    symbols.Add(
                        composer.Instances == 1
                            ? RefineOne(width, height)
                            : composer.Decode(width, height)
                    );
                }
            }
            if (widths.Count > 0) {
                // Huffman-coded: the class is one wide image.
                var row =
                    ReadClass(memory, reader, sizeTable.Decode(reader) ?? 0, totalWidth, height);
                var x = 0;
                foreach (var symbolWidth in widths) {
                    symbols.Add(row.Extract(memory, x, 0, symbolWidth, height));
                    x += symbolWidth;
                }
                memory.Release(row.Size);
            }
            if (symbols.Count == before && ++emptyClasses > MaxEmptyClasses) {
                throw new IOException("JBIG2 symbol dictionary has too many empty height classes.");
            }
        }

        // Runs of symbols that are, by turns, not exported and exported.
        var exported = false;
        var emptyRuns = 0;
        for (var i = 0; i < symbols.Count; exported = !exported) {
            var run = Number(HuffmanTable.Standard[1], exportContexts) ?? 0;
            emptyRuns = run == 0 ? emptyRuns + 1 : 0;
            if (run < 0 || run > symbols.Count - i || emptyRuns > 4) {
                throw new IOException("JBIG2 symbol dictionary has invalid export flags.");
            }
            if (exported) {
                result.Symbols.AddRange(symbols.GetRange(i, run));
            }
            i += run;
        }
        if (result.Symbols.Count != exportedCount) {
            throw new IOException("JBIG2 symbol dictionary exports the wrong number of symbols.");
        }
        return result;
    }

    static Jbig2Bitmap ReadClass(
        Jbig2Memory memory,
        Jbig2Reader reader,
        int size,
        int width,
        int height
    ) {
        reader.Align();
        if (size == 0) {
            // Not compressed.
            var bitmap = new Jbig2Bitmap(memory, width, height);
            if (reader.Remaining < bitmap.Data.Length) {
                throw new EndOfStreamException("JBIG2 data ends too early.");
            }
            Buffer.BlockCopy(reader.Data, reader.Position, bitmap.Data, 0, bitmap.Data.Length);
            reader.Skip(bitmap.Data.Length);
            return bitmap;
        }
        var start = reader.Position;
        reader.Skip(size);
        return MmrDecoder.Decode(
            memory,
            new Jbig2Reader(reader.Data, start, reader.Position),
            width,
            height
        );
    }
}
