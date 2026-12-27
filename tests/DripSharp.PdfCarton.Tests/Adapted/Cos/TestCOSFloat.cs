// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.PdfWriter;
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;
using Xunit;

namespace DripSharp.PdfCarton.Cos;

public class TestCOSFloat : TestCOSNumber {
    internal static void SetUp() {
        TestCOSBase.baseObject = COSNumber.Get(Support.TestPath("pdfbox", "1.1"));
    }

    internal abstract class BaseTester {
        internal int low = -100000;

        internal int high = 300000;

        internal int step = 20000;

        public virtual void SetLoop(int low, int high, int step) {
            this.low = low;
            this.high = high;
            this.step = step;
        }

        public virtual void RunTests() {
            Loop(123456);
            Loop(DateTimeOffset.UtcNow.ToUnixTimeMilliseconds());
        }

        internal void Loop(long seed) {
            var rnd = new Tests.JavaRandom(seed);
            for (int i = this.low; i < this.high; i += this.step) {
                var num = i * rnd.NextFloat();
                try {
                    RunTest(num);
                } catch (JavaAssertionError a) {
                    JavaAssertions.Fail("Assertion failed.");
                }
            }
        }

        internal abstract void RunTest(float num);

        static BaseTester() {
            SetUp();
        }

        readonly TestCOSFloat outer;

        internal BaseTester(TestCOSFloat outer) {
            this.outer = outer;
        }
    }

    [Fact]
    public void TestEquals() {
        new Anonymous_107_9(this).RunTests();
    }

    sealed class Anonymous_107_9 : BaseTester {
        readonly TestCOSFloat outer;

        public Anonymous_107_9(TestCOSFloat outer) : base(outer) {
            this.outer = outer;
        }

        internal override void RunTest(float num) {
            var test1 = new COSFloat(num);
            var test2 = new COSFloat(num);
            var test3 = new COSFloat(num);
            JavaAssertions.Equal(test1, test1, null);
            JavaAssertions.Equal(test2, test3, null);
            JavaAssertions.Equal(test3, test2, null);
            JavaAssertions.Equal(test1, test2, null);
            JavaAssertions.Equal(test2, test3, null);
            JavaAssertions.Equal(test1, test3, null);
            var nf = BitConverter.Int32BitsToSingle(JavaCompat.FloatToIntBits(num) + 1);
            var test4 = new COSFloat(nf);
            JavaAssertions.NotEqual(test4, test1, null);
        }
    }

    internal class HashCodeTester : BaseTester {
        internal override void RunTest(float num) {
            var test1 = new COSFloat(num);
            var test2 = new COSFloat(num);
            JavaAssertions.Equal(test1.GetHashCode(), test2.GetHashCode(), null);
            var nf = BitConverter.Int32BitsToSingle(JavaCompat.FloatToIntBits(num) + 1);
            var test3 = new COSFloat(nf);
            JavaAssertions.NotSame(test3.GetHashCode(), test1.GetHashCode(), null);
        }

        static HashCodeTester() {
            SetUp();
        }

        readonly TestCOSFloat outer;

        internal HashCodeTester(TestCOSFloat outer) : base(outer) {
            this.outer = outer;
        }
    }

    [Fact]
    public void TestHashCode() {
        new HashCodeTester(this).RunTests();
    }

    internal class FloatValueTester : BaseTester {
        internal override void RunTest(float num) {
            var testFloat = new COSFloat(num);
            JavaAssertions.Equal(num, testFloat.FloatValue, null);
        }

        static FloatValueTester() {
            SetUp();
        }

        readonly TestCOSFloat outer;

        internal FloatValueTester(TestCOSFloat outer) : base(outer) {
            this.outer = outer;
        }
    }

    [Fact]
    public override void TestFloatValue() {
        new FloatValueTester(this).RunTests();
    }

    internal class IntValueTester : BaseTester {
        internal override void RunTest(float num) {
            var testFloat = new COSFloat(num);
            JavaAssertions.Equal(JavaCompat.NumberIntValue(num), testFloat.IntValue, null);
        }

        static IntValueTester() {
            SetUp();
        }

        readonly TestCOSFloat outer;

        internal IntValueTester(TestCOSFloat outer) : base(outer) {
            this.outer = outer;
        }
    }

    [Fact]
    public override void TestIntValue() {
        new IntValueTester(this).RunTests();
    }

    internal class LongValueTester : BaseTester {
        internal override void RunTest(float num) {
            var testFloat = new COSFloat(num);
            JavaAssertions.Equal(JavaCompat.NumberLongValue(num), testFloat.LongValue, null);
        }

        static LongValueTester() {
            SetUp();
        }

        readonly TestCOSFloat outer;

