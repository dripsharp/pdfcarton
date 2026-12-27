// Mechanically translated from: org/apache/pdfbox/filter/CryptFilter.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.IO;
using DripSharp.PdfCarton.Cos;

namespace DripSharp.PdfCarton.Filters;

sealed class CryptFilter : Filter {
    public override DecodeResult Decode(
        Stream encoded,
        Stream decoded,
        COSDictionary parameters,
        int index
    ) {
        var encryptionName = parameters.GetCOSName(COSName.Name);
        if (encryptionName == null || encryptionName.Equals(COSName.Identity)) {
            Filter identityFilter = new IdentityFilter();
            identityFilter.Decode(encoded, decoded, parameters, index);
            return new DecodeResult(parameters);
        }
        throw new IOException($"Unsupported crypt filter {encryptionName.Value}");
    }

    public override void Encode(Stream input, Stream encoded, COSDictionary parameters) {
        var encryptionName = parameters.GetCOSName(COSName.Name);
        if (encryptionName == null || encryptionName.Equals(COSName.Identity)) {
            Filter identityFilter = new IdentityFilter();
            identityFilter.Encode(input, encoded, parameters);
        } else {
            throw new IOException($"Unsupported crypt filter {encryptionName.Value}");
        }
    }
}
