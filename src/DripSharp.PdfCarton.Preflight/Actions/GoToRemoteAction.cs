// Mechanically translated from: org/apache/pdfbox/preflight/action/GoToRemoteAction.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.IO;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Destination;

namespace DripSharp.PdfCarton.Preflight.Actions;

public class GoToRemoteAction : GoToAction {
    public GoToRemoteAction(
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
                    "/D entry is mandatory for the GoToActions"
                )
            );
            return false;
        }
        if (!(dest is COSName || dest is COSString || dest is COSArray)) {
            base.Context.AddValidationError(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorActionInvalidType,
                    $"Type {((object)dest).GetType().Name} of /D entry is invalid"
                )
            );
            return false;
        }
        var f = this.actionDictionary.GetItem(COSName.F);
        if (f == null) {
            base.Context.AddValidationError(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorActionMisingKey,
                    "/F entry is mandatory for the GoToRemoteActions"
                )
            );
            return false;
        }
        if (dest is COSArray) {
            var ar = (COSArray)dest;
            if (ar.Count < 2) {
                base.Context.AddValidationError(
                    new ValidationResult.ValidationError(
                        PreflightConstants.ErrorSyntaxDictInvalid,
                        "Destination array must have at least 2 elements"
                    )
                );
                return false;
            }
            if (ar.Get(1) is not COSName) {
                base.Context.AddValidationError(
                    new ValidationResult.ValidationError(
                        PreflightConstants.ErrorSyntaxDictInvalid,
                        "Second element of destination array must be a name"
                    )
                );
                return false;
            }
            ValidateExplicitDestination(ar);
        }
        try {
            PDDestination.Create(dest);
        } catch (IOException e) {
            base.Context.AddValidationError(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorSyntaxDictInvalid,
                    e.Message,
                    e
                )
            );
            return false;
        }
        return true;
    }

    bool ValidateExplicitDestination(COSArray ar) {
        if (ar.Get(0) is not COSNumber) {
            base.Context.AddValidationError(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorActionInvalidType,
                    $"First element in /D array entry of GoToRemoteAction must be a page number, but is {ar.Get(0)?.ShortText}"
                )
            );
            return false;
        }
        return true;
    }
}
