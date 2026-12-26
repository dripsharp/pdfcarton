// Mechanically translated from: org/apache/pdfbox/preflight/action/SubmitAction.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;

namespace DripSharp.PdfCarton.Preflight.Actions;

public class SubmitAction : AbstractActionManager {
    public SubmitAction(
        ActionManagerFactory amFact,
        COSDictionary adict,
        PreflightContext ctx,
        string aaKey
    )
        : base(amFact, adict, ctx, aaKey) { }

    protected internal override bool InnerValid() {
        var f = this.actionDictionary.GetItem(COSName.F);
        if (f == null) {
            base.Context.AddValidationError(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorActionMisingKey,
                    "F entry is mandatory for the SubmitActions"
                )
            );
            return false;
        }
        return true;
    }
}
