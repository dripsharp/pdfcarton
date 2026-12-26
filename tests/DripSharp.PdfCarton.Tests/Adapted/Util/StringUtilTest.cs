// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.Testing;

namespace DripSharp.PdfCarton.Util;

public class StringUtilTest {
    internal virtual void TestSplitOnSpace_happyPath() {
        var result = StringUtil.SplitOnSpace("a b c");
        JavaAssertions.Equal(new string[] { "a", "b", "c" }, result, null);
    }

    internal virtual void TestSplitOnSpace_emptyString() {
        var result = StringUtil.SplitOnSpace("");
        JavaAssertions.Equal(new string[] { "" }, result, null);
    }

    internal virtual void TestSplitOnSpace_onlySpaces() {
        var result = StringUtil.SplitOnSpace("   ");
        JavaAssertions.Equal(new string[] { }, result, null);
    }

    internal virtual void TestTokenizeOnSpace_happyPath() {
        var result = StringUtil.TokenizeOnSpace("a b c");
        JavaAssertions.Equal(new string[] { "a", " ", "b", " ", "c" }, result, null);
    }

    internal virtual void TestTokenizeOnSpace_emptyString() {
        var result = StringUtil.TokenizeOnSpace("");
        JavaAssertions.Equal(new string[] { "" }, result, null);
    }

    internal virtual void TestTokenizeOnSpace_onlySpaces() {
        var result = StringUtil.TokenizeOnSpace("   ");
        JavaAssertions.Equal(new string[] { " ", " ", " " }, result, null);
    }

    internal virtual void TestTokenizeOnSpace_onlySpacesWithText() {
        var result = StringUtil.TokenizeOnSpace("  a  ");
        JavaAssertions.Equal(new string[] { " ", " ", "a", " ", " " }, result, null);
    }

    [Xunit.Fact]
    public void __Upstream_1712950046_7fca8da3e95891c6() {
        try {
            TestSplitOnSpace_emptyString();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2619195013_1fd60e05e6659971() {
        try {
            TestSplitOnSpace_happyPath();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0445888409_733802c248314f84() {
        try {
            TestSplitOnSpace_onlySpaces();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0183627065_a3ef4b23d0fdb032() {
        try {
            TestTokenizeOnSpace_emptyString();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2353916768_8714d6b3f923b9ed() {
        try {
            TestTokenizeOnSpace_happyPath();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0812197406_7ba33cd068924ff3() {
        try {
            TestTokenizeOnSpace_onlySpaces();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0196092753_4c5d8155ee5359ed() {
        try {
            TestTokenizeOnSpace_onlySpacesWithText();
        } finally { }
    }
}
