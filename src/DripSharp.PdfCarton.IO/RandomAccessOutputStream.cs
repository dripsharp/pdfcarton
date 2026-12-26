// Mechanically translated from: org/apache/pdfbox/io/RandomAccessOutputStream.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
namespace DripSharp.PdfCarton.IO;

public class RandomAccessOutputStream : OutputStream {
    readonly IRandomAccessWrite writer = null;

    public RandomAccessOutputStream(IRandomAccessWrite writer) {
        this.writer = writer;
    }

    public override void Write(byte[] b, int offset, int length) {
        this.writer.Write(b, offset, length);
    }

    internal override void Write(byte[] b) {
        this.writer.Write(b);
    }

    internal override void Write(int b) {
        this.writer.Write(b);
    }
}
