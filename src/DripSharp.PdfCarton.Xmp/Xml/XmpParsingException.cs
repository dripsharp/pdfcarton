// Mechanically translated from: org/apache/xmpbox/xml/XmpParsingException.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;

namespace DripSharp.PdfCarton.Xmp.Xml;

public class XmpParsingException : Exception {
    readonly XmpErrorType errorType;

    internal const long serialVersionUID = -8843096358184702908L;

    public XmpParsingException(XmpErrorType error, string message, Exception cause)
        : base(message, cause) {
        this.errorType = error;
    }

    public XmpParsingException(XmpErrorType error, string message) : base(message) {
        this.errorType = error;
    }

    public virtual XmpErrorType ErrorType => this.errorType;
}

public enum XmpErrorType {
    Undefined,
    Configuration,
    XpacketBadStart,
    XpacketBadEnd,
    NoRootElement,
    NoSchema,
    InvalidPdfaSchema,
    NoType,
    InvalidType,
    Format,
    NoValueType,
    RequiredProperty,
    InvalidPrefix,
}
