// Mechanically translated from: org/apache/fontbox/ttf/RandomAccessReadDataStream.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.IO;
using DripSharp.PdfCarton.IO;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.Fonts.Ttf;

class RandomAccessReadDataStream : TTFDataStream {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(RandomAccessReadDataStream));

    readonly long length = default;

    readonly byte[] data = null;

    int currentPosition;

    internal RandomAccessReadDataStream(IRandomAccessRead randomAccessRead) {
        this.currentPosition = 0;

        this.length = randomAccessRead.Length;
        if (this.length > unchecked(int.MaxValue - 8)) {
            throw new IOException($"Stream is too long, size: {this.length}");
        }
        this.data = new byte[(int)this.length];
        var remainingBytes = this.data.Length;
        int amountRead;
        while ((amountRead = randomAccessRead.Read(
                    this.data,
                    this.data.Length - remainingBytes,
                    remainingBytes
                )
            ) > 0
        ) {
            remainingBytes -= amountRead;
        }
    }

    /// <summary>Reads the array itself, not a copy.</summary>
    internal RandomAccessReadDataStream(byte[] data) {
        this.data = data;
        this.length = data.Length;
    }

    internal RandomAccessReadDataStream(Stream inputStream) {
        this.currentPosition = 0;

        this.data = IOUtils.ToByteArray(inputStream);
        this.length = this.data.Length;
    }

    public override long CurrentPosition => this.currentPosition;

    public override void Dispose() { }

    public override int Read() {
        if (this.currentPosition >= this.length) {
            return -1;
        }
        return (int)this.data[this.currentPosition++];
    }

    public override long ReadLong() {
        return ((long)ReadInt() << 32) + (ReadInt() & 4294967295L);
    }

    int ReadInt() {
        var b1 = Read();
        var b2 = Read();
        var b3 = Read();
        var b4 = Read();
        return (b1 << 24) + (b2 << 16) + (b3 << 8) + b4;
    }

    public override void Seek(long pos) {
        if (pos < 0) {
            throw new IOException($"Invalid position {pos}");
        }
        this.currentPosition = pos < this.length ? (int)pos : (int)this.length;
    }

    public override int Read(byte[] b, int off, int len) {
        if (this.currentPosition >= this.length) {
            return -1;
        }
        var remainingBytes = (int)(this.length - this.currentPosition);
        var bytesToRead = Math.Min(remainingBytes, len);
        JavaCompat.ArrayCopy(this.data, this.currentPosition, b, off, bytesToRead);
        this.currentPosition += bytesToRead;
        return bytesToRead;
    }

    public override IRandomAccessRead CreateSubView(long length) {
        try {
            var buffer = new RandomAccessReadBuffer(this.data);
            return buffer.CreateView(this.currentPosition, length);
        } catch (IOException e) {
            LOG.LogWarning(e, "Could not create a SubView");
            return null;
        }
    }

    public override Stream GetOriginalData() {
        return JavaCompat.NewMemoryStream(this.data);
    }

    public override long OriginalDataSize => this.length;
}
