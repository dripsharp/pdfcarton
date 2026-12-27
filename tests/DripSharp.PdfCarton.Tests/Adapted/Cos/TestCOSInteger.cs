// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.PdfWriter;
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;
using Xunit;

namespace DripSharp.PdfCarton.Cos;

public class TestCOSInteger : TestCOSNumber {
    internal static void SetUp() {
        TestCOSBase.baseObject = COSNumber.Get("0");
    }

    [Fact]
    public void TestEquals() {
        for (int i = -1000; i < 3000; i += 200) {
            var test1 = COSInteger.Get(i);
            var test2 = COSInteger.Get(i);
            var test3 = COSInteger.Get(i);
            JavaAssertions.Equal(test1, test1, null);
            JavaAssertions.Equal(test2, test1, null);
            JavaAssertions.Equal(test1, test2, null);
            JavaAssertions.Equal(test1, test2, null);
            JavaAssertions.Equal(test2, test3, null);
            JavaAssertions.Equal(test1, test3, null);
            var test4 = COSInteger.Get(i + 1);
            JavaAssertions.NotEqual(test4, test1, null);
        }
    }

    [Fact]
    public void TestHashCode() {
        for (int i = -1000; i < 3000; i += 200) {
            var test1 = COSInteger.Get(i);
            var test2 = COSInteger.Get(i);
            JavaAssertions.Equal(test1.GetHashCode(), test2.GetHashCode(), null);
            var test3 = COSInteger.Get(i + 1);
            JavaAssertions.NotSame(test3.GetHashCode(), test1.GetHashCode(), null);
        }
    }

    [Fact]
    public override void TestFloatValue() {
        for (int i = -1000; i < 3000; i += 200) {
            JavaAssertions.Equal((float)i, COSInteger.Get(i).FloatValue, null);
        }
    }

    [Fact]
    public override void TestIntValue() {
        for (int i = -1000; i < 3000; i += 200) {
            JavaAssertions.Equal(i, COSInteger.Get(i).IntValue, null);
        }
    }

    [Fact]
    public override void TestLongValue() {
        for (int i = -1000; i < 3000; i += 200) {
            JavaAssertions.Equal((long)i, COSInteger.Get(i).LongValue, null);
        }
    }

    [Fact]
    public override void TestAccept() {
        var outStream = new JavaByteArrayOutputStream();
        var visitor = new COSWriter(outStream);
        for (int i = -1000; i < 3000; i += 200) {
            var index = i;
            JavaAssertions.DoesNotThrow(
                () => {
                    var cosInt = COSInteger.Get(index);
                    cosInt.Accept(visitor);
                    TestByteArrays(
                        JavaCompat.StringGetBytes(
                            JavaCompat.StringValueOf(index),
                            JavaStandardCharsets.ISO88591
                        ),
                        outStream.ToArray()
                    );
                    JavaCompat.ResetMemoryStream(outStream);
                },
                Support.TestPath("pdfbox", $"Failed to write {index}")
            );
        }
    }

    [Fact]
    public void TestWritePDF() {
        var outStream = new JavaByteArrayOutputStream();
        for (int i = -1000; i < 3000; i += 200) {
            var index = i;
            JavaAssertions.DoesNotThrow(
                () => {
                    var cosInt = COSInteger.Get(index);
                    cosInt.WritePDF(outStream);
                    TestByteArrays(
                        JavaCompat.StringGetBytes(
                            JavaCompat.StringValueOf(index),
                            JavaStandardCharsets.ISO88591
                        ),
                        outStream.ToArray()
                    );
                    JavaCompat.ResetMemoryStream(outStream);
                },
                Support.TestPath("pdfbox", $"Failed to write {index}")
            );
        }
    }

    static TestCOSInteger() {
        SetUp();
    }
}
