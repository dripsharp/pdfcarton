// Mechanically translated from: org/apache/pdfbox/preflight/action/HideAction.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;

namespace DripSharp.PdfCarton.Preflight.Actions;

public class HideAction : AbstractActionManager {
    public HideAction(
        ActionManagerFactory amFact,
        COSDictionary adict,
        PreflightContext ctx,
        string aaKey
    )
        : base(amFact, adict, ctx, aaKey) { }

    protected internal override bool InnerValid() {
        var t = this.actionDictionary.GetDictionaryObject(COSName.T);
        if (t == null) {
            base.Context.AddValidationError(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorActionMisingKey,
                    "T entry is mandatory for the NamedActions"
                )
            );
            return false;
        }
        if (!(t is COSDictionary || t is COSArray || t is COSString || t is COSName)) {
            base.Context.AddValidationError(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorActionInvalidType,
                    "T entry type is invalid"
                )
            );
            return false;
        }
        var h = this.actionDictionary.GetBoolean(COSName.H, true);
        if (h) {
            base.Context.AddValidationError(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorActionHideHInvalid,
                    "H entry is \"true\""
                )
            );
            return false;
        }
        return true;
    }
}
