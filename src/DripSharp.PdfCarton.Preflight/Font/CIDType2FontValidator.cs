// Mechanically translated from: org/apache/pdfbox/preflight/font/CIDType2FontValidator.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Font;
using DripSharp.PdfCarton.Preflight.Font.Container;
using DripSharp.PdfCarton.Preflight.Font.Descriptor;

namespace DripSharp.PdfCarton.Preflight.Font;

public class CIDType2FontValidator : DescendantFontValidator<CIDType2Container> {
    public CIDType2FontValidator(PreflightContext context, PDCIDFontType2 font)
        : base(context, font, new CIDType2Container(font)) { }

    protected internal override void CheckCIDToGIDMap(COSBase ctog) {
        CheckCIDToGIDMap(ctog, true);
    }

    protected internal override void CreateFontDescriptorHelper() {
        this.DescriptorHelper =
            new CIDType2DescriptorHelper(base.Context, base.Font, base.fontContainer);
    }
}
