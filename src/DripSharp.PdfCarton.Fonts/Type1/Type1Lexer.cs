// Mechanically translated from: org/apache/fontbox/type1/Type1Lexer.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.IO;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.Fonts.Type1;

class Type1Lexer {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(Type1Lexer));

    readonly JavaByteBuffer buffer = null;

    Token aheadToken = null;

    int openParens = 0;

    readonly TokenText text = new TokenText();

    /// <summary>
    /// Collects the characters of a token. Short ones, which are mostly numbers and a
    /// few operators, give the same string when they come back.
    /// </summary>
    sealed class TokenText {
        const int MaxShared = 8;

        readonly string[] recent = new string[256];

        char[] characters = new char[64];

        internal int Length { get; private set; }

        internal TokenText Clear() {
            Length = 0;
            return this;
        }

        internal void Append(char c) {
            if (Length == this.characters.Length) {
                Array.Resize(ref this.characters, Length * 2);
            }
            this.characters[Length++] = c;
        }

        public override string ToString() {
            if (Length > MaxShared) {
                return new string(this.characters, 0, Length);
            }
            uint hash = 0;
            for (int i = 0; i < Length; i++) {
                hash = hash * 31 + this.characters[i];
            }
            ref string shared = ref this.recent[(int)((hash ^ (hash >> 8)) & 255)];
            if (shared == null
                || !MemoryExtensions.SequenceEqual(
                    MemoryExtensions.AsSpan(shared),
                    new ReadOnlySpan<char>(this.characters, 0, Length)
                )
            ) {
                shared = new string(this.characters, 0, Length);
            }
            return shared;
        }
    }

    internal Type1Lexer(byte[] bytes) {
        this.buffer = JavaByteBuffer.wrap(bytes);
        this.aheadToken = ReadToken((Token)null);
    }

    public virtual Token NextToken() {
        var curToken = this.aheadToken;
        this.aheadToken = ReadToken(curToken);
        return curToken;
    }

    public virtual Token PeekToken() {
        return this.aheadToken;
    }

    public virtual bool PeekKind(TokenKind kind) {
        return this.aheadToken != null && this.aheadToken.Kind == kind;
    }

    char GetChar() {
        try {
            return (char)(sbyte)this.buffer.get();
        } catch (EndOfStreamException) {
            throw new IOException("Premature end of buffer reached");
        }
    }

    Token ReadToken(Token prevToken) {
        bool skip;
        do {
            skip = false;
            while (this.buffer.Remaining > 0) {
                var c = GetChar();
                if ((int)c == (int)'%') {
                    ReadComment();
                } else {
                    if ((int)c == (int)'(') {
                        return ReadString();
                    } else {
                        if ((int)c == (int)')') {
                            throw new IOException("unexpected closing parenthesis");
                        } else {
                            if ((int)c == (int)'[') {
                                return new Token(c, Token.START_ARRAY);
                            } else {
                                if ((int)c == (int)'{') {
                                    return new Token(c, Token.START_PROC);
                                } else {
                                    if ((int)c == (int)']') {
                                        return new Token(c, Token.END_ARRAY);
                                    } else {
                                        if ((int)c == (int)'}') {
                                            return new Token(c, Token.END_PROC);
                                        } else {
                                            if ((int)c == (int)'/') {
                                                var regular = ReadRegular();
                                                if (regular == null) {
                                                    throw new DamagedFontException(
                                                        $"Could not read token at position {this.buffer.position()}"
                                                    );
                                                }
                                                return new Token(regular, Token.LITERAL);
                                            } else {
                                                if ((int)c == (int)'<') {
                                                    var c2 = GetChar();
                                                    if ((int)c2 == (int)c) {
                                                        return new Token("<<", Token.START_DICT);
                                                    } else {
                                                        this.buffer.position(this.buffer.position() - 1);
                                                        return new Token(c, Token.NAME);
                                                    }
                                                } else {
                                                    if ((int)c == (int)'>') {
                                                        var c2 = GetChar();
                                                        if ((int)c2 == (int)c) {
                                                            return new Token(">>", Token.END_DICT);
                                                        } else {
                                                            this.buffer.position(
                                                                this.buffer.position() - 1
                                                            );
                                                            return new Token(c, Token.NAME);
                                                        }
                                                    } else {
                                                        if (JavaCompat.IsWhitespace(c)) {
                                                            skip = true;
                                                        } else {
                                                            if ((int)c == 0) {
                                                                LOG.LogWarning(
                                                                    "NULL byte in font, skipped"
                                                                );
                                                                skip = true;
                                                            } else {
                                                                this.buffer.position(
                                                                    this.buffer.position() - 1
                                                                );
                                                                var number = TryReadNumber();
                                                                if (number != null) {
                                                                    return number;
                                                                } else {
                                                                    var name = ReadRegular();
                                                                    if (name == null) {
                                                                        throw new DamagedFontException(
                                                                            $"Could not read token at position {this.buffer.position()}"
                                                                        );
                                                                    }
                                                                    if (name == "RD" || name == "-|") {
                                                                        if (prevToken != null
                                                                            && prevToken.Kind
                                                                                == Token.INTEGER
                                                                        ) {
                                                                            return ReadCharString(
                                                                                prevToken.IntValue
                                                                            );
                                                                        } else {
                                                                            throw new IOException(
                                                                                "expected INTEGER before -| or RD"
                                                                            );
                                                                        }
                                                                    } else {
                                                                        return new Token(
                                                                            name,
                                                                            Token.NAME
                                                                        );
                                                                    }
                                                                }
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        } while (skip);
        return null;
    }

    Token TryReadNumber() {
        this.buffer.mark();
        var sb = this.text.Clear();
        string radix = null;
        var c = GetChar();
        bool hasDigit = false;
        if ((int)c == (int)'+' || (int)c == (int)'-') {
            sb.Append(c);
            c = GetChar();
        }
        while (JavaCompat.IsDigit(c)) {
            sb.Append(c);
            c = GetChar();
            hasDigit = true;
        }
        if ((int)c == (int)'.') {
            sb.Append(c);
            c = GetChar();
        } else {
            if ((int)c == (int)'#') {
                radix = sb.ToString();
                sb.Clear();
                c = GetChar();
            } else {
                if (sb.Length == 0 || !hasDigit) {
                    this.buffer.reset();
                    return null;
                } else {
                    if ((int)c != (int)'e' && (int)c != (int)'E') {
                        this.buffer.position(this.buffer.position() - 1);
                        return new Token(sb.ToString(), Token.INTEGER);
                    }
                }
            }
        }
        if (JavaCompat.IsDigit(c)) {
            sb.Append(c);
            c = GetChar();
        } else {
            if ((int)c != (int)'e' && (int)c != (int)'E') {
                this.buffer.reset();
                return null;
            }
        }
        while (JavaCompat.IsDigit(c)) {
            sb.Append(c);
            c = GetChar();
        }
        if ((int)c == (int)'E' || (int)c == (int)'e') {
            sb.Append(c);
            c = GetChar();
            if ((int)c == (int)'-') {
                sb.Append(c);
                c = GetChar();
            }
            if (JavaCompat.IsDigit(c)) {
                sb.Append(c);
                c = GetChar();
            } else {
                this.buffer.reset();
                return null;
            }
            while (JavaCompat.IsDigit(c)) {
                sb.Append(c);
                c = GetChar();
            }
        }
        this.buffer.position(this.buffer.position() - 1);
        if (radix != null) {
            int val;
            try {
                val = JavaCompat.ParseInt(sb.ToString(), JavaCompat.ParseInt(radix, 10));
            } catch (JavaNumberFormatException ex) {
                throw new IOException($"Invalid number '{sb}'", ex);
            }
            return new Token(JavaCompat.StringValueOf(val), Token.INTEGER);
        }
        return new Token(sb.ToString(), Token.REAL);
    }

    string ReadRegular() {
        var sb = this.text.Clear();
        while (this.buffer.Remaining > 0) {
            this.buffer.mark();
            var c = GetChar();
            if (JavaCompat.IsWhitespace(c)
                || (int)c == (int)'('
                || (int)c == (int)')'
                || (int)c == (int)'<'
                || (int)c == (int)'>'
                || (int)c == (int)'['
                || (int)c == (int)']'
                || (int)c == (int)'{'
                || (int)c == (int)'}'
                || (int)c == (int)'/'
                || (int)c == (int)'%'
            ) {
                this.buffer.reset();
                break;
            } else {
                sb.Append(c);
            }
        }
        if (sb.Length == 0) {
            return null;
        }
        return sb.ToString();
    }

    string ReadComment() {
        var sb = this.text.Clear();
        while (this.buffer.Remaining > 0) {
            var c = GetChar();
            if ((int)c == (int)'\r' || (int)c == (int)'\n') {
                break;
            } else {
                sb.Append(c);
            }
        }
        return sb.ToString();
    }

    Token ReadString() {
        var sb = this.text.Clear();
        while (this.buffer.Remaining > 0) {
            var c = GetChar();
            switch (c) {
                case var __case_444_22_0 when __case_444_22_0 == '(':
                    this.openParens++;
                    sb.Append('(');
                    break;
                case var __case_448_22_0 when __case_448_22_0 == ')':
                    if (this.openParens == 0) {
                        return new Token(sb.ToString(), Token.STRING);
                    }
                    sb.Append(')');
                    this.openParens--;
                    break;
                case var __case_457_22_0 when __case_457_22_0 == '\\':
                    var c1 = GetChar();
                    switch (c1) {
                        case var __case_462_30_0 when __case_462_30_0 == 'n':
                        case var __case_463_30_0 when __case_463_30_0 == 'r':
                            sb.Append('\n');
                            break;
                        case var __case_464_30_0 when __case_464_30_0 == 't':
                            sb.Append('\t');
                            break;
                        case var __case_465_30_0 when __case_465_30_0 == 'b':
                            sb.Append('\b');
                            break;
                        case var __case_466_30_0 when __case_466_30_0 == 'f':
                            sb.Append('\f');
                            break;
                        case var __case_467_30_0 when __case_467_30_0 == '\\':
                            sb.Append('\\');
                            break;
                        case var __case_468_30_0 when __case_468_30_0 == '(':
                            sb.Append('(');
                            break;
                        case var __case_469_30_0 when __case_469_30_0 == ')':
                            sb.Append(')');
                            break;
                        default:
                            break;
                    }
                    if (JavaCompat.IsDigit(c1)) {
                        var num = JavaCompat.StringValueOf(new char[] { c1, GetChar(), GetChar() });
                        try {
                            var code = JavaCompat.ParseInt(num, 8);
                            sb.Append((char)code);
                        } catch (JavaNumberFormatException ex) {
                            throw new IOException(null, ex);
                        }
                    }
                    break;
                case var __case_488_22_0 when __case_488_22_0 == '\r':
                case var __case_489_22_0 when __case_489_22_0 == '\n':
                    sb.Append('\n');
                    break;
                default:
                    sb.Append(c);
                    break;
            }
        }
        return null;
    }

    Token ReadCharString(int length) {
        if (length > this.buffer.array().Length) {
            throw new IOException($"String length {length} is larger than input");
        }
        try {
            this.buffer.get();
            var data = new byte[length];
            this.buffer.get(data);
            return new Token(data, Token.CHARSTRING);
        } catch (EndOfStreamException) {
            throw new IOException("Premature end of buffer reached");
        }
    }
}
