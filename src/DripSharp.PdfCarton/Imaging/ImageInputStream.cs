// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

#nullable enable

using System;
using System.IO;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Imaging;

#pragma warning disable CS0618 // SKPath stays mutable while a path is built.

sealed class ImageInputStream : IDisposable {
    readonly byte[] data;
    long bitPosition;

    public ImageInputStream(Stream source) {
        ArgumentNullException.ThrowIfNull(source);
        using var buffer = new MemoryStream();
        source.CopyTo(buffer);
        data = buffer.ToArray();
    }

    public int BitOffset => (int)(bitPosition & 7);
    public long StreamPosition => (bitPosition + 7) / 8;
    internal byte[] Bytes => data;

    public int Read() {
        AlignToByte();
        if (bitPosition / 8 >= data.LongLength) {
            return -1;
        }
        var result = data[bitPosition / 8];
        bitPosition += 8;
        return result;
    }

    public int Read(byte[] destination) {
        ArgumentNullException.ThrowIfNull(destination);
        AlignToByte();
        var available = (int)Math.Min(destination.LongLength, data.LongLength - bitPosition / 8);
        if (available <= 0) {
            return -1;
        }
        for (var index = 0; index < available; index++) {
            destination[index] = data[bitPosition / 8 + index];
        }
        bitPosition += available * 8L;
        return available;
    }

    public long ReadBits(int numberOfBits) {
        if (numberOfBits is < 0 or > 64) {
            throw new ArgumentException("Bit count must be between 0 and 64.");
        }
        if (bitPosition + numberOfBits > data.LongLength * 8) {
            throw new EndOfStreamException();
        }
        var bitsLeft = 8 - (int)(bitPosition & 7);
        if (numberOfBits <= bitsLeft && numberOfBits > 0) {
            var single = data[bitPosition >> 3] >> (bitsLeft - numberOfBits);
            bitPosition += numberOfBits;
            return single & ((1 << numberOfBits) - 1);
        }
        ulong value = 0;
        while (numberOfBits > 0) {
            var bitsInByte = 8 - (int)(bitPosition & 7);
            var taken = Math.Min(bitsInByte, numberOfBits);
            var bits = (data[bitPosition >> 3] >> (bitsInByte - taken)) & ((1 << taken) - 1);
            value = (value << taken) | (uint)bits;
            bitPosition += taken;
            numberOfBits -= taken;
        }
        return (long)value;
    }

    public int ReadUnsignedShort() {
        var high = Read();
        var low = Read();
        if (low < 0) {
            throw new EndOfStreamException();
        }
        return high << 8 | low;
    }

    public void Seek(long position) {
        if (position < 0 || position > data.LongLength) {
            throw new IOException("Invalid image stream position.");
        }
        bitPosition = position * 8;
    }

    public void Dispose() { }

    void AlignToByte() {
        if ((bitPosition & 7) != 0) {
            bitPosition = (bitPosition + 7) & ~7L;
        }
    }
}
