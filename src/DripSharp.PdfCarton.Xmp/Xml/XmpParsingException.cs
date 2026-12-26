// Mechanically translated from: org/apache/xmpbox/xml/XmpParsingException.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Xmp.Xml;

public class XmpParsingException : Exception {
    readonly XmpErrorType errorType = null;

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

public sealed class XmpErrorType {
    [JavaEnumName("Undefined")]
    [JavaEnumOrdinal(0)]
    public static readonly XmpErrorType Undefined = new XmpErrorType();

    [JavaEnumName("Configuration")]
    [JavaEnumOrdinal(1)]
    public static readonly XmpErrorType Configuration = new XmpErrorType();

    [JavaEnumName("XpacketBadStart")]
    [JavaEnumOrdinal(2)]
    public static readonly XmpErrorType XpacketBadStart = new XmpErrorType();

    [JavaEnumName("XpacketBadEnd")]
    [JavaEnumOrdinal(3)]
    public static readonly XmpErrorType XpacketBadEnd = new XmpErrorType();

    [JavaEnumName("NoRootElement")]
    [JavaEnumOrdinal(4)]
    public static readonly XmpErrorType NoRootElement = new XmpErrorType();

    [JavaEnumName("NoSchema")]
    [JavaEnumOrdinal(5)]
    public static readonly XmpErrorType NoSchema = new XmpErrorType();

    [JavaEnumName("InvalidPdfaSchema")]
    [JavaEnumOrdinal(6)]
    public static readonly XmpErrorType InvalidPdfaSchema = new XmpErrorType();

    [JavaEnumName("NoType")]
    [JavaEnumOrdinal(7)]
    public static readonly XmpErrorType NoType = new XmpErrorType();

    [JavaEnumName("InvalidType")]
    [JavaEnumOrdinal(8)]
    public static readonly XmpErrorType InvalidType = new XmpErrorType();

    [JavaEnumName("Format")]
    [JavaEnumOrdinal(9)]
    public static readonly XmpErrorType Format = new XmpErrorType();

    [JavaEnumName("NoValueType")]
    [JavaEnumOrdinal(10)]
    public static readonly XmpErrorType NoValueType = new XmpErrorType();

    [JavaEnumName("RequiredProperty")]
    [JavaEnumOrdinal(11)]
    public static readonly XmpErrorType RequiredProperty = new XmpErrorType();

    [JavaEnumName("InvalidPrefix")]
    [JavaEnumOrdinal(12)]
    public static readonly XmpErrorType InvalidPrefix = new XmpErrorType();

    XmpErrorType() { }

    public static XmpErrorType[] Values() => JavaCompat.EnumValues<XmpErrorType>();

    public static XmpErrorType ValueOf(string name) => JavaCompat.EnumValueOf<XmpErrorType>(name);

    public override string ToString() => JavaCompat.EnumName(this);
}
