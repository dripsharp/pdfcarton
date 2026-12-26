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

public abstract class OutputStream : Stream, IDisposable
{
    private bool disposeDispatching;

    internal abstract void Write(int value);

    internal virtual void Write(byte[] buffer) => Write(buffer, 0, buffer.Length);

    public override bool CanRead => false;
    public override bool CanSeek => false;
    public override bool CanWrite => true;
    public override long Length => throw new NotSupportedException();
    public override long Position
    {
        get => throw new NotSupportedException();
        set => throw new NotSupportedException();
    }

    public override void Write(byte[] buffer, int offset, int count)
    {
        JavaCompat.CheckStreamRange(buffer, offset, count);
        for (var index = 0; index < count; index++) Write(buffer[offset + index]);
    }

    public override void WriteByte(byte value) => Write(value);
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
    public override int Read(byte[] buffer, int offset, int count) => throw new NotSupportedException();
    public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();
    public override void SetLength(long value) => throw new NotSupportedException();
}

public class FilterOutputStream : OutputStream
{
    protected readonly Stream @out;
    private bool closed;

    public FilterOutputStream(Stream output) => @out = output;
    public override bool CanWrite => @out.CanWrite;
    internal override void Write(int value) => @out.WriteByte(unchecked((byte)value));
    public override void Write(byte[] buffer, int offset, int count) =>
        base.Write(buffer, offset, count);
    public override void Flush() => @out.Flush();

    public override void Dispose()
    {
        if (closed) return;
        closed = true;
        Exception? flushFailure = null;
        try
        {
            Flush();
        }
        catch (Exception failure)
        {
            flushFailure = failure;
            throw;
        }
        finally
        {
            try { ((IDisposable)@out).Dispose(); }
            catch (Exception closeFailure)
            {
                // FilterOutputStream gives the close failure precedence over
                // a flush failure, retaining the latter as suppressed.
                if (flushFailure is not null && !ReferenceEquals(closeFailure, flushFailure))
                    JavaCompat.AddSuppressed(closeFailure, flushFailure);
                throw;
            }
            base.Dispose();
        }
    }
}
