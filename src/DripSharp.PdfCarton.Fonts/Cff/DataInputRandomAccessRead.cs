// Mechanically translated from: org/apache/fontbox/cff/DataInputRandomAccessRead.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.IO;
using DripSharp.PdfCarton.IO;

namespace DripSharp.PdfCarton.Fonts.Cff;

public class DataInputRandomAccessRead : IDataInput {
    readonly IRandomAccessRead randomAccessRead = null;

    public DataInputRandomAccessRead(IRandomAccessRead randomAccessRead) {
        this.randomAccessRead = randomAccessRead;
    }

    public virtual bool HasRemaining => this.randomAccessRead.Available() > 0;

    public virtual int Position {
        get => (int)this.randomAccessRead.Position;
        set {
            if (value < 0) {
                throw new IOException("position is negative");
            }
            if (value >= this.randomAccessRead.Length) {
                throw new IOException(
                    $"New position is out of range {value} >= {this.randomAccessRead.Length}"
                );
            }
            this.randomAccessRead.Seek(value);
        }
    }

    public virtual byte ReadByte() {
        if (!HasRemaining) {
            throw new IOException("End of buffer reached!");
        }
        return (byte)this.randomAccessRead.Read();
    }

    public virtual int ReadUnsignedByte() {
        if (!HasRemaining) {
            throw new IOException("End of buffer reached!");
        }
        return this.randomAccessRead.Read();
    }

    public virtual int PeekUnsignedByte(int offset) {
        if (offset < 0) {
            throw new IOException("offset is negative");
        }
        if (offset == 0) {
            return this.randomAccessRead.Peek();
        }
        var currentPosition = this.randomAccessRead.Position;
        if (currentPosition + offset >= this.randomAccessRead.Length) {
            throw new IOException(
                $"Offset position is out of range {currentPosition + offset} >= {this.randomAccessRead.Length}"
            );
        }
        this.randomAccessRead.Seek(currentPosition + offset);
        var peekValue = this.randomAccessRead.Read();
        this.randomAccessRead.Seek(currentPosition);
        return peekValue;
    }

    public virtual byte[] ReadBytes(int length) {
        if (length < 0) {
            throw new IOException("length is negative");
        }
        var bytes = new byte[length];
        this.randomAccessRead.ReadFully(bytes);
        return bytes;
    }

    public virtual int Length => (int)this.randomAccessRead.Length;

    public virtual int ReadInt() {
        var b1 = ReadUnsignedByte();
        var b2 = ReadUnsignedByte();
        var b3 = ReadUnsignedByte();
        var b4 = ReadUnsignedByte();
        return (((b1 << 24) | (b2 << 16)) | (b3 << 8)) | b4;
    }

    public virtual int ReadOffset(int offSize) {
        int value = 0;
        for (int i = 0; i < offSize; i++) {
            value = (value << 8) | ReadUnsignedByte();
        }
        return value;
    }

    public virtual short ReadShort() {
        return (short)((IDataInput)this).ReadUnsignedShort();
    }

    public virtual int ReadUnsignedShort() {
        var b1 = ReadUnsignedByte();
        var b2 = ReadUnsignedByte();
        return (b1 << 8) | b2;
    }
}
