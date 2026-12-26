// Mechanically translated from: org/apache/pdfbox/preflight/action/NamedAction.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;

namespace DripSharp.PdfCarton.Preflight.Actions;

public class NamedAction : AbstractActionManager {
    public NamedAction(
        ActionManagerFactory amFact,
        COSDictionary adict,
        PreflightContext ctx,
        string aaKey
    )
        : base(amFact, adict, ctx, aaKey) { }

    protected internal override bool InnerValid() {
        var n = this.actionDictionary.GetNameAsString(COSName.N);
        if (n == null || n.Length == 0) {
            base.Context.AddValidationError(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorActionMisingKey,
                    "N entry is mandatory for the NamedActions"
                )
            );
            return false;
        }
        if (!(PreflightConstants.ActionDictionaryValueAtypeNamedFirst == n
            || PreflightConstants.ActionDictionaryValueAtypeNamedLast == n
            || PreflightConstants.ActionDictionaryValueAtypeNamedNext == n
            || PreflightConstants.ActionDictionaryValueAtypeNamedPrev == n
        )) {
            base.Context.AddValidationError(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorActionForbiddenActionsNamed,
                    $"{n} isn't authorized as named action"
                )
            );
            return false;
        }
        return true;
    }
}
