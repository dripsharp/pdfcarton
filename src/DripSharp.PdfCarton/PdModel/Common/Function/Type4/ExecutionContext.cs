// Mechanically translated from: org/apache/pdfbox/pdmodel/common/function/type4/ExecutionContext.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Globalization;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Common.Function.Type4;

public class ExecutionContext {
    readonly Operators operators = null;

    readonly JavaStack<object> stack = new JavaStack<object>();

    public ExecutionContext(Operators operatorSet) {
        this.operators = operatorSet;
    }

    internal virtual JavaStack<object> Stack => this.stack;

    public virtual Operators Operators => this.operators;

    public virtual IConvertible PopNumber() {
        return (IConvertible)this.stack.Pop();
    }

    public virtual int PopInt() {
        return ((int?)this.stack.Pop()).Value;
    }

    public virtual float PopReal() {
        return Convert.ToSingle((IConvertible)this.stack.Pop(), CultureInfo.InvariantCulture);
    }
}
