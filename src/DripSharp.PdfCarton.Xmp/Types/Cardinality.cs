// Mechanically translated from: org/apache/xmpbox/type/Cardinality.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable

namespace DripSharp.PdfCarton.Xmp.Types;

public enum Cardinality {
    Simple,
    Bag,
    Seq,
    Alt,
}

public static class CardinalityExtensions {
    public static bool IsArray(this Cardinality cardinality) => cardinality != Cardinality.Simple;
}
