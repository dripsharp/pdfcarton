// Mechanically translated from: org/apache/pdfbox/io/RandomAccessReadMemoryMappedFile.java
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

public class RandomAccessReadMemoryMappedFile : IRandomAccessRead {
    JavaByteBuffer mappedByteBuffer = null;

    readonly long size = default;

    readonly JavaFileChannel fileChannel = null;

    readonly Action<JavaByteBuffer> unmapper = null;

    public RandomAccessReadMemoryMappedFile(string filename)
        : this(JavaCompat.NewJavaFile(filename)) { }

    public RandomAccessReadMemoryMappedFile(FileInfo file) : this(JavaCompat.FileToPath(file)) { }

    internal RandomAccessReadMemoryMappedFile(JavaPath path) {
        this.fileChannel =
            JavaFileChannel.open(path, JavaCompat.EnumSetOf(JavaStandardOpenOption.READ));
        this.size = this.fileChannel.size();
        if (this.size > int.MaxValue) {
            throw new IOException(
                $"{JavaCompat.ClassName(((object)this).GetType(),
        "DripSharp.PdfCarton.IO", "org.apache.pdfbox.io")} doesn't yet support files bigger than {int.MaxValue}"
            );
        }
        this.mappedByteBuffer =
            this.fileChannel.map(JavaFileChannelMapMode.READ_ONLY, 0, this.size);
        this.unmapper = IOUtils.Unmap;
    }

    RandomAccessReadMemoryMappedFile(RandomAccessReadMemoryMappedFile parent) {
        this.mappedByteBuffer = parent.mappedByteBuffer.duplicate();
        this.size = parent.size;
        this.mappedByteBuffer.rewind();
        this.unmapper = null;
        this.fileChannel = null;
    }

    public virtual void Dispose() {
        if (IsClosed) {
            return;
        }
        if (this.fileChannel != null) {
            this.fileChannel.close();
        }
        if (this.mappedByteBuffer != null) {
            JavaOptional<Action<JavaByteBuffer>>
                .OfNullable(this.unmapper)
                .IfPresent((u) => u(this.mappedByteBuffer));
            this.mappedByteBuffer = null;
        }
    }

    public virtual void Seek(long position) {
        CheckClosed();
        if (position < 0) {
            throw new IOException($"Invalid position {position}");
        }
        this.mappedByteBuffer.position((int)Math.Min(position, this.size));
    }

    public virtual long Position {
        get {
            CheckClosed();
            return this.mappedByteBuffer.position();
        }
    }

    public virtual int Read() {
        if (IsEOF) {
            return -1;
        }
        return (int)this.mappedByteBuffer.get();
    }

    public virtual int Read(byte[] b, int offset, int length) {
        if (IsEOF) {
            return -1;
        }
        var remainingBytes = (int)this.size - this.mappedByteBuffer.position();
        remainingBytes = Math.Min(remainingBytes, length);
        this.mappedByteBuffer.get(b, offset, remainingBytes);
        return remainingBytes;
    }

    public virtual long Length {
        get {
            CheckClosed();
            return this.size;
        }
    }

    void CheckClosed() {
        if (IsClosed) {
            throw new IOException($"{((object)this).GetType().Name} already closed");
        }
    }

    public virtual bool IsClosed => this.mappedByteBuffer == null;

    public virtual bool IsEOF {
        get {
            CheckClosed();
            return this.mappedByteBuffer.position() >= this.size;
        }
    }

    public virtual RandomAccessReadView CreateView(long startPosition, long streamLength) {
        return new RandomAccessReadView(
            new RandomAccessReadMemoryMappedFile(this),
            startPosition,
            streamLength,
            true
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

    public virtual void Rewind(int bytes) {
        Seek(Position - bytes);
    }

    public virtual void Skip(int length) {
        Seek(Position + length);
    }
}
