// Mechanically translated from: org/apache/pdfbox/pdfwriter/compress/CompressParameters.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;

namespace DripSharp.PdfCarton.PdfWriter.Compress;

public class CompressParameters {
    public static readonly CompressParameters DefaultCompression;

    public static readonly CompressParameters NoCompression;

    public const int DefaultObjectStreamSize = 200;

    readonly int objectStreamSize = default;

    public CompressParameters() : this(DefaultObjectStreamSize) { }

    public CompressParameters(int objectStreamSize) {
        if (objectStreamSize < 0) {
            throw new ArgumentException("Object stream size can't be a negative value");
        }
        this.objectStreamSize = objectStreamSize;
    }

    public virtual int ObjectStreamSize => this.objectStreamSize;

    public virtual bool IsCompress => this.objectStreamSize > 0;

    static CompressParameters() {
        DefaultCompression = new CompressParameters();
        NoCompression = new CompressParameters(0);
    }
}
