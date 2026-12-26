// Mechanically translated from: org/apache/pdfbox/printing/Orientation.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Printing;

public sealed class Orientation {
    [JavaEnumName("AUTO")]
    [JavaEnumOrdinal(0)]
    public static readonly Orientation Auto = new Orientation();

    [JavaEnumName("LANDSCAPE")]
    [JavaEnumOrdinal(1)]
    public static readonly Orientation Landscape = new Orientation();

    [JavaEnumName("PORTRAIT")]
    [JavaEnumOrdinal(2)]
    public static readonly Orientation Portrait = new Orientation();

    [JavaEnumName("REVERSE_LANDSCAPE")]
    [JavaEnumOrdinal(3)]
    public static readonly Orientation ReverseLandscape = new Orientation();

    Orientation() { }

    public static Orientation[] Values() => JavaCompat.EnumValues<Orientation>();

    public static Orientation ValueOf(string name) => JavaCompat.EnumValueOf<Orientation>(name);

    public override string ToString() => JavaCompat.EnumName(this);
}
