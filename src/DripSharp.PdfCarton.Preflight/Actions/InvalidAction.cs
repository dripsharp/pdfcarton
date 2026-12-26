// Mechanically translated from: org/apache/pdfbox/preflight/action/InvalidAction.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;

namespace DripSharp.PdfCarton.Preflight.Actions;

public class InvalidAction : AbstractActionManager {
    string actionName;

    public InvalidAction(
        ActionManagerFactory amFact,
        COSDictionary adict,
        PreflightContext ctx,
        string aaKey,
        string name
    )
        : base(amFact, adict, ctx, aaKey) {
        this.actionName = null;

        this.actionName = name;
    }

    protected internal override bool InnerValid() {
        base.Context.AddValidationError(
            new ValidationResult.ValidationError(
                PreflightConstants.ErrorActionForbiddenActionsExplicitlyForbidden,
                $"The action {this.actionName} is forbidden"
            )
        );
        return false;
    }
}
