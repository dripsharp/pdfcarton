// Mechanically translated from: org/apache/pdfbox/io/RandomAccessRead.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;

namespace DripSharp.PdfCarton.IO;

public interface IRandomAccessRead : IDisposable {
    public int Read();

    public int Read(byte[] b);

    public int Read(byte[] b, int offset, int length);

    public long Position { get; }

    public void Seek(long position);

    public long Length { get; }

    public bool IsClosed { get; }

    public int Peek();

    public void Rewind(int bytes);

    public bool IsEOF { get; }

    public int Available();

    public void Skip(int length);

    public RandomAccessReadView CreateView(long startPosition, long streamLength);

    public void ReadFully(byte[] b);

    public void ReadFully(byte[] b, int offset, int length);
}
