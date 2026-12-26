// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.Filters;

public class PredictorTest {
    internal virtual void TestGetBitSeq() {
        JavaAssertions.Equal(
            JavaCompat.ParseInt("11111111", 2),
            Predictor.GetBitSeq(JavaCompat.ParseInt("11111111", 2), 0, 8),
            null
        );
        JavaAssertions.Equal(
            JavaCompat.ParseInt("00000000", 2),
            Predictor.GetBitSeq(JavaCompat.ParseInt("00000000", 2), 0, 8),
            null
        );
        JavaAssertions.Equal(
            JavaCompat.ParseInt("1", 2),
            Predictor.GetBitSeq(JavaCompat.ParseInt("11111111", 2), 0, 1),
            null
        );
        JavaAssertions.Equal(
            JavaCompat.ParseInt("0", 2),
            Predictor.GetBitSeq(JavaCompat.ParseInt("00000000", 2), 0, 1),
            null
        );
        JavaAssertions.Equal(
            JavaCompat.ParseInt("001", 2),
            Predictor.GetBitSeq(JavaCompat.ParseInt("00110001", 2), 0, 3),
            null
        );
        JavaAssertions.Equal(
            JavaCompat.ParseInt("10101010", 2),
            Predictor.GetBitSeq(JavaCompat.ParseInt("10101010", 2), 0, 8),
            null
        );
        JavaAssertions.Equal(
            JavaCompat.ParseInt("10", 2),
            Predictor.GetBitSeq(JavaCompat.ParseInt("10101010", 2), 0, 2),
            null
        );
        JavaAssertions.Equal(
            JavaCompat.ParseInt("01", 2),
            Predictor.GetBitSeq(JavaCompat.ParseInt("10101010", 2), 1, 2),
            null
        );
        JavaAssertions.Equal(
            JavaCompat.ParseInt("10", 2),
            Predictor.GetBitSeq(JavaCompat.ParseInt("10101010", 2), 2, 2),
            null
        );
        JavaAssertions.Equal(
            JavaCompat.ParseInt("101", 2),
            Predictor.GetBitSeq(JavaCompat.ParseInt("10101010", 2), 3, 3),
            null
        );
        JavaAssertions.Equal(
            JavaCompat.ParseInt("1010101", 2),
            Predictor.GetBitSeq(JavaCompat.ParseInt("10101010", 2), 1, 7),
            null
        );
        JavaAssertions.Equal(
            JavaCompat.ParseInt("01", 2),
            Predictor.GetBitSeq(JavaCompat.ParseInt("10101010", 2), 3, 2),
            null
        );
        JavaAssertions.Equal(
            JavaCompat.ParseInt("00110001", 2),
            Predictor.GetBitSeq(JavaCompat.ParseInt("00110001", 2), 0, 8),
            null
        );
        JavaAssertions.Equal(
            JavaCompat.ParseInt("10001", 2),
            Predictor.GetBitSeq(JavaCompat.ParseInt("00110001", 2), 0, 5),
            null
        );
        JavaAssertions.Equal(
            JavaCompat.ParseInt("0011", 2),
            Predictor.GetBitSeq(JavaCompat.ParseInt("00110001", 2), 4, 4),
            null
        );
        JavaAssertions.Equal(
            JavaCompat.ParseInt("110", 2),
            Predictor.GetBitSeq(JavaCompat.ParseInt("00110001", 2), 3, 3),
            null
        );
        JavaAssertions.Equal(
            JavaCompat.ParseInt("00", 2),
            Predictor.GetBitSeq(JavaCompat.ParseInt("00110001", 2), 6, 2),
            null
        );
        JavaAssertions.Equal(
            JavaCompat.ParseInt("1111", 2),
            Predictor.GetBitSeq(JavaCompat.ParseInt("11110000", 2), 4, 4),
            null
        );
        JavaAssertions.Equal(
            JavaCompat.ParseInt("11", 2),
            Predictor.GetBitSeq(JavaCompat.ParseInt("11110000", 2), 6, 2),
            null
        );
        JavaAssertions.Equal(
            JavaCompat.ParseInt("0000", 2),
            Predictor.GetBitSeq(JavaCompat.ParseInt("11110000", 2), 0, 4),
            null
        );
    }

