// Mechanically translated from: org/apache/pdfbox/cos/COSNumber.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.IO;
using System.Text;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Cos;

public abstract class COSNumber : COSBase {
    public abstract float FloatValue { get; }

    public abstract int IntValue { get; }

    public abstract long LongValue { get; }

    public static COSNumber Get(string number) {
        if (number.Length == 1) {
            var digit = number[0];
            if ((int)'0' <= (int)digit && (int)digit <= (int)'9') {
                return COSInteger.Get((long)digit - '0');
            }
            if ((int)digit == (int)'-' || (int)digit == (int)'.') {
                return COSInteger.Zero;
            }
            throw new IOException($"Not a number: {number}");
        }
        if (IsFloat(number)) {
            return new COSFloat(number);
        }
        try {
            return COSInteger.Get(JavaCompat.ParseLong(number));
        } catch (JavaNumberFormatException) {
            string numberString = number.StartsWith("+", StringComparison.Ordinal)
                || number.StartsWith("-", StringComparison.Ordinal)
                    ? number.Substring(1)
                    : number;
            if (!JavaCompat.StringMatches(numberString, "\\d*")) {
                throw new IOException($"Not a number: {number}");
            }
            return number.StartsWith("-", StringComparison.Ordinal)
                ? (COSNumber)COSInteger.OUT_OF_RANGE_MIN
                : (COSNumber)COSInteger.OUT_OF_RANGE_MAX;
        }
    }

    /// <summary>
    /// The same as Get(text.ToString()), but short numbers do not create a string.
    /// Decimals are taken from recentFloats, unless it is null.
    /// </summary>
    internal static COSNumber Get(StringBuilder text, ref COSFloat[] recentFloats) {
        var length = text.Length;
        if (length == 0 || length > 8) {
            return Get(text.ToString());
        }
        ulong packed = 0;
        int digits = 0;
        int fraction = -1;
        int number = 0;
        for (int i = 0; i < length; i++) {
            var c = text[i];
            if (c >= '0' && c <= '9') {
                number = number * 10 + (c - '0');
                digits++;
                if (fraction >= 0) {
                    fraction++;
                }
            } else if (c == '.' && fraction < 0) {
                fraction = 0;
            } else if (!(i == 0 && (c == '-' || c == '+'))) {
                return Get(text.ToString());
            }
            packed |= (ulong)c << (i * 8);
        }
        if (digits == 0) {
            return Get(text.ToString());
        }
        if (fraction < 0) {
            return COSInteger.Get(text[0] == '-' ? -number : number);
        }
        if (recentFloats == null) {
            return COSFloat.FromShortText(packed, number, fraction);
        }
        if (recentFloats.Length == 0) {
            recentFloats = new COSFloat[128];
        }
        ref COSFloat recent = ref recentFloats[(int)(packed * 0x9E3779B97F4A7C15UL >> 57)];
        if (recent == null || !recent.HasShortText(packed)) {
            recent = COSFloat.FromShortText(packed, number, fraction);
        }
        return recent;
    }

    static bool IsFloat(string number) {
        var length = number.Length;
        for (int i = 0; i < length; i++) {
            var digit = number[i];
            if ((int)digit == (int)'.' || (int)digit == (int)'e') {
                return true;
            }
        }
        return false;
    }

    public COSNumber() { }
}
