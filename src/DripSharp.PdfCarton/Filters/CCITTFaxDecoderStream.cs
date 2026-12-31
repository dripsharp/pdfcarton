// Mechanically translated from: org/apache/pdfbox/filter/CCITTFaxDecoderStream.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.IO;
using DripSharp.PdfCarton.IO;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Filters;

sealed class CCITTFaxDecoderStream : FilterInputStream {
    // The rows of changes start this long, and grow with the data.
    const int FirstChanges = 256;

    // They may always take this much memory, whatever the limit for decoded streams.
    const long LeastRowBytes = 16 << 20;

    // The longest array that .NET allows.
    internal const int LongestArray = 0x7FFFFFC7;

    // The changes of the row above are searched in blocks of this many. It is even.
    const int BlockLength = 64;

    readonly int columns = default;

    readonly byte[] decodedRow = null;

    readonly bool optionG32D = default;

    readonly bool optionG3Fill = default;

    readonly bool optionUncompressed = default;

    readonly bool optionByteAligned = default;

    readonly int type = default;

    int decodedLength = default;

    int decodedPos = default;

    int[] changesReferenceRow = null;

    int[] changesCurrentRow = null;

    int changesReferenceRowCount = default;

    int changesCurrentRowCount = default;

    int lastChangingElement;

    // For each block of the row above but the first: the greatest change from its start to the end
    // of the row, first of those with an even index, then of those with an odd one.
    int[] greatestChanges = [];

    internal CCITTFaxDecoderStream(
        Stream stream,
        int columns,
        int type,
        long options,
        bool byteAligned
    )
        : base(stream) {
        this.lastChangingElement = 0;
        this.buffer = -1;
        this.bufferPos = -1;

        this.columns = columns;
        this.type = type;
        this.decodedRow = new byte[(columns + 7L) / 8];
        this.changesReferenceRow = new int[Math.Min(columns + 2L, FirstChanges)];
        this.changesCurrentRow = new int[this.changesReferenceRow.Length];
        switch (type) {
            case TIFFExtension.CompressionCcittModifiedHuffmanRle:
                this.optionByteAligned = byteAligned;
                this.optionG32D = false;
                this.optionG3Fill = false;
                this.optionUncompressed = false;
                break;
            case TIFFExtension.CompressionCcittT4:
                this.optionByteAligned = byteAligned;
                this.optionG32D = (options & TIFFExtension.Group3opt2dencoding) != 0;
                this.optionG3Fill = (options & TIFFExtension.Group3optFillbits) != 0;
                this.optionUncompressed = (options & TIFFExtension.Group3optUncompressed) != 0;
                break;
            case TIFFExtension.CompressionCcittT6:
                this.optionByteAligned = byteAligned;
                this.optionG32D = false;
                this.optionG3Fill = false;
                this.optionUncompressed = (options & TIFFExtension.Group4optUncompressed) != 0;
                break;
            default:
                throw new ArgumentException($"Illegal parameter: {type}");
        }
    }

    void Fetch() {
        if (this.decodedPos >= this.decodedLength) {
            this.decodedLength = 0;
            try {
                DecodeRow();
            } catch (IndexOutOfRangeException e) {
                throw new IOException("Malformed CCITT stream", e);
            } catch (EndOfStreamException) {
                if (this.decodedLength != 0) {
                    throw;
                }
                this.decodedLength = -1;
            }
            this.decodedPos = 0;
        }
    }

    void AddChange(int index) {
        if (this.changesCurrentRowCount == this.changesCurrentRow.Length) {
            GrowCurrentRow();
        }
        this.changesCurrentRow[this.changesCurrentRowCount++] = index;
    }

