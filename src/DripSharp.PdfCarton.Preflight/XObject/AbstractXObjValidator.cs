// Mechanically translated from: org/apache/pdfbox/preflight/xobject/AbstractXObjValidator.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;

namespace DripSharp.PdfCarton.Preflight.XObject;

public abstract class AbstractXObjValidator : IXObjectValidator {
    protected internal COSStream Xobject = null;

    protected internal PreflightContext Context = null;

    public AbstractXObjValidator(PreflightContext context, COSStream xobj) {
        this.Xobject = xobj;
        this.Context = context;
    }

    protected internal virtual void CheckSMask() {
        var smask = this.Xobject.GetDictionaryObject(COSName.Smask);
        if (smask != null && !COSName.None.Equals(smask)) {
            this.Context.AddValidationError(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorGraphicTransparencySmask,
                    $"Soft Mask must be null or None [{this.Xobject.ToString()}]"
                )
            );
        }
    }

    protected internal virtual void CheckOPI() {
        if (this.Xobject.GetItem(COSName.GetPDFName("OPI")) != null) {
            this.Context.AddValidationError(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorGraphicUnexpectedKey,
                    "Unexpected 'OPI' Key"
                )
            );
        }
    }

    protected internal virtual void CheckReferenceXObject() {
        if (this.Xobject.GetItem("Ref") != null) {
            this.Context.AddValidationError(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorGraphicUnexpectedKey,
                    "No reference XObject allowed in PDF/A"
                )
            );
        }
    }

    protected internal virtual void CheckPostscriptXObject() {
        var subtype = this.Xobject.GetCOSName(COSName.Subtype);
        if (COSName.Ps.Equals(subtype)) {
            this.Context.AddValidationError(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorGraphicUnexpectedValueForKey,
                    "No Postscript XObject allowed in PDF/A"
                )
            );
        } else {
            if (this.Xobject.GetItem(COSName.GetPDFName("Subtype2")) != null) {
                this.Context.AddValidationError(
                    new ValidationResult.ValidationError(
                        PreflightConstants.ErrorGraphicUnexpectedValueForKey,
                        "No Postscript XObject allowed in PDF/A (Subtype2)"
                    )
                );
            }
        }
    }

    protected internal abstract void CheckMandatoryFields();

    public virtual void Validate() {
        CheckMandatoryFields();
        CheckOPI();
        CheckSMask();
        CheckReferenceXObject();
        CheckPostscriptXObject();
    }
}
