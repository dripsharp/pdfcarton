// Mechanically translated from: org/apache/pdfbox/pdmodel/common/function/type4/BitwiseOperators.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;

namespace DripSharp.PdfCarton.PdModel.Common.Function.Type4;

class BitwiseOperators {
    BitwiseOperators() { }

    internal abstract class AbstractLogicalOperator : IOperator {
        public virtual void Execute(ExecutionContext context) {
            var stack = context.Stack;
            var op2 = stack.Pop();
            var op1 = stack.Pop();
            if (op1 is bool && op2 is bool) {
                var bool1 = ((bool?)op1).Value;
                var bool2 = ((bool?)op2).Value;
                var result = ApplyForBoolean(bool1, bool2);
                stack.Push(result);
            } else {
                if (op1 is int && op2 is int) {
                    var int1 = ((int?)op1).Value;
                    var int2 = ((int?)op2).Value;
                    var result = ApplyforInteger(int1, int2);
                    stack.Push(result);
                } else {
                    throw new InvalidCastException("Operands must be bool/bool or int/int");
                }
            }
        }

        protected internal abstract bool ApplyForBoolean(bool bool1, bool bool2);

        protected internal abstract int ApplyforInteger(int int1, int int2);

        internal AbstractLogicalOperator() { }
    }

    internal class And : AbstractLogicalOperator {
        protected internal override bool ApplyForBoolean(bool bool1, bool bool2) {
            return bool1 && bool2;
        }

        protected internal override int ApplyforInteger(int int1, int int2) {
            return int1 & int2;
        }
    }

    internal class Bitshift : IOperator {
        public virtual void Execute(ExecutionContext context) {
            var stack = context.Stack;
            var shift = ((int?)stack.Pop()).Value;
            var int1 = ((int?)stack.Pop()).Value;
            if (shift < 0) {
                var result = int1 >> Math.Abs(shift);
                stack.Push(result);
            } else {
                var result = int1 << shift;
                stack.Push(result);
            }
        }
    }

    internal class False : IOperator {
        public virtual void Execute(ExecutionContext context) {
            var stack = context.Stack;
            stack.Push(false);
        }
    }

    internal class Not : IOperator {
        public virtual void Execute(ExecutionContext context) {
            var stack = context.Stack;
            var op1 = stack.Pop();
            if (op1 is bool) {
                var bool1 = ((bool?)op1).Value;
                var result = !bool1;
                stack.Push(result);
            } else {
                if (op1 is int) {
                    var int1 = ((int?)op1).Value;
                    var result = -int1;
                    stack.Push(result);
                } else {
                    throw new InvalidCastException("Operand must be bool or int");
                }
            }
        }
    }

    internal class Or : AbstractLogicalOperator {
        protected internal override bool ApplyForBoolean(bool bool1, bool bool2) {
            return bool1 || bool2;
        }

        protected internal override int ApplyforInteger(int int1, int int2) {
            return int1 | int2;
        }
    }

    internal class True : IOperator {
        public virtual void Execute(ExecutionContext context) {
            var stack = context.Stack;
            stack.Push(true);
        }
    }

    internal class Xor : AbstractLogicalOperator {
        protected internal override bool ApplyForBoolean(bool bool1, bool bool2) {
            return bool1 ^ bool2;
        }

        protected internal override int ApplyforInteger(int int1, int int2) {
            return int1 ^ int2;
        }
    }
}
