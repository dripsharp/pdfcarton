// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0
#nullable enable
using System.IO;

namespace DripSharp.Runtime.Codecs.Jbig2;

/// <summary>Reads bits and big-endian numbers from part of an array.</summary>
sealed class Jbig2Reader {
    internal readonly byte[] Data;
    internal readonly int End;
    int bit;

    internal Jbig2Reader(byte[] data, int start, int end) {
        Data = data;
        Position = start;
        End = end;
    }

    /// <summary>The current byte. Reading whole bytes needs <see cref="Align" /> first.</summary>
    internal int Position { get; private set; }

    internal int Remaining => End - Position;

    internal int ReadBit() {
        if (Position >= End) {
            throw new EndOfStreamException("JBIG2 data ends too early.");
        }
        var value = Data[Position] >> (7 - bit) & 1;
        if (++bit == 8) {
            bit = 0;
            Position++;
        }
        return value;
    }

    internal int ReadBits(int count) {
        var value = 0;
        for (var i = 0; i < count; i++) {
            value = value << 1 | ReadBit();
        }
        return value;
    }

    /// <summary>The next bits without moving past them, or -1 near the end.</summary>
    internal int PeekBits(int count) {
        if (Remaining * 8L - bit < count) {
            return -1;
        }
        var (oldPosition, oldBit) = (Position, bit);
        var value = ReadBits(count);
        (Position, bit) = (oldPosition, oldBit);
        return value;
    }

    internal void Align() {
        if (bit != 0) {
            bit = 0;
            Position++;
        }
    }

    internal void Skip(int bytes) {
        if (bytes < 0 || bytes > Remaining) {
            throw new EndOfStreamException("JBIG2 data ends too early.");
        }
        Position += bytes;
    }

    internal int ReadByte() {
        if (Position >= End) {
            throw new EndOfStreamException("JBIG2 data ends too early.");
        }
        return Data[Position++];
    }

    internal int ReadSignedByte() => (sbyte)(byte)ReadByte();

    internal int ReadUInt16() => ReadByte() << 8 | ReadByte();

    internal int ReadInt32() => ReadUInt16() << 16 | ReadUInt16();

    /// <summary>An unsigned number that has to fit in an int.</summary>
    internal int ReadSize() {
        var value = ReadInt32();
        return value >= 0
            ? value
            : throw new IOException("JBIG2 data has a size that is too large.");
    }
}
