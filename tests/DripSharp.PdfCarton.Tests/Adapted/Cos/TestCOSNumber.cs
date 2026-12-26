// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;
using Xunit;

namespace DripSharp.PdfCarton.Cos;

public abstract class TestCOSNumber : TestCOSBase {
    public abstract void TestFloatValue();

    public abstract void TestIntValue();

    public abstract void TestLongValue();

    [Fact]
    public void TestGet() {
        JavaAssertions.Equal(COSInteger.Zero, COSNumber.Get("0"), null);
        JavaAssertions.Equal(COSInteger.Zero, COSNumber.Get("-"), null);
        JavaAssertions.Equal(COSInteger.Zero, COSNumber.Get(Support.TestPath("pdfbox", ".")), null);
        JavaAssertions.Equal(COSInteger.One, COSNumber.Get("1"), null);
        JavaAssertions.Equal(COSInteger.Two, COSNumber.Get("2"), null);
        JavaAssertions.Equal(COSInteger.Three, COSNumber.Get("3"), null);
        JavaAssertions.Equal(COSInteger.Get(100), COSNumber.Get("100"), null);
        JavaAssertions.Equal(COSInteger.Get(256), COSNumber.Get("256"), null);
        JavaAssertions.Equal(COSInteger.Get(-1000), COSNumber.Get("-1000"), null);
        JavaAssertions.Equal(COSInteger.Get(2000), COSNumber.Get("+2000"), null);
        JavaAssertions.Equal(
            new COSFloat(1.1F),
            COSNumber.Get(Support.TestPath("pdfbox", "1.1")),
            null
        );
        JavaAssertions.Equal(
            new COSFloat(100.0F),
            COSNumber.Get(Support.TestPath("pdfbox", "100.0")),
            null
        );
        JavaAssertions.Equal(
            new COSFloat(-100.001F),
            COSNumber.Get(Support.TestPath("pdfbox", "-100.001")),
            null
        );
        JavaAssertions.NotNull(COSNumber.Get("-2e-006"), null);
        JavaAssertions.NotNull(COSNumber.Get("-8e+05"), null);
        JavaAssertions.Throws<NullReferenceException>(() => COSNumber.Get((string)null), null);
        JavaAssertions.Throws<IOException>(() => COSNumber.Get("a"), null);
    }

    [Fact]
    public void TestLargeNumber() {
        var cosNumber =
            COSNumber.Get(Support.TestPath("pdfbox", JavaCompat.StringValueOf(long.MaxValue)));
        JavaAssertions.True(cosNumber is COSInteger, null);
        var cosInteger = (COSInteger)cosNumber;
        JavaAssertions.True(cosInteger.IsValid, null);
        cosNumber =
            COSNumber.Get(Support.TestPath("pdfbox", JavaCompat.StringValueOf(long.MinValue)));
        JavaAssertions.True(cosNumber is COSInteger, null);
        cosInteger = (COSInteger)cosNumber;
        JavaAssertions.True(cosInteger.IsValid, null);
        cosNumber = COSNumber.Get("18446744073307448448");
        JavaAssertions.True(cosNumber is COSInteger, null);
        cosInteger = (COSInteger)cosNumber;
        JavaAssertions.False(cosInteger.IsValid, null);
        cosNumber = COSNumber.Get("-18446744073307448448");
        JavaAssertions.True(cosNumber is COSInteger, null);
        cosInteger = (COSInteger)cosNumber;
        JavaAssertions.False(cosInteger.IsValid, null);
    }

    [Fact]
    public void TestInvalidNumber() {
        JavaAssertions.Throws<IOException>(() => COSNumber.Get("18446744073307F448448"), null);
    }

    internal TestCOSNumber() { }
}
