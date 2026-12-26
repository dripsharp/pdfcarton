// Mechanically translated from: org/apache/pdfbox/io/RandomAccessInputStream.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.IO;

public class RandomAccessInputStream : InputStream {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(RandomAccessInputStream));

    readonly IRandomAccessRead input = null;

    long position = default;

    public RandomAccessInputStream(IRandomAccessRead randomAccessRead) {
        this.input = randomAccessRead;
        this.position = 0;
    }

    internal virtual void RestorePosition() {
        this.input.Seek(this.position);
    }

    internal override int Available() {
        return (int)Math.Max(0, Math.Min(this.input.Length - this.position, int.MaxValue));
    }

    internal override int Read() {
        RestorePosition();
        if (this.input.IsEOF) {
            return -1;
        }
        var b = this.input.Read();
        if (b != -1) {
            this.position += 1;
        } else {
            LOG.LogError(
                "read() returns -1, assumed position: {Position}, actual position: {Position2}",
                this.position,
                this.input.Position
            );
        }
        return b;
    }

    internal override int ReadBytes(byte[] b, int off, int len) {
        RestorePosition();
        if (this.input.IsEOF) {
            return -1;
        }
        var n = this.input.Read(b, off, len);
        if (n != -1) {
            this.position += n;
        } else {
            LOG.LogError(
                "read() returns -1, assumed position: {Position}, actual position: {Position2}",
                this.position,
                this.input.Position
            );
        }
        return n;
    }

    internal override long Skip(long n) {
        if (n <= 0) {
            return 0;
        }
        RestorePosition();
        this.input.Seek(this.position + n);
        this.position += n;
        return n;
    }
}
