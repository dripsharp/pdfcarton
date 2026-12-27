// Mechanically translated from: org/apache/fontbox/cff/Type1FontUtil.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Text;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Fonts.Cff;

public sealed class Type1FontUtil {
    Type1FontUtil() { }

    public static string HexEncode(byte[] bytes) {
        var sb = new StringBuilder();
        foreach (var aByte in bytes) {
            var @string = JavaCompat.ToHexString(aByte);
            if (@string.Length == 1) {
                sb.Append('0');
            }
            sb.Append(@string.ToUpperInvariant());
        }
        return sb.ToString();
    }

    public static byte[] HexDecode(string @string) {
        if ((@string.Length % 2) != 0) {
            throw new ArgumentException();
        }
        var bytes = new byte[(@string.Length / 2)];
        for (int i = 0; i < @string.Length; i += 2) {
            bytes[i / 2] = (byte)JavaCompat.ParseInt(@string.Substring(i, i + 2 - i), 16);
        }
        return bytes;
    }

    public static byte[] EexecEncrypt(byte[] buffer) {
        return Encrypt(buffer, 55665, 4);
    }

    public static byte[] CharstringEncrypt(byte[] buffer, int n) {
        return Encrypt(buffer, 4330, n);
    }

    static byte[] Encrypt(byte[] plaintextBytes, int r, int n) {
        var buffer = new byte[(plaintextBytes.Length + n)];
        JavaCompat.ArrayCopy(plaintextBytes, 0, buffer, n, buffer.Length - n);
        int c1 = 52845;
        int c2 = 22719;
        var ciphertextBytes = new byte[buffer.Length];
        for (int i = 0; i < buffer.Length; i++) {
            var plain = (int)buffer[i];
            var cipher = plain ^ (r >> 8);
            ciphertextBytes[i] = (byte)cipher;
            r = (cipher + r) * c1 + c2 & 65535;
        }
        return ciphertextBytes;
    }

    public static byte[] EexecDecrypt(byte[] buffer) {
        return Decrypt(buffer, 55665, 4);
    }

    public static byte[] CharstringDecrypt(byte[] buffer, int n) {
        return Decrypt(buffer, 4330, n);
    }

    static byte[] Decrypt(byte[] ciphertextBytes, int r, int n) {
        var buffer = new byte[ciphertextBytes.Length];
        int c1 = 52845;
        int c2 = 22719;
        for (int i = 0; i < ciphertextBytes.Length; i++) {
            var cipher = (int)ciphertextBytes[i];
            var plain = cipher ^ (r >> 8);
            buffer[i] = (byte)plain;
            r = (cipher + r) * c1 + c2 & 65535;
        }
        var plaintextBytes = new byte[(ciphertextBytes.Length - n)];
        JavaCompat.ArrayCopy(buffer, n, plaintextBytes, 0, plaintextBytes.Length);
        return plaintextBytes;
    }
}