        internal LongValueTester(TestCOSFloat outer) : base(outer) {
            this.outer = outer;
        }
    }

    [Fact]
    public override void TestLongValue() {
        new LongValueTester(this).RunTests();
    }

    internal class AcceptTester : BaseTester {
        internal readonly JavaByteArrayOutputStream outStream;

        internal readonly COSWriter visitor;

        internal override void RunTest(float num) {
            try {
                var cosFloat = new COSFloat(num);
                cosFloat.Accept(this.visitor);
                JavaAssertions.Equal(
                    this.outer.FloatToString(cosFloat.FloatValue),
                    JavaCompat.MemoryStreamToString(this.outStream, "ISO-8859-1"),
                    null
                );
                this.outer.TestByteArrays(
                    JavaCompat.StringGetBytes(
                        this.outer.FloatToString(num),
                        JavaStandardCharsets.ISO88591
                    ),
                    this.outStream.ToArray()
                );
                JavaCompat.ResetMemoryStream(this.outStream);
            } catch (IOException e) {
                JavaAssertions.Fail("Assertion failed.");
            }
        }

        static AcceptTester() {
            SetUp();
        }

        readonly TestCOSFloat outer;

        internal AcceptTester(TestCOSFloat outer) : base(outer) {
            this.outer = outer;
            this.outStream = new JavaByteArrayOutputStream();
            this.visitor = new COSWriter(this.outStream);
        }
    }

    [Fact]
    public override void TestAccept() {
        new AcceptTester(this).RunTests();
    }

    internal class WritePDFTester : BaseTester {
        internal readonly JavaByteArrayOutputStream outStream;

        internal WritePDFTester(TestCOSFloat outer) : base(outer) {
            this.outer = outer;
            this.outStream = new JavaByteArrayOutputStream();

            SetLoop(-1000, 3000, 200);
        }

        internal override void RunTest(float num) {
            try {
                var cosFloat = new COSFloat(num);
                cosFloat.WritePDF(this.outStream);
                var expected = this.outer.FloatToString(cosFloat.FloatValue);
                JavaAssertions.Equal(
                    expected,
                    JavaCompat.MemoryStreamToString(this.outStream, "ISO-8859-1"),
                    null
                );
                JavaAssertions.Equal($"COSFloat{{{expected}}}", cosFloat.ToString(), null);
                expected = this.outer.FloatToString(num);
                JavaAssertions.Equal(
                    expected,
                    JavaCompat.MemoryStreamToString(this.outStream, "ISO-8859-1"),
                    null
                );
                JavaAssertions.Equal($"COSFloat{{{expected}}}", cosFloat.ToString(), null);
                this.outer.TestByteArrays(
                    JavaCompat.StringGetBytes(expected, JavaStandardCharsets.ISO88591),
                    this.outStream.ToArray()
                );
                JavaCompat.ResetMemoryStream(this.outStream);
            } catch (IOException e) {
                JavaAssertions.Fail("Assertion failed.");
            }
        }

        static WritePDFTester() {
            SetUp();
        }

        readonly TestCOSFloat outer;
    }

    [Fact]
    public void TestWritePDF() {
        var writePDFTester = new WritePDFTester(this);
        writePDFTester.RunTests();
        writePDFTester.RunTest(1.0E-33F);
    }

    [Fact]
    public void TestDoubleNegative() {
        var cosFloat = new COSFloat(Support.TestPath("pdfbox", "--16.33"));
        JavaAssertions.Equal(-16.33F, cosFloat.FloatValue, null);
    }

    [Fact]
    public void TestVerySmallValues() {
        double smallValue = float.Epsilon / 10.0D;
        JavaAssertions.Equal(
            -1,
            JavaCompat.CompareDouble(smallValue, float.Epsilon),
            Support.TestPath(
                "pdfbox",
                "Test must be performed with a value smaller than Float.MIN_VALUE."
            )
        );
        var asString = JavaCompat.StringValueOf(smallValue);
        var cosFloat = new COSFloat(Support.TestPath("pdfbox", asString));
        JavaAssertions.Equal(0.0F, cosFloat.FloatValue, null);
        asString = JavaCompat.JavaBigDecimalToPlainString(
            JavaCompat.JavaBigDecimalParse(Support.TestPath("pdfbox", asString))
        );
        cosFloat = new COSFloat(Support.TestPath("pdfbox", asString));
        JavaAssertions.Equal(0.0F, cosFloat.FloatValue, null);
        smallValue *= -1;
        asString = JavaCompat.StringValueOf(smallValue);
        cosFloat = new COSFloat(Support.TestPath("pdfbox", asString));
        JavaAssertions.Equal(0.0F, cosFloat.FloatValue, null);
        asString = JavaCompat.JavaBigDecimalToPlainString(
            JavaCompat.JavaBigDecimalParse(Support.TestPath("pdfbox", asString))
        );
        cosFloat = new COSFloat(Support.TestPath("pdfbox", asString));
        JavaAssertions.Equal(0.0F, cosFloat.FloatValue, null);
    }

