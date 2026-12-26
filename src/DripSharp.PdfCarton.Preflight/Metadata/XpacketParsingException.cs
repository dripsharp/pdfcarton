// Mechanically translated from: org/apache/pdfbox/preflight/metadata/XpacketParsingException.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;

namespace DripSharp.PdfCarton.Preflight.Metadata;

public class XpacketParsingException : Exception {
    internal const long serialVersionUID = 1L;

    protected internal ValidationResult.ValidationError error = null;

    public XpacketParsingException(string message, Exception cause) : base(message, cause) { }

    public XpacketParsingException(string message) : base(message) { }

    public XpacketParsingException(string message, ValidationResult.ValidationError error)
        : base(message) {
        this.error = error;
    }

    public virtual ValidationResult.ValidationError Error => this.error;
}
