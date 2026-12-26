// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

#nullable enable

using System.Collections;
using System.Collections.Generic;

namespace DripSharp.Runtime;

struct ImmutableReadOnlyListStructEnumerator<T> : IEnumerator<T> {
    readonly IReadOnlyList<T> _readOnlyList;
    int _pos;
    T? _current;

    public ImmutableReadOnlyListStructEnumerator(IReadOnlyList<T> readOnlyList) {
        _readOnlyList = readOnlyList;
        _pos = -1;
        _current = default;
    }

    public T Current => _current!;

    object? IEnumerator.Current => Current;

    public void Dispose() { }

    public bool MoveNext() {
        if (_pos >= _readOnlyList.Count - 1) {
            return false;
        }

        _current = _readOnlyList[++_pos];

        return true;
    }

    public void Reset() {
        _pos = -1;

        _current = default;
    }
}
