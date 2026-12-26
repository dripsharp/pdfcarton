// Mechanically translated from: org/apache/pdfbox/pdmodel/common/function/type4/InstructionSequenceBuilder.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Text.RegularExpressions;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Common.Function.Type4;

public sealed class InstructionSequenceBuilder : Parser.AbstractSyntaxHandler {
    static readonly Regex INTEGER_PATTERN = JavaCompat.CompileRegex("[\\+\\-]?\\d+");

    static readonly Regex REAL_PATTERN = JavaCompat.CompileRegex("\\-?\\d*\\.\\d*([Ee]\\-?\\d+)?");

    readonly InstructionSequence mainSequence;

    readonly JavaStack<InstructionSequence> seqStack;

    InstructionSequenceBuilder() {
        this.mainSequence = new InstructionSequence();
        this.seqStack = new JavaStack<InstructionSequence>();

        this.seqStack.Push(this.mainSequence);
    }

    public InstructionSequence InstructionSequence => this.mainSequence;

    public static InstructionSequence Parse(string text) {
        var builder = new InstructionSequenceBuilder();
        Parser.Parse(text, builder);
        return builder.InstructionSequence;
    }

    InstructionSequence CurrentSequence => this.seqStack.Peek();

    public override void Token(string text) {
        var token = text;
        this.token(token);
    }

    void token(string token) {
        if ("{" == token) {
            var child = new InstructionSequence();
            CurrentSequence.AddProc(child);
            this.seqStack.Push(child);
        } else {
            if ("}" == token) {
                this.seqStack.Pop();
            } else {
                var m = JavaCompat.RegexMatcher(INTEGER_PATTERN, token);
                if (m.Matches()) {
                    CurrentSequence.AddInteger(ParseInt(token));
                    return;
                }
                m = JavaCompat.RegexMatcher(REAL_PATTERN, token);
                if (m.Matches()) {
                    CurrentSequence.AddReal(ParseReal(token));
                    return;
                }
                CurrentSequence.AddName(token);
            }
        }
    }

    public static int ParseInt(string token) {
        return JavaCompat.ParseInt(token, 10);
    }

    public static float ParseReal(string token) {
        return JavaCompat.ParseFloat(token);
    }
}
