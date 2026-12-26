// Mechanically translated from: org/apache/pdfbox/filter/Predictor.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.IO;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.IO;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Filters;

public sealed class Predictor {
    Predictor() { }

    internal static void DecodePredictorRow(
        int predictor,
        int colors,
        int bitsPerComponent,
        int columns,
        byte[] actline,
        byte[] lastline
    ) {
        if (predictor == 1) {
            return;
        }
        var bitsPerPixel = colors * bitsPerComponent;
        var bytesPerPixel = (bitsPerPixel + 7) / 8;
        var rowlength = actline.Length;
        switch (predictor) {
            case var __case_61_18_0 when __case_61_18_0 == 2:
                if (bitsPerComponent == 8) {
                    for (int p = bytesPerPixel; p < rowlength; p++) {
                        var sub = (int)actline[p];
                        var left = (int)actline[p - bytesPerPixel];
                        actline[p] = (byte)(sub + left);
                    }
                    break;
                }
                if (bitsPerComponent == 16) {
                    for (int p = bytesPerPixel; p < rowlength - 1; p += 2) {
                        var sub = (actline[p] << 8) + actline[p + 1];
                        var left = (actline[p - bytesPerPixel] << 8) + actline[p - bytesPerPixel + 1];
                        actline[p] = (byte)((sub + left >> 8) & 255);
                        actline[p + 1] = (byte)(sub + left & 255);
                    }
                    break;
                }
                if (bitsPerComponent == 1 && colors == 1) {
                    for (int p = 0; p < rowlength; p++) {
                        for (int bit = 7; bit >= 0; --bit) {
                            var sub = ((sbyte)actline[p] >> bit) & 1;
                            if (p == 0 && bit == 7) {
                                continue;
                            }
                            int left;
                            if (bit == 7) {
                                left = actline[p - 1] & 1;
                            } else {
                                left = ((sbyte)actline[p] >> (bit + 1)) & 1;
                            }
                            if ((sub + left & 1) == 0) {
                                JavaCompat.CompoundAssign(
                                    ref actline[p],
                                    __dripsharpValue_115_33_0 =>
                                        (byte)((sbyte)__dripsharpValue_115_33_0 & ~(1 << bit))
                                );
                            } else {
                                JavaCompat.CompoundAssign(
                                    ref actline[p],
                                    __dripsharpValue_120_33_0 =>
                                        (byte)(__dripsharpValue_120_33_0 | (1 << bit))
                                );
                            }
                        }
                    }
                    break;
                }
                var elements = columns * colors;
                for (int p = colors; p < elements; ++p) {
                    var bytePosSub = p * bitsPerComponent / 8;
                    var bitPosSub = 8 - (p * bitsPerComponent % 8) - bitsPerComponent;
                    var bytePosLeft = (p - colors) * bitsPerComponent / 8;
                    var bitPosLeft = 8 - ((p - colors) * bitsPerComponent % 8) - bitsPerComponent;
                    var sub = GetBitSeq((sbyte)actline[bytePosSub], bitPosSub, bitsPerComponent);
                    var left = GetBitSeq((sbyte)actline[bytePosLeft], bitPosLeft, bitsPerComponent);
                    actline[bytePosSub] = (byte)CalcSetBitSeq(
                        (sbyte)actline[bytePosSub],
                        bitPosSub,
                        bitsPerComponent,
                        sub + left
                    );
                }
                break;
            case var __case_140_18_0 when __case_140_18_0 == 10:
                break;
            case var __case_144_18_0 when __case_144_18_0 == 11:
                for (int p = bytesPerPixel; p < rowlength; p++) {
                    int sub = (sbyte)actline[p];
                    int left = (sbyte)actline[p - bytesPerPixel];
                    actline[p] = (byte)(sub + left);
                }
                break;
            case var __case_153_18_0 when __case_153_18_0 == 12:
                for (int p = 0; p < rowlength; p++) {
                    var up = (int)actline[p];
                    var prior = (int)lastline[p];
                    actline[p] = (byte)(up + prior & 255);
                }
                break;
            case var __case_162_18_0 when __case_162_18_0 == 13:
                for (int p = 0; p < rowlength; p++) {
                    var avg = (int)actline[p];
                    int left = p - bytesPerPixel >= 0 ? (int)actline[p - bytesPerPixel] : 0;
                    var up = (int)lastline[p];
                    actline[p] = (byte)(avg + (left + up) / 2 & 255);
                }
                break;
            case var __case_172_18_0 when __case_172_18_0 == 14:
                for (int p = 0; p < rowlength; p++) {
                    var paeth = (int)actline[p];
                    int a = p - bytesPerPixel >= 0 ? (int)actline[p - bytesPerPixel] : 0;
                    var b = (int)lastline[p];
                    int c = p - bytesPerPixel >= 0 ? (int)lastline[p - bytesPerPixel] : 0;
                    var value = a + b - c;
                    var absa = Math.Abs(value - a);
                    var absb = Math.Abs(value - b);
                    var absc = Math.Abs(value - c);
                    if (absa <= absb && absa <= absc) {
                        actline[p] = (byte)(paeth + a & 255);
                    } else {
                        if (absb <= absc) {
                            actline[p] = (byte)(paeth + b & 255);
                        } else {
                            actline[p] = (byte)(paeth + c & 255);
                        }
                    }
                }
                break;
            default:
                break;
        }
    }

