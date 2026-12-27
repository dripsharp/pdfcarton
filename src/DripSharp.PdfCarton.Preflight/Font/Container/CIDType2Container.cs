// Mechanically translated from: org/apache/pdfbox/preflight/font/container/CIDType2Container.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.PdModel.Font;

namespace DripSharp.PdfCarton.Preflight.Font.Container;

public class CIDType2Container : FontContainer<PDCIDFontType2> {
    public CIDType2Container(PDCIDFontType2 font) : base(font) { }

    public override bool HasGlyph(int code) {
        return base.Font.CodeToGID(code) != 0;
    }
}
