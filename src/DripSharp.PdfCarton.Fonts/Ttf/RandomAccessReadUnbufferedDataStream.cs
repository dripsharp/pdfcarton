// Mechanically translated from: org/apache/fontbox/ttf/RandomAccessReadUnbufferedDataStream.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.IO;
using DripSharp.PdfCarton.IO;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Fonts.Ttf;

class RandomAccessReadUnbufferedDataStream : TTFDataStream {
    readonly long length = default;

    readonly IRandomAccessRead randomAccessRead = null;

    internal RandomAccessReadUnbufferedDataStream(IRandomAccessRead randomAccessRead) {
        this.length = randomAccessRead.Length;
        this.randomAccessRead = randomAccessRead;
    }

    public override long CurrentPosition => this.randomAccessRead.Position;

    public override void Dispose() {
        this.randomAccessRead.Dispose();
    }

    public override int Read() {
        return this.randomAccessRead.Read();
    }

    public override long ReadLong() {
        return ((long)ReadInt() << 32) | (ReadInt() & 4294967295L);
    }

    int ReadInt() {
        var b1 = Read();
        var b2 = Read();
        var b3 = Read();
        var b4 = Read();
        return (((b1 << 24) | (b2 << 16)) | (b3 << 8)) | b4;
    }

    public override void Seek(long pos) {
        this.randomAccessRead.Seek(pos);
    }

    public override int Read(byte[] b, int off, int len) {
        return this.randomAccessRead.Read(b, off, len);
    }

    public override Stream GetOriginalData() {
        return new RandomAccessReadNonClosingInputStream(
            this.randomAccessRead.CreateView(0, this.length)
        );
    }

    public override long OriginalDataSize => this.length;

    public override IRandomAccessRead CreateSubView(long length) {
        try {
            return this.randomAccessRead.CreateView(this.randomAccessRead.Position, length);
        } catch (IOException) {
            JavaCompat.Assert(
                () => false,
                () => $"Please implement {JavaCompat.StringValueOf(((object)this.randomAccessRead).GetType())}.createView()"
            );
            return null;
        }
    }

    internal sealed class RandomAccessReadNonClosingInputStream : InputStream {
        internal readonly RandomAccessReadView randomAccessRead = null;

        internal RandomAccessReadNonClosingInputStream(RandomAccessReadView randomAccessRead) {
            this.randomAccessRead = randomAccessRead;
        }

        internal override int Read() {
            return this.randomAccessRead.Read();
        }

        internal override int ReadBytes(byte[] b) {
            return ((IRandomAccessRead)this.randomAccessRead).Read(b);
        }

        internal override int ReadBytes(byte[] b, int off, int len) {
            return this.randomAccessRead.Read(b, off, len);
        }

        internal override long Skip(long n) {
            this.randomAccessRead.Seek(this.randomAccessRead.Position + n);
            return n;
        }

        public override void Dispose() { }
    }
}
