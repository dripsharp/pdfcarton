// Mechanically translated from: org/apache/pdfbox/filter/CCITTFaxFilter.java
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

sealed class CCITTFaxFilter : Filter {
    public override DecodeResult Decode(
        Stream encoded,
        Stream decoded,
        COSDictionary parameters,
        int index
    ) {
        var decodeParms = GetDecodeParams(parameters, index);
        var cols = decodeParms.GetInt(COSName.Columns, 1728);
        var rows = decodeParms.GetInt(COSName.Rows, 0);
        var height = parameters.GetInt(COSName.Height, COSName.H, 0);
        if (rows > 0 && height > 0) {
            rows = height;
        } else {
            rows = Math.Max(rows, height);
        }
        var k = decodeParms.GetInt(COSName.K, 0);
        var encodedByteAlign = decodeParms.GetBoolean(COSName.EncodedByteAlign, false);
        if (cols <= 0 || rows <= 0) {
            throw new IOException($"Invalid CCITT image dimensions: cols={cols}, rows={rows}");
        }
        PdfCartonSettings.CheckImageSize(cols, rows);
        var arraySizeLong = ((long)cols + 7) / 8 * rows;
        long maxBytes = unchecked(unchecked(256 * 1024) * 1024L);
        var sysProp = JavaCompat.GetProperty(Filter.SyspropCcittfaxMaxbytes);
        if (sysProp != null) {
            try {
                var parsed = JavaCompat.ParseLong(sysProp);
                if (parsed > 0) {
                    maxBytes = parsed;
                }
            } catch (JavaNumberFormatException) { }
        }
        if (arraySizeLong > maxBytes) {
            throw new IOException(
                $"CCITT decode buffer too large ({arraySizeLong} bytes) for cols={cols}, rows={rows}; max allowed={maxBytes}; increase {Filter.SyspropCcittfaxMaxbytes} to override"
            );
        }
        // The whole image is allocated before there is any data.
        (decoded as LimitedOutputStream)?.Check(arraySizeLong);
        var arraySize = (int)arraySizeLong;
        var decompressed = new byte[arraySize];
        CCITTFaxDecoderStream s;
        int type;
        long tiffOptions = 0;
        if (k == 0) {
            if (decodeParms.ContainsKey(COSName.EndOfLine)) {
                var hasEndOfLine = decodeParms.GetBoolean(COSName.EndOfLine, false);
                type = hasEndOfLine
                    ? TIFFExtension.CompressionCcittT4
                    : TIFFExtension.CompressionCcittModifiedHuffmanRle;
            } else {
                type = TIFFExtension.CompressionCcittT4;
                var streamData = new byte[20];
                var bytesRead = JavaCompat.InputStreamRead(encoded, streamData);
                if (bytesRead == -1) {
                    throw new IOException("EOF while reading CCITT header");
                }
                var pushbackInputStream = new JavaPushbackInputStream(encoded, streamData.Length);
                pushbackInputStream.Unread(streamData, 0, bytesRead);
                encoded = pushbackInputStream;
                if (streamData[0] != 0 || (((sbyte)streamData[1] >> 4) != 1 && streamData[1] != 1)) {
                    type = TIFFExtension.CompressionCcittModifiedHuffmanRle;
                    var b = (short)(((sbyte)streamData[0] << 8) + streamData[1] >> 4);
                    for (int i = 12; i < bytesRead * 8; i++) {
                        b = (short)((b << 1) + (((sbyte)streamData[i / 8] >> (7 - (i % 8))) & 1));
                        if ((b & 4095) == 1) {
                            type = TIFFExtension.CompressionCcittT4;
                            break;
                        }
                    }
                }
            }
        } else {
            if (k > 0) {
                type = TIFFExtension.CompressionCcittT4;
                tiffOptions = TIFFExtension.Group3opt2dencoding;
            } else {
                type = TIFFExtension.CompressionCcittT6;
            }
        }
        s = new CCITTFaxDecoderStream(encoded, cols, type, tiffOptions, encodedByteAlign);
        ReadFromDecoderStream(s, decompressed);
        var blackIsOne = decodeParms.GetBoolean(COSName.BlackIs1, false);
        if (!blackIsOne) {
            InvertBitmap(decompressed);
        }
        decoded.Write(decompressed, 0, decompressed.Length);
        return new DecodeResult(parameters);
    }

    internal void ReadFromDecoderStream(CCITTFaxDecoderStream decoderStream, byte[] result) {
        int pos = 0;
        int read;
        while ((read = decoderStream.ReadBytes(result, pos, result.Length - pos)) > -1) {
            pos += read;
            if (pos >= result.Length) {
                break;
            }
        }
    }

    void InvertBitmap(byte[] bufferData) {
        for (int i = 0, c = bufferData.Length; i < c; i++) {
            bufferData[i] = (byte)(~bufferData[i] & 255);
        }
    }

    public override void Encode(Stream input, Stream encoded, COSDictionary parameters) {
        var cols = parameters.GetInt(COSName.Columns);
        var rows = parameters.GetInt(COSName.Rows);
        var ccittFaxEncoderStream =
            new CCITTFaxEncoderStream(encoded, cols, rows, TIFFExtension.FillLeftToRight);
        IOUtils.Copy(input, ccittFaxEncoderStream);
    }
}
