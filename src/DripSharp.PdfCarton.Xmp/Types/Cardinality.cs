// Mechanically translated from: org/apache/xmpbox/type/Cardinality.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Xmp.Types;

public sealed class Cardinality {
    [JavaEnumName("Simple")]
    [JavaEnumOrdinal(0)]
    public static readonly Cardinality Simple = new Cardinality(false);

    [JavaEnumName("Bag")]
    [JavaEnumOrdinal(1)]
    public static readonly Cardinality Bag = new Cardinality(true);

    [JavaEnumName("Seq")]
    [JavaEnumOrdinal(2)]
    public static readonly Cardinality Seq = new Cardinality(true);

    [JavaEnumName("Alt")]
    [JavaEnumOrdinal(3)]
    public static readonly Cardinality Alt = new Cardinality(true);

    readonly bool array = default;

    Cardinality(bool a) {
        this.array = a;
    }

    public bool IsArray => this.array;

    public static Cardinality[] Values() => JavaCompat.EnumValues<Cardinality>();

    public static Cardinality ValueOf(string name) => JavaCompat.EnumValueOf<Cardinality>(name);

    public override string ToString() => JavaCompat.EnumName(this);
}
