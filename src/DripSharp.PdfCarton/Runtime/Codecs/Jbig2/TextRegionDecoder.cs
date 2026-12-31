// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0
#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using DripSharp.PdfCarton;

namespace DripSharp.Runtime.Codecs.Jbig2;

/// <summary>Draws symbols from a dictionary at coded positions (T.88 6.4).</summary>
/// <param name="memory">What the image may take.</param>
/// <param name="reader">The data, which Huffman codes come from.</param>
/// <param name="arithmetic">Null for a Huffman-coded region.</param>
/// <param name="symbols">The symbols to draw, which may grow while decoding.</param>
/// <param name="symbolIdLength">How many bits a symbol number has.</param>
sealed class TextRegionDecoder(
    Jbig2Memory memory,
    Jbig2Reader reader,
    ArithmeticDecoder? arithmetic,
    IReadOnlyList<Jbig2Bitmap> symbols,
    int symbolIdLength
) {
    // What the numbers for one symbol take, in pixels decoded.
    const int InstanceWork = 32;

    internal const int TopLeft = 1;
    const int BottomLeft = 0;
    const int BottomRight = 2;
    const int TopRight = 3;

    /// <summary>The Huffman tables for each kind of number, for a Huffman-coded region.</summary>
    internal sealed class HuffmanTables {
        internal HuffmanTable FirstS = HuffmanTable.Standard[6];
        internal HuffmanTable DeltaS = HuffmanTable.Standard[8];
        internal HuffmanTable DeltaT = HuffmanTable.Standard[11];
        internal HuffmanTable RefinementWidth = HuffmanTable.Standard[15];
        internal HuffmanTable RefinementHeight = HuffmanTable.Standard[15];
        internal HuffmanTable RefinementX = HuffmanTable.Standard[15];
        internal HuffmanTable RefinementY = HuffmanTable.Standard[15];
        internal HuffmanTable RefinementSize = HuffmanTable.Standard[1];
        internal HuffmanTable SymbolId = HuffmanTable.Standard[1];
    }

    /// <summary>
    /// The adaptive state for each kind of number. A symbol dictionary shares one of
    /// these between all the symbols it makes from others.
    /// </summary>
    internal sealed class Contexts(int symbolIdLength) {
        internal readonly byte[] DeltaT = new byte[512];
        internal readonly byte[] FirstS = new byte[512];
        internal readonly byte[] DeltaS = new byte[512];
        internal readonly byte[] InstanceT = new byte[512];
        internal readonly byte[] IsRefined = new byte[512];
        internal readonly byte[] RefinementWidth = new byte[512];
        internal readonly byte[] RefinementHeight = new byte[512];
        internal readonly byte[] RefinementX = new byte[512];
        internal readonly byte[] RefinementY = new byte[512];
        internal readonly byte[] SymbolId = new byte[1 << symbolIdLength];
    }

    internal readonly Contexts Numbers = new(symbolIdLength);
    internal HuffmanTables Tables = new();
    internal int Instances;
    internal bool Refines;
    internal int RefinementTemplate;
    internal byte[] RefinementPixels = [];
    internal byte[] RefinementContexts = [];
    internal int LogStripSize;
    internal int Corner = TopLeft;
    internal bool Transposed;
    internal CombinationOperator Combination;
    internal bool DefaultPixel;
    internal int DeltaSOffset;

    internal Jbig2Bitmap Decode(int width, int height) {
        var region = new Jbig2Bitmap(memory, width, height);
        if (DefaultPixel) {
            region.Fill(true);
        }
        var stripT = -Number(Tables.DeltaT, Numbers.DeltaT) << LogStripSize;
        var firstS = 0;
        var instance = 0;
        while (instance < Instances) {
            stripT += Number(Tables.DeltaT, Numbers.DeltaT) << LogStripSize;
            firstS += Number(Tables.FirstS, Numbers.FirstS);
            var s = firstS;
            while (true) {
                PageBudget.Check();
                if (instance++ >= Instances) {
                    throw new IOException("JBIG2 text region has more symbols than it says.");
                }
                memory.Work(InstanceWork);
                var t = stripT
                    + (LogStripSize == 0
                            ? 0
                            : arithmetic == null
                                ? reader.ReadBits(LogStripSize)
                                : arithmetic.DecodeInteger(Numbers.InstanceT) ?? 0
                    );
                var symbol = ReadSymbol(out var isRefined);
                Place(region, symbol, ref s, t);
                if (isRefined) {
                    // It is drawn only here.
                    memory.Release(symbol.Size);
                }
                // "Out of band" ends the strip.
                if (NumberOrEnd(Tables.DeltaS, Numbers.DeltaS) is not { } delta) {
                    break;
                }
                s += delta + DeltaSOffset;
            }
        }
        return region;
    }

    // Draws a symbol, and moves s to its far edge.
    void Place(Jbig2Bitmap region, Jbig2Bitmap symbol, ref int s, int t) {
        var length = (Transposed ? symbol.Height : symbol.Width) - 1;
        var isRight = Corner is TopRight or BottomRight;
        var isBottom = Corner is BottomLeft or BottomRight;
        var movesFirst = Transposed ? isBottom : isRight;
        if (movesFirst) {
            s += length;
        }
        var (x, y) = Transposed ? (t, s) : (s, t);
        region.Draw(
            memory,
            symbol,
            (long)x - (isRight ? symbol.Width - 1 : 0),
            (long)y - (isBottom ? symbol.Height - 1 : 0),
            Combination
        );
        if (!movesFirst) {
            s += length;
        }
    }

    Jbig2Bitmap ReadSymbol(out bool isRefined) {
        var id = arithmetic == null
            ? Tables.SymbolId.Decode(reader) ?? -1
            : arithmetic.DecodeSymbolId(Numbers.SymbolId, symbolIdLength);
        if (id < 0 || id >= symbols.Count) {
            throw new IOException($"JBIG2 text region uses symbol {id} of {symbols.Count}.");
        }
        var symbol = symbols[id];
        isRefined = Refines
            && (arithmetic == null ? reader.ReadBit() : arithmetic.DecodeInteger(Numbers.IsRefined))
                == 1;
        if (!isRefined) {
            return symbol;
        }

        var widthChange = Number(Tables.RefinementWidth, Numbers.RefinementWidth);
        var heightChange = Number(Tables.RefinementHeight, Numbers.RefinementHeight);
        var dx = (widthChange >> 1) + Number(Tables.RefinementX, Numbers.RefinementX);
        var dy = (heightChange >> 1) + Number(Tables.RefinementY, Numbers.RefinementY);
        return Refine(symbol, symbol.Width + widthChange, symbol.Height + heightChange, dx, dy);
    }

    /// <summary>Decodes a changed version of a symbol.</summary>
    internal Jbig2Bitmap Refine(Jbig2Bitmap symbol, int width, int height, int dx, int dy) {
        if (arithmetic != null) {
            return RegionDecoder.Refine(
                memory,
                arithmetic,
                RefinementContexts,
                RefinementTemplate,
                RefinementPixels,
                width,
                height,
                symbol,
                dx,
                dy
            );
        }

        // Among Huffman codes, the arithmetic-coded pixels are a block of whole bytes.
        var size = Tables.RefinementSize.Decode(reader) ?? 0;
        reader.Align();
        var result = RegionDecoder.Refine(
            memory,
            new ArithmeticDecoder(reader),
            RefinementContexts,
            RefinementTemplate,
            RefinementPixels,
            width,
            height,
            symbol,
            dx,
            dy
        );
        reader.Skip(size);
        return result;
    }

    int? NumberOrEnd(HuffmanTable table, byte[] contexts) =>
        arithmetic == null ? table.Decode(reader) : arithmetic.DecodeInteger(contexts);

    int Number(HuffmanTable table, byte[] contexts) => NumberOrEnd(table, contexts)
        ?? throw new IOException("JBIG2 text region is missing a number.");

    /// <summary>How many bits it takes to number this many things.</summary>
    internal static int BitsFor(long count) {
        var bits = 0;
        while (1L << bits < count) {
            bits++;
        }
        return bits;
    }
}
