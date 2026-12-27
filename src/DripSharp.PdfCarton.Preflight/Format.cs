// Mechanically translated from: org/apache/pdfbox/preflight/Format.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;

namespace DripSharp.PdfCarton.Preflight;

public enum Format {
    PdfA1b,
    PdfA1a,
}

public static class FormatExtensions {
    /// <summary>The name of the standard, such as "PDF/A1-b".</summary>
    public static string GetName(this Format format) => format switch {
        Format.PdfA1b => "PDF/A1-b",
        Format.PdfA1a => "PDF/A1-a",
        _ => throw new ArgumentOutOfRangeException(nameof(format), format, null),
    };
}
