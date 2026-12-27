// Mechanically translated from: org/apache/pdfbox/preflight/font/CIDType0FontValidator.java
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

public class CIDType0FontValidator : DescendantFontValidator<CIDType0Container> {
    public CIDType0FontValidator(PreflightContext context, PDCIDFontType0 font)
        : base(context, font, new CIDType0Container(font)) { }

    protected internal override void CheckCIDToGIDMap(COSBase ctog) {
        CheckCIDToGIDMap(ctog, false);
    }

    protected internal override void CreateFontDescriptorHelper() {
        this.DescriptorHelper =
            new CIDType0DescriptorHelper(base.Context, base.Font, base.fontContainer);
    }
}
