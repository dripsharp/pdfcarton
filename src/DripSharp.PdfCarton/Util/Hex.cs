// Mechanically translated from: org/apache/pdfbox/util/Hex.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.IO;
using System.Text;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.Util;

public sealed class Hex {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(Hex));

    static readonly byte[] HEX_BYTES = new byte[] {
        unchecked((byte)'0'),
        unchecked((byte)'1'),
        unchecked((byte)'2'),
        unchecked((byte)'3'),
        unchecked((byte)'4'),
        unchecked((byte)'5'),
        unchecked((byte)'6'),
        unchecked((byte)'7'),
        unchecked((byte)'8'),
        unchecked((byte)'9'),
        unchecked((byte)'A'),
        unchecked((byte)'B'),
        unchecked((byte)'C'),
        unchecked((byte)'D'),
        unchecked((byte)'E'),
        unchecked((byte)'F'),
    };

    static readonly char[] HEX_CHARS = new char[] {
        '0',
        '1',
        '2',
        '3',
        '4',
        '5',
        '6',
        '7',
        '8',
        '9',
        'A',
        'B',
        'C',
        'D',
        'E',
        'F',
    };

    Hex() { }

    public static string GetString(byte b) {
        var chars = new char[] { HEX_CHARS[GetHighNibble(b)], HEX_CHARS[GetLowNibble(b)] };
        return new string(chars);
    }

    public static string GetString(byte[] bytes) {
        var @string = new StringBuilder(bytes.Length * 2);
        foreach (var b in bytes) {
            @string.Append(HEX_CHARS[GetHighNibble(b)]).Append(HEX_CHARS[GetLowNibble(b)]);
        }
        return @string.ToString();
    }

    public static byte[] GetBytes(byte b) {
        return new byte[] { HEX_BYTES[GetHighNibble(b)], HEX_BYTES[GetLowNibble(b)] };
    }

    public static byte[] GetBytes(byte[] bytes) {
        var asciiBytes = new byte[(bytes.Length * 2)];
        for (int i = 0; i < bytes.Length; i++) {
            asciiBytes[i * 2] = HEX_BYTES[GetHighNibble(bytes[i])];
            asciiBytes[i * 2 + 1] = HEX_BYTES[GetLowNibble(bytes[i])];
        }
        return asciiBytes;
    }

    public static char[] GetChars(short num) {
        var hex = new char[4];
        hex[0] = HEX_CHARS[(num >> 12) & 15];
        hex[1] = HEX_CHARS[(num >> 8) & 15];
        hex[2] = HEX_CHARS[(num >> 4) & 15];
        hex[3] = HEX_CHARS[num & 15];
        return hex;
    }

    public static char[] GetCharsUTF16BE(string text) {
        var hex = new char[(text.Length * 4)];
        for (int stringIdx = 0, charIdx = 0; stringIdx < text.Length; stringIdx++) {
            var c = text[stringIdx];
            hex[charIdx++] = HEX_CHARS[(c >> 12) & 15];
            hex[charIdx++] = HEX_CHARS[(c >> 8) & 15];
            hex[charIdx++] = HEX_CHARS[(c >> 4) & 15];
            hex[charIdx++] = HEX_CHARS[c & 15];
        }
        return hex;
    }

    public static void WriteHexByte(byte b, Stream output) {
        output.WriteByte((byte)(int)HEX_BYTES[GetHighNibble(b)]);
        output.WriteByte((byte)(int)HEX_BYTES[GetLowNibble(b)]);
    }

    public static void WriteHexBytes(byte[] bytes, Stream output) {
        foreach (var b in bytes) {
            WriteHexByte(b, output);
        }
    }

    static int GetHighNibble(byte b) {
        return (b & 240) >> 4;
    }

    static int GetLowNibble(byte b) {
        return b & 15;
    }

    public static byte[] DecodeBase64(string base64Value) {
        return JavaBase64
            .GetDecoder()
            .Decode(JavaCompat.RegexMatcher(StringUtil.PatternSpace, base64Value).ReplaceAll(""));
    }

    public static byte[] DecodeHex(string s) {
        var baos = new JavaByteArrayOutputStream((s.Length + 1) / 2);
        int i = 0;
        while (i < s.Length - 1) {
            if ((int)s[i] == (int)'\n' || (int)s[i] == (int)'\r') {
                ++i;
            } else {
                var value = 16 * GetHexValue(s[i]) + GetHexValue(s[i + 1]);
                if (value >= 0) {
                    baos.WriteByte((byte)value);
                } else {
                    var hexByte = s.Substring(i, i + 2 - i);
                    LOG.LogError("Can't parse {HexByte}, aborting decode", hexByte);
                    break;
                }
                i += 2;
            }
        }
        return baos.ToArray();
    }

    public static int GetHexValue(char c) {
        if ((int)c >= (int)'0' && (int)c <= (int)'9') {
            return c - '0';
        } else {
            if ((int)c >= (int)'A' && (int)c <= (int)'F') {
                return c - 'A' + 10;
            } else {
                if ((int)c >= (int)'a' && (int)c <= (int)'f') {
                    return c - 'a' + 10;
                }
            }
        }
        return -256;
    }
}