    // Each change takes a bit of the data at least. A row of columns + 2 changes stays full, and
    // the next change is out of its range.
    void GrowCurrentRow() {
        var length =
            Math.Min(Math.Min(this.columns + 2L, LongestArray), this.changesCurrentRow.Length * 2L);
        // The row above can become as long.
        var allowed = Math.Max(LeastRowBytes, PdfCartonSettings.AllowedDecodedBytes(0));
        if (length * 2 * sizeof(int) > allowed) {
            throw DecodeLimit.Exceeded(allowed);
        }
        Array.Resize(ref this.changesCurrentRow, (int)length);
    }

    void Decode1D() {
        int index = 0;
        bool white = true;
        this.changesCurrentRowCount = 0;
        do {
            int completeRun;
            if (white) {
                completeRun = DecodeRun(whiteRunTree);
            } else {
                completeRun = DecodeRun(blackRunTree);
            }
            index += completeRun;
            AddChange(index);
            white = !white;
        } while (index < this.columns);
    }

    void Decode2D() {
        this.changesReferenceRowCount = this.changesCurrentRowCount;
        var tmp = this.changesCurrentRow;
        this.changesCurrentRow = this.changesReferenceRow;
        this.changesReferenceRow = tmp;
        FindGreatestChanges();
        bool white = true;
        int index = 0;
        this.changesCurrentRowCount = 0;
        while (index < this.columns) {
            var n = codeTree.root;
            while (true) {
                n = n.Walk(ReadBit());
                if (n == null) {
                    goto next2;
                } else {
                    if (n.isLeaf) {
                        switch (n.value) {
                            case VALUE_HMODE:
                                int runLength;
                                runLength = DecodeRun(white ? whiteRunTree : blackRunTree);
                                index += runLength;
                                AddChange(index);
                                runLength = DecodeRun(white ? blackRunTree : whiteRunTree);
                                index += runLength;
                                AddChange(index);
                                break;
                            case VALUE_PASSMODE:
                                var pChangingElement = GetNextChangingElement(index, white) + 1;
                                if (pChangingElement >= this.changesReferenceRowCount) {
                                    index = this.columns;
                                } else {
                                    index = this.changesReferenceRow[pChangingElement];
                                }
                                break;
                            default:
                                var vChangingElement = GetNextChangingElement(index, white);
                                if (vChangingElement >= this.changesReferenceRowCount
                                    || vChangingElement == -1
                                ) {
                                    index = this.columns + n.value;
                                } else {
                                    index = this.changesReferenceRow[vChangingElement] + n.value;
                                }
                                AddChange(index);
                                white = !white;
                                break;
                        }
                        goto next2;
                    }
                }
            }
            next2:
            ;
        }
    }

    // The changes of a damaged row need not be in order, so the last one is not always the greatest.
    void FindGreatestChanges() {
        var count = this.changesReferenceRowCount;
        if (count <= BlockLength) {
            return;
        }
        var length = ((count - 1) / BlockLength + 1) * 2;
        if (this.greatestChanges.Length < length) {
            this.greatestChanges = new int[Math.Max(length, this.greatestChanges.Length * 2)];
        }
        var even = int.MinValue;
        var odd = int.MinValue;
        for (var i = count - 1; i >= BlockLength; i--) {
            if ((i & 1) == 0) {
                even = Math.Max(even, this.changesReferenceRow[i]);
            } else {
                odd = Math.Max(odd, this.changesReferenceRow[i]);
            }
            if (i % BlockLength == 0) {
                this.greatestChanges[i / BlockLength * 2] = even;
                this.greatestChanges[i / BlockLength * 2 + 1] = odd;
            }
        }
    }

    // A search that finds a change starts the next one near it, so all of these together take time
    // linear in the codes. One that finds none must not go through the rest of the row, because
    // every code can start the same search again.
    int GetNextChangingElement(int a0, bool white) {
        var start = (this.lastChangingElement & -2) + (white ? 0 : 1);
        if (start > 2) {
            start -= 2;
        }
        if (a0 == 0) {
            return start;
        }
        for (int i = start; i < this.changesReferenceRowCount; i += 2) {
            if (a0 < this.changesReferenceRow[i]) {
                this.lastChangingElement = i;
                return i;
            }
            var next = i + 2;
            if (next % BlockLength < 2
                && next < this.changesReferenceRowCount
                && a0 >= this.greatestChanges[next / BlockLength * 2 + (next & 1)]
            ) {
                return -1;
            }
        }
        return -1;
    }

