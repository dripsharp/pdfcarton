// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.IO;
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;
using Xunit;

namespace DripSharp.PdfCarton.PdfParser;

public class TestBaseParser {
    [Fact]
    public void TestCheckForEndOfString() {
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

    [Fact]
    public void TestBaseParserStackOverflow() {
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

    [Fact]
    public void TestTable4Example_Name1() {
        var inputBytes = JavaCompat.StringGetBytes("/Name1 ", JavaStandardCharsets.USASCII);
        var buffer = new RandomAccessReadBuffer(inputBytes);
        var cosParser = new COSParser(buffer);
        var name = cosParser.ParseCOSName();
        JavaAssertions.Equal("Name1", name.Value, null);
    }

    [Fact]
    public void TestTable4Example_ASomewhatLongerName() {
        var inputBytes =
            JavaCompat.StringGetBytes("/ASomewhatLongerName ", JavaStandardCharsets.USASCII);
        var buffer = new RandomAccessReadBuffer(inputBytes);
        var cosParser = new COSParser(buffer);
        var name = cosParser.ParseCOSName();
        JavaAssertions.Equal("ASomewhatLongerName", name.Value, null);
    }

    [Fact]
    public void TestTable4Example_WithSpecialCharacters() {
        var inputBytes = JavaCompat.StringGetBytes(
            "/A;Name_With-Various***Characters? ",
            JavaStandardCharsets.USASCII
        );
        var buffer = new RandomAccessReadBuffer(inputBytes);
        var cosParser = new COSParser(buffer);
        var name = cosParser.ParseCOSName();
        JavaAssertions.Equal("A;Name_With-Various***Characters?", name.Value, null);
    }

    [Fact]
    public void TestTable4Example_Numeric() {
        var inputBytes = JavaCompat.StringGetBytes("/1.2 ", JavaStandardCharsets.USASCII);
        var buffer = new RandomAccessReadBuffer(inputBytes);
        var cosParser = new COSParser(buffer);
        var name = cosParser.ParseCOSName();
        JavaAssertions.Equal("1.2", name.Value, null);
    }

    [Fact]
    public void TestTable4Example_DollarSigns() {
        var inputBytes = JavaCompat.StringGetBytes("/$$ ", JavaStandardCharsets.USASCII);
        var buffer = new RandomAccessReadBuffer(inputBytes);
        var cosParser = new COSParser(buffer);
        var name = cosParser.ParseCOSName();
        JavaAssertions.Equal("$$", name.Value, null);
    }

    [Fact]
    public void TestTable4Example_AtPattern() {
        var inputBytes = JavaCompat.StringGetBytes("/@pattern ", JavaStandardCharsets.USASCII);
        var buffer = new RandomAccessReadBuffer(inputBytes);
        var cosParser = new COSParser(buffer);
        var name = cosParser.ParseCOSName();
        JavaAssertions.Equal("@pattern", name.Value, null);
    }

    [Fact]
    public void TestTable4Example_DotNotdef() {
        var inputBytes = JavaCompat.StringGetBytes("/#2Enotdef ", JavaStandardCharsets.USASCII);
        var buffer = new RandomAccessReadBuffer(inputBytes);
        var cosParser = new COSParser(buffer);
        var name = cosParser.ParseCOSName();
        JavaAssertions.Equal(".notdef", name.Value, null);
    }

    [Fact]
    public void TestTable4Example_HexEncodedSpace() {
        var inputBytes = JavaCompat.StringGetBytes("/lime#20Green ", JavaStandardCharsets.USASCII);
        var buffer = new RandomAccessReadBuffer(inputBytes);
        var cosParser = new COSParser(buffer);
        var name = cosParser.ParseCOSName();
        JavaAssertions.Equal("lime Green", name.Value, null);
    }

    [Fact]
    public void TestTable4Example_HexEncodedParentheses() {
        var inputBytes =
            JavaCompat.StringGetBytes("/paired#28#29parentheses ", JavaStandardCharsets.USASCII);
        var buffer = new RandomAccessReadBuffer(inputBytes);
        var cosParser = new COSParser(buffer);
        var name = cosParser.ParseCOSName();
        JavaAssertions.Equal("paired()parentheses", name.Value, null);
    }

    [Fact]
    public void TestTable4Example_HexEncodedNumberSign() {
        var inputBytes =
            JavaCompat.StringGetBytes("/The_Key_of_F#23_Minor ", JavaStandardCharsets.USASCII);
        var buffer = new RandomAccessReadBuffer(inputBytes);
        var cosParser = new COSParser(buffer);
        var name = cosParser.ParseCOSName();
        JavaAssertions.Equal("The_Key_of_F#_Minor", name.Value, null);
    }

    [Fact]
    public void TestTable4Example_HexEncodedLetter() {
        var inputBytes = JavaCompat.StringGetBytes("/A#42 ", JavaStandardCharsets.USASCII);
        var buffer = new RandomAccessReadBuffer(inputBytes);
        var cosParser = new COSParser(buffer);
        var name = cosParser.ParseCOSName();
        JavaAssertions.Equal("AB", name.Value, null);
    }

    [Fact]
    public void TestTable4Example_EmptyName() {
        var inputBytes = JavaCompat.StringGetBytes("/ ", JavaStandardCharsets.USASCII);
        var buffer = new RandomAccessReadBuffer(inputBytes);
        var cosParser = new COSParser(buffer);
        var name = cosParser.ParseCOSName();
        JavaAssertions.Equal("", name.Value, null);
    }

    [Fact]
    public void TestNullCharacterTermination() {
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

    [Fact]
    public void TestInvalidHexSequence() {
        var inputBytes = JavaCompat.StringGetBytes("/Name#GG ", JavaStandardCharsets.USASCII);
        var buffer = new RandomAccessReadBuffer(inputBytes);
        var cosParser = new COSParser(buffer);
        var name = cosParser.ParseCOSName();
        JavaAssertions.Equal("Name#GG", name.Value, null);
    }

    [Fact]
    public void TestHexEscapeLowercase() {
        var inputBytes = JavaCompat.StringGetBytes("/Name#2fTest ", JavaStandardCharsets.USASCII);
        var buffer = new RandomAccessReadBuffer(inputBytes);
        var cosParser = new COSParser(buffer);
        var name = cosParser.ParseCOSName();
        JavaAssertions.Equal("Name/Test", name.Value, null);
    }

    [Fact]
    public void TestHexEscapeUppercase() {
        var inputBytes = JavaCompat.StringGetBytes("/Name#2FTest ", JavaStandardCharsets.USASCII);
        var buffer = new RandomAccessReadBuffer(inputBytes);
        var cosParser = new COSParser(buffer);
        var name = cosParser.ParseCOSName();
        JavaAssertions.Equal("Name/Test", name.Value, null);
    }

    [Fact]
    public void TestNameTerminationByDelimiters() {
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

    [Fact]
    public void TestASCIIRegularCharacters() {
        var inputBytes =
            JavaCompat.StringGetBytes("/!\"$'*+-._:;=@~^`|\\", JavaStandardCharsets.USASCII);
        var buffer = new RandomAccessReadBuffer(inputBytes);
        var cosParser = new COSParser(buffer);
        var name = cosParser.ParseCOSName();
        JavaAssertions.Equal("!\"$'*+-._:;=@~^`|\\", name.Value, null);
    }

    [Fact]
    public void TestUTF8InNames() {
        string nameStr = "Test\u4E2D\u56FD";
        var nameBytes = JavaCompat.StringGetBytes(nameStr, JavaStandardCharsets.UTF8);
        var name = COSName.GetPDFName(nameBytes);
        var retrievedBytes = name.GetBytes();
        var retrievedStr = JavaCompat.NewString(retrievedBytes, JavaStandardCharsets.UTF8);
        JavaAssertions.Equal(nameStr, retrievedStr, null);
    }

    [Fact]
    public void TestNameCanonicaliation() {
        var bytes1 = JavaCompat.StringGetBytes("TestName", JavaStandardCharsets.USASCII);
        var bytes2 = JavaCompat.StringGetBytes("TestName", JavaStandardCharsets.USASCII);
        var name1 = COSName.GetPDFName(bytes1);
        var name2 = COSName.GetPDFName(bytes2);
        JavaAssertions.Equal(name1, name2, null);
    }
}
