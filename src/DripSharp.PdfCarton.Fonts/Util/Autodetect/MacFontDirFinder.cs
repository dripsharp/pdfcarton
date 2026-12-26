// Mechanically translated from: org/apache/fontbox/util/autodetect/MacFontDirFinder.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Fonts.Util.Autodetect;

public class MacFontDirFinder : NativeFontDirFinder {
    protected internal override string[] SearchableDirectories =>
        new string[] {
            $"{JavaCompat.GetProperty("user.home")}/Library/Fonts/",
            "/Library/Fonts/",
            "/System/Library/Fonts/",
            "/Network/Library/Fonts/",
        };
}
