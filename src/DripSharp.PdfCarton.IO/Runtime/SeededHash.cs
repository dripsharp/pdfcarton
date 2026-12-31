// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

#nullable enable

using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Security.Cryptography;

namespace DripSharp.Runtime;

/// <summary>
/// SipHash-1-3 with a random key for each process. The hashes of Java are the same for as many
/// keys as the author of a file wants, and a table of those is searched from end to end.
/// </summary>
static class SeededHash {
    static readonly (ulong First, ulong Second) Key = NewKey();

    static (ulong First, ulong Second) NewKey() {
        var bytes = new byte[16];
        using var random = RandomNumberGenerator.Create();
        random.GetBytes(bytes);
        return (
            BinaryPrimitives.ReadUInt64LittleEndian(bytes),
            BinaryPrimitives.ReadUInt64LittleEndian(bytes.AsSpan(8))
        );
    }

    internal static int Of(ReadOnlySpan<byte> data) => (int)Compute(data, Key.First, Key.Second);

    internal static int Of(string text) => Of(MemoryMarshal.AsBytes(text.AsSpan()));

    internal static int Of(IList<int> numbers) {
        var count = numbers.Count;
        Span<int> copy = count <= 128 ? stackalloc int[count] : new int[count];
        for (var i = 0; i < count; i++) {
            copy[i] = numbers[i];
        }
        return Of(MemoryMarshal.AsBytes(copy));
    }

    internal static ulong Compute(ReadOnlySpan<byte> data, ulong first, ulong second) {
        var v0 = first ^ 0x736f6d6570736575;
        var v1 = second ^ 0x646f72616e646f6d;
        var v2 = first ^ 0x6c7967656e657261;
        var v3 = second ^ 0x7465646279746573;

        // The last block has what is left of the data, and its length.
        var last = (ulong)data.Length << 56;
        for (; data.Length >= 8; data = data.Slice(8)) {
            Add(BinaryPrimitives.ReadUInt64LittleEndian(data));
        }
        for (var i = 0; i < data.Length; i++) {
            last |= (ulong)data[i] << (8 * i);
        }
        Add(last);

        v2 ^= 0xff;
        Mix();
        Mix();
        Mix();
        return v0 ^ v1 ^ v2 ^ v3;

        void Add(ulong block) {
            v3 ^= block;
            Mix();
            v0 ^= block;
        }

        void Mix() {
            v0 += v1;
            v1 = Rotate(v1, 13) ^ v0;
            v0 = Rotate(v0, 32);
            v2 += v3;
            v3 = Rotate(v3, 16) ^ v2;
            v0 += v3;
            v3 = Rotate(v3, 21) ^ v0;
            v2 += v1;
            v1 = Rotate(v1, 17) ^ v2;
            v2 = Rotate(v2, 32);
        }
    }

    static ulong Rotate(ulong value, int bits) => (value << bits) | (value >> (64 - bits));
}
