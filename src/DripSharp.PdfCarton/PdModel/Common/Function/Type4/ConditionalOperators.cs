// Mechanically translated from: org/apache/pdfbox/pdmodel/common/function/type4/ConditionalOperators.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
namespace DripSharp.PdfCarton.PdModel.Common.Function.Type4;

class ConditionalOperators {
    ConditionalOperators() { }

    internal class If : IOperator {
        public virtual void Execute(ExecutionContext context) {
            var stack = context.Stack;
            var proc = (InstructionSequence)stack.Pop();
            var condition = ((bool?)stack.Pop()).Value;
            if (condition) {
                proc.Execute(context);
            }
        }
    }

    internal class IfElse : IOperator {
        public virtual void Execute(ExecutionContext context) {
            var stack = context.Stack;
            var proc2 = (InstructionSequence)stack.Pop();
            var proc1 = (InstructionSequence)stack.Pop();
            var condition = ((bool?)stack.Pop()).Value;
            if (condition) {
                proc1.Execute(context);
            } else {
                proc2.Execute(context);
            }
        }
    }
}
