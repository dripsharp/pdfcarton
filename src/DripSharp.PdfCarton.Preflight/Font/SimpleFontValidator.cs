// Mechanically translated from: org/apache/pdfbox/preflight/font/SimpleFontValidator.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Font;
using DripSharp.PdfCarton.Preflight.Font.Container;

namespace DripSharp.PdfCarton.Preflight.Font;

public abstract class SimpleFontValidator<T> : FontValidator<T>
    where T : IFontContainer {
    protected internal readonly IPDFontLike Font = null;

    protected internal readonly COSDictionary FontDictionary = null;

    public SimpleFontValidator(
        PreflightContext context,
        IPDFontLike font,
        COSDictionary fontDictionary,
        T fContainer
    )
        : base(context, fontDictionary, fContainer) {
        this.FontDictionary = fontDictionary;
        this.Font = font;
    }

    public override void Validate() {
        CheckMandatoryField();
        CreateFontDescriptorHelper();
        ProcessFontDescriptorValidation();
        CheckEncoding();
        CheckToUnicode();
    }

    protected internal virtual void CheckMandatoryField() {
        string missingFields = "";
        var areFieldsPresent = this.FontDictionary.ContainsKey(COSName.Type);
        if (!areFieldsPresent) {
            missingFields = "type, ";
        }
        var subType = this.FontDictionary.ContainsKey(COSName.Subtype);
        areFieldsPresent &= subType;
        if (!subType) {
            missingFields += "subType, ";
        }
        var baseFont = this.FontDictionary.ContainsKey(COSName.BaseFont);
        areFieldsPresent &= baseFont;
        if (!baseFont) {
            missingFields += "baseFont, ";
        }
        var firstChar = this.FontDictionary.ContainsKey(COSName.FirstChar);
        areFieldsPresent &= firstChar;
        if (!firstChar) {
            missingFields += "firstChar, ";
        }
        var lastChar = this.FontDictionary.ContainsKey(COSName.LastChar);
        areFieldsPresent &= lastChar;
        if (!lastChar) {
            missingFields += "lastChar, ";
        }
        var widths = this.FontDictionary.ContainsKey(COSName.Widths);
        areFieldsPresent &= widths;
        if (!widths) {
            missingFields += "widths, ";
        }
        if (!areFieldsPresent) {
            missingFields = missingFields.Substring(0, missingFields.Length - 2);
            this.fontContainer.Push(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorFontsDictionaryInvalid,
                    $"{this.Font.Name}: some required fields are missing from the Font dictionary: {missingFields}."
                )
            );
        }
    }

    protected internal abstract void CreateFontDescriptorHelper();

    protected internal virtual void ProcessFontDescriptorValidation() {
        this.DescriptorHelper.Validate();
    }
}
