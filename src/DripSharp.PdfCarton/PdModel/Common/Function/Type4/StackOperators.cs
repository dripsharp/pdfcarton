// Mechanically translated from: org/apache/pdfbox/pdmodel/common/function/type4/StackOperators.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Common.Function.Type4;

class StackOperators {
    StackOperators() { }

    internal class Copy : IOperator {
        public virtual void Execute(ExecutionContext context) {
            var stack = context.Stack;
            var n = JavaCompat.NumberIntValue((IConvertible)stack.Pop());
            if (n > 0) {
                var size = stack.Count;
                IList<object> copy = new List<object>(stack.SubList(size - n, size));
                stack.AddAll(copy);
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
            var n = JavaCompat.NumberIntValue((IConvertible)stack.Pop());
            if (n < 0) {
                throw new ArgumentException($"rangecheck: {n}");
            }
            var size = stack.Count;
            stack.Push(stack.Get(size - n - 1));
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
            var j = JavaCompat.NumberIntValue((IConvertible)stack.Pop());
            var n = JavaCompat.NumberIntValue((IConvertible)stack.Pop());
            if (j == 0) {
                return;
            }
            if (n < 0) {
                throw new ArgumentException($"rangecheck: {n}");
            }
            var rolled = new List<object>();
            var moved = new List<object>();
            if (j < 0) {
                var n1 = n + j;
                for (int i = 0; i < n1; i++) {
                    JavaCompat.ListAddFirst(moved, stack.Pop());
                }
                for (int i = j; i < 0; i++) {
                    JavaCompat.ListAddFirst(rolled, stack.Pop());
                }
                stack.AddAll(moved);
                stack.AddAll(rolled);
            } else {
                var n1 = n - j;
                for (int i = j; i > 0; i--) {
                    JavaCompat.ListAddFirst(rolled, stack.Pop());
                }
                for (int i = 0; i < n1; i++) {
                    JavaCompat.ListAddFirst(moved, stack.Pop());
                }
                stack.AddAll(rolled);
                stack.AddAll(moved);
            }
        }
    }
}
