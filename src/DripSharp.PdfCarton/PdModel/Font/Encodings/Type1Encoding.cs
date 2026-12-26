// Mechanically translated from: org/apache/pdfbox/pdmodel/font/encoding/Type1Encoding.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Fonts.Afm;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Font.Encodings;

public class Type1Encoding : Encoding {
    public static Type1Encoding FromFontBox(Fonts.Encodings.Encoding encoding) {
        var codeToName = encoding.CodeToNameMap;
        var enc = new Type1Encoding();
        JavaCompat.ForEach(codeToName, enc.Add);
        return enc;
    }

    public Type1Encoding() { }

    public Type1Encoding(FontMetrics fontMetrics) {
        foreach (var nextMetric in fontMetrics.CharMetrics) {
            Add(nextMetric.CharacterCode, nextMetric.Name);
        }
    }

    public override COSBase COSObject => null;

    public override string EncodingName => "built-in (Type 1)";
}
