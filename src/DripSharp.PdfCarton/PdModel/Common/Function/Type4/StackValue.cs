// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

#nullable enable

using System;

namespace DripSharp.PdfCarton.PdModel.Common.Function.Type4;

/// <summary>
/// A value on the stack of a calculator function: an integer, a real, a boolean or a
/// procedure. A shading or tint can run such a function for every pixel, so this is a
/// struct, which keeps numbers off the heap.
/// </summary>
readonly struct StackValue {
    enum Kind : byte {
        Integer,
        Real,
        Boolean,
        Procedure,
    }

    readonly Kind kind;
    readonly int integer;
    readonly float real;
    readonly InstructionSequence? procedure;

    StackValue(Kind kind, int integer, float real, InstructionSequence? procedure) {
        this.kind = kind;
        this.integer = integer;
        this.real = real;
        this.procedure = procedure;
    }

    public static implicit operator StackValue(int value) => new(Kind.Integer, value, 0, null);

    public static implicit operator StackValue(float value) => new(Kind.Real, 0, value, null);

    public static implicit operator StackValue(bool value) =>
        new(Kind.Boolean, value ? 1 : 0, 0, null);

    public static implicit operator StackValue(InstructionSequence value) =>
        new(Kind.Procedure, 0, 0, value);

    public bool IsInteger => this.kind == Kind.Integer;

    public bool IsReal => this.kind == Kind.Real;

    public bool IsBoolean => this.kind == Kind.Boolean;

    public bool IsProcedure => this.kind == Kind.Procedure;

    public int Integer => IsInteger ? this.integer : throw Unexpected("an integer");

    public bool Boolean => IsBoolean ? this.integer != 0 : throw Unexpected("a boolean");

    public InstructionSequence Procedure => this.procedure ?? throw Unexpected("a procedure");

    /// <summary>The number as a float. A boolean counts as 1 or 0.</summary>
    public float ToSingle() => this.kind switch {
        Kind.Real => this.real,
        Kind.Procedure => throw Unexpected("a number"),
        _ => this.integer,
    };

    /// <summary>The number as a double. A boolean counts as 1 or 0.</summary>
    public double ToDouble() => this.kind == Kind.Integer ? this.integer : ToSingle();

    /// <summary>The number without its fraction, limited to what an integer can hold.</summary>
    public int ToInt32() {
        if (this.kind != Kind.Real) {
            return this.kind == Kind.Procedure ? throw Unexpected("a number") : this.integer;
        }
        if (float.IsNaN(this.real)) {
            return 0;
        }
        if (this.real >= int.MaxValue) {
            return int.MaxValue;
        }
        return this.real <= int.MinValue ? int.MinValue : (int)this.real;
    }

    InvalidCastException Unexpected(string wanted) => new($"Expected {wanted} but found {this.kind}.");
}
