// Mechanically translated from: org/apache/pdfbox/preflight/font/Type0FontValidator.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.IO;
using System.Runtime.CompilerServices;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Fonts.Cmap;
using DripSharp.PdfCarton.PdModel.Font;
using DripSharp.PdfCarton.Preflight.Font.Container;

namespace DripSharp.PdfCarton.Preflight.Font;

public class Type0FontValidator : FontValidator<Type0Container> {
    protected internal readonly PDFont Font = null;

    public Type0FontValidator(PreflightContext context, PDFont font)
        : base(context, font.COSObject, new Type0Container(font)) {
        this.Font = font;
    }

    public override void Validate() {
        CheckMandatoryFields();
        ProcessDescendantFont();
        CheckEncoding();
        CheckToUnicode();
    }

    protected internal virtual void CheckMandatoryFields() {
        var fontDictionary = this.Font.COSObject;
        var areFieldsPResent = fontDictionary.ContainsKey(COSName.Type);
        areFieldsPResent &= fontDictionary.ContainsKey(COSName.Subtype);
        areFieldsPResent &= fontDictionary.ContainsKey(COSName.BaseFont);
        areFieldsPResent &= fontDictionary.ContainsKey(COSName.DescendantFonts);
        areFieldsPResent &= fontDictionary.ContainsKey(COSName.Encoding);
        if (!areFieldsPResent) {
            this.fontContainer.Push(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorFontsDictionaryInvalid,
                    $"{this.Font.Name}: Some keys are missing from composite font dictionary"
                )
            );
        }
    }

    protected internal virtual void ProcessDescendantFont() {
        var fontDictionary = this.Font.COSObject;
        var array = fontDictionary.GetCOSArray(COSName.DescendantFonts);
        if (array == null || array.Count != 1) {
            this.fontContainer.Push(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorFontsCidkeyedInvalid,
                    $"{this.Font.Name}: CIDFont is missing from the DescendantFonts array or the size of array is greater than 1"
                )
            );
            return;
        }
        var cidFont = (COSDictionary)array.GetObject(0);
        if (cidFont == null) {
            this.fontContainer.Push(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorFontsCidkeyedInvalid,
                    $"{this.Font.Name}: The DescendantFonts array should have one element with is a dictionary."
                )
            );
            return;
        }
        var cidFontValidator = CreateDescendantValidator(cidFont);
        if (cidFontValidator != null) {
            this.fontContainer.SetDelegateFontContainer(cidFontValidator.FontContainer);
            cidFontValidator.Validate();
        }
    }

    protected internal virtual IFontValidator CreateDescendantValidator(COSDictionary cidFont) {
        var subtype = cidFont.GetCOSName(COSName.Subtype);
        IFontValidator cidFontValidator = null;
        if (COSName.CidFontType0.Equals(subtype)) {
            cidFontValidator = CreateCIDType0FontValidator(cidFont);
        } else {
            if (COSName.CidFontType2.Equals(subtype)) {
                cidFontValidator = CreateCIDType2FontValidator(cidFont);
            } else {
                this.fontContainer.Push(
                    new ValidationResult.ValidationError(
                        PreflightConstants.ErrorFontsDictionaryInvalid,
                        $"{this.Font.Name}: Type and/or Subtype keys are missing"
                    )
                );
            }
        }
        return cidFontValidator;
    }

    protected internal virtual IFontValidator CreateCIDType0FontValidator(COSDictionary fDict) {
        try {
            return new CIDType0FontValidator(
                base.Context,
                new PDCIDFontType0(fDict, (PDType0Font)this.Font)
            );
        } catch (IOException e) {
            this.fontContainer.Push(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorFontsCidDamaged,
                    $"{this.Font.Name}: The CIDType0 font is damaged",
                    e
                )
            );
            return null;
        }
    }

    protected internal virtual IFontValidator CreateCIDType2FontValidator(COSDictionary fDict) {
        try {
            return new CIDType2FontValidator(
                base.Context,
                new PDCIDFontType2(fDict, (PDType0Font)this.Font)
            );
        } catch (IOException e) {
            this.fontContainer.Push(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorFontsCidDamaged,
                    $"{this.Font.Name}: The CIDType2 font is damaged",
                    e
                )
            );
            return null;
        }
    }

    protected internal override void CheckEncoding() {
        var encoding = this.Font.COSObject.GetDictionaryObject(COSName.Encoding);
        CheckCMapEncoding(encoding);
    }

    protected internal virtual void CheckCMapEncoding(COSBase encoding) {
        RuntimeHelpers.EnsureSufficientExecutionStack();
        if (encoding is COSName || encoding is COSString) {
            string str = encoding is COSName ? ((COSName)encoding).Value : ((COSString)encoding).String;
            if (!(PreflightConstants.FontDictionaryValueCmapIdentityV == str
                || PreflightConstants.FontDictionaryValueCmapIdentityH == str
            )) {
                this.fontContainer.Push(
                    new ValidationResult.ValidationError(
                        PreflightConstants.ErrorFontsCidkeyedInvalid,
                        $"{this.Font.Name}: The CMap is a string but it isn't an Identity-H/V"
                    )
                );
            }
        } else {
            if (encoding is COSStream) {
                ProcessCMapAsStream((COSStream)encoding);
            } else {
                this.fontContainer.Push(
                    new ValidationResult.ValidationError(
                        PreflightConstants.ErrorFontsCidkeyedCmapInvalidOrMissing,
                        $"{this.Font.Name}: The CMap type is invalid"
                    )
                );
            }
        }
    }

    void ProcessCMapAsStream(COSStream aCMap) {
        CheckCIDSystemInfo(aCMap.GetCOSDictionary(COSName.Cidsysteminfo));
        try {
            using (var randomAccessRead = aCMap.CreateView()) {
                var fontboxCMap = new CMapParser(true).Parse(randomAccessRead);
                var wmValue = fontboxCMap.WMode;
                var cmnValue = fontboxCMap.Name;
                var wmode =
                    aCMap.GetInt(COSName.Wmode, PreflightConstants.FontDictionaryDefaultCmapWmode);
                var type = aCMap.GetCOSName(COSName.Type);
                var cmapName = aCMap.GetNameAsString(COSName.Cmapname);
                if (cmapName == null || "" == cmapName || wmode > 1) {
                    this.fontContainer.Push(
                        new ValidationResult.ValidationError(
                            PreflightConstants.ErrorFontsCidkeyedCmapInvalidOrMissing,
                            $"{this.Font.Name}: Some elements in the CMap dictionary are missing or invalid"
                        )
                    );
                } else {
                    if (!(wmValue == wmode && cmapName == cmnValue)) {
                        this.fontContainer.Push(
                            new ValidationResult.ValidationError(
                                PreflightConstants.ErrorFontsCidkeyedCmapInvalidOrMissing,
                                $"{this.Font.Name}: CMapName or WMode is inconsistent"
                            )
                        );
                    } else {
                        if (!COSName.Cmap.Equals(type)) {
                            this.fontContainer.Push(
                                new ValidationResult.ValidationError(
                                    PreflightConstants.ErrorFontsCidkeyedCmapInvalidOrMissing,
                                    $"{this.Font.Name}: The CMap type is invalid"
                                )
                            );
                        }
                    }
                }
            }
        } catch (IOException e) {
            this.fontContainer.Push(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorFontsCidCmapDamaged,
                    $"{this.Font.Name}: The CMap type is damaged",
                    e
                )
            );
        }
        var cmapUsed = (COSDictionary)aCMap.GetDictionaryObject(COSName.UseCmap);
        if (cmapUsed != null) {
            CheckCMapEncoding(cmapUsed);
        }
        CompareCIDSystemInfo(aCMap);
    }

    protected internal virtual bool CheckCIDSystemInfo(COSDictionary cidSysInfo) {
        bool result = true;
        if (cidSysInfo != null) {
            var reg = cidSysInfo.GetString(COSName.Registry);
            var ord = cidSysInfo.GetString(COSName.Ordering);
            var sup = cidSysInfo.GetDictionaryObject(COSName.Supplement);
            if (!(reg != null && ord != null && sup is COSInteger)) {
                this.fontContainer.Push(
                    new ValidationResult.ValidationError(PreflightConstants.ErrorFontsCidkeyedSysinfo)
                );
                result = false;
            }
        } else {
            this.fontContainer.Push(
                new ValidationResult.ValidationError(PreflightConstants.ErrorFontsCidkeyedSysinfo)
            );
            result = false;
        }
        return result;
    }

    void CompareCIDSystemInfo(COSDictionary cmap) {
        var fontDictionary = this.Font.COSObject;
        var array = fontDictionary.GetCOSArray(COSName.DescendantFonts);
        if (array != null && array.Count > 0) {
            var cidFont = (COSDictionary)array.GetObject(0);
            var cmsi = cmap.GetCOSDictionary(COSName.Cidsysteminfo);
            var cfsi = cidFont.GetCOSDictionary(COSName.Cidsysteminfo);
            var regCM = cmsi.GetString(COSName.Registry);
            var ordCM = cmsi.GetString(COSName.Ordering);
            var regCF = cfsi.GetString(COSName.Registry);
            var ordCF = cfsi.GetString(COSName.Ordering);
            if (regCF != regCM || ordCF != ordCM) {
                this.fontContainer.Push(
                    new ValidationResult.ValidationError(
                        PreflightConstants.ErrorFontsCidkeyedSysinfo,
                        $"{this.Font.Name}: The CIDSystemInfo is inconsistent"
                    )
                );
            }
        }
    }
}
