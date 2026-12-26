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

    readonly TokenKind kind;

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

enum TokenKind {
    None,
    String,
    Name,
    Literal,
    Real,
    Integer,
    StartArray,
    EndArray,
    StartProc,
    EndProc,
    StartDict,
    EndDict,
    Charstring,
}
