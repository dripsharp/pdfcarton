// Mechanically translated from: org/apache/pdfbox/io/NonSeekableRandomAccessReadInputStream.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.IO;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.IO;

public class NonSeekableRandomAccessReadInputStream : IRandomAccessRead {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(NonSeekableRandomAccessReadInputStream));

    protected internal long position = 0;

    protected internal int CurrentBufferPointer = 0;

    protected internal long Size = 0;

    readonly Stream @is = null;

    const int BUFFER_SIZE = 4096;

    const int CURRENT = 0;

    const int LAST = 1;

    const int NEXT = 2;

    readonly byte[][] buffers = new byte[][] {
        new byte[BUFFER_SIZE],
        new byte[BUFFER_SIZE],
        new byte[BUFFER_SIZE],
    };

    readonly int[] bufferBytes = new int[] { -1, -1, -1 };

    bool isClosed = false;

    bool isEOF = false;

    public NonSeekableRandomAccessReadInputStream(Stream inputStream) {
        this.@is = inputStream;
    }

    public virtual void Dispose() {
        this.@is.Dispose();
        this.isClosed = true;
    }

    public virtual void Seek(long position) {
        throw new IOException(
            $"{JavaCompat.ClassName(((object)this).GetType(),
      "DripSharp.PdfCarton.IO", "org.apache.pdfbox.io")}.seek isn't supported."
        );
    }

    public virtual void Skip(int length) {
        var skipBuffer = new byte[Math.Min(length, BUFFER_SIZE)];
        var remaining = length;
        while (remaining > 0) {
            var bytesRead = Read(skipBuffer, 0, Math.Min(remaining, skipBuffer.Length));
            if (bytesRead == -1) {
                break;
            }
            remaining -= bytesRead;
        }
    }

    public virtual long Position {
        get {
            CheckClosed();
            return this.position;
        }
    }

    public virtual int Read() {
        CheckClosed();
        if (IsEOF) {
            return -1;
        }
        if (this.CurrentBufferPointer >= this.bufferBytes[CURRENT] && !Fetch()) {
            this.isEOF = true;
            return -1;
        }
        this.position++;
        return (int)this.buffers[CURRENT][this.CurrentBufferPointer++];
    }

    public virtual int Read(byte[] b, int offset, int length) {
        CheckClosed();
        if (b == null) {
            throw new NullReferenceException("buffer is null");
        }
        if (offset < 0 || length < 0 || offset + length > b.Length) {
            throw new ArgumentOutOfRangeException(
                $"buffer length={b.Length} offset={offset} length={length}"
            );
        }
        if (length == 0) {
            return 0;
        }
        if (IsEOF) {
            return -1;
        }
        int numberOfBytesRead = 0;
        while (numberOfBytesRead < length) {
            var available = this.bufferBytes[CURRENT] - this.CurrentBufferPointer;
            if (available > 0) {
                var bytes2Copy = Math.Min(length - numberOfBytesRead, available);
                JavaCompat.ArrayCopy(
                    this.buffers[CURRENT],
                    this.CurrentBufferPointer,
                    b,
                    numberOfBytesRead + offset,
                    bytes2Copy
                );
                this.CurrentBufferPointer += bytes2Copy;
                this.position += bytes2Copy;
                numberOfBytesRead += bytes2Copy;
            } else {
                if (!Fetch()) {
                    this.isEOF = true;
                    break;
                }
            }
        }
        return numberOfBytesRead > 0 ? numberOfBytesRead : -1;
    }

    public virtual void ReadFully(byte[] b, int offset, int length) {
        CheckClosed();
        int bytesReadTotal = 0;
        while (bytesReadTotal < length) {
            var bytesReadNow = Read(b, offset + bytesReadTotal, length - bytesReadTotal);
            if (bytesReadNow <= 0) {
                throw new EndOfStreamException("EOF, should have been detected earlier");
            }
            bytesReadTotal += bytesReadNow;
        }
    }

    void SwitchBuffers(int firstBuffer, int secondBuffer) {
        var tmpBuffer = this.buffers[firstBuffer];
        this.buffers[firstBuffer] = this.buffers[secondBuffer];
        this.buffers[secondBuffer] = tmpBuffer;
        var tmpBufferBytes = this.bufferBytes[firstBuffer];
        this.bufferBytes[firstBuffer] = this.bufferBytes[secondBuffer];
        this.bufferBytes[secondBuffer] = tmpBufferBytes;
    }

    public virtual int Available() {
        CheckClosed();
        var buffered = Math.Max(0, this.bufferBytes[CURRENT] - this.CurrentBufferPointer);
        return buffered + JavaCompat.InputStreamAvailable(this.@is);
    }

    bool Fetch() {
        CheckClosed();
        this.CurrentBufferPointer = 0;
        if (this.bufferBytes[NEXT] > -1) {
            SwitchBuffers(CURRENT, LAST);
            SwitchBuffers(CURRENT, NEXT);
            this.bufferBytes[NEXT] = -1;
            return true;
        }
        try {
            if (this.bufferBytes[LAST] == BUFFER_SIZE
                && this.bufferBytes[CURRENT] > 0
                && this.bufferBytes[CURRENT] < BUFFER_SIZE
            ) {
                JavaCompat.ArrayCopy(
                    this.buffers[LAST],
                    this.bufferBytes[CURRENT],
                    this.buffers[LAST],
                    0,
                    BUFFER_SIZE - this.bufferBytes[CURRENT]
                );
                JavaCompat.ArrayCopy(
                    this.buffers[CURRENT],
                    0,
                    this.buffers[LAST],
                    BUFFER_SIZE - this.bufferBytes[CURRENT],
                    this.bufferBytes[CURRENT]
                );
                this.bufferBytes[LAST] = BUFFER_SIZE;
            } else {
                SwitchBuffers(CURRENT, LAST);
            }
            this.bufferBytes[CURRENT] = JavaCompat.InputStreamRead(this.@is, this.buffers[CURRENT]);
            if (this.bufferBytes[CURRENT] <= 0) {
                this.bufferBytes[CURRENT] = -1;
                return false;
            }
            this.Size += this.bufferBytes[CURRENT];
        } catch (IOException exception) {
            LOG.LogWarning(exception, "premature end of stream, some data could be read ");
            this.isEOF = true;
            throw;
        }
        return true;
    }

    public virtual long Length {
        get {
            CheckClosed();
            return this.Size + JavaCompat.InputStreamAvailable(this.@is);
        }
    }

    public virtual void Rewind(int bytes) {
        if (this.CurrentBufferPointer >= bytes) {
            this.CurrentBufferPointer -= bytes;
            this.position -= bytes;
            this.isEOF = false;
        } else {
            if (this.bufferBytes[LAST] > 0
                && bytes - this.CurrentBufferPointer <= this.bufferBytes[LAST]
            ) {
                var remainingBytesToRewind = bytes - this.CurrentBufferPointer;
                SwitchBuffers(CURRENT, NEXT);
                SwitchBuffers(CURRENT, LAST);
                this.bufferBytes[LAST] = -1;
                this.CurrentBufferPointer = this.bufferBytes[CURRENT] - remainingBytesToRewind;
                this.position -= bytes;
                this.isEOF = false;
            } else {
                throw new IOException("not enough bytes available to perform the rewind operation");
            }
        }
    }

    protected internal virtual void CheckClosed() {
        if (this.isClosed) {
            throw new IOException($"{((object)this).GetType().Name} already closed");
        }
    }

    public virtual bool IsClosed => this.isClosed;

    public virtual bool IsEOF {
        get {
            CheckClosed();
            return this.isEOF;
        }
    }

    public virtual RandomAccessReadView CreateView(long startPosition, long streamLength) {
        throw new IOException(
            $"{JavaCompat.ClassName(((object)this).GetType(),
      "DripSharp.PdfCarton.IO", "org.apache.pdfbox.io")}.createView isn't supported."
        );
    }

    public virtual int Peek() {
        if (!this.isClosed && !this.isEOF && this.CurrentBufferPointer < this.bufferBytes[CURRENT]) {
            return (int)this.buffers[CURRENT][this.CurrentBufferPointer];
        }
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
}
