// Mechanically translated from: org/apache/pdfbox/filter/CCITTFaxEncoderStream.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.IO;
using System.Runtime.CompilerServices;
using DripSharp.PdfCarton.IO;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Filters;

sealed class CCITTFaxEncoderStream : OutputStream {
    int currentBufferLength;

    byte[] inputBuffer = null;

    readonly int inputBufferLength = default;

    readonly int columns = default;

    readonly int rows = default;

    int[] changesCurrentRow = null;

    int[] changesReferenceRow = null;

    int currentRow;

    int changesCurrentRowLength;

    int changesReferenceRowLength;

    readonly byte[] output = new byte[1024];

    int outputLength;

    // The low pendingBitCount bits (at most 7 between writes) are still to be put out.
    uint pendingBits;

    int pendingBitCount;

    readonly int fillOrder = default;

    readonly Stream stream = null;

    internal CCITTFaxEncoderStream(Stream stream, int columns, int rows, int fillOrder) {
        this.currentBufferLength = 0;
        this.currentRow = 0;
        this.changesCurrentRowLength = 0;
        this.changesReferenceRowLength = 0;

        this.stream = stream;
        this.columns = columns;
        this.rows = rows;
        this.fillOrder = fillOrder;
        this.changesReferenceRow = new int[columns];
        this.changesCurrentRow = new int[columns];
        this.inputBufferLength = (columns + 7) / 8;
        this.inputBuffer = new byte[this.inputBufferLength];
    }

    internal override void Write(int b) {
        this.inputBuffer[this.currentBufferLength] = (byte)b;
        this.currentBufferLength++;
        if (this.currentBufferLength == this.inputBufferLength) {
            EncodeRow();
            this.currentBufferLength = 0;
        }
    }

    public override void Write(byte[] buffer, int offset, int count) {
        if (this.inputBufferLength == 0) {
            base.Write(buffer, offset, count);
            return;
        }
        JavaCompat.CheckStreamRange(buffer, offset, count);
        while (count > 0) {
            var copied = Math.Min(count, this.inputBufferLength - this.currentBufferLength);
            Buffer.BlockCopy(buffer, offset, this.inputBuffer, this.currentBufferLength, copied);
            offset += copied;
            count -= copied;
            this.currentBufferLength += copied;
            if (this.currentBufferLength == this.inputBufferLength) {
                EncodeRow();
                this.currentBufferLength = 0;
            }
        }
    }

    public override void Flush() {
        this.stream.Flush();
    }

    public override void Dispose() {
        this.changesCurrentRow = null;
        this.changesReferenceRow = null;
        this.inputBuffer = null;
        this.stream.Dispose();
    }

    // Pages are encoded one at a time, too few for tiered compilation to help, so
    // the inner methods are optimized from the first call (512 is
    // MethodImplOptions.AggressiveOptimization, which netstandard2.0 lacks).
    [MethodImpl((MethodImplOptions)512)]
    void EncodeRow() {
        this.currentRow++;
        var tmp = this.changesReferenceRow;
        this.changesReferenceRow = this.changesCurrentRow;
        this.changesCurrentRow = tmp;
        this.changesReferenceRowLength = this.changesCurrentRowLength;
        this.changesCurrentRowLength = 0;
        int color = 0; // of the run so far, as a whole byte
        for (int i = 0; i < this.inputBufferLength; i++) {
            var different = this.inputBuffer[i] ^ color;
            while (different != 0) {
                var bit = LeadingZeros[different];
                var index = i * 8 + bit;
                if (index >= this.columns) {
                    break;
                }
                this.changesCurrentRow[this.changesCurrentRowLength++] = index;
                color ^= 255;
                different = (different ^ 255) & (255 >> bit);
            }
        }
        EncodeRowType6();
        if (this.currentRow == this.rows) {
            WriteEOL();
            WriteEOL();
            Fill();
        }
        FlushOutput();
    }

    void EncodeRowType6() {
        Encode2D();
    }

    void WriteRun(int runLength, bool white) {
        var nonterm = runLength / 64;
        Code[] codes = white ? WHITE_NONTERMINATING_CODES : BLACK_NONTERMINATING_CODES;
        while (nonterm > 0) {
            if (nonterm >= codes.Length) {
                Write(codes[codes.Length - 1].code, codes[codes.Length - 1].length);
                nonterm -= codes.Length;
            } else {
                Write(codes[nonterm - 1].code, codes[nonterm - 1].length);
                nonterm = 0;
            }
        }
        Code c = white
            ? WHITE_TERMINATING_CODES[runLength % 64]
            : BLACK_TERMINATING_CODES[runLength % 64];
        Write(c.code, c.length);
    }

