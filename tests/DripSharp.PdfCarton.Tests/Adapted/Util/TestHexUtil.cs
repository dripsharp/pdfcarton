// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using System.Globalization;
using System.Text;
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.Util;

public class TestHexUtil {
    internal virtual void TestGetCharsFromShortWithoutPassingInABuffer() {
        JavaAssertions.Equal(new char[] { '0', '0', '0', '0' }, Hex.GetChars((short)0), null);
        JavaAssertions.Equal(new char[] { '0', '0', '0', 'F' }, Hex.GetChars((short)15), null);
        JavaAssertions.Equal(
            new char[] { 'A', 'B', 'C', 'D' },
            Hex.GetChars(unchecked((short)43981)),
            null
        );
        JavaAssertions.Equal(
            new char[] { 'B', 'A', 'B', 'E' },
            Hex.GetChars(unchecked((short)-889275714)),
            null
        );
    }

    internal virtual void TestGetCharsUTF16BE() {
        JavaAssertions.Equal(
            new char[] { '0', '0', '6', '1', '0', '0', '6', '2' },
            Hex.GetCharsUTF16BE("ab"),
            null
        );
        JavaAssertions.Equal(
            new char[] { '5', 'E', '2', 'E', '5', '2', 'A', '9' },
            Hex.GetCharsUTF16BE("\u5E2E\u52A9"),
            null
        );
    }

    internal virtual void TestMisc() {
        var byteSrcArray = new byte[256];
        for (int i = 0; i < 256; ++i) {
            byteSrcArray[i] = (byte)i;
            var bytes = Hex.GetBytes((byte)i);
            JavaAssertions.Equal(2, bytes.Length, null);
            var s2 = JavaCompat.JavaStringFormat(CultureInfo.GetCultureInfo("en-US"), "%02X", i);
            JavaAssertions.Equal(
                JavaCompat.StringGetBytes(s2, JavaStandardCharsets.USASCII),
                bytes,
                null
            );
            s2 = Hex.GetString((byte)i);
            JavaAssertions.Equal(
                JavaCompat.StringGetBytes(s2, JavaStandardCharsets.USASCII),
                bytes,
                null
            );
            JavaAssertions.Equal(
                new byte[] { (byte)i },
                Hex.DecodeHex(Support.TestPath("pdfbox", s2)),
                null
            );
        }
        var byteDstArray = Hex.GetBytes(byteSrcArray);
        JavaAssertions.Equal(byteDstArray.Length, byteSrcArray.Length * 2, null);
        var dstString = Hex.GetString(byteSrcArray);
        JavaAssertions.Equal(dstString.Length, byteSrcArray.Length * 2, null);
        JavaAssertions.Equal(
            JavaCompat.StringGetBytes(dstString, JavaStandardCharsets.USASCII),
            byteDstArray,
            null
        );
        JavaAssertions.Equal(
            byteSrcArray,
            Hex.DecodeHex(Support.TestPath("pdfbox", dstString)),
            null
        );
    }

    internal virtual void TestGetHexValue() {
        ISet<char> validHexCharacters = new HashSet<char>();
        for (char c = '0'; (int)c <= (int)'9'; ++c) {
            validHexCharacters.Add(c);
            var s = new StringBuilder().Append(c).ToString();
            JavaAssertions.Equal(
                JavaCompat.ParseInt(Support.TestPath("pdfbox", s), 16),
                Hex.GetHexValue(c),
                null
            );
        }
        for (char c = 'a'; (int)c <= (int)'f'; ++c) {
            validHexCharacters.Add(c);
            var s = new StringBuilder().Append(c).ToString();
            JavaAssertions.Equal(
                JavaCompat.ParseInt(Support.TestPath("pdfbox", s), 16),
                Hex.GetHexValue(c),
                null
            );
        }
        for (char c = 'A'; (int)c <= (int)'F'; ++c) {
            validHexCharacters.Add(c);
            var s = new StringBuilder().Append(c).ToString();
            JavaAssertions.Equal(
                JavaCompat.ParseInt(Support.TestPath("pdfbox", s), 16),
                Hex.GetHexValue(c),
                null
            );
        }
        JavaAssertions.Equal(22, validHexCharacters.Count, null);
        for (char c = (char)0; (int)c < 256; ++c) {
            if (!validHexCharacters.Contains(c)) {
                JavaAssertions.Equal(-256, Hex.GetHexValue(c), null);
            }
        }
    }

    [Xunit.Fact]
    public void __Upstream_3270405754_cecfbd19ddb08ce0() {
        try {
            TestGetCharsFromShortWithoutPassingInABuffer();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2977520694_1ef00148b81dd1dd() {
        try {
            TestGetCharsUTF16BE();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3096066202_59b437b04523c409() {
        try {
            TestGetHexValue();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1000490142_152e37b3a3eaeb54() {
        try {
            TestMisc();
        } finally { }
    }
}
