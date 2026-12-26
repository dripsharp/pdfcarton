// Mechanically translated from: org/apache/xmpbox/xml/XmpSerializationException.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;

namespace DripSharp.PdfCarton.Xmp.Xml;

public class XmpSerializationException : Exception {
    internal const long serialVersionUID = -3495894314480173555L;

    public XmpSerializationException(string message) : base(message) { }

    public XmpSerializationException(string message, Exception cause) : base(message, cause) { }
}
