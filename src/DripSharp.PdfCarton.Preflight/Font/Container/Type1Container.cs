// Mechanically translated from: org/apache/pdfbox/preflight/font/container/Type1Container.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.PdModel.Font;

namespace DripSharp.PdfCarton.Preflight.Font.Container;

public class Type1Container : FontContainer<PDSimpleFont> {
    public Type1Container(PDSimpleFont font) : base(font) { }

    public override bool HasGlyph(int code) {
        if (base.Font.IsEmbedded) {
            var name = base.Font.Encoding.GetName(code);
            return base.Font.FontBoxFont.HasGlyph(name);
        }
        return false;
    }
}
