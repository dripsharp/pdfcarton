// Mechanically translated from: org/apache/pdfbox/cos/COSOutputStream.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using System.IO;
using DripSharp.PdfCarton.Filters;
using DripSharp.PdfCarton.IO;

namespace DripSharp.PdfCarton.Cos;

public sealed class COSOutputStream : FilterOutputStream {
    readonly IList<Filter> filters = null;

    readonly COSDictionary parameters = null;

    readonly IRandomAccessStreamCache streamCache = null;

    IRandomAccess buffer = null;

    internal COSOutputStream(
        IList<Filter> filters,
        COSDictionary parameters,
        Stream output,
        IRandomAccessStreamCache streamCache
    )
        : base(output) {
        this.filters = filters;
        this.parameters = parameters;
        this.streamCache = streamCache;
        this.buffer = filters.Count == 0 ? (IRandomAccess)null : streamCache.CreateBuffer();
    }

    internal override void Write(byte[] b) {
        Write(b, 0, b.Length);
    }

    public override void Write(byte[] b, int off, int len) {
        if (this.buffer != null) {
            this.buffer.Write(b, off, len);
        } else {
            base.Write(b, off, len);
        }
    }

    internal override void Write(int b) {
        if (this.buffer != null) {
            this.buffer.Write(b);
        } else {
            base.Write(b);
        }
    }

    public override void Flush() {
        if (this.buffer == null) {
            base.Flush();
        }
    }

    public override void Dispose() {
        try {
            if (this.buffer != null) {
                try {
                    for (int i = this.filters.Count - 1; i >= 0; i--) {
                        using (Stream unfilteredIn = new RandomAccessInputStream(this.buffer)) {
                            if (i == 0) {
                                this.filters[i].Encode(unfilteredIn, @out, this.parameters, i);
                            } else {
                                var filteredBuffer = this.streamCache.CreateBuffer();
                                try {
                                    using (Stream filteredOut =
                                        new RandomAccessOutputStream(filteredBuffer)
                                    ) {
                                        this.filters[i]
                                            .Encode(unfilteredIn, filteredOut, this.parameters, i);
                                    }
                                } finally {
                                    this.buffer.Dispose();
                                    this.buffer = filteredBuffer;
                                }
                            }
                        }
                    }
                } finally {
                    this.buffer.Dispose();
                    this.buffer = null;
                }
            }
        } finally {
            base.Dispose();
        }
    }
}
