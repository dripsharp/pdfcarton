// Mechanically translated from: org/apache/fontbox/ttf/model/Language.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable

namespace DripSharp.PdfCarton.Fonts.Ttf.Model;

public enum Language {
    Bengali,
    Devanagari,
    Gujarati,
    Latin,
    Dflt,
    Unspecified,
}

public static class LanguageExtensions {
    /// <summary>The OpenType script tags of the language, the preferred one first.</summary>
    public static string[] GetScriptNames(this Language language) => language switch {
        Language.Bengali => ["bng2", "beng"],
        Language.Devanagari => ["dev2", "deva"],
        Language.Gujarati => ["gjr2", "gujr"],
        Language.Latin => ["latn"],
        Language.Dflt => ["DFLT"],
        _ => [],
    };
}