    [MethodImpl((MethodImplOptions)512)]
    void Encode2D() {
        bool white = true;
        int index = 0;
        // The first change after index in each row. Index never goes back, so nor do these.
        int change = 0;
        int refChange = 0;
        while (index < this.columns) {
            // At the start of the row, a change at position 0 counts as well.
            if (index != 0 || !white) {
                while (change < this.changesCurrentRowLength
                    && this.changesCurrentRow[change] <= index
                ) {
                    change++;
                }
                while (refChange < this.changesReferenceRowLength
                    && this.changesReferenceRow[refChange] <= index
                ) {
                    refChange++;
                }
            }
            // Changes to black have even numbers, changes to white odd ones.
            var oppositeRefChange = refChange + (((refChange & 1) == 0) == white ? 0 : 1);
            var nextChange = CurrentChange(change);
            var nextRef = ReferenceChange(oppositeRefChange);
            var secondRef = ReferenceChange(oppositeRefChange + 1);
            var difference = nextChange - nextRef;
            if (nextChange > secondRef) {
                Write(1, 4);
                index = secondRef;
            } else {
                if (difference > 3 || difference < -3) {
                    Write(1, 3);
                    var secondChange = CurrentChange(change + 1);
                    WriteRun(nextChange - index, white);
                    WriteRun(secondChange - nextChange, !white);
                    index = secondChange;
                } else {
                    switch (difference) {
                        case 0:
                            Write(1, 1);
                            break;
                        case 1:
                            Write(3, 3);
                            break;
                        case 2:
                            Write(3, 6);
                            break;
                        case 3:
                            Write(3, 7);
                            break;
                        case -1:
                            Write(2, 3);
                            break;
                        case -2:
                            Write(2, 6);
                            break;
                        case -3:
                            Write(2, 7);
                            break;
                        default:
                            break;
                    }
                    white = !white;
                    index = nextRef + difference;
                }
            }
        }
    }

    int CurrentChange(int i) {
        return i < this.changesCurrentRowLength ? this.changesCurrentRow[i] : this.columns;
    }

    int ReferenceChange(int i) {
        return i < this.changesReferenceRowLength ? this.changesReferenceRow[i] : this.columns;
    }

    [MethodImpl((MethodImplOptions)512)]
    void Write(int code, int codeLength) {
        this.pendingBits = (this.pendingBits << codeLength) | (uint)code;
        this.pendingBitCount += codeLength;
        while (this.pendingBitCount >= 8) {
            this.pendingBitCount -= 8;
            WriteOutput((byte)(this.pendingBits >> this.pendingBitCount));
        }
    }

    void WriteOutput(byte value) {
        if (this.fillOrder != TIFFExtension.FillLeftToRight) {
            value = ReverseBits(value);
        }
        if (this.outputLength == this.output.Length) {
            FlushOutput();
        }
        this.output[this.outputLength++] = value;
    }

    void FlushOutput() {
        this.stream.Write(this.output, 0, this.outputLength);
        this.outputLength = 0;
    }

    static byte ReverseBits(int value) {
        value = ((value & 0x55) << 1) | ((value >> 1) & 0x55);
        value = ((value & 0x33) << 2) | ((value >> 2) & 0x33);
        return (byte)((value << 4) | (value >> 4));
    }

    void WriteEOL() {
        Write(1, 12);
    }

    void Fill() {
        if (this.pendingBitCount != 0) {
            WriteOutput((byte)(this.pendingBits << (8 - this.pendingBitCount)));
        }
        this.pendingBitCount = 0;
    }

    internal class Code {
        internal Code(int code, int length) {
            this.code = code;
            this.length = length;
        }

        internal readonly int code = default;

        internal readonly int length = default;
    }

    // Of a value as a byte.
    static readonly byte[] LeadingZeros = new byte[256];

    static readonly Code[] WHITE_TERMINATING_CODES = null;

    static readonly Code[] WHITE_NONTERMINATING_CODES = null;

    static readonly Code[] BLACK_TERMINATING_CODES = null;

    static readonly Code[] BLACK_NONTERMINATING_CODES = null;

    static CCITTFaxEncoderStream() {
        for (int i = 1; i < 256; i++) {
            for (int bits = i; bits < 128; bits <<= 1) {
                LeadingZeros[i]++;
            }
        }
        WHITE_TERMINATING_CODES = new Code[64];
        WHITE_NONTERMINATING_CODES = new Code[40];
        for (int i = 0; i < CCITTFaxDecoderStream.WhiteCodes.Length; i++) {
            var bitLength = i + 4;
            for (int j = 0; j < CCITTFaxDecoderStream.WhiteCodes[i].Length; j++) {
                int value2 = CCITTFaxDecoderStream.WhiteRunLengths[i][j];
                int code = CCITTFaxDecoderStream.WhiteCodes[i][j];
                if (value2 < 64) {
                    WHITE_TERMINATING_CODES[value2] = new Code(code, bitLength);
                } else {
                    WHITE_NONTERMINATING_CODES[value2 / 64 - 1] = new Code(code, bitLength);
                }
            }
        }
        BLACK_TERMINATING_CODES = new Code[64];
        BLACK_NONTERMINATING_CODES = new Code[40];
        for (int i = 0; i < CCITTFaxDecoderStream.BLACK_CODES.Length; i++) {
            var bitLength = i + 2;
            for (int j = 0; j < CCITTFaxDecoderStream.BLACK_CODES[i].Length; j++) {
                int value2 = CCITTFaxDecoderStream.BLACK_RUN_LENGTHS[i][j];
                int code = CCITTFaxDecoderStream.BLACK_CODES[i][j];
                if (value2 < 64) {
                    BLACK_TERMINATING_CODES[value2] = new Code(code, bitLength);
                } else {
                    BLACK_NONTERMINATING_CODES[value2 / 64 - 1] = new Code(code, bitLength);
                }
            }
        }
    }
}
