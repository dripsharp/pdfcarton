// Mechanically translated from: org/apache/pdfbox/filter/ASCII85Filter.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.IO;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.IO;

namespace DripSharp.PdfCarton.Filters;

sealed class ASCII85Filter : Filter {
    public override DecodeResult Decode(
        Stream encoded,
        Stream decoded,
        COSDictionary parameters,
        int index
    ) {
        using (var @is = new ASCII85InputStream(encoded)) {
            IOUtils.Copy(@is, decoded);
        }
        decoded.Flush();
        return new DecodeResult(parameters);
    }

    public override void Encode(Stream input, Stream encoded, COSDictionary parameters) {
        using (var os = new ASCII85OutputStream(encoded)) {
            IOUtils.Copy(input, os);
        }
        encoded.Flush();
    }
}
