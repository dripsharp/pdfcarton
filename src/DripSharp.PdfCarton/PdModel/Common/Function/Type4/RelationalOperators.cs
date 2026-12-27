// Mechanically translated from: org/apache/pdfbox/pdmodel/common/function/type4/RelationalOperators.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Common.Function.Type4;

class RelationalOperators {
    RelationalOperators() { }

    internal class Eq : IOperator {
        public virtual void Execute(ExecutionContext context) {
            var stack = context.Stack;
            var op2 = stack.Pop();
            var op1 = stack.Pop();
            var result = IsEqual(op1, op2);
            stack.Push(result);
        }

        internal virtual bool IsEqual(StackValue op1, StackValue op2) {
            if (op1.IsProcedure || op2.IsProcedure) {
                return op1.IsProcedure && op2.IsProcedure && op1.Procedure == op2.Procedure;
            }
            return JavaCompat.CompareFloat(op1.ToSingle(), op2.ToSingle()) == 0;
        }
    }

    internal abstract class AbstractNumberComparisonOperator : IOperator {
        public virtual void Execute(ExecutionContext context) {
            var stack = context.Stack;
            var num2 = stack.Pop();
            var num1 = stack.Pop();
            var result = Compare(num1, num2);
            stack.Push(result);
        }

        internal abstract bool Compare(StackValue num1, StackValue num2);

        internal AbstractNumberComparisonOperator() { }
    }

    internal class Ge : AbstractNumberComparisonOperator {
        internal override bool Compare(StackValue num1, StackValue num2) {
            return num1.ToSingle() >= num2.ToSingle();
        }
    }

    internal class Gt : AbstractNumberComparisonOperator {
        internal override bool Compare(StackValue num1, StackValue num2) {
            return num1.ToSingle() > num2.ToSingle();
        }
    }

    internal class Le : AbstractNumberComparisonOperator {
        internal override bool Compare(StackValue num1, StackValue num2) {
            return num1.ToSingle() <= num2.ToSingle();
        }
    }

    internal class Lt : AbstractNumberComparisonOperator {
        internal override bool Compare(StackValue num1, StackValue num2) {
            return num1.ToSingle() < num2.ToSingle();
        }
    }

    internal class Ne : Eq {
        internal override bool IsEqual(StackValue op1, StackValue op2) {
            var result = base.IsEqual(op1, op2);
            return !result;
        }
    }
}
