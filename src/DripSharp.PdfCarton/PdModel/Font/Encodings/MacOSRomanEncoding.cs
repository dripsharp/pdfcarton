// Mechanically translated from: org/apache/pdfbox/pdmodel/font/encoding/MacOSRomanEncoding.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Font.Encodings;

public class MacOSRomanEncoding : MacRomanEncoding {
    static readonly object[][] MAC_OS_ROMAN_ENCODING_TABLE;

    public static new readonly MacOSRomanEncoding Instance;

    public MacOSRomanEncoding() {
        foreach (var encodingEntry in MAC_OS_ROMAN_ENCODING_TABLE) {
            Add(
                ((int?)encodingEntry[Encoding.CharCode]).Value,
                JavaCompat.StringValueOf(encodingEntry[Encoding.CharName])
            );
        }
    }

    public override COSBase COSObject => null;

    static MacOSRomanEncoding() {
        MAC_OS_ROMAN_ENCODING_TABLE = new object[][] {
            new object[] { 173, "notequal" },
            new object[] { 176, "infinity" },
            new object[] { 178, "lessequal" },
            new object[] { 179, "greaterequal" },
            new object[] { 182, "partialdiff" },
            new object[] { 183, "summation" },
            new object[] { 184, "product" },
            new object[] { 185, "pi" },
            new object[] { 186, "integral" },
            new object[] { 189, "Omega" },
            new object[] { 195, "radical" },
            new object[] { 197, "approxequal" },
            new object[] { 198, "Delta" },
            new object[] { 215, "lozenge" },
            new object[] { 219, "Euro" },
            new object[] { 240, "apple" },
        };
        Instance = new MacOSRomanEncoding();
    }
}
