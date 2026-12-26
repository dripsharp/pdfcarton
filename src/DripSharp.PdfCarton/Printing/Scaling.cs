// Mechanically translated from: org/apache/pdfbox/printing/Scaling.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Printing;

public sealed class Scaling {
    [JavaEnumName("ACTUAL_SIZE")]
    [JavaEnumOrdinal(0)]
    public static readonly Scaling ActualSize = new Scaling();

    [JavaEnumName("SHRINK_TO_FIT")]
    [JavaEnumOrdinal(1)]
    public static readonly Scaling ShrinkToFit = new Scaling();

    [JavaEnumName("STRETCH_TO_FIT")]
    [JavaEnumOrdinal(2)]
    public static readonly Scaling StretchToFit = new Scaling();

    [JavaEnumName("SCALE_TO_FIT")]
    [JavaEnumOrdinal(3)]
    public static readonly Scaling ScaleToFit = new Scaling();

    Scaling() { }

    public static Scaling[] Values() => JavaCompat.EnumValues<Scaling>();

    public static Scaling ValueOf(string name) => JavaCompat.EnumValueOf<Scaling>(name);

    public override string ToString() => JavaCompat.EnumName(this);
}
