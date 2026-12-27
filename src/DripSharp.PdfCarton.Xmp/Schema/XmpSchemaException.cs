// Mechanically translated from: org/apache/xmpbox/schema/XmpSchemaException.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;

namespace DripSharp.PdfCarton.Xmp.Schema;

public class XmpSchemaException : Exception {
    internal const long serialVersionUID = -980712488563404867L;

    public XmpSchemaException(string message) : base(message) { }

    public XmpSchemaException(string message, Exception cause) : base(message, cause) { }
}
