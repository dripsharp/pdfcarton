// Mechanically translated from: org/apache/pdfbox/preflight/font/descriptor/CIDType2DescriptorHelper.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.PdfCarton.PdModel.Font;
using DripSharp.PdfCarton.Preflight.Font.Container;

namespace DripSharp.PdfCarton.Preflight.Font.Descriptor;

public class CIDType2DescriptorHelper : FontDescriptorHelper<CIDType2Container> {
    public CIDType2DescriptorHelper(
        PreflightContext context,
        IPDFontLike font,
        CIDType2Container fontContainer
    )
        : base(context, font, fontContainer) { }

    protected internal virtual void CheckCIDSet(PDFontDescriptor pfDescriptor) {
        if (FontDescriptorHelper<IFontContainer>.IsSubSet(pfDescriptor.FontName)) {
            var cidset = pfDescriptor.COSObject.GetDictionaryObject(COSName.CidSet);
            if (cidset is not COSStream) {
                this.FContainer.Push(
                    new ValidationResult.ValidationError(
                        PreflightConstants.ErrorFontsCidsetMissingForSubset,
                        $"{pfDescriptor.FontName}: The CIDSet entry is missing for the Composite Subset"
                    )
                );
            }
        }
    }

    public override PDStream ExtractFontFile(PDFontDescriptor fontDescriptor) {
        var ff2 = fontDescriptor.FontFile2;
        if (ff2 != null) {
            var stream = ff2.COSObject;
            if (stream == null) {
                this.FContainer.Push(
                    new ValidationResult.ValidationError(
                        PreflightConstants.ErrorFontsFontFilexInvalid,
                        $"{fontDescriptor.FontName}: The FontFile is missing"
                    )
                );
                this.FContainer.NotEmbedded();
            }
        }
        CheckCIDSet(fontDescriptor);
        return ff2;
    }

    protected internal override void ProcessFontFile(
        PDFontDescriptor fontDescriptor,
        PDStream fontFile
    ) {
        if (base.Font.IsDamaged) {
            this.FContainer.Push(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorFontsCidDamaged,
                    $"{base.Font.Name}: The FontFile can't be read"
                )
            );
        }
    }
}
