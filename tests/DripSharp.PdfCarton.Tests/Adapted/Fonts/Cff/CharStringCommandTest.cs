// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.Testing;
using Xunit;

namespace DripSharp.PdfCarton.Fonts.Cff;

public class CharStringCommandTest {
    [Theory]
    [InlineData(1, "HSTEM|")]
    [InlineData(12, "ESCAPE|")]
    [InlineData(13, "HSBW|")]
    [InlineData(31, "HVCURVETO|")]
    [InlineData(0, "unknown command|")]
    [InlineData(-1, "unknown command|")]
    [InlineData(255, "unknown command|")]
    public void OneByteCommands(int b0, string expected) =>
        Assert.Equal(expected, CharStringCommand.GetInstance(b0).ToString());

    [Theory]
    [InlineData(0, "DOTSECTION|")]
    [InlineData(3, "AND|")]
    [InlineData(37, "FLEX1|")]
    [InlineData(8, "unknown command|")]
    [InlineData(38, "unknown command|")]
    [InlineData(255, "unknown command|")]
    public void TwoByteCommands(int b1, string expected) =>
        Assert.Equal(expected, CharStringCommand.GetInstance(12, b1).ToString());

    [Fact]
    public void TestCharStringCommand() {
        var charStringCommand1 = CharStringCommand.GetInstance(1);
        JavaAssertions.Equal(Type1KeyWord.Hstem, charStringCommand1.Type1KeyWord, null);
        JavaAssertions.Equal(Type2KeyWord.Hstem, charStringCommand1.Type2KeyWord, null);
        JavaAssertions.Equal("HSTEM|", charStringCommand1.ToString(), null);
        var charStringCommand12_0 = CharStringCommand.GetInstance(12, 0);
        JavaAssertions.Equal(Type1KeyWord.Dotsection, charStringCommand12_0.Type1KeyWord, null);
        JavaAssertions.Null(charStringCommand12_0.Type2KeyWord, null);
        JavaAssertions.Equal("DOTSECTION|", charStringCommand12_0.ToString(), null);
        var values12_3 = new int[] { 12, 3 };
        var charStringCommand12_3 = CharStringCommand.GetInstance(values12_3);
        JavaAssertions.Null(charStringCommand12_3.Type1KeyWord, null);
        JavaAssertions.Equal(Type2KeyWord.And, charStringCommand12_3.Type2KeyWord, null);
        JavaAssertions.Equal("AND|", charStringCommand12_3.ToString(), null);
    }

    [Fact]
    public void TestUnknownCharStringCommand() {
        var charStringCommandUnknown = CharStringCommand.GetInstance(99);
        JavaAssertions.Equal("unknown command|", charStringCommandUnknown.ToString(), null);
    }
}
