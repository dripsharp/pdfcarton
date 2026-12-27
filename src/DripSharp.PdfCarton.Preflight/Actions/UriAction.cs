// Mechanically translated from: org/apache/pdfbox/preflight/action/UriAction.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;

namespace DripSharp.PdfCarton.Preflight.Actions;

public class UriAction : AbstractActionManager {
    public UriAction(
        ActionManagerFactory amFact,
        COSDictionary adict,
        PreflightContext ctx,
        string aaKey
    )
        : base(amFact, adict, ctx, aaKey) { }

    protected internal override bool InnerValid() {
        var uri = this.actionDictionary.GetDictionaryObject(COSName.Uri);
        if (uri == null) {
            base.Context.AddValidationError(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorActionMisingKey,
                    "URI entry is mandatory for the UriAction"
                )
            );
            return false;
        }
        if (uri is not COSString) {
            base.Context.AddValidationError(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorActionInvalidType,
                    "URI entry should be a string"
                )
            );
            return false;
        }
        return true;
    }
}
