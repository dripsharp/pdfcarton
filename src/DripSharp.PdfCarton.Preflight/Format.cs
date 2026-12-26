// Mechanically translated from: org/apache/pdfbox/preflight/Format.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Preflight;

public sealed class Format {
    [JavaEnumName("PDF_A1B")]
    [JavaEnumOrdinal(0)]
    public static readonly Format PdfA1b = new Format("PDF/A1-b");

    [JavaEnumName("PDF_A1A")]
    [JavaEnumOrdinal(1)]
    public static readonly Format PdfA1a = new Format("PDF/A1-a");

    readonly string fname = null;

    Format(string name) {
        this.fname = name;
    }

    public string Fname => this.fname;

    public static Format[] Values() => JavaCompat.EnumValues<Format>();

    public static Format ValueOf(string name) => JavaCompat.EnumValueOf<Format>(name);

    public override string ToString() => JavaCompat.EnumName(this);
}
