// Mechanically translated from: org/apache/pdfbox/pdmodel/common/function/type4/Parser.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Text;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Common.Function.Type4;

public sealed class Parser {
    internal sealed class State {
        [JavaEnumName("NEWLINE")]
        [JavaEnumOrdinal(0)]
        public static readonly State Newline = new State();

        [JavaEnumName("WHITESPACE")]
        [JavaEnumOrdinal(1)]
        public static readonly State Whitespace = new State();

        [JavaEnumName("COMMENT")]
        [JavaEnumOrdinal(2)]
        public static readonly State Comment = new State();

        [JavaEnumName("TOKEN")]
        [JavaEnumOrdinal(3)]
        public static readonly State Token = new State();

        State() { }

        public static State[] Values() => JavaCompat.EnumValues<State>();

        public static State ValueOf(string name) => JavaCompat.EnumValueOf<State>(name);

        public override string ToString() => JavaCompat.EnumName(this);
    }

    Parser() { }

    public static void Parse(string input, ISyntaxHandler handler) {
        var tokenizer = new Tokenizer(input, handler);
        tokenizer.Tokenize();
    }

    public interface ISyntaxHandler {
        public void NewLine(string text);

        public void Whitespace(string text);

        public void Token(string text);

        public void Comment(string text);
    }

    public abstract class AbstractSyntaxHandler : ISyntaxHandler {
        public virtual void Comment(string text) { }

        public virtual void NewLine(string text) { }

        public virtual void Whitespace(string text) { }

        public abstract void Token(string text);

        public AbstractSyntaxHandler() { }
    }

    internal sealed class Tokenizer {
        internal const char NUL = '\u0000';

        internal const char EOT = '\u0004';

        internal const char TAB = '\t';

        internal const char FF = '\f';

        internal const char CR = '\r';

        internal const char LF = '\n';

        internal const char SPACE = ' ';

        internal readonly string input = null;

        internal int index = default;

        internal readonly ISyntaxHandler handler = null;

        internal State state = State.Whitespace;

        internal readonly StringBuilder buffer = new StringBuilder();

        internal Tokenizer(string text, ISyntaxHandler syntaxHandler) {
            this.input = text;
            this.handler = syntaxHandler;
        }

        internal bool HasMore => this.index < this.input.Length;

        internal char CurrentChar() {
            return this.input[this.index];
        }

        internal char NextChar() {
            this.index++;
            if (!HasMore) {
                return EOT;
            } else {
                return CurrentChar();
            }
        }

        internal char Peek() {
            if (this.index < this.input.Length - 1) {
                return this.input[this.index + 1];
            } else {
                return EOT;
            }
        }

        internal State NextState() {
            var ch = CurrentChar();
            switch (ch) {
                case CR:
                case LF:
                case FF:
                    this.state = State.Newline;
                    break;
                case NUL:
                case TAB:
                case SPACE:
                    this.state = State.Whitespace;
                    break;
                case '%':
                    this.state = State.Comment;
                    break;
                default:
                    this.state = State.Token;
                    break;
            }
            return this.state;
        }

        internal void Tokenize() {
            while (HasMore) {
                this.buffer.Length = 0;
                NextState();
                switch (JavaCompat.EnumOrdinal(this.state)) {
                    case 0:
                        ScanNewLine();
                        break;
                    case 1:
                        ScanWhitespace();
                        break;
                    case 2:
                        ScanComment();
                        break;
                    default:
                        ScanToken();
                        break;
                }
            }
        }

        internal void ScanNewLine() {
            JavaCompat.Assert(() => this.state == State.Newline);
            var ch = CurrentChar();
            this.buffer.Append(ch);
            if ((int)ch == (int)CR && (int)Peek() == (int)LF) {
                this.buffer.Append(NextChar());
            }
            this.handler.NewLine(this.buffer.ToString());
            NextChar();
        }

        internal void ScanWhitespace() {
            JavaCompat.Assert(() => this.state == State.Whitespace);
            this.buffer.Append(CurrentChar());
            while (HasMore) {
                var ch = NextChar();
                switch (ch) {
                    case NUL:
                    case TAB:
                    case SPACE:
                        this.buffer.Append(ch);
                        break;
                    default:
                        goto done;
                }
            }
            done:
            ;
            this.handler.Whitespace(this.buffer.ToString());
        }

        internal void ScanComment() {
            JavaCompat.Assert(() => this.state == State.Comment);
            this.buffer.Append(CurrentChar());
            while (HasMore) {
                var ch = NextChar();
                switch (ch) {
                    case CR:
                    case LF:
                    case FF:
                        goto done;
                    default:
                        this.buffer.Append(ch);
                        break;
                }
            }
            done:
            ;
            this.handler.Comment(this.buffer.ToString());
        }

        internal void ScanToken() {
            JavaCompat.Assert(() => this.state == State.Token);
            var ch = CurrentChar();
            this.buffer.Append(ch);
            switch (ch) {
                case '{':
                case '}':
                    this.handler.Token(this.buffer.ToString());
                    NextChar();
                    return;
                default:
                    break;
            }
            while (HasMore) {
                ch = NextChar();
                switch (ch) {
                    case NUL:
                    case TAB:
                    case SPACE:
                    case CR:
                    case LF:
                    case FF:
                    case EOT:
                    case '{':
                    case '}':
                        goto done;
                    default:
                        this.buffer.Append(ch);
                        break;
                }
            }
            done:
            ;
            this.handler.Token(this.buffer.ToString());
        }
    }
}
