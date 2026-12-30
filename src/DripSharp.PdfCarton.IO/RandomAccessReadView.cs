// Mechanically translated from: org/apache/pdfbox/io/RandomAccessReadView.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.IO;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.IO;

public class RandomAccessReadView : IRandomAccessRead {
    IRandomAccessRead randomAccessRead = null;

    readonly long startPosition = default;

    readonly long streamLength = default;

    readonly bool closeInput = default;

    long currentPosition = 0;

    public RandomAccessReadView(
        IRandomAccessRead randomAccessRead,
        long startPosition,
        long streamLength
    )
        : this(randomAccessRead, startPosition, streamLength, false) { }

    public RandomAccessReadView(
        IRandomAccessRead randomAccessRead,
        long startPosition,
        long streamLength,
        bool closeInput
    ) {
        this.randomAccessRead = randomAccessRead;
        this.startPosition = startPosition;
        this.streamLength = streamLength;
        this.closeInput = closeInput;
    }

    public virtual long Position {
        get {
            CheckClosed();
            return this.currentPosition;
        }
    }

    public virtual void Seek(long newOffset) {
        CheckClosed();
        if (newOffset < 0) {
            throw new IOException($"Invalid position {newOffset}");
        }
        this.randomAccessRead.Seek(this.startPosition + Math.Min(newOffset, this.streamLength));
        this.currentPosition = newOffset;
    }

    public virtual int Read() {
        if (IsEOF) {
            return -1;
        }
        RestorePosition();
        var readValue = this.randomAccessRead.Read();
        if (readValue > -1) {
            this.currentPosition++;
        }
        return readValue;
    }

    public virtual int Read(byte[] b, int off, int len) {
        if (IsEOF) {
            return -1;
        }
        RestorePosition();
        var readBytes = this.randomAccessRead.Read(
            b,
            off,
            Math.Min(len, ((IRandomAccessRead)this).Available())
        );
        this.currentPosition += readBytes;
        return readBytes;
    }

    public virtual long Length {
        get {
            CheckClosed();
            return this.streamLength;
        }
    }

    /// <summary>The length of what this is a view of.</summary>
    internal long SourceLength {
        get {
            CheckClosed();
            return this.randomAccessRead.Length;
        }
    }

    public virtual void Dispose() {
        if (this.closeInput && this.randomAccessRead != null) {
            this.randomAccessRead.Dispose();
        }
        this.randomAccessRead = null;
    }

    public virtual bool IsClosed => this.randomAccessRead == null || this.randomAccessRead.IsClosed;

    public virtual void Rewind(int bytes) {
        CheckClosed();
        RestorePosition();
        this.randomAccessRead.Rewind(bytes);
        this.currentPosition -= bytes;
    }

    public virtual bool IsEOF {
        get {
            CheckClosed();
            return this.currentPosition >= this.streamLength;
        }
    }

    void RestorePosition() {
        this.randomAccessRead.Seek(this.startPosition + this.currentPosition);
    }

    void CheckClosed() {
        if (IsClosed) {
            throw new IOException("RandomAccessReadView already closed");
        }
    }

    public virtual RandomAccessReadView CreateView(long startPosition, long streamLength) {
        throw new IOException(
            $"{JavaCompat.ClassName(((object)this).GetType(),
      "DripSharp.PdfCarton.IO", "org.apache.pdfbox.io")}.createView isn't supported."
        );
    }

    public virtual int Available() {
        return (int)Math.Min(Length - Position, int.MaxValue);
    }

    public virtual int Peek() {
        var result = Read();
        if (result != -1) {
            ((IRandomAccessRead)this).Rewind(1);
        }
        return result;
    }

    public virtual int Read(byte[] b) {
        return Read(b, 0, b.Length);
    }

    public virtual void ReadFully(byte[] b) {
        ((IRandomAccessRead)this).ReadFully(b, 0, b.Length);
    }

    public virtual void ReadFully(byte[] b, int offset, int length) {
        if (Length - Position < length) {
            throw new EndOfStreamException("Premature end of buffer reached");
        }
        int bytesReadTotal = 0;
        while (bytesReadTotal < length) {
            var bytesReadNow = Read(b, offset + bytesReadTotal, length - bytesReadTotal);
            if (bytesReadNow <= 0) {
                throw new EndOfStreamException("EOF, should have been detected earlier");
            }
            bytesReadTotal += bytesReadNow;
        }
    }

    public virtual void Skip(int length) {
        Seek(Position + length);
    }
}
