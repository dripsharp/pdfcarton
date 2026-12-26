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
    // Either the name of an operator, or a value to push.
    readonly struct Instruction {
        internal readonly string Name;
        internal readonly IOperator Command;
        internal readonly StackValue Value;

        internal Instruction(StackValue value) {
            this.Name = null;
            this.Command = null;
            this.Value = value;
        }

        internal Instruction(string name, IOperator command) {
            this.Name = name;
            this.Command = command;
            this.Value = default;
        }
    }

    sealed class Resolved {
        internal Operators Operators;
        internal Instruction[] Instructions;
    }

    readonly List<Instruction> instructions = new List<Instruction>();

    // The instructions with their operators looked up, which is done once.
    volatile Resolved resolved;

    public virtual void AddName(string name) {
        Add(new Instruction(name, null));
    }

    public virtual void AddInteger(int value) {
        Add(new Instruction(value));
    }

    public virtual void AddReal(float value) {
        Add(new Instruction(value));
    }

    public virtual void AddBoolean(bool value) {
        Add(new Instruction(value));
    }

    public virtual void AddProc(InstructionSequence child) {
        Add(new Instruction(child));
    }

    void Add(Instruction instruction) {
        this.instructions.Add(instruction);
        this.resolved = null;
    }

    Instruction[] Resolve(Operators operators) {
        var known = this.resolved;
        if (known == null || known.Operators != operators) {
            var all = this.instructions.ToArray();
            for (int i = 0; i < all.Length; i++) {
                if (all[i].Name is { } name) {
                    all[i] = new Instruction(name, operators.GetOperator(name));
                }
            }
            known = new Resolved { Operators = operators, Instructions = all };
            this.resolved = known;
        }
        return known.Instructions;
    }

    public virtual void Execute(ExecutionContext context) {
        RuntimeHelpers.EnsureSufficientExecutionStack();
        PageBudget.Check();
        var stack = context.Stack;
        foreach (ref readonly var instruction in Resolve(context.Operators).AsSpan()) {
            if (instruction.Name == null) {
                stack.Push(instruction.Value);
            } else if (instruction.Command != null) {
                instruction.Command.Execute(context);
            } else {
                throw new NotSupportedException($"Unknown operator or name: {instruction.Name}");
            }
        }
        while (stack.Count > 0 && stack.Peek().IsProcedure) {
            stack.Pop().Procedure.Execute(context);
        }
    }
}
