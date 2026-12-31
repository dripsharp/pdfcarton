// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/digitalsignature/COSFilterInputStream.java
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

namespace DripSharp.PdfCarton.PdModel.Interactive.DigitalSignature;

public class COSFilterInputStream : FilterInputStream {
    long[][] ranges = null;

    int range = default;

    long position;

    /// <summary>
    /// Reads only the given parts of a stream. Reading throws an <see cref="IOException"/> if the
    /// stream ends before the last part does.
    /// </summary>
    /// <param name="in">The stream, at the position that the offsets count from.</param>
    /// <param name="byteRange">The offset and the length of each part, in ascending order.</param>
    /// <exception cref="IOException">
    /// If a value is negative or has no pair, or if a part starts before the previous one ends.
    /// </exception>
    public COSFilterInputStream(Stream @in, int[] byteRange) : base(@in) {
        this.position = 0;

        CalculateRanges(byteRange);
    }

    public COSFilterInputStream(byte[] @in, int[] byteRange)
        : this(JavaCompat.NewMemoryStream(@in), byteRange) { }

    internal override int Read() {
        if (!FindData()) {
            return -1;
        }
        var result = base.Read();
        if (result < 0) {
            throw EndOfData();
        }
        this.position++;
        return result;
    }

    internal override int ReadBytes(byte[] b) {
        return ReadBytes(b, 0, b.Length);
    }

    internal override int ReadBytes(byte[] b, int off, int len) {
        if (len == 0) {
            return 0;
        }
        if (!FindData()) {
            return -1;
        }
        var bytesRead = base.ReadBytes(b, off, (int)Math.Min(len, Remaining));
        if (bytesRead < 0) {
            throw EndOfData();
        }
        this.position += bytesRead;
        return bytesRead;
    }

    public virtual byte[] ToByteArray() {
        return IOUtils.ToByteArray(this);
    }

    void CalculateRanges(int[] byteRange) {
        if (byteRange.Length % 2 != 0) {
            throw new IOException($"Invalid byte range: {byteRange.Length} values are not pairs");
        }
        this.ranges = new long[byteRange.Length / 2][];
        long previousEnd = 0;
        for (int i = 0; i < this.ranges.Length; i++) {
            long start = byteRange[i * 2];
            long length = byteRange[i * 2 + 1];
            if (start < previousEnd || length < 0) {
                throw new IOException(
                    $"Invalid byte range: offset {start} with length {length} is negative or starts before {previousEnd}"
                );
            }
            previousEnd = start + length;
            this.ranges[i] = new long[] { start, previousEnd };
        }
        this.range = -1;
    }

    IOException EndOfData() =>
        new IOException(
            $"The data ends at {this.position}, inside the byte range {JavaCompat.ArrayToString(this.ranges[this.range])}"
        );

    // Moves to the next range that has bytes left.
    bool FindData() {
        while (this.range == -1 || Remaining <= 0) {
            if (!NextRange()) {
                return false;
            }
        }
        return true;
    }

    long Remaining => this.ranges[this.range][1] - this.position;

    bool NextRange() {
        if (this.range + 1 < this.ranges.Length) {
            this.range++;
            while (this.position < this.ranges[this.range][0]) {
                var skipped = base.Skip(this.ranges[this.range][0] - this.position);
                if (skipped == 0) {
                    throw new IOException(
                        $"FilterInputStream.skip() returns 0, range: {JavaCompat.ArrayToString(this.ranges[this.range])}"
                    );
                }
                this.position += skipped;
            }
            return true;
        } else {
            return false;
        }
    }
}
