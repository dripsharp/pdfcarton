// Mechanically translated from: org/apache/fontbox/cmap/CMapStrings.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Fonts.Cmap;

public class CMapStrings {
    static readonly IList<string> twoByteMappings;

    static readonly IList<string> oneByteMappings;

    static readonly IList<int> indexValues;

    static readonly IList<byte[]> oneByteValues;

    static readonly IList<byte[]> twoByteValues;

    static CMapStrings() {
        twoByteMappings = new List<string>(unchecked(256 * 256));
        oneByteMappings = new List<string>(256);
        indexValues = new List<int>(unchecked(256 * 256));
        oneByteValues = new List<byte[]>(256);
        twoByteValues = new List<byte[]>(unchecked(256 * 256));
        {
            FillMappings();
        }
    }

    CMapStrings() { }

    static void FillMappings() {
        for (int i = 0; i < 256; i++) {
            for (int j = 0; j < 256; j++) {
                var bytes = new byte[] { (byte)i, (byte)j };
                twoByteMappings.Add(JavaCompat.NewString(bytes, JavaStandardCharsets.UTF16BE));
                twoByteValues.Add(bytes);
                indexValues.Add(i * 256 + j);
            }
        }
        for (int i = 0; i < 256; i++) {
            var bytes = new byte[] { (byte)i };
            oneByteMappings.Add(JavaCompat.NewString(bytes, JavaStandardCharsets.ISO88591));
            oneByteValues.Add(bytes);
        }
    }

    public static string GetMapping(byte[] bytes) {
        if (bytes.Length > 2) {
            return null;
        }
        return bytes.Length == 1
            ? oneByteMappings[CMap.ToInt(bytes)]
            : twoByteMappings[CMap.ToInt(bytes)];
    }

    public static int? GetIndexValue(byte[] bytes) {
        if (bytes.Length > 2) {
            return null;
        }
        return indexValues[CMap.ToInt(bytes)];
    }

    // The bytes of a code; those of one or two bytes are shared.
    internal static byte[] ToBytes(int code, int length) {
        if (length == 1) {
            return oneByteValues[code];
        }
        if (length == 2) {
            return twoByteValues[code];
        }
        var bytes = new byte[length];
        for (int i = length - 1; i >= 0; i--) {
            bytes[i] = (byte)code;
            code >>= 8;
        }
        return bytes;
    }

    public static byte[] GetByteValue(byte[] bytes) {
        if (bytes.Length > 2) {
            return null;
        }
        return bytes.Length == 1
            ? oneByteValues[CMap.ToInt(bytes)]
            : twoByteValues[CMap.ToInt(bytes)];
    }
}
