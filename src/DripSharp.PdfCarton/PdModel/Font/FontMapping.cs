// Mechanically translated from: org/apache/pdfbox/pdmodel/font/FontMapping.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Fonts;

namespace DripSharp.PdfCarton.PdModel.Font;

public class FontMapping<T>
    where T : IFontBoxFont {
    readonly T font = default;

    readonly bool isFallback = default;

    public FontMapping(T font, bool isFallback) {
        this.font = font;
        this.isFallback = isFallback;
    }

    public virtual T Font => this.font;

    public virtual bool IsFallback => this.isFallback;
}
