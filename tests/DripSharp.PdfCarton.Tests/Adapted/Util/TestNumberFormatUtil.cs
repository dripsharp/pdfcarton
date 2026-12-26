// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.Util;

public class TestNumberFormatUtil {
    readonly byte[] buffer = new byte[64];

    internal virtual void TestFormatOfIntegerValues() {
        JavaAssertions.Equal(2, NumberFormatUtil.FormatFloatFast(51, 5, this.buffer), null);
        JavaAssertions.Equal(
            new byte[] { unchecked((byte)'5'), unchecked((byte)'1') },
            JavaCompat.CopyOfRange(this.buffer, 0, 2),
            null
        );
        JavaAssertions.Equal(3, NumberFormatUtil.FormatFloatFast(-51, 5, this.buffer), null);
        JavaAssertions.Equal(
            new byte[] { unchecked((byte)'-'), unchecked((byte)'5'), unchecked((byte)'1') },
            JavaCompat.CopyOfRange(this.buffer, 0, 3),
            null
        );
        JavaAssertions.Equal(1, NumberFormatUtil.FormatFloatFast(0, 5, this.buffer), null);
        JavaAssertions.Equal(
            new byte[] { unchecked((byte)'0') },
            JavaCompat.CopyOfRange(this.buffer, 0, 1),
            null
        );
        JavaAssertions.Equal(
            19,
            NumberFormatUtil.FormatFloatFast(long.MaxValue, 5, this.buffer),
            null
        );
        JavaAssertions.Equal(
            new byte[] {
                unchecked((byte)'9'),
                unchecked((byte)'2'),
                unchecked((byte)'2'),
                unchecked((byte)'3'),
                unchecked((byte)'3'),
                unchecked((byte)'7'),
                unchecked((byte)'2'),
                unchecked((byte)'0'),
                unchecked((byte)'3'),
                unchecked((byte)'6'),
                unchecked((byte)'8'),
                unchecked((byte)'5'),
                unchecked((byte)'4'),
                unchecked((byte)'7'),
                unchecked((byte)'7'),
                unchecked((byte)'5'),
                unchecked((byte)'8'),
                unchecked((byte)'0'),
                unchecked((byte)'7'),
            },
            JavaCompat.CopyOfRange(this.buffer, 0, 19),
            null
        );
        JavaAssertions.Equal(
            10,
            NumberFormatUtil.FormatFloatFast(int.MaxValue, 5, this.buffer),
            null
        );
        JavaAssertions.Equal(
            new byte[] {
                unchecked((byte)'2'),
                unchecked((byte)'1'),
                unchecked((byte)'4'),
                unchecked((byte)'7'),
                unchecked((byte)'4'),
                unchecked((byte)'8'),
                unchecked((byte)'3'),
                unchecked((byte)'6'),
                unchecked((byte)'4'),
                unchecked((byte)'8'),
            },
            JavaCompat.CopyOfRange(this.buffer, 0, 10),
            null
        );
        JavaAssertions.Equal(
            11,
            NumberFormatUtil.FormatFloatFast(int.MinValue, 5, this.buffer),
            null
        );
        JavaAssertions.Equal(
            new byte[] {
                unchecked((byte)'-'),
                unchecked((byte)'2'),
                unchecked((byte)'1'),
                unchecked((byte)'4'),
                unchecked((byte)'7'),
                unchecked((byte)'4'),
                unchecked((byte)'8'),
                unchecked((byte)'3'),
                unchecked((byte)'6'),
                unchecked((byte)'4'),
                unchecked((byte)'8'),
            },
            JavaCompat.CopyOfRange(this.buffer, 0, 11),
            null
        );
    }

    internal virtual void TestFormatOfRealValues() {
        JavaAssertions.Equal(3, NumberFormatUtil.FormatFloatFast(0.7F, 5, this.buffer), null);
        JavaAssertions.Equal(
            new byte[] { unchecked((byte)'0'), unchecked((byte)'.'), unchecked((byte)'7') },
            JavaCompat.CopyOfRange(this.buffer, 0, 3),
            null
        );
        JavaAssertions.Equal(4, NumberFormatUtil.FormatFloatFast(-0.7F, 5, this.buffer), null);
        JavaAssertions.Equal(
            new byte[] {
                unchecked((byte)'-'),
                unchecked((byte)'0'),
                unchecked((byte)'.'),
                unchecked((byte)'7'),
            },
            JavaCompat.CopyOfRange(this.buffer, 0, 4),
            null
        );
        JavaAssertions.Equal(5, NumberFormatUtil.FormatFloatFast(0.003F, 5, this.buffer), null);
        JavaAssertions.Equal(
            new byte[] {
                unchecked((byte)'0'),
                unchecked((byte)'.'),
                unchecked((byte)'0'),
                unchecked((byte)'0'),
                unchecked((byte)'3'),
            },
            JavaCompat.CopyOfRange(this.buffer, 0, 5),
            null
        );
        JavaAssertions.Equal(6, NumberFormatUtil.FormatFloatFast(-0.003F, 5, this.buffer), null);
        JavaAssertions.Equal(
            new byte[] {
                unchecked((byte)'-'),
                unchecked((byte)'0'),
                unchecked((byte)'.'),
                unchecked((byte)'0'),
                unchecked((byte)'0'),
                unchecked((byte)'3'),
            },
            JavaCompat.CopyOfRange(this.buffer, 0, 6),
            null
        );
    }

