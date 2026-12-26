// Mechanically translated from: org/apache/pdfbox/io/RandomAccessReadBuffer.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.IO;

public class RandomAccessReadBuffer : IRandomAccessRead {
    public const int DefaultChunkSize4kb = 1 << 12;

    protected internal int ChunkSize = DefaultChunkSize4kb;

    readonly IList<JavaByteBuffer> bufferList = null;

    internal JavaByteBuffer CurrentBuffer = null;

    protected internal long Pointer = 0;

    protected internal int CurrentBufferPointer = 0;

    protected internal long Size = 0;

    int bufferListIndex = 0;

    int bufferListMaxIndex = 0;

    // Null until a view is made: a dictionary is larger than most buffers.
    ConcurrentDictionary<long, RandomAccessReadBuffer> rarbCopies;

    protected internal RandomAccessReadBuffer() : this(DefaultChunkSize4kb) { }

    protected internal RandomAccessReadBuffer(int definedChunkSize) {
        this.ChunkSize = definedChunkSize;
        this.CurrentBuffer = JavaByteBuffer.allocate(this.ChunkSize);
        this.bufferList = new List<JavaByteBuffer>(1);
        this.bufferList.Add(this.CurrentBuffer);
    }

    public RandomAccessReadBuffer(byte[] input) : this(JavaByteBuffer.wrap(input)) { }

    internal RandomAccessReadBuffer(JavaByteBuffer input) {
        this.ChunkSize = input.limit();
        this.Size = this.ChunkSize;
        this.CurrentBuffer = input;
        this.bufferList = new List<JavaByteBuffer>(1);
        this.bufferList.Add(this.CurrentBuffer);
    }

    public RandomAccessReadBuffer(Stream input) : this() {
        int bytesRead = 0;
        var remainingBytes = this.ChunkSize;
        int offset = 0;
        var eofCheck = new byte[1];
        while (remainingBytes > 0
            && (bytesRead = JavaCompat.InputStreamRead(
                    input,
                    this.CurrentBuffer.array(),
                    offset,
                    remainingBytes
                )
            ) > -1
        ) {
            remainingBytes -= bytesRead;
            offset += bytesRead;
            this.Size += bytesRead;
            if (remainingBytes == 0 && JavaCompat.InputStreamRead(input, eofCheck) > 0) {
                ExpandBuffer();
                this.CurrentBuffer.put(eofCheck);
                offset = 1;
                remainingBytes = this.ChunkSize - 1;
                this.Size++;
            }
        }
        this.CurrentBuffer.limit(offset);
        Seek(0);
    }

    RandomAccessReadBuffer(RandomAccessReadBuffer parent) {
        this.ChunkSize = parent.ChunkSize;
        this.Size = parent.Size;
        this.bufferListMaxIndex = parent.bufferListMaxIndex;
        this.bufferList = new List<JavaByteBuffer>(parent.bufferList.Count);
        foreach (var buffer in parent.bufferList) {
            var newBuffer = buffer.duplicate();
            newBuffer.rewind();
            this.bufferList.Add(newBuffer);
        }
        this.CurrentBuffer = this.bufferList[0];
    }

    public virtual void Dispose() {
        if (!IsClosed) {
            if (this.rarbCopies != null) {
                JavaCompat.ForEach(this.rarbCopies.Values, IOUtils.CloseQuietly);
                this.rarbCopies.Clear();
            }
            this.CurrentBuffer = null;
            this.bufferList.Clear();
        }
    }

    public virtual void Seek(long position) {
        CheckClosed();
        if (position < 0) {
            throw new IOException($"Invalid position {position}");
        }
        if (position < this.Size) {
            this.Pointer = position;
            this.bufferListIndex = this.ChunkSize > 0
                ? (int)JavaCompat.IntegralDivide(this.Pointer, this.ChunkSize)
                : 0;
            this.CurrentBufferPointer = this.ChunkSize > 0
                ? (int)JavaCompat.IntegralRemainder(this.Pointer, this.ChunkSize)
                : 0;
            this.CurrentBuffer = this.bufferList[this.bufferListIndex];
        } else {
            this.Pointer = this.Size;
            this.bufferListIndex = this.bufferListMaxIndex;
            this.CurrentBuffer = this.bufferList[this.bufferListIndex];
            this.CurrentBufferPointer = this.ChunkSize > 0
                ? (int)JavaCompat.IntegralRemainder(this.Size, this.ChunkSize)
                : 0;
        }
        this.CurrentBuffer.position(this.CurrentBufferPointer);
    }

    public virtual long Position {
        get {
            CheckClosed();
            return this.Pointer;
        }
    }

    public virtual int Read() {
        CheckClosed();
        if (this.Pointer >= this.Size) {
            return -1;
        }
        if (this.CurrentBufferPointer >= this.ChunkSize) {
            if (this.bufferListIndex >= this.bufferListMaxIndex) {
                return -1;
            } else {
                this.CurrentBuffer = this.bufferList[++this.bufferListIndex];
                this.CurrentBufferPointer = 0;
            }
        }
        this.Pointer++;
        return (int)this.CurrentBuffer.get(this.CurrentBufferPointer++);
    }

