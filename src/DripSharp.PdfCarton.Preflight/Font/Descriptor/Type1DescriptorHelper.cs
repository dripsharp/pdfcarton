// Mechanically translated from: org/apache/pdfbox/preflight/font/descriptor/Type1DescriptorHelper.java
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

public class Type1DescriptorHelper : FontDescriptorHelper<Type1Container> {
    public Type1DescriptorHelper(
        PreflightContext context,
        PDSimpleFont font,
        Type1Container fontContainer
    )
        : base(context, font, fontContainer) { }

    protected internal override bool CheckMandatoryFields(COSDictionary fDescriptor) {
        var result = base.CheckMandatoryFields(fDescriptor);
        if (FontDescriptorHelper<IFontContainer>.IsSubSet(base.FontDescriptor.FontName)) {
            var charsetStr = base.FontDescriptor.CharSet;
            if (charsetStr == null || charsetStr.Length == 0) {
                this.FContainer.Push(
                    new ValidationResult.ValidationError(
                        PreflightConstants.ErrorFontsCharsetMissingForSubset,
                        $"{base.FontDescriptor.FontName}: The Charset entry is missing for the Type1 Subset"
                    )
                );
                result = false;
            }
        }
        return result;
    }

    public override PDStream ExtractFontFile(PDFontDescriptor fontDescriptor) {
        var ff1 = fontDescriptor.FontFile;
        var ff3 = fontDescriptor.FontFile3;
        if (ff1 != null) {
            var stream = ff1.COSObject;
            if (stream == null) {
                this.FContainer.Push(
                    new ValidationResult.ValidationError(
                        PreflightConstants.ErrorFontsFontFilexInvalid,
                        $"{fontDescriptor.FontName}: The FontFile is missing"
                    )
                );
                this.FContainer.NotEmbedded();
                return null;
            }
            var hasLength1 = stream.GetInt(COSName.Length1) > 0;
            var hasLength2 = stream.GetInt(COSName.Length2) > 0;
            var hasLength3 = stream.GetInt(COSName.Length3) >= 0;
            if (!(hasLength1 && hasLength2 && hasLength3)) {
                this.FContainer.Push(
                    new ValidationResult.ValidationError(
                        PreflightConstants.ErrorFontsFontFilexInvalid,
                        $"{fontDescriptor.FontName}: The FontFile is invalid"
                    )
                );
                return null;
            }
            return ff1;
        } else {
            return ff3;
        }
    }

    protected internal override void ProcessFontFile(
        PDFontDescriptor fontDescriptor,
        PDStream fontFile
    ) {
        if (base.Font.IsDamaged) {
            this.FContainer.Push(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorFontsType1Damaged,
                    $"{this.Font.Name}: The FontFile can't be read"
                )
            );
        }
    }
}
