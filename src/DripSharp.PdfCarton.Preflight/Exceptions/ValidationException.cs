// Mechanically translated from: org/apache/pdfbox/preflight/exception/ValidationException.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.IO;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Preflight.Exceptions;

public class ValidationException : IOException {
    internal const long serialVersionUID = -1616141241190424669L;

    protected internal int? pageNumber;

    public ValidationException(string message, Exception cause, int? pageNumber) : base(message) {
        this.pageNumber = null;

        JavaCompat.InitCause(this, cause);
        this.pageNumber = pageNumber;
    }

    public ValidationException(string message, Exception cause) : base(message) {
        this.pageNumber = null;

        JavaCompat.InitCause(this, cause);
    }

    public ValidationException(string message) : base(message) {
        this.pageNumber = null;
    }

    public ValidationException(Exception cause) : base() {
        this.pageNumber = null;

        JavaCompat.InitCause(this, cause);
    }

    public virtual int? PageNumber => this.pageNumber;
}
