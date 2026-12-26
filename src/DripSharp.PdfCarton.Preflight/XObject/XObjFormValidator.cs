// Mechanically translated from: org/apache/pdfbox/preflight/xobject/XObjFormValidator.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel;
using DripSharp.PdfCarton.PdModel.Graphics.Form;
using DripSharp.PdfCarton.Preflight.Content;
using DripSharp.PdfCarton.Preflight.Utils;

namespace DripSharp.PdfCarton.Preflight.XObject;

public class XObjFormValidator : AbstractXObjValidator {
    internal PDFormXObject pdXObj;

    public XObjFormValidator(PreflightContext context, PDFormXObject xobj)
        : base(context, xobj.COSObject) {
        this.pdXObj = null;

        this.pdXObj = xobj;
    }

    public override void Validate() {
        base.Validate();
        CheckGroup();
        CheckSubtype2Value();
        ValidateXObjectResources();
        ValidateXObjectContent();
    }

    protected internal override void CheckMandatoryFields() {
        var lastMod = this.Xobject.GetItem(COSName.LastModified) != null;
        var pieceInfo = this.Xobject.GetItem(COSName.PieceInfo) != null;
        if (lastMod ^ pieceInfo) {
            base.Context.AddValidationError(
                new ValidationResult.ValidationError(PreflightConstants.ErrorGraphicMissingField)
            );
            return;
        }
        var bbArray = this.Xobject.GetCOSArray(COSName.Bbox);
        if (bbArray == null) {
            base.Context.AddValidationError(
                new ValidationResult.ValidationError(PreflightConstants.ErrorGraphicInvalidBbox)
            );
        }
    }

    protected internal virtual void ValidateXObjectContent() {
        var vPath = base.Context.ValidationPath;
        var csWrapper = new PreflightContentStream(
            base.Context,
            vPath.GetClosestPathElement<PDPage>(typeof(PDPage))
        );
        csWrapper.ValidateXObjContentStream(this.pdXObj);
    }

    protected internal virtual void CheckGroup() {
        var groupDictionary = this.Xobject.GetCOSDictionary(COSName.Group);
        if (groupDictionary != null) {
            if (!COSName.Group.Equals(groupDictionary.GetCOSName(COSName.Type))) {
                base.Context.AddValidationError(
                    new ValidationResult.ValidationError(
                        PreflightConstants.ErrorGraphicMissingField,
                        "The Group dictionary hasn't Group as Type value"
                    )
                );
            } else {
                var sVal = groupDictionary.GetCOSName(COSName.S);
                if (sVal == null || COSName.Transparency.Equals(sVal)) {
                    base.Context.AddValidationError(
                        new ValidationResult.ValidationError(
                            PreflightConstants.ErrorGraphicTransparencyGroup,
                            $"Group has a transparency S entry or the S entry is null [{base.Xobject.ToString()}]"
                        )
                    );
                }
            }
        }
    }

    protected internal virtual void CheckPS() {
        if (this.Xobject.GetItem(COSName.Ps) != null) {
            base.Context.AddValidationError(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorGraphicUnexpectedKey,
                    "Unexpected 'PS' Key"
                )
            );
        }
    }

    protected internal virtual void CheckSubtype2Value() {
        if (this.Xobject.GetItem(COSName.GetPDFName("Subtype2")) != null
            && "PS" == this.Xobject.GetNameAsString("Subtype2")
        ) {
            base.Context.AddValidationError(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorGraphicUnexpectedValueForKey,
                    "Unexpected 'PS' value for 'Subtype2' Key"
                )
            );
        }
    }

    protected internal virtual void ValidateXObjectResources() {
        var resources = this.pdXObj.Resources;
        if (resources != null) {
            ContextHelper.ValidateElement(
                base.Context,
                resources,
                PreflightConfiguration.ResourcesProcess
            );
        }
    }
}
