// Mechanically translated from: org/apache/pdfbox/preflight/font/util/GlyphDetail.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
namespace DripSharp.PdfCarton.Preflight.Font.Util;

public class GlyphDetail {
    readonly int code = default;

    readonly GlyphException exception = null;

    public GlyphDetail(int code) {
        this.code = code;
        this.exception = null;
    }

    public GlyphDetail(int code, GlyphException error) {
        this.code = code;
        this.exception = error;
    }

    public virtual void ThrowExceptionIfNotValid() {
        if (this.exception != null) {
            throw this.exception;
        }
    }

    public virtual int Code => this.code;
}
