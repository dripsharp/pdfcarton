// Mechanically translated from: org/apache/pdfbox/filter/ASCIIHexFilter.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.IO;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Util;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.Filters;

sealed class ASCIIHexFilter : Filter {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(ASCIIHexFilter));

    static readonly int[] REVERSE_HEX = new int[] {
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        0,
        1,
        2,
        3,
        4,
        5,
        6,
        7,
        8,
        9,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        10,
        11,
        12,
        13,
        14,
        15,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        10,
        11,
        12,
        13,
        14,
        15,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
        -1,
    };

    public override DecodeResult Decode(
        Stream encoded,
        Stream decoded,
        COSDictionary parameters,
        int index
    ) {
        int value;
        int firstByte;
        int secondByte;
        while ((firstByte = JavaCompat.InputStreamRead(encoded)) != -1) {
            while (IsWhitespace(firstByte)) {
                firstByte = JavaCompat.InputStreamRead(encoded);
            }
            if (firstByte == -1 || IsEOD(firstByte)) {
                break;
            }
            if (REVERSE_HEX[firstByte] == -1) {
                LOG.LogError(
                    "Invalid hex, int: {FirstByte} char: {Value}",
                    firstByte,
                    (char)firstByte
                );
            }
            value = REVERSE_HEX[firstByte] * 16;
            secondByte = JavaCompat.InputStreamRead(encoded);
            if (secondByte == -1 || IsEOD(secondByte)) {
                decoded.WriteByte((byte)value);
                break;
            }
            if (REVERSE_HEX[secondByte] == -1) {
                LOG.LogError(
                    "Invalid hex, int: {SecondByte} char: {Value}",
                    secondByte,
                    (char)secondByte
                );
            }
            value += REVERSE_HEX[secondByte];
            decoded.WriteByte((byte)value);
        }
        decoded.Flush();
        return new DecodeResult(parameters);
    }

    static bool IsWhitespace(int c) {
        switch (c) {
            case var __case_118_14_0 when __case_118_14_0 == 0:
            case var __case_119_14_0 when __case_119_14_0 == 9:
            case var __case_120_14_0 when __case_120_14_0 == 10:
            case var __case_121_14_0 when __case_121_14_0 == 12:
            case var __case_122_14_0 when __case_122_14_0 == 13:
            case var __case_123_14_0 when __case_123_14_0 == 32:
                return true;
            default:
                return false;
        }
    }

    static bool IsEOD(int c) {
        return c == (int)'>';
    }

    public override void Encode(Stream input, Stream encoded, COSDictionary parameters) {
        int byteRead;
        while ((byteRead = JavaCompat.InputStreamRead(input)) != -1) {
            Hex.WriteHexByte((byte)byteRead, encoded);
        }
        encoded.Flush();
    }
}
