// Mechanically translated from: org/apache/pdfbox/pdmodel/common/function/type4/StackOperators.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;

namespace DripSharp.PdfCarton.PdModel.Common.Function.Type4;

class StackOperators {
    StackOperators() { }

    internal class Copy : IOperator {
        public virtual void Execute(ExecutionContext context) {
            var stack = context.Stack;
            var n = stack.Pop().ToInt32();
            if (n > 0) {
                stack.Copy(n);
            }
        }
    }

    internal class Dup : IOperator {
        public virtual void Execute(ExecutionContext context) {
            var stack = context.Stack;
            stack.Push(stack.Peek());
        }
    }

    internal class Exch : IOperator {
        public virtual void Execute(ExecutionContext context) {
            var stack = context.Stack;
            var any2 = stack.Pop();
            var any1 = stack.Pop();
            stack.Push(any2);
            stack.Push(any1);
        }
    }

    internal class Index : IOperator {
        public virtual void Execute(ExecutionContext context) {
            var stack = context.Stack;
            var n = stack.Pop().ToInt32();
            if (n < 0) {
                throw new ArgumentException($"rangecheck: {n}");
            }
            stack.Push(stack.FromTop(n));
        }
    }

    internal class Pop : IOperator {
        public virtual void Execute(ExecutionContext context) {
            var stack = context.Stack;
            stack.Pop();
        }
    }

    internal class Roll : IOperator {
        public virtual void Execute(ExecutionContext context) {
            var stack = context.Stack;
            var j = stack.Pop().ToInt32();
            var n = stack.Pop().ToInt32();
            if (j == 0) {
                return;
            }
            if (n < 0) {
                throw new ArgumentException($"rangecheck: {n}");
            }
            stack.Roll(n, j);
        }
    }
}
