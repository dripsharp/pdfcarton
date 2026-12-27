// Mechanically translated from: org/apache/pdfbox/io/RandomAccessReadWriteBuffer.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;

namespace DripSharp.PdfCarton.IO;

public class RandomAccessReadWriteBuffer : RandomAccessReadBuffer, IRandomAccess {
    public RandomAccessReadWriteBuffer() : base() { }

    public RandomAccessReadWriteBuffer(int definedChunkSize) : base(definedChunkSize) { }

    public virtual void Clear() {
        CheckClosed();
        ResetBuffers();
    }

    public virtual void Write(int b) {
        CheckClosed();
        if (base.ChunkSize - base.CurrentBufferPointer <= 0) {
            ExpandBuffer();
        }
        base.CurrentBuffer.put((byte)b);
        base.CurrentBufferPointer++;
        base.Pointer++;
        if (base.Pointer > base.Size) {
            base.Size = base.Pointer;
        }
    }

    public virtual void Write(byte[] b) {
        Write(b, 0, b.Length);
    }

    public virtual void Write(byte[] b, int off, int len) {
        CheckClosed();
        var remain = len;
        var bOff = off;
        while (remain > 0) {
            var bytesToWrite = Math.Min(remain, base.ChunkSize - base.CurrentBufferPointer);
            if (bytesToWrite <= 0) {
                ExpandBuffer();
                bytesToWrite = Math.Min(remain, base.ChunkSize - base.CurrentBufferPointer);
            }
            if (bytesToWrite > 0) {
                base.CurrentBuffer.put(b, bOff, bytesToWrite);
                base.CurrentBufferPointer += bytesToWrite;
                base.Pointer += bytesToWrite;
            }
            bOff += bytesToWrite;
            remain -= bytesToWrite;
        }
        if (base.Pointer > base.Size) {
            base.Size = base.Pointer;
        }
    }
}
