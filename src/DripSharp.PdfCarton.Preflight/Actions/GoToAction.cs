// Mechanically translated from: org/apache/pdfbox/preflight/action/GoToAction.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Preflight.Utils;

namespace DripSharp.PdfCarton.Preflight.Actions;

public class GoToAction : AbstractActionManager {
    public GoToAction(
        ActionManagerFactory amFact,
        COSDictionary adict,
        PreflightContext ctx,
        string aaKey
    )
        : base(amFact, adict, ctx, aaKey) { }

    protected internal override bool InnerValid() {
        var dest = this.actionDictionary.GetItem(COSName.D);
        if (dest == null) {
            base.Context.AddValidationError(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorActionMisingKey,
                    "D entry is mandatory for the GoToActions"
                )
            );
            return false;
        }
        ContextHelper.ValidateElement(
            base.Context,
            dest,
            PreflightConfiguration.DestinationProcess
        );
        return true;
    }
}
