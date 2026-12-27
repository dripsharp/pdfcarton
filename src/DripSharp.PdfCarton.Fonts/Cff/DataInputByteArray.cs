// Mechanically translated from: org/apache/fontbox/cff/DataInputByteArray.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.IO;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Fonts.Cff;

public class DataInputByteArray : IDataInput {
    readonly byte[] inputBuffer = null;

    int bufferPosition = 0;

    public DataInputByteArray(byte[] buffer) {
        this.inputBuffer = buffer;
    }

    public virtual bool HasRemaining => this.bufferPosition < this.inputBuffer.Length;

    public virtual int Position {
        get => this.bufferPosition;
        set {
            if (value < 0) {
                throw new IOException("position is negative");
            }
            if (value >= this.inputBuffer.Length) {
                throw new IOException(
                    $"New position is out of range {value} >= {this.inputBuffer.Length}"
                );
            }
            this.bufferPosition = value;
        }
    }

    public virtual byte ReadByte() {
        if (!HasRemaining) {
            throw new IOException("End off buffer reached");
        }
        return this.inputBuffer[this.bufferPosition++];
    }

    public virtual int ReadUnsignedByte() {
        if (!HasRemaining) {
            throw new IOException("End off buffer reached");
        }
        return (int)this.inputBuffer[this.bufferPosition++];
    }

    public virtual int PeekUnsignedByte(int offset) {
        if (offset < 0) {
            throw new IOException("offset is negative");
        }
        if (this.bufferPosition + offset >= this.inputBuffer.Length) {
            throw new IOException(
                $"Offset position is out of range {this.bufferPosition + offset} >= {this.inputBuffer.Length}"
            );
        }
        return (int)this.inputBuffer[this.bufferPosition + offset];
    }

    public virtual byte[] ReadBytes(int length) {
        if (length < 0) {
            throw new IOException("length is negative");
        }
        if (this.inputBuffer.Length - this.bufferPosition < length) {
            throw new IOException("Premature end of buffer reached");
        }
        var bytes = new byte[length];
        JavaCompat.ArrayCopy(this.inputBuffer, this.bufferPosition, bytes, 0, length);
        this.bufferPosition += length;
        return bytes;
    }

    public virtual int Length => this.inputBuffer.Length;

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
