// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.PdfParser;

public class TestBaseParser {
    internal virtual void TestCheckForEndOfString() {
        var inputBytes = new byte[] {
            (byte)40,
            (byte)84,
            (byte)101,
            (byte)115,
            (byte)116,
            (byte)41,
        };
        var buffer = new RandomAccessReadBuffer(inputBytes);
        BaseParser baseParser = new COSParser(buffer);
        var cosString = baseParser.ParseCOSString();
        JavaAssertions.Equal("Test", cosString.String, null);
        string output = "(Test";
        inputBytes = new byte[] {
            unchecked((byte)'('),
            unchecked((byte)'('),
            unchecked((byte)'T'),
            unchecked((byte)'e'),
            unchecked((byte)'s'),
            unchecked((byte)'t'),
            unchecked((byte)')'),
            (byte)10,
            unchecked((byte)'/'),
            unchecked((byte)' '),
        };
        buffer = new RandomAccessReadBuffer(inputBytes);
        baseParser = new COSParser(buffer);
        cosString = baseParser.ParseCOSString();
        JavaAssertions.Equal(output, cosString.String, null);
        inputBytes = new byte[] {
            unchecked((byte)'('),
            unchecked((byte)'('),
            unchecked((byte)'T'),
            unchecked((byte)'e'),
            unchecked((byte)'s'),
            unchecked((byte)'t'),
            unchecked((byte)')'),
            (byte)13,
            unchecked((byte)'/'),
            unchecked((byte)' '),
        };
        buffer = new RandomAccessReadBuffer(inputBytes);
        baseParser = new COSParser(buffer);
        cosString = baseParser.ParseCOSString();
        JavaAssertions.Equal(output, cosString.String, null);
        inputBytes = new byte[] {
            unchecked((byte)'('),
            unchecked((byte)'('),
            unchecked((byte)'T'),
            unchecked((byte)'e'),
            unchecked((byte)'s'),
            unchecked((byte)'t'),
            unchecked((byte)')'),
            (byte)13,
            (byte)10,
            unchecked((byte)'/'),
        };
        buffer = new RandomAccessReadBuffer(inputBytes);
        baseParser = new COSParser(buffer);
        cosString = baseParser.ParseCOSString();
        JavaAssertions.Equal(output, cosString.String, null);
        inputBytes = new byte[] {
            unchecked((byte)'('),
            unchecked((byte)'('),
            unchecked((byte)'T'),
            unchecked((byte)'e'),
            unchecked((byte)'s'),
            unchecked((byte)'t'),
            unchecked((byte)')'),
            (byte)10,
            unchecked((byte)'>'),
            unchecked((byte)' '),
        };
        buffer = new RandomAccessReadBuffer(inputBytes);
        baseParser = new COSParser(buffer);
        cosString = baseParser.ParseCOSString();
        JavaAssertions.Equal(output, cosString.String, null);
        inputBytes = new byte[] {
            unchecked((byte)'('),
            unchecked((byte)'('),
            unchecked((byte)'T'),
            unchecked((byte)'e'),
            unchecked((byte)'s'),
            unchecked((byte)'t'),
            unchecked((byte)')'),
            (byte)13,
            unchecked((byte)'>'),
            unchecked((byte)' '),
        };
        buffer = new RandomAccessReadBuffer(inputBytes);
        baseParser = new COSParser(buffer);
        cosString = baseParser.ParseCOSString();
        JavaAssertions.Equal(output, cosString.String, null);
        inputBytes = new byte[] {
            unchecked((byte)'('),
            unchecked((byte)'('),
            unchecked((byte)'T'),
            unchecked((byte)'e'),
            unchecked((byte)'s'),
            unchecked((byte)'t'),
            unchecked((byte)')'),
            (byte)13,
            (byte)10,
            unchecked((byte)'>'),
        };
        buffer = new RandomAccessReadBuffer(inputBytes);
        baseParser = new COSParser(buffer);
        cosString = baseParser.ParseCOSString();
        JavaAssertions.Equal(output, cosString.String, null);
    }

    internal virtual void TestBaseParserStackOverflow() {
        try {
            using (var @is = Support.ResourceStream(
                typeof(TestBaseParser),
                Support.TestPath("pdfbox", "PDFBOX-6041-example.pdf")
            )) {
                Loader.LoadPDF(new RandomAccessReadBuffer(@is)).Dispose();
            }
        } catch (IOException exception) {
            JavaAssertions.Equal(
                "Missing root object specification in trailer.",
                exception.Message,
                null
            );
        }
    }

