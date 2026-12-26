// Mechanically translated from: org/apache/pdfbox/rendering/RenderDestination.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Rendering;

public sealed class RenderDestination {
    [JavaEnumName("EXPORT")]
    [JavaEnumOrdinal(0)]
    public static readonly RenderDestination Export = new RenderDestination();

    [JavaEnumName("VIEW")]
    [JavaEnumOrdinal(1)]
    public static readonly RenderDestination View = new RenderDestination();

    [JavaEnumName("PRINT")]
    [JavaEnumOrdinal(2)]
    public static readonly RenderDestination Print = new RenderDestination();

    RenderDestination() { }

    public static RenderDestination[] Values() => JavaCompat.EnumValues<RenderDestination>();

    public static RenderDestination ValueOf(string name) =>
        JavaCompat.EnumValueOf<RenderDestination>(name);

    public override string ToString() => JavaCompat.EnumName(this);
}
