// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.PdfWriter;
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.Cos;

public class TestCOSBoolean : TestCOSBase {
    internal readonly COSBoolean cosBooleanTrue;

    internal readonly COSBoolean cosBooleanFalse;

    internal static void SetUp() {
        TestCOSBase.baseObject = COSBoolean.True;
    }

    internal virtual void TestGetValue() {
        JavaAssertions.True(this.cosBooleanTrue.Value, null);
        JavaAssertions.False(this.cosBooleanFalse.Value, null);
    }

    internal virtual void TestGetValueAsObject() {
        JavaAssertions.True(this.cosBooleanTrue.ValueAsObject is bool, null);
        JavaAssertions.Equal(true, this.cosBooleanTrue.ValueAsObject, null);
        JavaAssertions.True(this.cosBooleanFalse.ValueAsObject is bool, null);
        JavaAssertions.Equal(false, this.cosBooleanFalse.ValueAsObject, null);
    }

    internal virtual void TestGetBoolean() {
        JavaAssertions.Equal(this.cosBooleanTrue, COSBoolean.GetBoolean((bool?)true), null);
        JavaAssertions.Equal(this.cosBooleanFalse, COSBoolean.GetBoolean((bool?)false), null);
    }

    internal virtual void TestEquals() {
        var test1 = COSBoolean.True;
        var test2 = COSBoolean.True;
        var test3 = COSBoolean.True;
        JavaAssertions.Equal(test1, test1, null);
        JavaAssertions.Equal(test2, test1, null);
        JavaAssertions.Equal(test1, test2, null);
        JavaAssertions.Equal(test1, test2, null);
        JavaAssertions.Equal(test2, test3, null);
        JavaAssertions.Equal(test1, test3, null);
        JavaAssertions.NotEqual(COSBoolean.True, COSBoolean.False, null);
        JavaAssertions.NotEqual(true, COSBoolean.True, null);
        JavaAssertions.NotEqual(false, COSBoolean.False, null);
        JavaAssertions.NotEqual(true, COSBoolean.True, null);
        JavaAssertions.NotEqual(true, COSBoolean.False, null);
    }

    internal override void TestAccept() {
        var outStream = new JavaByteArrayOutputStream();
        var visitor = new COSWriter(outStream);
        this.cosBooleanTrue.Accept(visitor);
        TestByteArrays(
            JavaCompat.StringGetBytes(
                JavaCompat.StringValueOf(this.cosBooleanTrue),
                JavaStandardCharsets.ISO88591
            ),
            outStream.ToArray()
        );
        JavaCompat.ResetMemoryStream(outStream);
        this.cosBooleanFalse.Accept(visitor);
        TestByteArrays(
            JavaCompat.StringGetBytes(
                JavaCompat.StringValueOf(this.cosBooleanFalse),
                JavaStandardCharsets.ISO88591
            ),
            outStream.ToArray()
        );
    }

    [Xunit.Fact]
    public void __Upstream_3343757370_0b03c98dd9f1a412() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestAccept();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3471735537_d9839425d6741edb() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestEquals();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2535045668_c758dd24263fedc3() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestGetBoolean();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3571534498_8af388b19e176fe5() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestGetCOSObject();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0534654573_01408c0ed782ac41() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestGetValue();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2129789854_5385a7b9386d9691() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestGetValueAsObject();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2816239855_a15492a4af9f3f47() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestIsSetDirect();
        } finally { }
    }

    static readonly bool __UpstreamBeforeAll;

    static bool __RunUpstreamBeforeAll() {
        SetUp();
        return true;
    }

    static TestCOSBoolean() {
        __UpstreamBeforeAll = __RunUpstreamBeforeAll();
    }

    public TestCOSBoolean() {
        this.cosBooleanTrue = COSBoolean.True;
        this.cosBooleanFalse = COSBoolean.False;
    }
}