    internal virtual void TestTable4Example_Name1() {
        var inputBytes = JavaCompat.StringGetBytes("/Name1 ", JavaStandardCharsets.USASCII);
        var buffer = new RandomAccessReadBuffer(inputBytes);
        var cosParser = new COSParser(buffer);
        var name = cosParser.ParseCOSName();
        JavaAssertions.Equal("Name1", name.Value, null);
    }

    internal virtual void TestTable4Example_ASomewhatLongerName() {
        var inputBytes =
            JavaCompat.StringGetBytes("/ASomewhatLongerName ", JavaStandardCharsets.USASCII);
        var buffer = new RandomAccessReadBuffer(inputBytes);
        var cosParser = new COSParser(buffer);
        var name = cosParser.ParseCOSName();
        JavaAssertions.Equal("ASomewhatLongerName", name.Value, null);
    }

    internal virtual void TestTable4Example_WithSpecialCharacters() {
        var inputBytes = JavaCompat.StringGetBytes(
            "/A;Name_With-Various***Characters? ",
            JavaStandardCharsets.USASCII
        );
        var buffer = new RandomAccessReadBuffer(inputBytes);
        var cosParser = new COSParser(buffer);
        var name = cosParser.ParseCOSName();
        JavaAssertions.Equal("A;Name_With-Various***Characters?", name.Value, null);
    }

    internal virtual void TestTable4Example_Numeric() {
        var inputBytes = JavaCompat.StringGetBytes("/1.2 ", JavaStandardCharsets.USASCII);
        var buffer = new RandomAccessReadBuffer(inputBytes);
        var cosParser = new COSParser(buffer);
        var name = cosParser.ParseCOSName();
        JavaAssertions.Equal("1.2", name.Value, null);
    }

    internal virtual void TestTable4Example_DollarSigns() {
        var inputBytes = JavaCompat.StringGetBytes("/$$ ", JavaStandardCharsets.USASCII);
        var buffer = new RandomAccessReadBuffer(inputBytes);
        var cosParser = new COSParser(buffer);
        var name = cosParser.ParseCOSName();
        JavaAssertions.Equal("$$", name.Value, null);
    }

    internal virtual void TestTable4Example_AtPattern() {
        var inputBytes = JavaCompat.StringGetBytes("/@pattern ", JavaStandardCharsets.USASCII);
        var buffer = new RandomAccessReadBuffer(inputBytes);
        var cosParser = new COSParser(buffer);
        var name = cosParser.ParseCOSName();
        JavaAssertions.Equal("@pattern", name.Value, null);
    }

    internal virtual void TestTable4Example_DotNotdef() {
        var inputBytes = JavaCompat.StringGetBytes("/#2Enotdef ", JavaStandardCharsets.USASCII);
        var buffer = new RandomAccessReadBuffer(inputBytes);
        var cosParser = new COSParser(buffer);
        var name = cosParser.ParseCOSName();
        JavaAssertions.Equal(".notdef", name.Value, null);
    }

    internal virtual void TestTable4Example_HexEncodedSpace() {
        var inputBytes = JavaCompat.StringGetBytes("/lime#20Green ", JavaStandardCharsets.USASCII);
        var buffer = new RandomAccessReadBuffer(inputBytes);
        var cosParser = new COSParser(buffer);
        var name = cosParser.ParseCOSName();
        JavaAssertions.Equal("lime Green", name.Value, null);
    }

    internal virtual void TestTable4Example_HexEncodedParentheses() {
        var inputBytes =
            JavaCompat.StringGetBytes("/paired#28#29parentheses ", JavaStandardCharsets.USASCII);
        var buffer = new RandomAccessReadBuffer(inputBytes);
        var cosParser = new COSParser(buffer);
        var name = cosParser.ParseCOSName();
        JavaAssertions.Equal("paired()parentheses", name.Value, null);
    }

    internal virtual void TestTable4Example_HexEncodedNumberSign() {
        var inputBytes =
            JavaCompat.StringGetBytes("/The_Key_of_F#23_Minor ", JavaStandardCharsets.USASCII);
        var buffer = new RandomAccessReadBuffer(inputBytes);
        var cosParser = new COSParser(buffer);
        var name = cosParser.ParseCOSName();
        JavaAssertions.Equal("The_Key_of_F#_Minor", name.Value, null);
    }