    void DecodeRowType2() {
        if (this.optionByteAligned) {
            ResetBuffer();
        }
        Decode1D();
    }

    void DecodeRowType4() {
        if (this.optionByteAligned) {
            ResetBuffer();
        }
        while (true) {
            var n = eolOnlyTree.root;
            while (true) {
                n = n.Walk(ReadBit());
                if (n == null) {
                    goto next2;
                }
                if (n.isLeaf) {
                    goto done;
                }
            }
            next2:
            ;
        }
        done:
        ;
        if (!this.optionG32D || ReadBit()) {
            Decode1D();
        } else {
            Decode2D();
        }
    }

    void DecodeRowType6() {
        if (this.optionByteAligned) {
            ResetBuffer();
        }
        Decode2D();
    }

    void DecodeRow() {
        switch (this.type) {
            case TIFFExtension.CompressionCcittModifiedHuffmanRle:
                DecodeRowType2();
                break;
            case TIFFExtension.CompressionCcittT4:
                DecodeRowType4();
                break;
            case TIFFExtension.CompressionCcittT6:
                DecodeRowType6();
                break;
            default:
                throw new ArgumentException($"Illegal parameter: {this.type}");
        }
        int index = 0;
        bool white = true;
        this.lastChangingElement = 0;
        Array.Clear(this.decodedRow, 0, this.decodedRow.Length);
        for (int i = 0; i <= this.changesCurrentRowCount; i++) {
            var nextChange = this.columns;
            if (i != this.changesCurrentRowCount) {
                nextChange = this.changesCurrentRow[i];
            }
            if (nextChange > this.columns) {
                nextChange = this.columns;
            }
            if (nextChange > index) {
                if (!white) {
                    SetBits(this.decodedRow, index, nextChange);
                }
                index = nextChange;
            }
            white = !white;
        }
        if (index != this.columns) {
            throw new IOException(
                $"Sum of run-lengths does not equal scan line width: {index} > {this.columns}"
            );
        }
        this.decodedLength = (int)((index + 7L) / 8);
    }

    // Sets the bits from start up to end, which is after start; the first bit
    // of a byte is its highest.
    static void SetBits(byte[] row, int start, int end) {
        var last = (end - 1) >> 3;
        var first = start >> 3;
        var firstMask = 0xFF >> (start & 7);
        var lastMask = 0xFF << (7 - ((end - 1) & 7));
        if (first == last) {
            row[first] |= (byte)(firstMask & lastMask);
            return;
        }
        row[first] |= (byte)firstMask;
        for (var i = first + 1; i < last; i++) {
            row[i] = 0xFF;
        }
        row[last] |= (byte)lastMask;
    }

    int DecodeRun(Tree tree) {
        int total = 0;
        var n = tree.root;
        while (true) {
            var bit = ReadBit();
            n = n.Walk(bit);
            if (n == null) {
                throw new IOException("Unknown code in Huffman RLE stream");
            }
            if (n.isLeaf) {
                total += n.value;
                if (n.value >= 64) {
                    n = tree.root;
                } else {
                    if (n.value >= 0) {
                        return total;
                    } else {
                        return this.columns;
                    }
                }
            }
        }
    }

    void ResetBuffer() {
        this.bufferPos = -1;
    }

    internal int buffer;

    internal int bufferPos;

