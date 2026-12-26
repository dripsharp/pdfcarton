// Mechanically translated from: org/apache/pdfbox/pdmodel/common/function/type4/ArithmeticOperators.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Common.Function.Type4;

class ArithmeticOperators {
    ArithmeticOperators() { }

    internal class Abs : IOperator {
        public virtual void Execute(ExecutionContext context) {
            var num = context.PopNumber();
            if (num.IsInteger) {
                context.Stack.Push(Math.Abs(num.ToInt32()));
            } else {
                context.Stack.Push(Math.Abs(num.ToSingle()));
            }
        }
    }

    internal class Add : IOperator {
        public virtual void Execute(ExecutionContext context) {
            var num2 = context.PopNumber();
            var num1 = context.PopNumber();
            if (num1.IsInteger && num2.IsInteger) {
                var sum = (long)num1.Integer + (long)num2.Integer;
                if (sum < int.MinValue || sum > int.MaxValue) {
                    context.Stack.Push((float)sum);
                } else {
                    context.Stack.Push((int)sum);
                }
            } else {
                var sum = num1.ToSingle() + num2.ToSingle();
                context.Stack.Push(sum);
            }
        }
    }

    internal class Atan : IOperator {
        public virtual void Execute(ExecutionContext context) {
            var den = context.PopReal();
            var num = context.PopReal();
            var atan = (float)Math.Atan2(num, den);
            atan = (float)JavaCompat.ToDegrees(atan) % 360;
            if (atan < 0) {
                atan = atan + 360;
            }
            context.Stack.Push(atan);
        }
    }

    internal class Ceiling : IOperator {
        public virtual void Execute(ExecutionContext context) {
            var num = context.PopNumber();
            if (num.IsInteger) {
                context.Stack.Push(num);
            } else {
                context.Stack.Push((float)Math.Ceiling(num.ToDouble()));
            }
        }
    }

    internal class Cos : IOperator {
        public virtual void Execute(ExecutionContext context) {
            var angle = context.PopReal();
            var cos = (float)Math.Cos(JavaCompat.ToRadians(angle));
            context.Stack.Push(cos);
        }
    }

    internal class Cvi : IOperator {
        public virtual void Execute(ExecutionContext context) {
            var num = context.PopNumber();
            context.Stack.Push(num.ToInt32());
        }
    }

    internal class Cvr : IOperator {
        public virtual void Execute(ExecutionContext context) {
            var num = context.PopNumber();
            context.Stack.Push(num.ToSingle());
        }
    }

    internal class Div : IOperator {
        public virtual void Execute(ExecutionContext context) {
            var num2 = context.PopNumber();
            var num1 = context.PopNumber();
            context.Stack.Push(num1.ToSingle() / num2.ToSingle());
        }
    }

    internal class Exp : IOperator {
        public virtual void Execute(ExecutionContext context) {
            var exp = context.PopNumber();
            var @base = context.PopNumber();
            var value = Math.Pow(@base.ToDouble(), exp.ToDouble());
            context.Stack.Push((float)value);
        }
    }

    internal class Floor : IOperator {
        public virtual void Execute(ExecutionContext context) {
            var num = context.PopNumber();
            if (num.IsInteger) {
                context.Stack.Push(num);
            } else {
                context.Stack.Push((float)Math.Floor(num.ToDouble()));
            }
        }
    }

    internal class IDiv : IOperator {
        public virtual void Execute(ExecutionContext context) {
            var num2 = context.PopInt();
            var num1 = context.PopInt();
            context.Stack.Push(JavaCompat.IntegralDivide(num1, num2));
        }
    }

    internal class Ln : IOperator {
        public virtual void Execute(ExecutionContext context) {
            var num = context.PopNumber();
            context.Stack.Push((float)Math.Log(num.ToDouble()));
        }
    }

    internal class Log : IOperator {
        public virtual void Execute(ExecutionContext context) {
            var num = context.PopNumber();
            context.Stack.Push((float)Math.Log10(num.ToDouble()));
        }
    }

    internal class Mod : IOperator {
        public virtual void Execute(ExecutionContext context) {
            var int2 = context.PopInt();
            var int1 = context.PopInt();
            context.Stack.Push(JavaCompat.IntegralRemainder(int1, int2));
        }
    }

    internal class Mul : IOperator {
        public virtual void Execute(ExecutionContext context) {
            var num2 = context.PopNumber();
            var num1 = context.PopNumber();
            if (num1.IsInteger && num2.IsInteger) {
                var result = (long)num1.Integer * (long)num2.Integer;
                if (result >= int.MinValue && result <= int.MaxValue) {
                    context.Stack.Push((int)result);
                } else {
                    context.Stack.Push((float)result);
                }
            } else {
                var result = num1.ToDouble() * num2.ToDouble();
                context.Stack.Push((float)result);
            }
        }
    }

    internal class Neg : IOperator {
        public virtual void Execute(ExecutionContext context) {
            var num = context.PopNumber();
            if (num.IsInteger) {
                var v = num.ToInt32();
                if (v == int.MinValue) {
                    context.Stack.Push(-num.ToSingle());
                } else {
                    context.Stack.Push(-num.ToInt32());
                }
            } else {
                context.Stack.Push(-num.ToSingle());
            }
        }
    }

    internal class Round : IOperator {
        public virtual void Execute(ExecutionContext context) {
            var num = context.PopNumber();
            if (num.IsInteger) {
                context.Stack.Push(num.ToInt32());
            } else {
                context.Stack.Push((float)JavaCompat.MathRound(num.ToDouble()));
            }
        }
    }

    internal class Sin : IOperator {
        public virtual void Execute(ExecutionContext context) {
            var angle = context.PopReal();
            var sin = (float)Math.Sin(JavaCompat.ToRadians(angle));
            context.Stack.Push(sin);
        }
    }

    internal class Sqrt : IOperator {
        public virtual void Execute(ExecutionContext context) {
            var num = context.PopReal();
            if (num < 0) {
                throw new ArgumentException("argument must be nonnegative");
            }
            context.Stack.Push((float)Math.Sqrt(num));
        }
    }

    internal class Sub : IOperator {
        public virtual void Execute(ExecutionContext context) {
            var stack = context.Stack;
            var num2 = context.PopNumber();
            var num1 = context.PopNumber();
            if (num1.IsInteger && num2.IsInteger) {
                var result = (long)num1.Integer - (long)num2.Integer;
                if (result < int.MinValue || result > int.MaxValue) {
                    stack.Push((float)result);
                } else {
                    stack.Push((int)result);
                }
            } else {
                var result = num1.ToSingle() - num2.ToSingle();
                stack.Push(result);
            }
        }
    }

    internal class Truncate : IOperator {
        public virtual void Execute(ExecutionContext context) {
            var num = context.PopNumber();
            if (num.IsInteger) {
                context.Stack.Push(num.ToInt32());
            } else {
                context.Stack.Push((float)num.ToInt32());
            }
        }
    }
}
