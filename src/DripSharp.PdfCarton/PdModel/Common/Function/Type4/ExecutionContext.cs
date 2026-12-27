// Mechanically translated from: org/apache/pdfbox/pdmodel/common/function/type4/ExecutionContext.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;

namespace DripSharp.PdfCarton.PdModel.Common.Function.Type4;

public class ExecutionContext {
    readonly Operators operators = null;

    readonly ValueStack stack = new ValueStack();

    public ExecutionContext(Operators operatorSet) {
        this.operators = operatorSet;
    }

    internal ValueStack Stack => this.stack;

    public virtual Operators Operators => this.operators;

    internal StackValue PopNumber() {
        var value = this.stack.Pop();
        return value.IsProcedure ? throw new InvalidCastException("Expected a number.") : value;
    }

    public virtual int PopInt() {
        return this.stack.Pop().Integer;
    }

    public virtual float PopReal() {
        return this.stack.Pop().ToSingle();
    }
}