    bool ReadBit() {
        if (this.bufferPos < 0 || this.bufferPos > 7) {
            this.buffer = JavaCompat.InputStreamRead(@in);
            if (this.buffer == -1) {
                throw new EndOfStreamException("Unexpected end of Huffman RLE stream");
            }
            this.bufferPos = 0;
        }
        var isSet = (this.buffer & 128) != 0;
        this.buffer <<= 1;
        this.bufferPos++;
        return isSet;
    }

    internal override int Read() {
        if (this.decodedLength < 0) {
            return 0;
        }
        if (this.decodedPos >= this.decodedLength) {
            Fetch();
            if (this.decodedLength < 0) {
                return 0;
            }
        }
        return (int)this.decodedRow[this.decodedPos++];
    }

    internal override int ReadBytes(byte[] b, int off, int len) {
        if (this.decodedLength < 0) {
            JavaCompat.Fill(b, off, off + len, (byte)0);
            return len;
        }
        if (this.decodedPos >= this.decodedLength) {
            Fetch();
            if (this.decodedLength < 0) {
                JavaCompat.Fill(b, off, off + len, (byte)0);
                return len;
            }
        }
        var read = Math.Min(this.decodedLength - this.decodedPos, len);
        JavaCompat.ArrayCopy(this.decodedRow, this.decodedPos, b, off, read);
        this.decodedPos += read;
        return read;
    }

    internal override long Skip(long n) {
        if (this.decodedLength < 0) {
            return -1;
        }
        if (this.decodedPos >= this.decodedLength) {
            Fetch();
            if (this.decodedLength < 0) {
                return -1;
            }
        }
        var skipped = (int)Math.Min(this.decodedLength - this.decodedPos, n);
        this.decodedPos += skipped;
        return skipped;
    }

    internal override bool MarkSupported() {
        return false;
    }

    internal override void Reset() {
        throw new IOException("mark/reset not supported");
    }

    internal sealed class Node {
        internal Node left = null;

        internal Node right = null;

        internal int value = default;

        internal bool canBeFill = false;

        internal bool isLeaf = false;

        internal void Set(bool next, Node node) {
            if (!next) {
                this.left = node;
            } else {
                this.right = node;
            }
        }

        internal Node Walk(bool next) {
            return next ? this.right : this.left;
        }

        public override string ToString() {
            return $"[leaf={JavaCompat.StringValueOf(this.isLeaf)}, value={this.value}, canBeFill={JavaCompat.StringValueOf(this.canBeFill)}]";
        }
    }

    internal sealed class Tree {
        internal readonly Node root = new Node();

        internal void Fill(int depth, int path, int value) {
            var current = this.root;
            for (int i = 0; i < depth; i++) {
                var bitPos = depth - 1 - i;
                var isSet = ((path >> bitPos) & 1) == 1;
                var next = current.Walk(isSet);
                if (next == null) {
                    next = new Node();
                    if (i == depth - 1) {
                        next.value = value;
                        next.isLeaf = true;
                    }
                    if (path == 0) {
                        next.canBeFill = true;
                    }
                    current.Set(isSet, next);
                } else {
                    if (next.isLeaf) {
                        throw new IOException("node is leaf, no other following");
                    }
                }
                current = next;
            }
        }

        internal void Fill(int depth, int path, Node node) {
            var current = this.root;
            for (int i = 0; i < depth; i++) {
                var bitPos = depth - 1 - i;
                var isSet = ((path >> bitPos) & 1) == 1;
                var next = current.Walk(isSet);
                if (next == null) {
                    if (i == depth - 1) {
                        next = node;
                    } else {
                        next = new Node();
                    }
                    if (path == 0) {
                        next.canBeFill = true;
                    }
                    current.Set(isSet, next);
                } else {
                    if (next.isLeaf) {
                        throw new IOException("node is leaf, no other following");
                    }
                }
                current = next;
            }
        }
    }

    internal static readonly short[][] BLACK_CODES;

    internal static readonly short[][] BLACK_RUN_LENGTHS;

    public static readonly short[][] WhiteCodes;

