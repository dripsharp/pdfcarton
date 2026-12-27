// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.Testing;
using Xunit;

namespace DripSharp.PdfCarton.Util;

public class StringUtilTest {
    [Fact]
    public void TestSplitOnSpace_happyPath() {
        var result = StringUtil.SplitOnSpace("a b c");
        JavaAssertions.Equal(new string[] { "a", "b", "c" }, result, null);
    }

    [Fact]
    public void TestSplitOnSpace_emptyString() {
        var result = StringUtil.SplitOnSpace("");
        JavaAssertions.Equal(new string[] { "" }, result, null);
    }

    [Fact]
    public void TestSplitOnSpace_onlySpaces() {
        var result = StringUtil.SplitOnSpace("   ");
        JavaAssertions.Equal(new string[] { }, result, null);
    }

    [Fact]
    public void TestTokenizeOnSpace_happyPath() {
        var result = StringUtil.TokenizeOnSpace("a b c");
        JavaAssertions.Equal(new string[] { "a", " ", "b", " ", "c" }, result, null);
    }

    [Fact]
    public void TestTokenizeOnSpace_emptyString() {
        var result = StringUtil.TokenizeOnSpace("");
        JavaAssertions.Equal(new string[] { "" }, result, null);
    }

    [Fact]
    public void TestTokenizeOnSpace_onlySpaces() {
        var result = StringUtil.TokenizeOnSpace("   ");
        JavaAssertions.Equal(new string[] { " ", " ", " " }, result, null);
    }

    [Fact]
    public void TestTokenizeOnSpace_onlySpacesWithText() {
        var result = StringUtil.TokenizeOnSpace("  a  ");
        JavaAssertions.Equal(new string[] { " ", " ", "a", " ", " " }, result, null);
    }
}
