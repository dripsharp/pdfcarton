// Mechanically translated from: org/apache/fontbox/type1/Token.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Fonts.Type1;

class Token {
    internal static readonly TokenKind STRING = TokenKind.String;

    internal static readonly TokenKind NAME = TokenKind.Name;

    internal static readonly TokenKind LITERAL = TokenKind.Literal;

    internal static readonly TokenKind REAL = TokenKind.Real;

    internal static readonly TokenKind INTEGER = TokenKind.Integer;

    internal static readonly TokenKind START_ARRAY = TokenKind.StartArray;

    internal static readonly TokenKind END_ARRAY = TokenKind.EndArray;

    internal static readonly TokenKind START_PROC = TokenKind.StartProc;

    internal static readonly TokenKind END_PROC = TokenKind.EndProc;

    internal static readonly TokenKind CHARSTRING = TokenKind.Charstring;

    internal static readonly TokenKind START_DICT = TokenKind.StartDict;

    internal static readonly TokenKind END_DICT = TokenKind.EndDict;

    string text = null;

    byte[] data = null;

    readonly TokenKind kind = null;

    internal Token(string text, TokenKind type) {
        this.text = text;
        this.kind = type;
    }

    internal Token(char character, TokenKind type) {
        this.text = JavaCompat.CodePointToString(character);
        this.kind = type;
    }

    internal Token(byte[] data, TokenKind type) {
        this.data = data;
        this.kind = type;
    }

    public virtual string Text => this.text;

    public virtual TokenKind Kind => this.kind;

    public virtual int IntValue => JavaCompat.NumberIntValue(JavaCompat.ParseFloat(this.text));

    public virtual float FloatValue => JavaCompat.ParseFloat(this.text);

    public virtual bool BooleanValue => this.text == "true";

    public virtual byte[] Data => this.data;

    public override string ToString() {
        if (this.kind == CHARSTRING) {
            return $"Token[kind=CHARSTRING, data={this.data.Length} bytes]";
        } else {
            return $"Token[kind={this.kind}, text={this.text}]";
        }
    }
}

sealed class TokenKind {
    [JavaEnumName("NONE")]
    [JavaEnumOrdinal(0)]
    public static readonly TokenKind None = new TokenKind();

    [JavaEnumName("STRING")]
    [JavaEnumOrdinal(1)]
    public static readonly TokenKind String = new TokenKind();

    [JavaEnumName("NAME")]
    [JavaEnumOrdinal(2)]
    public static readonly TokenKind Name = new TokenKind();

    [JavaEnumName("LITERAL")]
    [JavaEnumOrdinal(3)]
    public static readonly TokenKind Literal = new TokenKind();

    [JavaEnumName("REAL")]
    [JavaEnumOrdinal(4)]
    public static readonly TokenKind Real = new TokenKind();

    [JavaEnumName("INTEGER")]
    [JavaEnumOrdinal(5)]
    public static readonly TokenKind Integer = new TokenKind();

    [JavaEnumName("START_ARRAY")]
    [JavaEnumOrdinal(6)]
    public static readonly TokenKind StartArray = new TokenKind();

    [JavaEnumName("END_ARRAY")]
    [JavaEnumOrdinal(7)]
    public static readonly TokenKind EndArray = new TokenKind();

    [JavaEnumName("START_PROC")]
    [JavaEnumOrdinal(8)]
    public static readonly TokenKind StartProc = new TokenKind();

    [JavaEnumName("END_PROC")]
    [JavaEnumOrdinal(9)]
    public static readonly TokenKind EndProc = new TokenKind();

    [JavaEnumName("START_DICT")]
    [JavaEnumOrdinal(10)]
    public static readonly TokenKind StartDict = new TokenKind();

    [JavaEnumName("END_DICT")]
    [JavaEnumOrdinal(11)]
    public static readonly TokenKind EndDict = new TokenKind();

    [JavaEnumName("CHARSTRING")]
    [JavaEnumOrdinal(12)]
    public static readonly TokenKind Charstring = new TokenKind();

    TokenKind() { }

    public static TokenKind[] Values() => JavaCompat.EnumValues<TokenKind>();

    public static TokenKind ValueOf(string name) => JavaCompat.EnumValueOf<TokenKind>(name);

    public override string ToString() => JavaCompat.EnumName(this);
}
