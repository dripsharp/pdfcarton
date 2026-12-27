// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

#nullable enable

using System;

namespace DripSharp.PdfCarton.PdModel.Common.Function.Type4;

/// <summary>The operand stack of a calculator function.</summary>
sealed class ValueStack {
    StackValue[] values = new StackValue[16];
    int count;

    public int Count => this.count;

    public bool IsEmpty => this.count == 0;

    public void Push(StackValue value) {
        if (this.count == this.values.Length) {
            Array.Resize(ref this.values, this.count * 2);
        }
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
        var start = this.count - number;
        for (var i = 0; i < number; i++) {
            Push(this.values[start + i]);
        }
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
            throw new InvalidOperationException("Stack is empty.");
        }
    }
}
