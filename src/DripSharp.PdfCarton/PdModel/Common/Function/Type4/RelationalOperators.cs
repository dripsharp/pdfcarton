// Mechanically translated from: org/apache/pdfbox/pdmodel/common/function/type4/RelationalOperators.java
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

        protected internal virtual bool IsEqual(object op1, object op2) {
            bool result;
            if (op1 is IConvertible && op2 is IConvertible) {
                var num1 = (IConvertible)op1;
                var num2 = (IConvertible)op2;
                result = JavaCompat.CompareFloat(
                        Convert.ToSingle(num1, CultureInfo.InvariantCulture),
                        Convert.ToSingle(num2, CultureInfo.InvariantCulture)
                    ) == 0;
            } else {
                result = JavaCompat.Equals(op1, op2);
            }
            return result;
        }
    }

    internal abstract class AbstractNumberComparisonOperator : IOperator {
        public virtual void Execute(ExecutionContext context) {
            var stack = context.Stack;
            var op2 = stack.Pop();
            var op1 = stack.Pop();
            var num1 = (IConvertible)op1;
            var num2 = (IConvertible)op2;
            var result = Compare(num1, num2);
            stack.Push(result);
        }

        protected internal abstract bool Compare(IConvertible num1, IConvertible num2);

        internal AbstractNumberComparisonOperator() { }
    }

    internal class Ge : AbstractNumberComparisonOperator {
        protected internal override bool Compare(IConvertible num1, IConvertible num2) {
            return Convert.ToSingle(num1, CultureInfo.InvariantCulture)
                >= Convert.ToSingle(num2, CultureInfo.InvariantCulture);
        }
    }

    internal class Gt : AbstractNumberComparisonOperator {
        protected internal override bool Compare(IConvertible num1, IConvertible num2) {
            return Convert.ToSingle(num1, CultureInfo.InvariantCulture)
                > Convert.ToSingle(num2, CultureInfo.InvariantCulture);
        }
    }

    internal class Le : AbstractNumberComparisonOperator {
        protected internal override bool Compare(IConvertible num1, IConvertible num2) {
            return Convert.ToSingle(num1, CultureInfo.InvariantCulture)
                <= Convert.ToSingle(num2, CultureInfo.InvariantCulture);
        }
    }

    internal class Lt : AbstractNumberComparisonOperator {
        protected internal override bool Compare(IConvertible num1, IConvertible num2) {
            return Convert.ToSingle(num1, CultureInfo.InvariantCulture)
                < Convert.ToSingle(num2, CultureInfo.InvariantCulture);
        }
    }

    internal class Ne : Eq {
        protected internal override bool IsEqual(object op1, object op2) {
            var result = base.IsEqual(op1, op2);
            return !result;
        }
    }
}
