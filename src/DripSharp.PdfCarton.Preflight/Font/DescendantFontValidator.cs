// Mechanically translated from: org/apache/pdfbox/preflight/font/DescendantFontValidator.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.IO;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Font;
using DripSharp.PdfCarton.Preflight.Font.Container;

namespace DripSharp.PdfCarton.Preflight.Font;

public abstract class DescendantFontValidator<T> : SimpleFontValidator<T>
    where T : IFontContainer {
    public DescendantFontValidator(PreflightContext context, PDCIDFont font, T fContainer)
        : base(context, font, font.COSObject, fContainer) { }

    protected internal override void CheckMandatoryField() {
        var arePresent = base.FontDictionary.ContainsKey(COSName.Type);
        arePresent &= base.FontDictionary.ContainsKey(COSName.Subtype);
        arePresent &= base.FontDictionary.ContainsKey(COSName.BaseFont);
        arePresent &= base.FontDictionary.ContainsKey(COSName.Cidsysteminfo);
        arePresent &= base.FontDictionary.ContainsKey(COSName.FontDesc);
        if (!arePresent) {
            this.fontContainer.Push(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorFontsDictionaryInvalid,
                    $"{base.Font.Name}: Required keys are missing"
                )
            );
        }
        CheckCIDSystemInfo(base.FontDictionary.GetCOSDictionary(COSName.Cidsysteminfo));
        CheckCIDToGIDMap(base.FontDictionary.GetDictionaryObject(COSName.CidToGidMap));
    }

    protected internal virtual void CheckCIDSystemInfo(COSDictionary sysinfo) {
        if (sysinfo != null) {
            var reg = sysinfo.GetString(COSName.Registry);
            var ord = sysinfo.GetString(COSName.Ordering);
            var sup = sysinfo.GetDictionaryObject(COSName.Supplement);
            if (!(reg != null && ord != null && sup is COSInteger)) {
                this.fontContainer.Push(
                    new ValidationResult.ValidationError(PreflightConstants.ErrorFontsCidkeyedSysinfo)
                );
            }
        } else {
            this.fontContainer.Push(
                new ValidationResult.ValidationError(PreflightConstants.ErrorFontsCidkeyedSysinfo)
            );
        }
    }

    protected internal abstract void CheckCIDToGIDMap(COSBase ctog);

    protected internal virtual void CheckCIDToGIDMap(COSBase ctog, bool mandatory) {
        if (ctog is COSName) {
            if (!COSName.Identity.Equals(ctog)) {
                this.fontContainer.Push(
                    new ValidationResult.ValidationError(
                        PreflightConstants.ErrorFontsCidkeyedCidtogid,
                        $"{base.Font.Name}: The CIDToGID entry is invalid"
                    )
                );
            }
        } else {
            if (ctog is COSStream) {
                try {
                    Stream @is = ((COSStream)ctog).CreateInputStream();
                    @is.Dispose();
                } catch (IOException e) {
                    this.fontContainer.Push(
                        new ValidationResult.ValidationError(
                            PreflightConstants.ErrorFontsCidkeyedCidtogid,
                            $"{base.Font.Name}: error getting CIDToGIDMap",
                            e
                        )
                    );
                }
            } else {
                if (mandatory) {
                    this.fontContainer.Push(
                        new ValidationResult.ValidationError(
                            PreflightConstants.ErrorFontsCidkeyedCidtogid,
                            $"{base.Font.Name}: mandatory CIDToGIDMap missing"
                        )
                    );
                }
            }
        }
    }
}
