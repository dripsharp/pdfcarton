// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using System.Text;
using DripSharp.PdfCarton.PdfWriter;
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.Cos;

public class TestCOSString : TestCOSBase {
    const string ESC_CHAR_STRING = "( test#some) escaped< \\chars>!~1239857 ";

    const string ESC_CHAR_STRING_PDF_FORMAT = "\\( test#some\\) escaped< \\\\chars>!~1239857 ";

    internal static void SetUp() {
        TestCOSBase.baseObject = new COSString("test cos string");
    }

    internal virtual void TestSetForceHexLiteralForm() {
        string inputString = "Test with a text and a few numbers 1, 2 and 3";
        var pdfHex = $"<{CreateHex(Support.TestPath("pdfbox", inputString))}>";
        var cosStr = new COSString(Support.TestPath("pdfbox", inputString));
        cosStr.ForceHexForm = true;
        WritePDFTests(Support.TestPath("pdfbox", pdfHex), cosStr);
        var escStr = new COSString(Support.TestPath("pdfbox", ESC_CHAR_STRING));
        WritePDFTests(Support.TestPath("pdfbox", $"({ESC_CHAR_STRING_PDF_FORMAT})"), escStr);
        escStr.ForceHexForm = true;
        WritePDFTests(
            Support.TestPath(
                "pdfbox",
                $"<{CreateHex(Support.TestPath("pdfbox",
      ESC_CHAR_STRING))}>"
            ),
            escStr
        );
    }

    void WritePDFTests(string expected, COSString testSubj) {
        var outStream = new JavaByteArrayOutputStream();
        COSWriter.WriteString(testSubj, outStream);
        JavaAssertions.Equal(expected, Support.OutputText(outStream), null);
    }

    internal virtual void TestFromHex() {
        string expected = "Quick and simple test";
        var hexForm = CreateHex(Support.TestPath("pdfbox", expected));
        var test1 = COSString.ParseHex(Support.TestPath("pdfbox", hexForm));
        WritePDFTests(Support.TestPath("pdfbox", $"({expected})"), test1);
        var test2 = COSString.ParseHex(
            Support.TestPath("pdfbox", CreateHex(Support.TestPath("pdfbox", ESC_CHAR_STRING)))
        );
        WritePDFTests(Support.TestPath("pdfbox", $"({ESC_CHAR_STRING_PDF_FORMAT})"), test2);
        JavaAssertions.Throws<IOException>(
            () => COSString.ParseHex(Support.TestPath("pdfbox", $"{hexForm}xx")),
            "Should have thrown an IOException here"
        );
    }

    string CreateHex(string str) {
        var sb = new StringBuilder();
        foreach (var c in str.ToCharArray()) {
            sb.Append(Support.TestPath("pdfbox", JavaCompat.ToStringRadix((int)c, 16)));
        }
        return sb.ToString().ToUpper();
    }

    internal virtual void TestGetHex() {
        string expected = "Test subject for testing getHex";
        var test1 = new COSString(Support.TestPath("pdfbox", expected));
        var hexForm = CreateHex(Support.TestPath("pdfbox", expected));
        JavaAssertions.Equal(hexForm, test1.ToHexString(), null);
        var escCS = new COSString(Support.TestPath("pdfbox", ESC_CHAR_STRING));
        JavaAssertions.Equal(
            CreateHex(Support.TestPath("pdfbox", ESC_CHAR_STRING)),
            escCS.ToHexString(),
            null
        );
    }

    internal virtual void TestGetString() {
        string testStr = "Test subject for getString()";
        var test1 = new COSString(Support.TestPath("pdfbox", testStr));
        JavaAssertions.Equal(testStr, test1.String, null);
        var hexStr = COSString.ParseHex(
            Support.TestPath("pdfbox", CreateHex(Support.TestPath("pdfbox", testStr)))
        );
        JavaAssertions.Equal(testStr, hexStr.String, null);
        var escapedString = new COSString(Support.TestPath("pdfbox", ESC_CHAR_STRING));
        JavaAssertions.Equal(ESC_CHAR_STRING, escapedString.String, null);
        testStr = "Line1\nLine2\nLine3\n";
        var lineFeedString = new COSString(Support.TestPath("pdfbox", testStr));
        JavaAssertions.Equal(testStr, lineFeedString.String, null);
    }

    internal virtual void TestGetBytes() {
        var str = new COSString(Support.TestPath("pdfbox", ESC_CHAR_STRING));
        TestByteArrays(JavaCompat.StringGetBytes(ESC_CHAR_STRING, Encoding.UTF8), str.GetBytes());
    }

    internal virtual void TestWritePDF() {
        var testSubj = new COSString(Support.TestPath("pdfbox", ESC_CHAR_STRING));
        WritePDFTests(Support.TestPath("pdfbox", $"({ESC_CHAR_STRING_PDF_FORMAT})"), testSubj);
        string textString = "This is just an arbitrary piece of text for testing";
        var testSubj2 = new COSString(Support.TestPath("pdfbox", textString));
        WritePDFTests(Support.TestPath("pdfbox", $"({textString})"), testSubj2);
    }

    internal virtual void TestUnicode() {
        string theString = "\u4E16";
        var @string = new COSString(Support.TestPath("pdfbox", theString));
        JavaAssertions.Equal(@string.String, theString, null);
        string textAscii = "This is some regular text. It should all be expressible in ASCII";
        string text8Bit =
            "En fran\u00E7ais o\u00F9 les choses sont accentu\u00E9s. En espa\u00F1ol, as\u00ED";
        string textHighBits = "\u3092\u30AF\u30EA\u30C3\u30AF\u3057\u3066\u304F";
        var stringAscii = new COSString(Support.TestPath("pdfbox", textAscii));
        JavaAssertions.Equal(stringAscii.String, textAscii, null);
        var string8Bit = new COSString(Support.TestPath("pdfbox", text8Bit));
        JavaAssertions.Equal(string8Bit.String, text8Bit, null);
        var stringHighBits = new COSString(Support.TestPath("pdfbox", textHighBits));
        JavaAssertions.Equal(stringHighBits.String, textHighBits, null);
        JavaAssertions.Equal(
            textAscii,
            JavaCompat.NewString(stringAscii.GetBytes(), JavaStandardCharsets.ISO88591),
            null
        );
        JavaAssertions.Equal(
            text8Bit,
            JavaCompat.NewString(string8Bit.GetBytes(), JavaStandardCharsets.ISO88591),
            null
        );
        JavaAssertions.Equal(
            textHighBits,
            JavaCompat.NewString(stringHighBits.GetBytes(), Support.EncodingByName("UnicodeBig")),
            null
        );
        var @out = new JavaByteArrayOutputStream();
        COSWriter.WriteString(stringAscii, @out);
        JavaAssertions.Equal(
            $"({textAscii})",
            JavaCompat.NewString(@out.ToArray(), Support.EncodingByName("ASCII")),
            null
        );
        JavaCompat.ResetMemoryStream(@out);
        COSWriter.WriteString(string8Bit, @out);
        var hex = new StringBuilder();
        foreach (var c in text8Bit.ToCharArray()) {
            hex.Append(Support.TestPath("pdfbox", JavaCompat.ToHexString((int)c).ToUpper()));
        }
        JavaAssertions.Equal(
            $"<{hex.ToString()}>",
            JavaCompat.NewString(@out.ToArray(), Support.EncodingByName("ASCII")),
            null
        );
        JavaCompat.ResetMemoryStream(@out);
        COSWriter.WriteString(stringHighBits, @out);
        hex = new StringBuilder();
        hex.Append("FEFF");
        foreach (var c in textHighBits.ToCharArray()) {
            hex.Append(Support.TestPath("pdfbox", JavaCompat.ToHexString((int)c).ToUpper()));
        }
        JavaAssertions.Equal(
            $"<{hex.ToString()}>",
            JavaCompat.NewString(@out.ToArray(), Support.EncodingByName("ASCII")),
            null
        );
    }

    internal override void TestAccept() {
        var outStream = new JavaByteArrayOutputStream();
        ICOSVisitor visitor = new COSWriter(outStream);
        var testSubj = new COSString(Support.TestPath("pdfbox", ESC_CHAR_STRING));
        testSubj.Accept(visitor);
        JavaAssertions.Equal(
            $"({ESC_CHAR_STRING_PDF_FORMAT})",
            Support.OutputText(outStream),
            null
        );
        JavaCompat.ResetMemoryStream(outStream);
        testSubj.ForceHexForm = true;
        testSubj.Accept(visitor);
        JavaAssertions.Equal(
            $"<{CreateHex(Support.TestPath("pdfbox",
      ESC_CHAR_STRING))}>",
            Support.OutputText(outStream),
            null
        );
    }

    internal virtual void TestEquals() {
        for (int i = 0; i < 10; i++) {
            var x1 = new COSString("Test");
            JavaAssertions.Equal(x1, x1, null);
            var y1 = new COSString("Test");
            JavaAssertions.Equal(x1, y1, null);
            JavaAssertions.Equal(y1, x1, null);
            var x2 = new COSString("Test");
            x2.ForceHexForm = true;
            JavaAssertions.NotEqual(x1, x2, null);
            JavaAssertions.NotEqual(x2, x1, null);
            var z1 = new COSString("Test");
            JavaAssertions.Equal(x1, y1, null);
            JavaAssertions.Equal(y1, z1, null);
            JavaAssertions.Equal(x1, z1, null);
            JavaAssertions.Equal(x1, y1, null);
            JavaAssertions.NotEqual(y1, x2, null);
            JavaAssertions.NotEqual(x1, x2, null);
        }
    }

    internal virtual void TestHashCode() {
        var str1 = new COSString("Test1");
        var str2 = new COSString("Test2");
        JavaAssertions.NotEqual(str1.GetHashCode(), str2.GetHashCode(), null);
        var str3 = new COSString("Test1");
        JavaAssertions.Equal(str1.GetHashCode(), str3.GetHashCode(), null);
        str3.ForceHexForm = true;
        JavaAssertions.NotEqual(str1.GetHashCode(), str3.GetHashCode(), null);
    }

    internal virtual void TestCompareFromHexString() {
        var test1 = COSString.ParseHex("000000FF000000");
        var test2 = COSString.ParseHex("000000FF00FFFF");
        JavaAssertions.Equal(test1, test1, null);
        JavaAssertions.Equal(test2, test2, null);
        JavaAssertions.NotEqual(test1.ToHexString(), test2.ToHexString(), null);
        JavaAssertions.False(JavaCompat.ArrayEquals(test1.GetBytes(), test2.GetBytes()), null);
        JavaAssertions.NotEqual(test1, test2, null);
        JavaAssertions.NotEqual(test2, test1, null);
        JavaAssertions.NotEqual(test1.String, test2.String, null);
    }

    internal virtual void TestEmptyStringWithBOM() {
        JavaAssertions.True(COSString.ParseHex("FEFF").String.Length == 0, null);
        JavaAssertions.True(COSString.ParseHex("FFFE").String.Length == 0, null);
    }

    [Xunit.Fact]
    public void __Upstream_3343757370_aadb805439fac285() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestAccept();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3244765519_bc34f52e6ff227b0() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestCompareFromHexString();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2927605166_ef0667dc91c1e64d() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestEmptyStringWithBOM();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3471735537_7d1ae62308fc58cc() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestEquals();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1160533535_b8ca56ade2412234() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestFromHex();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0516906343_9f33160d43d4d15f() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestGetBytes();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3571534498_d8d600a150d70016() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestGetCOSObject();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3517857559_b5d6699a755fb069() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestGetHex();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3621216917_a27761c59f45e1f2() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestGetString();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3009520333_8367b382f7af8cc5() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestHashCode();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2816239855_dfc2982b715381a7() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestIsSetDirect();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_4102662963_060316df1788805d() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestSetForceHexLiteralForm();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1467868651_e9127b1ce7b73823() {
        if (!__UpstreamBeforeAll) {
            throw new InvalidOperationException("Upstream @BeforeAll initialization failed.");
        }
        try {
            TestUnicode();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1015337797_e1b98251b888c297() {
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

    static TestCOSString() {
        __UpstreamBeforeAll = __RunUpstreamBeforeAll();
    }
}
