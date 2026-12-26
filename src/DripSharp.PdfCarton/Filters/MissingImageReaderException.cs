// Mechanically translated from: org/apache/pdfbox/filter/MissingImageReaderException.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.IO;

namespace DripSharp.PdfCarton.Filters;

public class MissingImageReaderException : IOException {
    internal const long serialVersionUID = 1L;

    public MissingImageReaderException(string message) : base(message) { }
}