    internal virtual void TestTable4Example_HexEncodedLetter() {
        var inputBytes = JavaCompat.StringGetBytes("/A#42 ", JavaStandardCharsets.USASCII);
        var buffer = new RandomAccessReadBuffer(inputBytes);
        var cosParser = new COSParser(buffer);
        var name = cosParser.ParseCOSName();
        JavaAssertions.Equal("AB", name.Value, null);
    }

    internal virtual void TestTable4Example_EmptyName() {
        var inputBytes = JavaCompat.StringGetBytes("/ ", JavaStandardCharsets.USASCII);
        var buffer = new RandomAccessReadBuffer(inputBytes);
        var cosParser = new COSParser(buffer);
        var name = cosParser.ParseCOSName();
        JavaAssertions.Equal("", name.Value, null);
    }

    internal virtual void TestNullCharacterTermination() {
        var inputBytes = new byte[] {
            unchecked((byte)'/'),
            unchecked((byte)'N'),
            unchecked((byte)'a'),
            unchecked((byte)'m'),
            unchecked((byte)'e'),
            (byte)0,
            unchecked((byte)'E'),
            unchecked((byte)'x'),
            unchecked((byte)'t'),
            unchecked((byte)'r'),
            unchecked((byte)'a'),
            unchecked((byte)' '),
        };
        var buffer = new RandomAccessReadBuffer(inputBytes);
        var cosParser = new COSParser(buffer);
        var name = cosParser.ParseCOSName();
        JavaAssertions.Equal("Name", name.Value, null);
    }

    internal virtual void TestInvalidHexSequence() {
        var inputBytes = JavaCompat.StringGetBytes("/Name#GG ", JavaStandardCharsets.USASCII);
        var buffer = new RandomAccessReadBuffer(inputBytes);
        var cosParser = new COSParser(buffer);
        var name = cosParser.ParseCOSName();
        JavaAssertions.Equal("Name#GG", name.Value, null);
    }

    internal virtual void TestHexEscapeLowercase() {
        var inputBytes = JavaCompat.StringGetBytes("/Name#2fTest ", JavaStandardCharsets.USASCII);
        var buffer = new RandomAccessReadBuffer(inputBytes);
        var cosParser = new COSParser(buffer);
        var name = cosParser.ParseCOSName();
        JavaAssertions.Equal("Name/Test", name.Value, null);
    }

    internal virtual void TestHexEscapeUppercase() {
        var inputBytes = JavaCompat.StringGetBytes("/Name#2FTest ", JavaStandardCharsets.USASCII);
        var buffer = new RandomAccessReadBuffer(inputBytes);
        var cosParser = new COSParser(buffer);
        var name = cosParser.ParseCOSName();
        JavaAssertions.Equal("Name/Test", name.Value, null);
    }

    internal virtual void TestNameTerminationByDelimiters() {
        var inputBytes = JavaCompat.StringGetBytes("/Name1>", JavaStandardCharsets.USASCII);
        var buffer = new RandomAccessReadBuffer(inputBytes);
        var cosParser = new COSParser(buffer);
        var name = cosParser.ParseCOSName();
        JavaAssertions.Equal("Name1", name.Value, null);
        inputBytes = JavaCompat.StringGetBytes("/Name2<", JavaStandardCharsets.USASCII);
        buffer = new RandomAccessReadBuffer(inputBytes);
        cosParser = new COSParser(buffer);
        name = cosParser.ParseCOSName();
        JavaAssertions.Equal("Name2", name.Value, null);
        inputBytes = JavaCompat.StringGetBytes("/Name3[", JavaStandardCharsets.USASCII);
        buffer = new RandomAccessReadBuffer(inputBytes);
        cosParser = new COSParser(buffer);
        name = cosParser.ParseCOSName();
        JavaAssertions.Equal("Name3", name.Value, null);
        inputBytes = JavaCompat.StringGetBytes("/Name4]", JavaStandardCharsets.USASCII);
        buffer = new RandomAccessReadBuffer(inputBytes);
        cosParser = new COSParser(buffer);
        name = cosParser.ParseCOSName();
        JavaAssertions.Equal("Name4", name.Value, null);
        inputBytes = JavaCompat.StringGetBytes("/Name5(", JavaStandardCharsets.USASCII);
        buffer = new RandomAccessReadBuffer(inputBytes);
        cosParser = new COSParser(buffer);
        name = cosParser.ParseCOSName();
        JavaAssertions.Equal("Name5", name.Value, null);
        inputBytes = JavaCompat.StringGetBytes("/Name6)", JavaStandardCharsets.USASCII);
        buffer = new RandomAccessReadBuffer(inputBytes);
        cosParser = new COSParser(buffer);
        name = cosParser.ParseCOSName();
        JavaAssertions.Equal("Name6", name.Value, null);
        inputBytes = JavaCompat.StringGetBytes("/Name7/", JavaStandardCharsets.USASCII);
        buffer = new RandomAccessReadBuffer(inputBytes);
        cosParser = new COSParser(buffer);
        name = cosParser.ParseCOSName();
        JavaAssertions.Equal("Name7", name.Value, null);
        inputBytes = JavaCompat.StringGetBytes("/Name8%", JavaStandardCharsets.USASCII);
        buffer = new RandomAccessReadBuffer(inputBytes);
        cosParser = new COSParser(buffer);
        name = cosParser.ParseCOSName();
        JavaAssertions.Equal("Name8", name.Value, null);
    }

