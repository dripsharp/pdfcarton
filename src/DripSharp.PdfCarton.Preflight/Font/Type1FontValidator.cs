// Mechanically translated from: org/apache/pdfbox/preflight/font/Type1FontValidator.java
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

public class Type1FontValidator : SimpleFontValidator<Type1Container> {
    public Type1FontValidator(PreflightContext context, PDSimpleFont font)
        : base(context, font, font.COSObject, new Type1Container(font)) { }

    protected internal override void CreateFontDescriptorHelper() {
        base.DescriptorHelper =
            new Type1DescriptorHelper(base.Context, (PDSimpleFont)base.Font, base.fontContainer);
    }

    protected internal override void CheckEncoding() {
        var encoding = base.FontDictionary.GetDictionaryObject(COSName.Encoding);
        if (encoding != null) {
            if (encoding is COSName) {
                var encodingName = (COSName)encoding;
                if (!(encodingName.Equals(COSName.MacRomanEncoding)
                    || encodingName.Equals(COSName.MacExpertEncoding)
                    || encodingName.Equals(COSName.WinAnsiEncoding)
                    || encodingName.Equals(COSName.PdfDocEncoding)
                    || encodingName.Equals(COSName.StandardEncoding)
                )) {
                    base.fontContainer.Push(
                        new ValidationResult.ValidationError(PreflightConstants.ErrorFontsEncoding)
                    );
                }
            } else {
                if (encoding is not COSDictionary) {
                    base.fontContainer.Push(
                        new ValidationResult.ValidationError(PreflightConstants.ErrorFontsEncoding)
                    );
                }
            }
        }
    }
}
