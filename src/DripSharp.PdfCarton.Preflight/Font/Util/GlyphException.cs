// Mechanically translated from: org/apache/pdfbox/preflight/font/util/GlyphException.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;

namespace DripSharp.PdfCarton.Preflight.Font.Util;

public class GlyphException : Exception {
    readonly string errorCode = null;

    readonly int invalidCid = default;

    public GlyphException(string errorCode, int cid) : base() {
        this.errorCode = errorCode;
        this.invalidCid = cid;
    }

    public GlyphException(string errorCode, int cid, string message) : base(message) {
        this.errorCode = errorCode;
        this.invalidCid = cid;
    }

    public GlyphException(string errorCode, int cid, string message, Exception cause)
        : base(message, cause) {
        this.errorCode = errorCode;
        this.invalidCid = cid;
    }

    public virtual string ErrorCode => this.errorCode;

    public virtual int InvalidCid => this.invalidCid;
}