    internal virtual void TestCalcSetBitSeq() {
        JavaAssertions.Equal(
            JavaCompat.ParseInt("00000000", 2),
            Predictor.CalcSetBitSeq(JavaCompat.ParseInt("11111111", 2), 0, 8, 0),
            null
        );
        JavaAssertions.Equal(
            JavaCompat.ParseInt("00000001", 2),
            Predictor.CalcSetBitSeq(JavaCompat.ParseInt("11111111", 2), 0, 8, 1),
            null
        );
        JavaAssertions.Equal(
            JavaCompat.ParseInt("11111111", 2),
            Predictor.CalcSetBitSeq(JavaCompat.ParseInt("11111111", 2), 0, 1, 1),
            null
        );
        JavaAssertions.Equal(
            JavaCompat.ParseInt("11111101", 2),
            Predictor.CalcSetBitSeq(JavaCompat.ParseInt("11111111", 2), 0, 2, 1),
            null
        );
        JavaAssertions.Equal(
            JavaCompat.ParseInt("11111001", 2),
            Predictor.CalcSetBitSeq(JavaCompat.ParseInt("11111111", 2), 0, 3, 1),
            null
        );
        JavaAssertions.Equal(
            JavaCompat.ParseInt("00000001", 2),
            Predictor.CalcSetBitSeq(JavaCompat.ParseInt("00000000", 2), 0, 2, 1),
            null
        );
        JavaAssertions.Equal(
            JavaCompat.ParseInt("11110001", 2),
            Predictor.CalcSetBitSeq(JavaCompat.ParseInt("11111111", 2), 0, 4, 1),
            null
        );
        JavaAssertions.Equal(
            JavaCompat.ParseInt("11100011", 2),
            Predictor.CalcSetBitSeq(JavaCompat.ParseInt("11111111", 2), 1, 4, 1),
            null
        );
        JavaAssertions.Equal(
            JavaCompat.ParseInt("00000010", 2),
            Predictor.CalcSetBitSeq(JavaCompat.ParseInt("00000000", 2), 1, 1, 1),
            null
        );
        JavaAssertions.Equal(
            JavaCompat.ParseInt("11111111", 2),
            Predictor.CalcSetBitSeq(JavaCompat.ParseInt("11111111", 2), 7, 1, 1),
            null
        );
        JavaAssertions.Equal(
            JavaCompat.ParseInt("01111111", 2),
            Predictor.CalcSetBitSeq(JavaCompat.ParseInt("11111111", 2), 7, 1, 0),
            null
        );
        JavaAssertions.Equal(
            JavaCompat.ParseInt("10000000", 2),
            Predictor.CalcSetBitSeq(JavaCompat.ParseInt("00000000", 2), 7, 1, 1),
            null
        );
        JavaAssertions.Equal(
            JavaCompat.ParseInt("00000000", 2),
            Predictor.CalcSetBitSeq(JavaCompat.ParseInt("00000000", 2), 7, 1, 0),
            null
        );
        JavaAssertions.Equal(
            JavaCompat.ParseInt("01000000", 2),
            Predictor.CalcSetBitSeq(JavaCompat.ParseInt("00000000", 2), 6, 1, 1),
            null
        );
        JavaAssertions.Equal(
            JavaCompat.ParseInt("00000000", 2),
            Predictor.CalcSetBitSeq(JavaCompat.ParseInt("00000000", 2), 6, 1, 0),
            null
        );
        JavaAssertions.Equal(
            JavaCompat.ParseInt("00110000", 2),
            Predictor.CalcSetBitSeq(JavaCompat.ParseInt("00000000", 2), 3, 3, 6),
            null
        );
        JavaAssertions.Equal(
            JavaCompat.ParseInt("01100000", 2),
            Predictor.CalcSetBitSeq(JavaCompat.ParseInt("00000000", 2), 4, 3, 6),
            null
        );
        JavaAssertions.Equal(
            JavaCompat.ParseInt("11000000", 2),
            Predictor.CalcSetBitSeq(JavaCompat.ParseInt("00000000", 2), 5, 3, 6),
            null
        );
        JavaAssertions.Equal(
            JavaCompat.ParseInt("11111111", 2),
            Predictor.CalcSetBitSeq(JavaCompat.ParseInt("00000000", 2), 0, 8, 255),
            null
        );
        JavaAssertions.Equal(
            JavaCompat.ParseInt("11111111", 2),
            Predictor.CalcSetBitSeq(JavaCompat.ParseInt("11111111", 2), 0, 8, 255),
            null
        );
        JavaAssertions.Equal(126, Predictor.CalcSetBitSeq(165, 0, 8, unchecked(217 + 165)), null);
        JavaAssertions.Equal(
            JavaCompat.ParseInt("00000010", 2),
            Predictor.CalcSetBitSeq(JavaCompat.ParseInt("00000000", 2), 1, 1, 3),
            null
        );
    }

    [Xunit.Fact]
    public void __Upstream_3725116621_d60340aadea37e4b() {
        try {
            TestCalcSetBitSeq();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3124400790_dcf444089ce708d3() {
        try {
            TestGetBitSeq();
        } finally { }
    }
}
