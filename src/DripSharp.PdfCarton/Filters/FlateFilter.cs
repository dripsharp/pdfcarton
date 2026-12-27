// Mechanically translated from: org/apache/pdfbox/filter/FlateFilter.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.IO;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.IO;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Filters;

sealed class FlateFilter : Filter {
    public override DecodeResult Decode(
        Stream encoded,
        Stream decoded,
        COSDictionary parameters,
        int index
    ) {
        var decodeParams = GetDecodeParams(parameters, index);
        using (var decoderStream = new FlateFilterDecoderStream(encoded)) {
            var wrapPredictor = Predictor.WrapPredictor(decoded, decodeParams);
            IOUtils.Copy(decoderStream, wrapPredictor);
            wrapPredictor.Flush();
        }
        return new DecodeResult(parameters);
    }

    public override void Encode(Stream input, Stream encoded, COSDictionary parameters) {
        var compressionLevel = Filter.GetCompressionLevel();
        var deflater = new JavaDeflater(compressionLevel);
        using (var @out = new JavaDeflaterOutputStream(encoded, deflater)) {
            IOUtils.Copy(input, @out);
        }
        encoded.Flush();
        deflater.End();
    }
}
