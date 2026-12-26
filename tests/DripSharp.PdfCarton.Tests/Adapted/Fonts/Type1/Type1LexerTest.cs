// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.Fonts.Type1;

public class Type1LexerTest {
    internal virtual void TestRealNumbers() {
        string s = "/FontMatrix [1e-3 0e-3 0e-3 -1E-03 0 0 1.23 -1.23 ] readonly def";
        var t1l = new Type1Lexer(JavaCompat.StringGetBytes(s, JavaStandardCharsets.USASCII));
        var tokens = ReadTokens(t1l);
        JavaAssertions.Equal(Token.LITERAL, tokens[0].Kind, null);
        JavaAssertions.Equal("FontMatrix", tokens[0].Text, null);
        JavaAssertions.Equal(Token.START_ARRAY, tokens[1].Kind, null);
        JavaAssertions.Equal(Token.REAL, tokens[2].Kind, null);
        JavaAssertions.Equal(Token.REAL, tokens[3].Kind, null);
        JavaAssertions.Equal(Token.REAL, tokens[4].Kind, null);
        JavaAssertions.Equal(Token.REAL, tokens[5].Kind, null);
        JavaAssertions.Equal(Token.INTEGER, tokens[6].Kind, null);
        JavaAssertions.Equal(Token.INTEGER, tokens[7].Kind, null);
        JavaAssertions.Equal(Token.REAL, tokens[8].Kind, null);
        JavaAssertions.Equal(Token.REAL, tokens[9].Kind, null);
        JavaAssertions.Equal("1e-3", tokens[2].Text, null);
        JavaAssertions.Equal("0e-3", tokens[3].Text, null);
        JavaAssertions.Equal("0e-3", tokens[4].Text, null);
        JavaAssertions.Equal("-1E-03", tokens[5].Text, null);
        JavaAssertions.Equal(-0.001F, tokens[5].FloatValue, null);
        JavaAssertions.Equal("0", tokens[6].Text, null);
        JavaAssertions.Equal("0", tokens[7].Text, null);
        JavaAssertions.Equal("1.23", tokens[8].Text, null);
        JavaAssertions.Equal("-1.23", tokens[9].Text, null);
        JavaAssertions.Equal(Token.END_ARRAY, tokens[10].Kind, null);
        JavaAssertions.Equal(Token.NAME, tokens[11].Kind, null);
        JavaAssertions.Equal(Token.NAME, tokens[12].Kind, null);
    }

    internal virtual void TestEmptyName() {
        string s = "dup 127 / put";
        var t1l = new Type1Lexer(JavaCompat.StringGetBytes(s, JavaStandardCharsets.USASCII));
        var ex = JavaAssertions.Throws<DamagedFontException>(
            () => {
                Token nextToken;
                do {
                    nextToken = t1l.NextToken();
                } while (nextToken != null);
            },
            null
        );
        JavaAssertions.Equal("Could not read token at position 9", ex.Message, null);
    }

    internal virtual void TestProcAndNameAndDictAndString() {
        string s = "/ND {noaccess def} executeonly def \n 8#173 +2#110 \n%comment \n<< (string \\n \\r \\t \\b \\f \\\\ \\( \\) \\123) >>";
        var t1l = new Type1Lexer(JavaCompat.StringGetBytes(s, JavaStandardCharsets.USASCII));
        var tokens = ReadTokens(t1l);
        JavaAssertions.Equal(Token.LITERAL, tokens[0].Kind, null);
        JavaAssertions.Equal("ND", tokens[0].Text, null);
        JavaAssertions.Equal(Token.START_PROC, tokens[1].Kind, null);
        JavaAssertions.Equal(Token.NAME, tokens[2].Kind, null);
        JavaAssertions.Equal("noaccess", tokens[2].Text, null);
        JavaAssertions.Equal(Token.NAME, tokens[3].Kind, null);
        JavaAssertions.Equal("def", tokens[3].Text, null);
        JavaAssertions.Equal(Token.END_PROC, tokens[4].Kind, null);
        JavaAssertions.Equal(Token.NAME, tokens[5].Kind, null);
        JavaAssertions.Equal("executeonly", tokens[5].Text, null);
        JavaAssertions.Equal(Token.NAME, tokens[6].Kind, null);
        JavaAssertions.Equal("def", tokens[6].Text, null);
        JavaAssertions.Equal(Token.INTEGER, tokens[7].Kind, null);
        JavaAssertions.Equal("123", tokens[7].Text, null);
        JavaAssertions.Equal(Token.INTEGER, tokens[8].Kind, null);
        JavaAssertions.Equal("6", tokens[8].Text, null);
        JavaAssertions.Equal(Token.START_DICT, tokens[9].Kind, null);
        JavaAssertions.Equal(Token.STRING, tokens[10].Kind, null);
        JavaAssertions.Equal("string \n \n \t \b \f \\ ( ) S", tokens[10].Text, null);
        JavaAssertions.Equal(Token.END_DICT, tokens[11].Kind, null);
    }

    internal virtual void TestData() {
        string s = "3 RD 123 ND";
        var t1l = new Type1Lexer(JavaCompat.StringGetBytes(s, JavaStandardCharsets.USASCII));
        var tokens = ReadTokens(t1l);
        JavaAssertions.Equal(Token.INTEGER, tokens[0].Kind, null);
        JavaAssertions.Equal(3, tokens[0].IntValue, null);
        JavaAssertions.Equal(Token.CHARSTRING, tokens[1].Kind, null);
        JavaAssertions.Equal(
            new byte[] { unchecked((byte)'1'), unchecked((byte)'2'), unchecked((byte)'3') },
            tokens[1].Data,
            null
        );
        JavaAssertions.Equal(Token.NAME, tokens[2].Kind, null);
        JavaAssertions.Equal("ND", tokens[2].Text, null);
    }

    internal virtual void TestPDFBOX6043() {
        string s = "999 RD";
        var t1l = new Type1Lexer(JavaCompat.StringGetBytes(s, JavaStandardCharsets.USASCII));
        var ex = JavaAssertions.Throws<IOException>(() => ReadTokens(t1l), null);
        JavaAssertions.Equal("String length 999 is larger than input", ex.Message, null);
    }

    IList<Token> ReadTokens(Type1Lexer t1l) {
        Token nextToken;
        IList<Token> tokens = new List<Token>();
        do {
            nextToken = t1l.NextToken();
            if (nextToken != null) {
                tokens.Add(nextToken);
            }
        } while (nextToken != null);
        return tokens;
    }

    [Xunit.Fact]
    public void __Upstream_1064858492_965061c2da76f0f8() {
        try {
            TestData();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_4071921668_69fa00110a4d1362() {
        try {
            TestPDFBOX6043();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1397024006_e3994efdfc554dfa() {
        try {
            TestEmptyName();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1850549781_d8ef9578ec176ff6() {
        try {
            TestProcAndNameAndDictAndString();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_4100625114_fa8ae8afc64fd293() {
        try {
            TestRealNumbers();
        } finally { }
    }
}
