// Mechanically translated from: org/apache/fontbox/util/autodetect/UnixFontDirFinder.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Fonts.Util.Autodetect;

public class UnixFontDirFinder : NativeFontDirFinder {
    protected internal override string[] SearchableDirectories =>
        new string[] {
            $"{JavaCompat.GetProperty("user.home")}/.fonts",
            "/usr/local/fonts",
            "/usr/local/share/fonts",
            "/usr/share/fonts",
            "/usr/X11R6/lib/X11/fonts",
            "/usr/share/X11/fonts",
        };
}