    public static readonly short[][] WhiteRunLengths;

    internal static readonly Node EOL = null;

    internal static readonly Node FILL = null;

    internal static readonly Tree blackRunTree = null;

    internal static readonly Tree whiteRunTree = null;

    internal static readonly Tree eolOnlyTree = null;

    internal static readonly Tree codeTree = null;

    internal const int VALUE_EOL = -2000;

    internal const int VALUE_FILL = -1000;

    internal const int VALUE_PASSMODE = -3000;

    internal const int VALUE_HMODE = -4000;

    static CCITTFaxDecoderStream() {
        BLACK_CODES = new short[][] {
            new short[] { 2, 3 },
            new short[] { 2, 3 },
            new short[] { 2, 3 },
            new short[] { 3 },
            new short[] { 4, 5 },
            new short[] { 4, 5, 7 },
            new short[] { 4, 7 },
            new short[] { 24 },
            new short[] { 23, 24, 55, 8, 15 },
            new short[] { 23, 24, 40, 55, 103, 104, 108, 8, 12, 13 },
            new short[] {
                18,
                19,
                20,
                21,
                22,
                23,
                28,
                29,
                30,
                31,
                36,
                39,
                40,
                43,
                44,
                51,
                52,
                53,
                55,
                56,
                82,
                83,
                84,
                85,
                86,
                87,
                88,
                89,
                90,
                91,
                100,
                101,
                102,
                103,
                104,
                105,
                106,
                107,
                108,
                109,
                200,
                201,
                202,
                203,
                204,
                205,
                210,
                211,
                212,
                213,
                214,
                215,
                218,
                219,
            },
            new short[] {
                74,
                75,
                76,
                77,
                82,
                83,
                84,
                85,
                90,
                91,
                100,
                101,
                108,
                109,
                114,
                115,
                116,
                117,
                118,
                119,
            },
        };
        BLACK_RUN_LENGTHS = new short[][] {
            new short[] { 3, 2 },
            new short[] { 1, 4 },
            new short[] { 6, 5 },
            new short[] { 7 },
            new short[] { 9, 8 },
            new short[] { 10, 11, 12 },
            new short[] { 13, 14 },
            new short[] { 15 },
            new short[] { 16, 17, 0, 18, 64 },
            new short[] { 24, 25, 23, 22, 19, 20, 21, 1792, 1856, 1920 },
            new short[] {
                1984,
                2048,
                2112,
                2176,
                2240,
                2304,
                2368,
                2432,
                2496,
                2560,
                52,
                55,
                56,
                59,
                60,
                320,
                384,
                448,
                53,
                54,
                50,
                51,
                44,
                45,
                46,
                47,
                57,
                58,
                61,
                256,
                48,
                49,
                62,
                63,
                30,
                31,
                32,
                33,
                40,
                41,
                128,
                192,
                26,
                27,
                28,
                29,
                34,
                35,
                36,
                37,
                38,
                39,
                42,
                43,
            },
            new short[] {
                640,
                704,
                768,
                832,
                1280,
                1344,
                1408,
                1472,
                1536,
                1600,
                1664,
                1728,
                512,
                576,
                896,
                960,
                1024,
                1088,
                1152,
                1216,
            },
        };
        WhiteCodes = new short[][] {
            new short[] { 7, 8, 11, 12, 14, 15 },
            new short[] { 18, 19, 20, 27, 7, 8 },
            new short[] { 23, 24, 42, 43, 3, 52, 53, 7, 8 },
            new short[] { 19, 23, 24, 36, 39, 40, 43, 3, 55, 4, 8, 12 },
            new short[] {
                18,
                19,
                20,
                21,
                22,
                23,
                26,
                27,
                2,
                36,
                37,
                40,
                41,
                42,
                43,
                44,
                45,
                3,
                50,
                51,
                52,
                53,
                54,
                55,
                4,
                74,
                75,
                5,
                82,
                83,
                84,
                85,
                88,
                89,
                90,
                91,
                100,
                101,
                103,
                104,
                10,
                11,
            },
            new short[] {
                152,
                153,
                154,
                155,
                204,
                205,
                210,
                211,
                212,
                213,
                214,
                215,
                216,
                217,
                218,
                219,
            },
            new short[] { },
            new short[] { 8, 12, 13 },
            new short[] { 18, 19, 20, 21, 22, 23, 28, 29, 30, 31 },
        };
        WhiteRunLengths = new short[][] {
            new short[] { 2, 3, 4, 5, 6, 7 },
            new short[] { 128, 8, 9, 64, 10, 11 },
            new short[] { 192, 1664, 16, 17, 13, 14, 15, 1, 12 },
            new short[] { 26, 21, 28, 27, 18, 24, 25, 22, 256, 23, 20, 19 },
            new short[] {
                33,
                34,
                35,
                36,
                37,
                38,
                31,
                32,
                29,
                53,
                54,
                39,
                40,
                41,
                42,
                43,
                44,
                30,
                61,
                62,
                63,
                0,
                320,
                384,
                45,
                59,
                60,
                46,
                49,
                50,
                51,
                52,
                55,
                56,
                57,
                58,
                448,
                512,
                640,
                576,
                47,
                48,
            },
            new short[] {
                1472,
                1536,
                1600,
                1728,
                704,
                768,
                832,
                896,
                960,
                1024,
                1088,
                1152,
                1216,
                1280,
                1344,
                1408,
            },
            new short[] { },
            new short[] { 1792, 1856, 1920 },
            new short[] { 1984, 2048, 2112, 2176, 2240, 2304, 2368, 2432, 2496, 2560 },
        };
        {
            EOL = new Node();
            EOL.isLeaf = true;
            EOL.value = VALUE_EOL;
            FILL = new Node();
            FILL.value = VALUE_FILL;
            FILL.left = FILL;
            FILL.right = EOL;
            eolOnlyTree = new Tree();
            try {
                eolOnlyTree.Fill(12, 0, FILL);
                eolOnlyTree.Fill(12, 1, EOL);
            } catch (IOException e) {
                throw new JavaAssertionError(e);
            }
            blackRunTree = new Tree();
            try {
                for (int i = 0; i < BLACK_CODES.Length; i++) {
                    for (int j = 0; j < BLACK_CODES[i].Length; j++) {
                        blackRunTree.Fill(i + 2, BLACK_CODES[i][j], BLACK_RUN_LENGTHS[i][j]);
                    }
                }
                blackRunTree.Fill(12, 0, FILL);
                blackRunTree.Fill(12, 1, EOL);
            } catch (IOException e) {
                throw new JavaAssertionError(e);
            }
            whiteRunTree = new Tree();
            try {
                for (int i = 0; i < WhiteCodes.Length; i++) {
                    for (int j = 0; j < WhiteCodes[i].Length; j++) {
                        whiteRunTree.Fill(i + 4, WhiteCodes[i][j], WhiteRunLengths[i][j]);
                    }
                }
                whiteRunTree.Fill(12, 0, FILL);
                whiteRunTree.Fill(12, 1, EOL);
            } catch (IOException e) {
                throw new JavaAssertionError(e);
            }
            codeTree = new Tree();
            try {
                codeTree.Fill(4, 1, VALUE_PASSMODE);
                codeTree.Fill(3, 1, VALUE_HMODE);
                codeTree.Fill(1, 1, 0);
                codeTree.Fill(3, 3, 1);
                codeTree.Fill(6, 3, 2);
                codeTree.Fill(7, 3, 3);
                codeTree.Fill(3, 2, -1);
                codeTree.Fill(6, 2, -2);
                codeTree.Fill(7, 2, -3);
            } catch (IOException e) {
                throw new JavaAssertionError(e);
            }
        }
    }
}
