// Mechanically translated from: org/apache/pdfbox/preflight/font/TrueTypeFontValidator.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Font;
using DripSharp.PdfCarton.PdModel.Font.Encodings;
using DripSharp.PdfCarton.Preflight.Font.Container;
using DripSharp.PdfCarton.Preflight.Font.Descriptor;

namespace DripSharp.PdfCarton.Preflight.Font;

public class TrueTypeFontValidator : SimpleFontValidator<TrueTypeContainer> {
    public TrueTypeFontValidator(PreflightContext context, PDTrueTypeFont font)
        : base(context, font, font.COSObject, new TrueTypeContainer(font)) { }

    protected internal override void CreateFontDescriptorHelper() {
        this.DescriptorHelper = new TrueTypeDescriptorHelper(
            base.Context,
            (PDTrueTypeFont)base.Font,
            base.fontContainer
        );
    }

    protected internal override void CheckEncoding() {
        var ttFont = (PDTrueTypeFont)base.Font;
        var fd = ttFont.FontDescriptor;
        if (fd != null) {
            if (fd.IsNonSymbolic) {
                var encodingValue = ttFont.Encoding;
                if (!(encodingValue is MacRomanEncoding || encodingValue is WinAnsiEncoding)) {
                    this.fontContainer.Push(
                        new ValidationResult.ValidationError(
                            PreflightConstants.ErrorFontsEncoding,
                            $"{fd.FontName}: The Encoding is invalid for the NonSymbolic TTF"
                        )
                    );
                }
            }
            if (fd.IsSymbolic && base.FontDictionary.GetItem(COSName.Encoding) != null) {
                this.fontContainer.Push(
                    new ValidationResult.ValidationError(
                        PreflightConstants.ErrorFontsEncoding,
                        $"{fd.FontName}: The Encoding should be missing for the Symbolic TTF"
                    )
                );
            }
        }
    }
}
