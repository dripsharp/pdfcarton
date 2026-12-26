// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

#nullable enable

using System;
using System.IO;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Imaging;

#pragma warning disable CS0618 // SKPath stays mutable while a path is built.

sealed class ImageOutputStream : IDisposable {
    readonly Stream destination;
    int pendingByte;
    int pendingBits;

    public ImageOutputStream(Stream destination) {
        ArgumentNullException.ThrowIfNull(destination);
        this.destination = destination;
    }

    public int BitOffset => pendingBits;
    internal Stream Destination => destination;

    public void WriteBits(long value, int numberOfBits) {
        if (numberOfBits is < 0 or > 64) {
            throw new ArgumentException("Bit count must be between 0 and 64.");
        }
        var unsigned = (ulong)value;
        for (var bitIndex = numberOfBits - 1; bitIndex >= 0; bitIndex--) {
            pendingByte = pendingByte << 1 | (int)(unsigned >> bitIndex & 1);
            pendingBits++;
            if (pendingBits == 8) {
                WritePendingByte();
            }
        }
    }

    public void Flush() {
        if (pendingBits != 0) {
            pendingByte <<= 8 - pendingBits;
            WritePendingByte();
        }
        destination.Flush();
    }

    public void Dispose() => Flush();

    void WritePendingByte() {
        destination.WriteByte((byte)pendingByte);
        pendingByte = 0;
        pendingBits = 0;
    }
}
