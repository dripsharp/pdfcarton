// Mechanically translated from: org/apache/pdfbox/preflight/process/reflect/FontValidationProcess.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.PdModel.Font;
using DripSharp.PdfCarton.Preflight.Font;

namespace DripSharp.PdfCarton.Preflight.Process.Reflect;

public class FontValidationProcess : AbstractProcess {
    public override void Validate(PreflightContext context) {
        var vPath = context.ValidationPath;
        if (vPath.IsEmpty) {
            return;
        }
        if (!vPath.IsExpectedType(typeof(PDFont))) {
            context.AddValidationError(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorFontsInvalidData,
                    "Font validation process needs at least one PDFont object"
                )
            );
        } else {
            var font = (PDFont)vPath.Peek();
            var fontContainer = context.GetFontContainer(font.COSObject);
            if (fontContainer == null) {
                var validator = GetFontValidator(context, font);
                if (validator != null) {
                    validator.Validate();
                }
            }
        }
    }

    protected internal virtual IFontValidator GetFontValidator(
        PreflightContext context,
        PDFont font
    ) {
        var subtype = font.SubType;
        if (PreflightConstants.FontDictionaryValueTruetype == subtype) {
            return new TrueTypeFontValidator(context, (PDTrueTypeFont)font);
        }
        if (PreflightConstants.FontDictionaryValueMmtype == subtype
            || PreflightConstants.FontDictionaryValueType1 == subtype
        ) {
            return new Type1FontValidator(context, (PDSimpleFont)font);
        }
        if (PreflightConstants.FontDictionaryValueType3 == subtype) {
            return new Type3FontValidator(context, (PDType3Font)font);
        }
        if (PreflightConstants.FontDictionaryValueComposite == subtype) {
            return new Type0FontValidator(context, font);
        }
        if (PreflightConstants.FontDictionaryValueType2 == subtype
            || PreflightConstants.FontDictionaryValueType1c == subtype
            || PreflightConstants.FontDictionaryValueType0c == subtype
            || PreflightConstants.FontDictionaryValueType0 == subtype
        ) {
            return null;
        }
        context.AddValidationError(
            new ValidationResult.ValidationError(
                PreflightConstants.ErrorFontsUnknownFontType,
                $"Unknown font type: {subtype}"
            )
        );
        return null;
    }
}
