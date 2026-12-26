// Mechanically translated from: org/apache/pdfbox/filter/RunLengthDecodeFilter.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.IO;
using DripSharp.PdfCarton.Cos;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Filters;

sealed class RunLengthDecodeFilter : Filter {
    const int RUN_LENGTH_EOD = 128;

    public override DecodeResult Decode(
        Stream encoded,
        Stream decoded,
        COSDictionary parameters,
        int index
    ) {
        int dupAmount;
        var buffer = new byte[128];
        while ((dupAmount = JavaCompat.InputStreamRead(encoded)) != -1 && dupAmount != RUN_LENGTH_EOD) {
            if (dupAmount <= 127) {
                var amountToCopy = dupAmount + 1;
                int compressedRead;
                while (amountToCopy > 0) {
                    compressedRead = JavaCompat.InputStreamRead(encoded, buffer, 0, amountToCopy);
                    if (compressedRead == -1) {
                        break;
                    }
                    decoded.Write(buffer, 0, compressedRead);
                    amountToCopy -= compressedRead;
                }
            } else {
                var dupByte = JavaCompat.InputStreamRead(encoded);
                if (dupByte == -1) {
                    break;
                }
                for (int i = 0; i < 257 - dupAmount; i++) {
                    decoded.WriteByte((byte)dupByte);
                }
            }
        }
        return new DecodeResult(parameters);
    }

    public override void Encode(Stream input, Stream encoded, COSDictionary parameters) {
        int lastVal = -1;
        int byt;
        int count = 0;
        bool equality = false;
        var buf = new byte[128];
        while ((byt = JavaCompat.InputStreamRead(input)) != -1) {
            if (lastVal == -1) {
                lastVal = byt;
                count = 1;
            } else {
                if (count == 128) {
                    if (equality) {
                        encoded.WriteByte((byte)129);
                        encoded.WriteByte((byte)lastVal);
                    } else {
                        encoded.WriteByte((byte)127);
                        encoded.Write(buf, 0, 128);
                    }
                    equality = false;
                    lastVal = byt;
                    count = 1;
                } else {
                    if (count == 1) {
                        if (byt == lastVal) {
                            equality = true;
                        } else {
                            buf[0] = (byte)lastVal;
                            buf[1] = (byte)byt;
                            lastVal = byt;
                        }
                        count = 2;
                    } else {
                        if (byt == lastVal) {
                            if (equality) {
                                ++count;
                            } else {
                                encoded.WriteByte((byte)(count - 2));
                                encoded.Write(buf, 0, count - 1);
                                count = 2;
                                equality = true;
                            }
                        } else {
                            if (equality) {
                                encoded.WriteByte((byte)(257 - count));
                                encoded.WriteByte((byte)lastVal);
                                equality = false;
                                count = 1;
                            } else {
                                buf[count] = (byte)byt;
                                ++count;
                            }
                            lastVal = byt;
                        }
                    }
                }
            }
        }
        if (count > 0) {
            if (count == 1) {
                encoded.WriteByte((byte)0);
                encoded.WriteByte((byte)lastVal);
            } else {
                if (equality) {
                    encoded.WriteByte((byte)(257 - count));
                    encoded.WriteByte((byte)lastVal);
                } else {
                    encoded.WriteByte((byte)(count - 1));
                    encoded.Write(buf, 0, count);
                }
            }
        }
        encoded.WriteByte((byte)RUN_LENGTH_EOD);
    }
}