    internal static int CalculateRowLength(int colors, int bitsPerComponent, int columns) {
        var bitsPerPixel = colors * bitsPerComponent;
        return (columns * bitsPerPixel + 7) / 8;
    }

    internal static int GetBitSeq(int by, int startBit, int bitSize) {
        var mask = (1 << bitSize) - 1;
        return (by >>> startBit) & mask;
    }

    internal static int CalcSetBitSeq(int by, int startBit, int bitSize, int val) {
        var mask = (1 << bitSize) - 1;
        var truncatedVal = val & mask;
        mask = ~(mask << startBit);
        return (by & mask) | (truncatedVal << startBit);
    }

    internal static Stream WrapPredictor(Stream @out, COSDictionary decodeParams) {
        var predictor = decodeParams.GetInt(COSName.Predictor);
        if (predictor > 1) {
            var colors = Math.Min(decodeParams.GetInt(COSName.Colors, 1), 32);
            var bitsPerPixel = decodeParams.GetInt(COSName.BitsPerComponent, 8);
            var columns = decodeParams.GetInt(COSName.Columns, 1);
            return new PredictorOutputStream(@out, predictor, colors, bitsPerPixel, columns);
        } else {
            return @out;
        }
    }

    internal sealed class PredictorOutputStream : FilterOutputStream {
        internal int predictor = default;

        internal readonly int colors = default;

        internal readonly int bitsPerComponent = default;

        internal readonly int columns = default;

        internal readonly int rowLength = default;

        internal readonly bool predictorPerRow = default;

        internal byte[] currentRow = null;

        internal byte[] lastRow = null;

        internal int currentRowData;

        internal bool predictorRead;

        internal PredictorOutputStream(
            Stream @out,
            int predictor,
            int colors,
            int bitsPerComponent,
            int columns
        )
            : base(@out) {
            this.currentRowData = 0;
            this.predictorRead = false;

            this.predictor = predictor;
            this.colors = colors;
            this.bitsPerComponent = bitsPerComponent;
            this.columns = columns;
            this.rowLength = CalculateRowLength(colors, bitsPerComponent, columns);
            if (this.rowLength < 0) {
                throw new IOException($"Calculated row length is negative: {this.rowLength}");
            }
            // Two rows are allocated before there is any data.
            (@out as LimitedOutputStream)?.Check(this.rowLength);
            this.predictorPerRow = predictor >= 10;
            this.currentRow = new byte[this.rowLength];
            this.lastRow = new byte[this.rowLength];
        }

        internal override void Write(byte[] bytes) {
            Write(bytes, 0, bytes.Length);
        }

        public override void Write(byte[] bytes, int off, int len) {
            var currentOffset = off;
            var maxOffset = currentOffset + len;
            while (currentOffset < maxOffset) {
                if (this.predictorPerRow && this.currentRowData == 0 && !this.predictorRead) {
                    this.predictor = (sbyte)bytes[currentOffset] + 10;
                    currentOffset++;
                    this.predictorRead = true;
                } else {
                    var toRead =
                        Math.Min(this.rowLength - this.currentRowData, maxOffset - currentOffset);
                    JavaCompat.ArrayCopy(
                        bytes,
                        currentOffset,
                        this.currentRow,
                        this.currentRowData,
                        toRead
                    );
                    this.currentRowData += toRead;
                    currentOffset += toRead;
                    if (this.currentRowData == this.currentRow.Length) {
                        DecodeAndWriteRow();
                    }
                }
            }
        }

        internal void DecodeAndWriteRow() {
            DecodePredictorRow(
                this.predictor,
                this.colors,
                this.bitsPerComponent,
                this.columns,
                this.currentRow,
                this.lastRow
            );
            @out.Write(this.currentRow, 0, this.currentRow.Length);
            FlipRows();
        }

        internal void FlipRows() {
            var temp = this.lastRow;
            this.lastRow = this.currentRow;
            this.currentRow = temp;
            this.currentRowData = 0;
            this.predictorRead = false;
        }

        public override void Flush() {
            if (this.currentRowData > 0) {
                JavaCompat.Fill(this.currentRow, this.currentRowData, this.rowLength, (byte)0);
                DecodeAndWriteRow();
            }
            base.Flush();
        }

        internal override void Write(int i) {
            throw new NotSupportedException("Not supported");
        }
    }
}
