// Mechanically translated from: org/apache/pdfbox/preflight/action/ThreadAction.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;

namespace DripSharp.PdfCarton.Preflight.Actions;

public class ThreadAction : AbstractActionManager {
    public ThreadAction(
        ActionManagerFactory amFact,
        COSDictionary adict,
        PreflightContext ctx,
        string aaKey
    )
        : base(amFact, adict, ctx, aaKey) { }

    protected internal override bool InnerValid() {
        var d = this.actionDictionary.GetDictionaryObject(COSName.D);
        if (d == null) {
            base.Context.AddValidationError(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorActionMisingKey,
                    "D entry is mandatory for the ThreadAction"
                )
            );
            return false;
        }
        if (!(d is COSInteger || d is COSName || d is COSString || d is COSDictionary)) {
            base.Context.AddValidationError(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorActionInvalidType,
                    "D entry type is invalid"
                )
            );
            return false;
        }
        return true;
    }
}
