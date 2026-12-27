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
    int[][] ranges = null;

    int range = default;

    long position;

    public COSFilterInputStream(Stream @in, int[] byteRange) : base(@in) {
        this.position = 0;

        CalculateRanges(byteRange);
    }

    public COSFilterInputStream(byte[] @in, int[] byteRange)
        : this(JavaCompat.NewMemoryStream(@in), byteRange) { }

    internal override int Read() {
        if ((this.range == -1 || Remaining <= 0) && !NextRange()) {
            return -1;
        }
        var result = base.Read();
        this.position++;
        return result;
    }

    internal override int ReadBytes(byte[] b) {
        return ReadBytes(b, 0, b.Length);
    }

    internal override int ReadBytes(byte[] b, int off, int len) {
        if ((this.range == -1 || Remaining <= 0) && !NextRange()) {
            return -1;
        }
        var bytesRead = base.ReadBytes(b, off, (int)Math.Min(len, Remaining));
        this.position += bytesRead;
        return bytesRead;
    }

    public virtual byte[] ToByteArray() {
        return IOUtils.ToByteArray(this);
    }

    void CalculateRanges(int[] byteRange) {
        this.ranges = new int[(byteRange.Length / 2)][];
        for (int i = 0; i < byteRange.Length / 2; i++) {
            this.ranges[i] = new int[] {
                byteRange[i * 2],
                byteRange[i * 2] + byteRange[i * 2 + 1],
            };
        }
        this.range = -1;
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
