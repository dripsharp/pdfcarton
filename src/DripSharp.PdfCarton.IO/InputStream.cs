// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

#nullable enable

using System;
using System.Buffers;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.IO.MemoryMappedFiles;
using System.Linq;
using System.Reflection;
using System.Resources;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.RegularExpressions;
using System.Numerics;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.IO;

public abstract class InputStream : Stream, IDisposable
{
    private bool disposeDispatching;

    internal abstract int Read();

    internal virtual int ReadBytes(byte[] buffer) => ReadBytes(buffer, 0, buffer.Length);

    internal virtual int ReadBytes(byte[] buffer, int offset, int count)
    {
        ArgumentNullException.ThrowIfNull(buffer);
        if (offset < 0 || count < 0 || offset > buffer.Length - count)
            throw new IndexOutOfRangeException();
        if (count == 0) return 0;
        var first = Read();
        if (first < 0) return -1;
        buffer[offset] = unchecked((byte)first);
        var copied = 1;
        while (copied < count)
        {
            int next;
            // InputStream's default bulk read treats an IOException after the
            // first byte as a short read; failure on the first byte propagates.
            try { next = Read(); }
            catch (IOException) { break; }
            if (next < 0) break;
            buffer[offset + copied++] = unchecked((byte)next);
        }
        return copied;
    }

    internal virtual int Available() => 0;
    internal virtual long Skip(long count)
    {
        if (count <= 0) return 0;
        var skipped = 0L;
        while (skipped < count && Read() >= 0) skipped++;
        return skipped;
    }
    internal virtual void Mark(int readLimit) => _ = readLimit;
    internal virtual void Reset() =>
        throw new IOException("mark/reset is not supported by this input stream.");
    internal virtual bool MarkSupported() => false;
    public override bool CanRead => true;
    public override bool CanSeek => false;
    public override bool CanWrite => false;
    public override long Length => throw new NotSupportedException();
    public override long Position
    {
        get => throw new NotSupportedException();
        set => throw new NotSupportedException();
    }

    public override int Read(byte[] buffer, int offset, int count)
    {
        JavaCompat.CheckStreamRange(buffer, offset, count);
        return Math.Max(0, ReadBytes(buffer, offset, count));
    }

    public override int ReadByte() => Read();
    public override void Flush() { }
    public new virtual void Dispose()
    {
        if (disposeDispatching)
        {
            base.Dispose();
            return;
        }
        disposeDispatching = true;
        try
        {
            base.Dispose();
        }
        finally
        {
            disposeDispatching = false;
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing && !disposeDispatching)
        {
            disposeDispatching = true;
            try
            {
                Dispose();
            }
            finally
            {
                disposeDispatching = false;
            }
        }
        base.Dispose(disposing);
    }

    void IDisposable.Dispose() => Dispose();
    public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();
    public override void SetLength(long value) => throw new NotSupportedException();
    public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();
}

public class FilterInputStream : InputStream
{
    protected readonly Stream @in;

    protected FilterInputStream(Stream input) =>
        @in = input ?? throw new ArgumentNullException(nameof(input));

    internal override int Read() => @in.ReadByte();

    internal override int ReadBytes(byte[] buffer, int offset, int count) =>
        JavaCompat.InputStreamRead(@in, buffer, offset, count);

    internal override int Available() =>
        @in.CanSeek ? checked((int)Math.Min(int.MaxValue, @in.Length - @in.Position)) : 0;

    internal override long Skip(long count)
    {
        if (count <= 0) return 0;
        if (@in.CanSeek)
        {
            var original = @in.Position;
            @in.Position = Math.Min(@in.Length, original + count);
            return @in.Position - original;
        }
        return base.Skip(count);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) ((IDisposable)@in).Dispose();
        base.Dispose(disposing);
    }
}
