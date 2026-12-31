// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

#nullable enable

using System;
using System.IO;

namespace DripSharp.PdfCarton.PdModel.Common.Function.Type4;

/// <summary>The operand stack of a calculator function.</summary>
sealed class ValueStack {
    // What the PDF specification gives a calculator function.
    const int MaxValues = 100;

    readonly StackValue[] values = new StackValue[MaxValues];
    int count;

    public int Count => this.count;

    public bool IsEmpty => this.count == 0;

    public void Push(StackValue value) {
        RequireRoom(1);
        this.values[this.count++] = value;
    }

    public StackValue Pop() {
        Require(1);
        return this.values[--this.count];
    }

    public StackValue Peek() => FromTop(0);

    /// <summary>The value that many places below the top one.</summary>
    public StackValue FromTop(int index) {
        Require((long)index + 1);
        return this.values[this.count - 1 - index];
    }

    /// <summary>Pushes a copy of the top values.</summary>
    public void Copy(int number) {
        Require(number);
        RequireRoom(number);
        Array.Copy(this.values, this.count - number, this.values, this.count, number);
        this.count += number;
    }

    /// <summary>
    /// Moves the top <paramref name="size" /> values up by <paramref name="shift" /> places.
    /// Those that leave at the top return at the bottom.
    /// </summary>
    public void Roll(int size, int shift) {
        var distance = Math.Abs((long)shift);
        Require(Math.Max(size, distance));
        if (distance >= size) {
            return;
        }
        var top = this.values.AsSpan(this.count - size, size);
        var bottomPart = shift > 0 ? size - shift : -shift;
        top.Slice(0, bottomPart).Reverse();
        top.Slice(bottomPart).Reverse();
        top.Reverse();
    }

    public void Clear() {
        Array.Clear(this.values, 0, this.count);
        this.count = 0;
    }

    void Require(long number) {
        if (number > this.count) {
            throw new IOException(
                $"The calculator function needs {number} values on its stack, which has {this.count}."
            );
        }
    }

    void RequireRoom(int number) {
        if (number > MaxValues - this.count) {
            throw new LimitExceededException(
                $"The stack of the calculator function holds more than {MaxValues} values."
            );
        }
    }
}
