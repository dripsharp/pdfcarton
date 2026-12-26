// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.PdfWriter;
using DripSharp.Runtime;
using DripSharp.Testing;
using Xunit;

namespace DripSharp.PdfCarton.Cos;

public class TestCOSBoolean : TestCOSBase {
    internal readonly COSBoolean cosBooleanTrue;

    internal readonly COSBoolean cosBooleanFalse;

    internal static void SetUp() {
        TestCOSBase.baseObject = COSBoolean.True;
    }

    [Fact]
    public void TestGetValue() {
        JavaAssertions.True(this.cosBooleanTrue.Value, null);
        JavaAssertions.False(this.cosBooleanFalse.Value, null);
    }

    [Fact]
    public void TestGetValueAsObject() {
        JavaAssertions.True(this.cosBooleanTrue.ValueAsObject is bool, null);
        JavaAssertions.Equal(true, this.cosBooleanTrue.ValueAsObject, null);
        JavaAssertions.True(this.cosBooleanFalse.ValueAsObject is bool, null);
        JavaAssertions.Equal(false, this.cosBooleanFalse.ValueAsObject, null);
    }

    [Fact]
    public void TestGetBoolean() {
        JavaAssertions.Equal(this.cosBooleanTrue, COSBoolean.GetBoolean((bool?)true), null);
        JavaAssertions.Equal(this.cosBooleanFalse, COSBoolean.GetBoolean((bool?)false), null);
    }

    [Fact]
    public void TestEquals() {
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

    [Fact]
    public override void TestAccept() {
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

    static TestCOSBoolean() {
        SetUp();
    }

    public TestCOSBoolean() {
        this.cosBooleanTrue = COSBoolean.True;
        this.cosBooleanFalse = COSBoolean.False;
    }
}
