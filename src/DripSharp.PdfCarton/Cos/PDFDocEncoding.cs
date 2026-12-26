// Mechanically translated from: org/apache/pdfbox/cos/PDFDocEncoding.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using System.Text;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Cos;

sealed class PDFDocEncoding {
    const char REPLACEMENT_CHARACTER = '\uFFFD';

    static readonly int[] CODE_TO_UNI = null;

    static readonly IDictionary<char, int> UNI_TO_CODE = null;

    static PDFDocEncoding() {
        CODE_TO_UNI = new int[256];
        UNI_TO_CODE = JavaCompat.NewJavaDictionary<char, int>(256);
        for (int i = 0; i < 256; i++) {
            if (i > 23 && i < 32) {
                continue;
            }
            if (i > 126 && i < 161) {
                continue;
            }
            if (i == 173) {
                continue;
            }
            Set(i, (char)i);
        }
        Set(24, '\u02D8');
        Set(25, '\u02C7');
        Set(26, '\u02C6');
        Set(27, '\u02D9');
        Set(28, '\u02DD');
        Set(29, '\u02DB');
        Set(30, '\u02DA');
        Set(31, '\u02DC');
        Set(127, REPLACEMENT_CHARACTER);
        Set(128, '\u2022');
        Set(129, '\u2020');
        Set(130, '\u2021');
        Set(131, '\u2026');
        Set(132, '\u2014');
        Set(133, '\u2013');
        Set(134, '\u0192');
        Set(135, '\u2044');
        Set(136, '\u2039');
        Set(137, '\u203A');
        Set(138, '\u2212');
        Set(139, '\u2030');
        Set(140, '\u201E');
        Set(141, '\u201C');
        Set(142, '\u201D');
        Set(143, '\u2018');
        Set(144, '\u2019');
        Set(145, '\u201A');
        Set(146, '\u2122');
        Set(147, '\uFB01');
        Set(148, '\uFB02');
        Set(149, '\u0141');
        Set(150, '\u0152');
        Set(151, '\u0160');
        Set(152, '\u0178');
        Set(153, '\u017D');
        Set(154, '\u0131');
        Set(155, '\u0142');
        Set(156, '\u0153');
        Set(157, '\u0161');
        Set(158, '\u017E');
        Set(159, REPLACEMENT_CHARACTER);
        Set(160, '\u20AC');
    }

    PDFDocEncoding() { }

    static void Set(int code, char unicode) {
        CODE_TO_UNI[code] = unicode;
        UNI_TO_CODE[unicode] = code;
    }

    public static string ToString(byte[] bytes) {
        var sb = new StringBuilder(bytes.Length);
        foreach (var b in bytes) {
            if (b >= CODE_TO_UNI.Length) {
                sb.Append('?');
            } else {
                sb.Append((char)CODE_TO_UNI[(int)b]);
            }
        }
        return sb.ToString();
    }

    public static byte[] GetBytes(string text) {
        var @out = new JavaByteArrayOutputStream(text.Length);
        foreach (var c in text.ToCharArray()) {
            @out.WriteByte((byte)JavaCompat.MapGetOrDefault(UNI_TO_CODE, c, 0));
        }
        return @out.ToArray();
    }

    public static bool ContainsChar(char character) {
        return UNI_TO_CODE.ContainsKey(character);
    }
}
