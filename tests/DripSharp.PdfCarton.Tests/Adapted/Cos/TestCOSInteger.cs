// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.PdfWriter;
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.Cos;

public class TestCOSInteger : TestCOSNumber {
    internal static void SetUp() {
        TestCOSBase.baseObject = COSNumber.Get("0");
    }

    internal virtual void TestEquals() {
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

    internal virtual void TestHashCode() {
        for (int i = -1000; i < 3000; i += 200) {
            var test1 = COSInteger.Get(i);
            var test2 = COSInteger.Get(i);
            JavaAssertions.Equal(test1.GetHashCode(), test2.GetHashCode(), null);
            var test3 = COSInteger.Get(i + 1);
            JavaAssertions.NotSame(test3.GetHashCode(), test1.GetHashCode(), null);
        }
    }

    internal override void TestFloatValue() {
        for (int i = -1000; i < 3000; i += 200) {
            JavaAssertions.Equal((float)i, COSInteger.Get(i).FloatValue, null);
        }
    }

    internal override void TestIntValue() {
        for (int i = -1000; i < 3000; i += 200) {
            JavaAssertions.Equal(i, COSInteger.Get(i).IntValue, null);
        }
    }

    internal override void TestLongValue() {
        for (int i = -1000; i < 3000; i += 200) {
            JavaAssertions.Equal((long)i, COSInteger.Get(i).LongValue, null);
        }
    }

    internal override void TestAccept() {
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

    internal virtual void TestWritePDF() {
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

    [Xunit.Fact]
    public void __Upstream_3343757370_b0291769e0a69361() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestAccept();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3471735537_ea91f0a3a072b646() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestEquals();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0407743143_cc106ba349d9d57f() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestFloatValue();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0725004644_83b4832007e23f82() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestGet();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3571534498_8fac0f03859d336b() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestGetCOSObject();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3009520333_34ad2c9ec86d6510() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestHashCode();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3417873780_d52d5624a65eafc6() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestIntValue();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2725022894_123c9945505984f8() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestInvalidNumber();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2816239855_f4419dad0745085c() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestIsSetDirect();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_4121304690_fa908bf81674a18a() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestLargeNumber();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2936432611_a2cc00236bfce69b() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestLongValue();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1015337797_160a818c0b324f37() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestWritePDF();
        } finally { }
    }

    static readonly bool __UpstreamBeforeAll;

    static bool __RunUpstreamBeforeAll() {
        SetUp();
        return true;
    }

    static TestCOSInteger() {
        __UpstreamBeforeAll = __RunUpstreamBeforeAll();
    }
}
