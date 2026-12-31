// Mechanically translated from: org/apache/pdfbox/util/NumberFormatUtil.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Util;

public class NumberFormatUtil {
    const int MAX_FRACTION_DIGITS = 5;

    static readonly long[] POWER_OF_TENS = null;

    static readonly int[] POWER_OF_TENS_INT = null;

    static NumberFormatUtil() {
        POWER_OF_TENS = new long[19];
        POWER_OF_TENS[0] = 1;
        for (int exp = 1; exp < POWER_OF_TENS.Length; exp++) {
            POWER_OF_TENS[exp] = POWER_OF_TENS[exp - 1] * 10;
        }
        POWER_OF_TENS_INT = new int[10];
        POWER_OF_TENS_INT[0] = 1;
        for (int exp = 1; exp < POWER_OF_TENS_INT.Length; exp++) {
            POWER_OF_TENS_INT[exp] = POWER_OF_TENS_INT[exp - 1] * 10;
        }
    }

    NumberFormatUtil() { }

    public static int FormatFloatFast(float value, int maxFractionDigits, byte[] asciiBuffer) {
        if (float.IsNaN(value)
            || float.IsInfinity(value)
            || value > long.MaxValue
            || value <= long.MinValue
            || maxFractionDigits > MAX_FRACTION_DIGITS
        ) {
            return -1;
        }
        int offset = 0;
        var integerPart = JavaCompat.NumberLongValue(value);
        if (value < 0) {
            asciiBuffer[offset++] = unchecked((byte)'-');
            integerPart = -integerPart;
        }
        var fractionPart = JavaCompat.NumberLongValue(
            (Math.Abs((double)value) - integerPart) * POWER_OF_TENS[maxFractionDigits] + 0.5D
        );
        if (fractionPart >= POWER_OF_TENS[maxFractionDigits]) {
            integerPart++;
            fractionPart -= POWER_OF_TENS[maxFractionDigits];
        }
        offset =
            FormatPositiveNumber(integerPart, GetExponent(integerPart), false, asciiBuffer, offset);
        if (fractionPart > 0 && maxFractionDigits > 0) {
            asciiBuffer[offset++] = unchecked((byte)'.');
            offset = FormatPositiveNumber(
                fractionPart,
                maxFractionDigits - 1,
                true,
                asciiBuffer,
                offset
            );
        }
        return offset;
    }

    static int FormatPositiveNumber(
        long number,
        int exp,
        bool omitTrailingZeros,
        byte[] asciiBuffer,
        int startOffset
    ) {
        var offset = startOffset;
        var remaining = number;
        // What remains of 20000000000000000 after its first digit fits an int, but its place does not.
        while (remaining > int.MaxValue || exp >= POWER_OF_TENS_INT.Length) {
            var digit = JavaCompat.IntegralDivide(remaining, POWER_OF_TENS[exp]);
            remaining -= digit * POWER_OF_TENS[exp];
            asciiBuffer[offset++] = (byte)('0' + digit);
            exp--;
        }
        var remainingInt = (int)remaining;
        while (exp >= 0 && (!omitTrailingZeros || remainingInt > 0)) {
            var digit = JavaCompat.IntegralDivide(remainingInt, POWER_OF_TENS_INT[exp]);
            remainingInt -= digit * POWER_OF_TENS_INT[exp];
            asciiBuffer[offset++] = (byte)('0' + digit);
            exp--;
        }
        return offset;
    }

    static int GetExponent(long number) {
        for (int exp = 0; exp < POWER_OF_TENS.Length - 1; exp++) {
            if (number < POWER_OF_TENS[exp + 1]) {
                return exp;
            }
        }
        return POWER_OF_TENS.Length - 1;
    }
}