    public virtual int Read(byte[] b, int offset, int length) {
        CheckClosed();
        var bytesRead = ReadRemainingBytes(b, offset, length);
        if (bytesRead == -1) {
            if (((IRandomAccessRead)this).Available() > 0) {
                bytesRead = 0;
            } else {
                return -1;
            }
        }
        while (bytesRead < length && ((IRandomAccessRead)this).Available() > 0) {
            if (this.CurrentBufferPointer == this.ChunkSize) {
                NextBuffer();
            }
            bytesRead += ReadRemainingBytes(b, offset + bytesRead, length - bytesRead);
        }
        return bytesRead;
    }

    int ReadRemainingBytes(byte[] b, int offset, int length) {
        if (this.Pointer >= this.Size) {
            return -1;
        }
        var maxLength = (int)Math.Min(length, this.Size - this.Pointer);
        var remainingBytes = this.ChunkSize - this.CurrentBufferPointer;
        if (remainingBytes == 0) {
            return -1;
        }
        if (maxLength >= remainingBytes) {
            this.CurrentBuffer.position(this.CurrentBufferPointer);
            this.CurrentBuffer.get(b, offset, remainingBytes);
            this.CurrentBufferPointer += remainingBytes;
            this.Pointer += remainingBytes;
            return remainingBytes;
        } else {
            this.CurrentBuffer.position(this.CurrentBufferPointer);
            this.CurrentBuffer.get(b, offset, maxLength);
            this.CurrentBufferPointer += maxLength;
            this.Pointer += maxLength;
            return maxLength;
        }
    }

    public virtual long Length {
        get {
            CheckClosed();
            return this.Size;
        }
    }

    protected internal virtual void ExpandBuffer() {
        if (this.bufferListMaxIndex > this.bufferListIndex) {
            NextBuffer();
        } else {
            this.CurrentBuffer = JavaByteBuffer.allocate(this.ChunkSize);
            this.bufferList.Add(this.CurrentBuffer);
            this.CurrentBufferPointer = 0;
            this.bufferListMaxIndex++;
            this.bufferListIndex++;
        }
    }

    void NextBuffer() {
        if (this.bufferListIndex == this.bufferListMaxIndex) {
            throw new IOException("No more chunks available, end of buffer reached");
        }
        this.CurrentBufferPointer = 0;
        this.CurrentBuffer = this.bufferList[++this.bufferListIndex];
        this.CurrentBuffer.rewind();
    }

    protected internal virtual void CheckClosed() {
        if (this.CurrentBuffer == null) {
            throw new IOException("RandomAccessBuffer already closed");
        }
    }

    public virtual bool IsClosed => this.CurrentBuffer == null;

    public virtual bool IsEOF {
        get {
            CheckClosed();
            return this.Pointer >= this.Size;
        }
    }

    public virtual RandomAccessReadView CreateView(long startPosition, long streamLength) {
        if (this.rarbCopies == null) {
            Interlocked.CompareExchange(
                ref this.rarbCopies,
                new ConcurrentDictionary<long, RandomAccessReadBuffer>(),
                null
            );
        }
        var currentThreadID = JavaThread.CurrentThread().getId();
        var randomAccessReadBuffer = JavaCompat.MapGet(this.rarbCopies, currentThreadID);
        if (randomAccessReadBuffer == null || randomAccessReadBuffer.IsClosed) {
            randomAccessReadBuffer = new RandomAccessReadBuffer(this);
            this.rarbCopies[currentThreadID] = randomAccessReadBuffer;
        }
        return new RandomAccessReadView(randomAccessReadBuffer, startPosition, streamLength);
    }

    public static RandomAccessReadBuffer CreateBufferFromStream(Stream inputStream) {
        RandomAccessReadBuffer randomAccessRead = null;
        try {
            randomAccessRead = new RandomAccessReadBuffer(inputStream);
        } finally {
            inputStream.Dispose();
        }
        return randomAccessRead;
    }

    protected internal virtual void ResetBuffers() {
        this.Size = 0;
        this.Pointer = 0;
        this.CurrentBuffer = this.bufferList[0];
        this.CurrentBuffer.position(0);
        this.CurrentBufferPointer = 0;
        this.bufferListIndex = 0;
        this.bufferListMaxIndex = 0;
        this.bufferList.Clear();
        this.bufferList.Add(this.CurrentBuffer);
    }

    public virtual int Available() {
        return (int)Math.Min(Length - Position, int.MaxValue);
    }

    public virtual int Peek() {
        if (this.CurrentBuffer != null
            && this.Pointer < this.Size
            && this.CurrentBufferPointer < this.ChunkSize
        ) {
            return (int)this.CurrentBuffer.get(this.CurrentBufferPointer);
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

    public virtual void Rewind(int bytes) {
        if (this.CurrentBuffer != null
            && bytes >= 0
            && bytes <= this.CurrentBufferPointer
            && this.CurrentBufferPointer <= this.Pointer
        ) {
            // Stays in the same chunk.
            this.Pointer -= bytes;
            this.CurrentBufferPointer -= bytes;
            this.CurrentBuffer.position(this.CurrentBufferPointer);
            return;
        }
        Seek(Position - bytes);
    }

    public virtual void Skip(int length) {
        Seek(Position + length);
    }
}
