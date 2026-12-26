// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

#nullable enable

using System;
using System.Collections.Generic;
using System.Formats.Asn1;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Security.Cryptography.Pkcs;
using System.Security.Cryptography.X509Certificates;
using System.Threading;
using System.Xml;
using SkiaSharp;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Imaging;

#pragma warning disable CS0618 // SKPath stays mutable while a path is built.

internal sealed class ImageInputStream : IDisposable
{
    private readonly byte[] data;
    private long bitPosition;

    public ImageInputStream(Stream source)
    {
        ArgumentNullException.ThrowIfNull(source);
        using var buffer = new MemoryStream();
        source.CopyTo(buffer);
        data = buffer.ToArray();
    }

    public int BitOffset => (int)(bitPosition & 7);
    public long StreamPosition => (bitPosition + 7) / 8;
    internal byte[] Bytes => data;

    public int Read()
    {
        AlignToByte();
        if (bitPosition / 8 >= data.LongLength) return -1;
        var result = data[bitPosition / 8];
        bitPosition += 8;
        return result;
    }

    public int Read(byte[] destination)
    {
        ArgumentNullException.ThrowIfNull(destination);
        AlignToByte();
        var available = (int)Math.Min(destination.LongLength, data.LongLength - bitPosition / 8);
        if (available <= 0) return -1;
        for (var index = 0; index < available; index++)
        {
            destination[index] = unchecked((byte)data[bitPosition / 8 + index]);
        }
        bitPosition += available * 8L;
        return available;
    }

    public long ReadBits(int numberOfBits)
    {
        if (numberOfBits is < 0 or > 64) throw new ArgumentException("Bit count must be between 0 and 64.");
        if (bitPosition + numberOfBits > data.LongLength * 8) throw new EndOfStreamException();
        ulong value = 0;
        for (var index = 0; index < numberOfBits; index++)
        {
            var sourceByte = data[bitPosition >> 3];
            var bit = (sourceByte >> (7 - (int)(bitPosition & 7))) & 1;
            value = value << 1 | (uint)bit;
            bitPosition++;
        }
        return unchecked((long)value);
    }

    public int ReadUnsignedShort()
    {
        var high = Read();
        var low = Read();
        if (low < 0) throw new EndOfStreamException();
        return high << 8 | low;
    }

    public void Seek(long position)
    {
        if (position < 0 || position > data.LongLength) throw new IOException("Invalid image stream position.");
        bitPosition = position * 8;
    }

    public void Dispose()
    {
    }

    private void AlignToByte()
    {
        if ((bitPosition & 7) != 0) bitPosition = (bitPosition + 7) & ~7L;
    }
}
