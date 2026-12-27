// Mechanically translated from: org/apache/pdfbox/pdmodel/font/FontMapper.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Fonts;
using DripSharp.PdfCarton.Fonts.Ttf;

namespace DripSharp.PdfCarton.PdModel.Font;

public interface IFontMapper {
    public FontMapping<TrueTypeFont> GetTrueTypeFont(
        string baseFont,
        PDFontDescriptor fontDescriptor
    );

    public FontMapping<IFontBoxFont> GetFontBoxFont(
        string baseFont,
        PDFontDescriptor fontDescriptor
    );

    public CIDFontMapping GetCIDFont(
        string baseFont,
        PDFontDescriptor fontDescriptor,
        PDCIDSystemInfo cidSystemInfo
    );
}
