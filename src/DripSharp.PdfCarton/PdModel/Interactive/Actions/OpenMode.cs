// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/action/OpenMode.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Interactive.Actions;

public sealed class OpenMode {
    [JavaEnumName("USER_PREFERENCE")]
    [JavaEnumOrdinal(0)]
    public static readonly OpenMode UserPreference = new OpenMode();

    [JavaEnumName("SAME_WINDOW")]
    [JavaEnumOrdinal(1)]
    public static readonly OpenMode SameWindow = new OpenMode();

    [JavaEnumName("NEW_WINDOW")]
    [JavaEnumOrdinal(2)]
    public static readonly OpenMode NewWindow = new OpenMode();

    OpenMode() { }

    public static OpenMode[] Values() => JavaCompat.EnumValues<OpenMode>();

    public static OpenMode ValueOf(string name) => JavaCompat.EnumValueOf<OpenMode>(name);

    public override string ToString() => JavaCompat.EnumName(this);
}
