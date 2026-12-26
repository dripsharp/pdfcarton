// Mechanically translated from: org/apache/xmpbox/type/BadFieldValueException.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;

namespace DripSharp.PdfCarton.Xmp.Types;

public class BadFieldValueException : Exception {
    internal const long serialVersionUID = 8100277682314632644L;

    public BadFieldValueException(string message) : base(message) { }

    public BadFieldValueException(string message, Exception cause) : base(message, cause) { }
}
