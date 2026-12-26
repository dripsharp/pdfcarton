// Mechanically translated from: org/apache/fontbox/ttf/TTCDataStream.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.IO;
using DripSharp.PdfCarton.IO;

namespace DripSharp.PdfCarton.Fonts.Ttf;

class TTCDataStream : TTFDataStream {
    readonly TTFDataStream stream = null;

    internal TTCDataStream(TTFDataStream stream) {
        this.stream = stream;
    }

    public override int Read() {
        return this.stream.Read();
    }

    public override long ReadLong() {
        return this.stream.ReadLong();
    }

    public override void Dispose() { }

    public override void Seek(long pos) {
        this.stream.Seek(pos);
    }

    public override int Read(byte[] b, int off, int len) {
        return this.stream.Read(b, off, len);
    }

    public override long CurrentPosition => this.stream.CurrentPosition;

    public override Stream GetOriginalData() {
        return this.stream.GetOriginalData();
    }

    public override long OriginalDataSize => this.stream.OriginalDataSize;

    public override IRandomAccessRead CreateSubView(long length) {
        return this.stream.CreateSubView(length);
    }
}
