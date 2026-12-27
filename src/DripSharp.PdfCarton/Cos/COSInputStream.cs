// Mechanically translated from: org/apache/pdfbox/cos/COSInputStream.java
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

public sealed class COSInputStream : FilterInputStream {
    internal static COSInputStream Create(
        IList<Filter> filters,
        COSDictionary parameters,
        Stream @in,
        DecodeOptions options,
        long imageBytes = 0
    ) {
        if (filters.Count == 0) {
            return new COSInputStream(@in, (DecodeResult)null);
        }
        IList<DecodeResult> results = new List<DecodeResult>(filters.Count);
        var decoded = Filter.Decode(@in, filters, parameters, options, results, imageBytes);
        if (results.Count == 0) {
            return new COSInputStream(@in, (DecodeResult)null);
        }
        return new COSInputStream(new RandomAccessInputStream(decoded), results[results.Count - 1]);
    }

    readonly DecodeResult decodeResult = null;

    COSInputStream(Stream input, DecodeResult decodeResult) : base(input) {
        this.decodeResult = decodeResult;
    }

    public DecodeResult GetDecodeResult() {
        if (this.decodeResult == null) {
            return DecodeResult.CreateDefault();
        }
        return this.decodeResult;
    }
}
