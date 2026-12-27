// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using System.Globalization;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.PdModel.Common.Function.Type4;

public class Type4Tester {
    readonly ExecutionContext context = null;

    Type4Tester(ExecutionContext ctxt) {
        this.context = ctxt;
    }

    public static Type4Tester Create(string text) {
        var instructions = InstructionSequenceBuilder.Parse(text);
        var context = new ExecutionContext(new Operators());
        instructions.Execute(context);
        return new Type4Tester(context);
    }

    public virtual Type4Tester Pop(bool expected) {
        var value = ((bool?)this.context.Stack.Pop()).Value;
        JavaAssertions.Equal(expected, value, null);
        return this;
    }

    public virtual Type4Tester PopReal(float expected) {
        return PopReal(expected, 1.0E-7D);
    }

    public virtual Type4Tester PopReal(float expected, double delta) {
        var value = ((float?)this.context.Stack.Pop()).Value;
        JavaAssertions.Equal((double)expected, (double)value, null, delta);
        return this;
    }

    public virtual Type4Tester Pop(int expected) {
        var value = this.context.PopInt();
        JavaAssertions.Equal(expected, value, null);
        return this;
    }

    public virtual Type4Tester Pop(float expected) {
        return Pop(expected, 1.0E-7D);
    }

    public virtual Type4Tester Pop(float expected, double delta) {
        var value = this.context.PopNumber();
        JavaAssertions.Equal(
            (double)expected,
            Convert.ToDouble(value, CultureInfo.InvariantCulture),
            null,
            delta
        );
        return this;
    }

    public virtual Type4Tester IsEmpty {
        get {
            JavaAssertions.True(this.context.Stack.IsEmpty, null);
            return this;
        }
    }

    public virtual ExecutionContext ToExecutionContext() {
        return this.context;
    }
}
