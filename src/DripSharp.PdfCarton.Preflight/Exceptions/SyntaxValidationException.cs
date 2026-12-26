// Mechanically translated from: org/apache/pdfbox/preflight/exception/SyntaxValidationException.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;

namespace DripSharp.PdfCarton.Preflight.Exceptions;

public class SyntaxValidationException : ValidationException {
    readonly ValidationResult result = null;

    public SyntaxValidationException(string message, Exception cause, ValidationResult result)
        : base(message, cause) {
        this.result = result;
    }

    public SyntaxValidationException(string message, ValidationResult result) : base(message) {
        this.result = result;
    }

    public SyntaxValidationException(Exception cause, ValidationResult result) : base(cause) {
        this.result = result;
    }

    public virtual ValidationResult Result => this.result;
}
