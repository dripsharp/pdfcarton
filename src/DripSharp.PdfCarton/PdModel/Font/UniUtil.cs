// Mechanically translated from: org/apache/pdfbox/pdmodel/font/UniUtil.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Font;

sealed class UniUtil {
    UniUtil() { }

    internal static string GetUniNameOfCodePoint(int codePoint) {
        var hex = JavaCompat.ToStringRadix(codePoint, 16).ToUpperInvariant();
        switch (hex.Length) {
            case var __case_37_18_0 when __case_37_18_0 == 1:
                return $"uni000{hex}";
            case var __case_39_18_0 when __case_39_18_0 == 2:
                return $"uni00{hex}";
            case var __case_41_18_0 when __case_41_18_0 == 3:
                return $"uni0{hex}";
            default:
                return $"uni{hex}";
        }
    }
}
