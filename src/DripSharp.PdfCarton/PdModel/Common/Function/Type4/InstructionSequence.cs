// Mechanically translated from: org/apache/pdfbox/pdmodel/common/function/type4/InstructionSequence.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace DripSharp.PdfCarton.PdModel.Common.Function.Type4;

public class InstructionSequence {
    readonly IList<object> instructions = new List<object>();

    public virtual void AddName(string name) {
        this.instructions.Add(name);
    }

    public virtual void AddInteger(int value) {
        this.instructions.Add(value);
    }

    public virtual void AddReal(float value) {
        this.instructions.Add(value);
    }

    public virtual void AddBoolean(bool value) {
        this.instructions.Add(value);
    }

    public virtual void AddProc(InstructionSequence child) {
        this.instructions.Add(child);
    }

    public virtual void Execute(ExecutionContext context) {
        RuntimeHelpers.EnsureSufficientExecutionStack();
        PageBudget.Check();
        var stack = context.Stack;
        foreach (var o in this.instructions) {
            if (o is string) {
                var name = (string)o;
                var cmd = context.Operators.GetOperator(name);
                if (cmd != null) {
                    cmd.Execute(context);
                } else {
                    throw new NotSupportedException($"Unknown operator or name: {name}");
                }
            } else {
                stack.Push(o);
            }
        }
        while (!stack.IsEmpty && stack.Peek() is InstructionSequence) {
            var nested = (InstructionSequence)stack.Pop();
            nested.Execute(context);
        }
    }
}
