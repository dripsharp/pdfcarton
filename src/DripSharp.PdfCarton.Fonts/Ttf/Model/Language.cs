// Mechanically translated from: org/apache/fontbox/ttf/model/Language.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Fonts.Ttf.Model;

public sealed class Language {
    [JavaEnumName("BENGALI")]
    [JavaEnumOrdinal(0)]
    public static readonly Language Bengali = new Language(new string[] { "bng2", "beng" });

    [JavaEnumName("DEVANAGARI")]
    [JavaEnumOrdinal(1)]
    public static readonly Language Devanagari = new Language(new string[] { "dev2", "deva" });

    [JavaEnumName("GUJARATI")]
    [JavaEnumOrdinal(2)]
    public static readonly Language Gujarati = new Language(new string[] { "gjr2", "gujr" });

    [JavaEnumName("LATIN")]
    [JavaEnumOrdinal(3)]
    public static readonly Language Latin = new Language(new string[] { "latn" });

    [JavaEnumName("DFLT")]
    [JavaEnumOrdinal(4)]
    public static readonly Language Dflt = new Language(new string[] { "DFLT" });

    [JavaEnumName("UNSPECIFIED")]
    [JavaEnumOrdinal(5)]
    public static readonly Language Unspecified = new Language(new string[0]);

    readonly string[] scriptNames = null;

    Language(string[] scriptNames) {
        this.scriptNames = scriptNames;
    }

    public string[] ScriptNames => this.scriptNames;

    public static Language[] Values() => JavaCompat.EnumValues<Language>();

    public static Language ValueOf(string name) => JavaCompat.EnumValueOf<Language>(name);

    public override string ToString() => JavaCompat.EnumName(this);
}