    internal virtual void TestASCIIRegularCharacters() {
        var inputBytes =
            JavaCompat.StringGetBytes("/!\"$'*+-._:;=@~^`|\\", JavaStandardCharsets.USASCII);
        var buffer = new RandomAccessReadBuffer(inputBytes);
        var cosParser = new COSParser(buffer);
        var name = cosParser.ParseCOSName();
        JavaAssertions.Equal("!\"$'*+-._:;=@~^`|\\", name.Value, null);
    }

    internal virtual void TestUTF8InNames() {
        string nameStr = "Test\u4E2D\u56FD";
        var nameBytes = JavaCompat.StringGetBytes(nameStr, JavaStandardCharsets.UTF8);
        var name = COSName.GetPDFName(nameBytes);
        var retrievedBytes = name.GetBytes();
        var retrievedStr = JavaCompat.NewString(retrievedBytes, JavaStandardCharsets.UTF8);
        JavaAssertions.Equal(nameStr, retrievedStr, null);
    }

    internal virtual void TestNameCanonicaliation() {
        var bytes1 = JavaCompat.StringGetBytes("TestName", JavaStandardCharsets.USASCII);
        var bytes2 = JavaCompat.StringGetBytes("TestName", JavaStandardCharsets.USASCII);
        var name1 = COSName.GetPDFName(bytes1);
        var name2 = COSName.GetPDFName(bytes2);
        JavaAssertions.Equal(name1, name2, null);
    }

    [Xunit.Fact]
    public void __Upstream_2950770439_d11dafb18686c48a() {
        try {
            TestASCIIRegularCharacters();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3287958856_5935615ab1151d2e() {
        try {
            TestBaseParserStackOverflow();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1882667888_54c723f6e6a644da() {
        try {
            TestCheckForEndOfString();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0936692167_e9940ce53d5eb656() {
        try {
            TestHexEscapeLowercase();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1674723048_5835bda32d5b3b66() {
        try {
            TestHexEscapeUppercase();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2620230071_6e685141d44267d5() {
        try {
            TestInvalidHexSequence();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0539618851_c3a327e63d19e0df() {
        try {
            TestNameCanonicaliation();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1405927722_a8e04503cc8dea16() {
        try {
            TestNameTerminationByDelimiters();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1413845748_ff1a26f49d79b6b9() {
        try {
            TestNullCharacterTermination();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2260655488_35a81ad478c436bf() {
        try {
            TestTable4Example_ASomewhatLongerName();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1316403376_4a33a46b04494175() {
        try {
            TestTable4Example_AtPattern();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1100046093_06195ea227b195ef() {
        try {
            TestTable4Example_DollarSigns();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1401678798_1dc225ccb6e41a9c() {
        try {
            TestTable4Example_DotNotdef();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2244531787_52dbf2b79fa50ff0() {
        try {
            TestTable4Example_EmptyName();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3884908358_830256a5a6e3d892() {
        try {
            TestTable4Example_HexEncodedLetter();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0461024198_63eac4c8da1f755e() {
        try {
            TestTable4Example_HexEncodedNumberSign();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1703484602_d4e272300da3dec2() {
        try {
            TestTable4Example_HexEncodedParentheses();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3595776486_449e911c5a8eeefa() {
        try {
            TestTable4Example_HexEncodedSpace();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2927757657_81418184070cbea2() {
        try {
            TestTable4Example_Name1();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0944178336_e7ad434fbce2d2b0() {
        try {
            TestTable4Example_Numeric();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2356712496_6a41750141972ade() {
        try {
            TestTable4Example_WithSpecialCharacters();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2803699840_b5fba31cb9aede53() {
        try {
            TestUTF8InNames();
        } finally { }
    }
}