    internal virtual void TestFormatOfRealValuesReturnsMinusOneIfItCannotBeFormatted() {
        JavaAssertions.Equal(
            -1,
            NumberFormatUtil.FormatFloatFast(float.NaN, 5, this.buffer),
            "NaN should not be formattable"
        );
        JavaAssertions.Equal(
            -1,
            NumberFormatUtil.FormatFloatFast(float.PositiveInfinity, 5, this.buffer),
            "+Infinity should not be formattable"
        );
        JavaAssertions.Equal(
            -1,
            NumberFormatUtil.FormatFloatFast(float.NegativeInfinity, 5, this.buffer),
            "-Infinity should not be formattable"
        );
        JavaAssertions.Equal(
            -1,
            NumberFormatUtil.FormatFloatFast((float)long.MaxValue + 1.0E12F, 5, this.buffer),
            "Too big number should not be formattable"
        );
        JavaAssertions.Equal(
            -1,
            NumberFormatUtil.FormatFloatFast(long.MinValue, 5, this.buffer),
            "Too big negative number should not be formattable"
        );
    }

    internal virtual void TestRoundingUp() {
        JavaAssertions.Equal(1, NumberFormatUtil.FormatFloatFast(0.999999F, 5, this.buffer), null);
        JavaAssertions.Equal(
            new byte[] { unchecked((byte)'1') },
            JavaCompat.CopyOfRange(this.buffer, 0, 1),
            null
        );
        JavaAssertions.Equal(4, NumberFormatUtil.FormatFloatFast(0.125F, 2, this.buffer), null);
        JavaAssertions.Equal(
            new byte[] {
                unchecked((byte)'0'),
                unchecked((byte)'.'),
                unchecked((byte)'1'),
                unchecked((byte)'3'),
            },
            JavaCompat.CopyOfRange(this.buffer, 0, 4),
            null
        );
        JavaAssertions.Equal(2, NumberFormatUtil.FormatFloatFast(-0.999999F, 5, this.buffer), null);
        JavaAssertions.Equal(
            new byte[] { unchecked((byte)'-'), unchecked((byte)'1') },
            JavaCompat.CopyOfRange(this.buffer, 0, 2),
            null
        );
    }

    internal virtual void TestRoundingDown() {
        JavaAssertions.Equal(4, NumberFormatUtil.FormatFloatFast(0.994F, 2, this.buffer), null);
        JavaAssertions.Equal(
            new byte[] {
                unchecked((byte)'0'),
                unchecked((byte)'.'),
                unchecked((byte)'9'),
                unchecked((byte)'9'),
            },
            JavaCompat.CopyOfRange(this.buffer, 0, 4),
            null
        );
    }

    internal virtual void TestFormattingInRange() {
        var minVal = JavaCompat.JavaBigDecimalParse("-10");
        var maxVal = JavaCompat.JavaBigDecimalParse("10");
        var maxDelta = JavaCompat.JavaBigDecimalZero();
        var pattern = JavaCompat.CompileRegex(Support.TestPath("pdfbox", "^\\-?\\d+(\\.\\d+)?$"));
        var formatBuffer = new byte[32];
        for (int maxFractionDigits = 0; maxFractionDigits <= 5; maxFractionDigits++) {
            var increment = JavaCompat.JavaBigDecimalPow(
                JavaCompat.JavaBigDecimalValueOf(10),
                -maxFractionDigits
            );
            for (
                JavaCompat.JavaBigDecimal value = minVal;
                JavaCompat.JavaBigDecimalCompare(value, maxVal) < 0;
                value = JavaCompat.JavaBigDecimalAdd(value, increment)
            ) {
                var byteCount = NumberFormatUtil.FormatFloatFast(
                    JavaCompat.JavaBigDecimalFloatValue(value),
                    maxFractionDigits,
                    formatBuffer
                );
                JavaAssertions.NotEqual(-1, byteCount, null);
                var newStringResult =
                    JavaCompat.NewString(formatBuffer, 0, byteCount, JavaStandardCharsets.USASCII);
                var formattedDecimal =
                    JavaCompat.JavaBigDecimalParse(Support.TestPath("pdfbox", newStringResult));
                var expectedDecimal =
                    JavaCompat.JavaBigDecimalFromDouble(JavaCompat.JavaBigDecimalFloatValue(value));
                expectedDecimal = JavaCompat.JavaBigDecimalSetScale(
                    expectedDecimal,
                    maxFractionDigits,
                    JavaRoundingMode.HalfUp
                );
                var diff = JavaCompat.JavaBigDecimalAbs(
                    JavaCompat.JavaBigDecimalSubtract(formattedDecimal, expectedDecimal)
                );
                JavaAssertions.True(
                    JavaCompat.RegexMatcher(pattern, newStringResult).Matches(),
                    null
                );
                if (JavaCompat.JavaBigDecimalCompare(diff, maxDelta) > 0) {
                    JavaAssertions.Fail("Assertion failed.");
                }
            }
        }
    }

    [Xunit.Fact]
    public void __Upstream_3093506304_120fd52411c0f850() {
        try {
            TestFormatOfIntegerValues();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2053263200_2938ed684c0496b1() {
        try {
            TestFormatOfRealValues();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3160067893_14fdd4f848ef3c70() {
        try {
            TestFormatOfRealValuesReturnsMinusOneIfItCannotBeFormatted();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_4137030017_d0239b95ce1d9647() {
        try {
            TestFormattingInRange();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0479711240_17a36766aaa96515() {
        try {
            TestRoundingDown();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1296587649_11d8f0cc95022676() {
        try {
            TestRoundingUp();
        } finally { }
    }
}