    [Fact]
    public void TestVeryLargeValues() {
        double largeValue = float.MaxValue * 10.0D;
        JavaAssertions.Equal(
            1,
            JavaCompat.CompareDouble(largeValue, float.MaxValue),
            Support.TestPath(
                "pdfbox",
                "Test must be performed with a value larger than Float.MAX_VALUE."
            )
        );
        var asString = JavaCompat.StringValueOf(largeValue);
        var cosFloat = new COSFloat(Support.TestPath("pdfbox", asString));
        JavaAssertions.Equal(float.MaxValue, cosFloat.FloatValue, null);
        asString = JavaCompat.JavaBigDecimalToPlainString(
            JavaCompat.JavaBigDecimalParse(Support.TestPath("pdfbox", asString))
        );
        cosFloat = new COSFloat(Support.TestPath("pdfbox", asString));
        JavaAssertions.Equal(float.MaxValue, cosFloat.FloatValue, null);
        largeValue *= -1;
        asString = JavaCompat.StringValueOf(largeValue);
        cosFloat = new COSFloat(Support.TestPath("pdfbox", asString));
        JavaAssertions.Equal(-float.MaxValue, cosFloat.FloatValue, null);
        asString = JavaCompat.JavaBigDecimalToPlainString(
            JavaCompat.JavaBigDecimalParse(Support.TestPath("pdfbox", asString))
        );
        cosFloat = new COSFloat(Support.TestPath("pdfbox", asString));
        JavaAssertions.Equal(-float.MaxValue, cosFloat.FloatValue, null);
    }

    [Fact]
    public void TestMisplacedNegative() {
        var cosFloat = new COSFloat(Support.TestPath("pdfbox", "0.00000-33917698"));
        JavaAssertions.Equal(
            new COSFloat(Support.TestPath("pdfbox", "-0.0000033917698")),
            cosFloat,
            null
        );
        cosFloat = new COSFloat(Support.TestPath("pdfbox", "0.-262"));
        JavaAssertions.Equal(new COSFloat(Support.TestPath("pdfbox", "-0.262")), cosFloat, null);
        cosFloat = new COSFloat(Support.TestPath("pdfbox", "-0.-262"));
        JavaAssertions.Equal(new COSFloat(Support.TestPath("pdfbox", "-0.262")), cosFloat, null);
        cosFloat = new COSFloat(Support.TestPath("pdfbox", "-12.-1"));
        JavaAssertions.Equal(new COSFloat(Support.TestPath("pdfbox", "-12.1")), cosFloat, null);
    }

    [Fact]
    public void TestDuplicateMisplacedNegative() {
        JavaAssertions.Throws<IOException>(
            () => new COSFloat(Support.TestPath("pdfbox", "0.-26-2")),
            null
        );
        JavaAssertions.Throws<IOException>(
            () => new COSFloat(Support.TestPath("pdfbox", "---0.262")),
            null
        );
        JavaAssertions.Throws<IOException>(
            () => new COSFloat(Support.TestPath("pdfbox", "--0.2-62")),
            null
        );
    }

    [Fact]
    public void TestStubOperatorMinMaxValues() {
        float largeValue = 32768.0F;
        float largeNegativeValue = -32768.0F;
        JavaAssertions.Equal(largeValue, new COSFloat(largeValue).FloatValue, null);
        JavaAssertions.Equal(largeNegativeValue, new COSFloat(largeNegativeValue).FloatValue, null);
    }

    string FloatToString(float value) {
        return RemoveTrailingNull(
            Support.TestPath(
                "pdfbox",
                JavaCompat.JavaBigDecimalToPlainString(
                    JavaCompat.JavaBigDecimalParse(
                        Support.TestPath("pdfbox", JavaCompat.StringValueOf(value))
                    )
                )
            )
        );
    }

    string RemoveTrailingNull(string value) {
        if (JavaCompat.StringIndexOf(value, (int)'.') > -1
            && !value.EndsWith(Support.TestPath("pdfbox", ".0"), StringComparison.Ordinal)
        ) {
            while (value.EndsWith("0", StringComparison.Ordinal)
                && !value.EndsWith(Support.TestPath("pdfbox", ".0"), StringComparison.Ordinal)
            ) {
                value = value.Substring(0, value.Length - 1);
            }
        }
        return value;
    }

    static TestCOSFloat() {
        SetUp();
    }
}
