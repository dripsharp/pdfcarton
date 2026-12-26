// Mechanically translated from: org/apache/pdfbox/preflight/content/ContentStreamException.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using DripSharp.PdfCarton.Preflight.Exceptions;

namespace DripSharp.PdfCarton.Preflight.Content;

public class ContentStreamException : ValidationException {
    string errorCode;

    public ContentStreamException(string arg0, Exception arg1) : base(arg0) {
        this.errorCode = "";
    }

    public ContentStreamException(string arg0) : base(arg0) {
        this.errorCode = "";
    }

    public ContentStreamException(Exception arg0) : base(arg0.Message) {
        this.errorCode = "";
    }

    public virtual string ErrorCode {
        get => this.errorCode;
        set => this.errorCode = value;
    }
}
