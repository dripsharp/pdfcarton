// Mechanically translated from: org/apache/fontbox/cff/CFFEncoding.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Fonts.Encodings;

namespace DripSharp.PdfCarton.Fonts.Cff;

public abstract class CFFEncoding : Encoding {
    internal CFFEncoding() { }

    public virtual void Add(int code, int sid, string name) {
        AddCharacterEncoding(code, name);
    }

    protected internal virtual void Add(int code, int sid) {
        AddCharacterEncoding(code, CFFStandardString.GetName(sid));
    }
}
