// Mechanically translated from: org/apache/pdfbox/preflight/process/reflect/ActionsValidationProcess.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel;

namespace DripSharp.PdfCarton.Preflight.Process.Reflect;

public class ActionsValidationProcess : AbstractProcess {
    public override void Validate(PreflightContext context) {
        var vPath = context.ValidationPath;
        if (vPath.IsEmpty) {
            return;
        } else {
            if (!vPath.IsExpectedType(typeof(COSDictionary))) {
                context.AddValidationError(
                    new ValidationResult.ValidationError(
                        PreflightConstants.ErrorActionInvalidType,
                        "Action validation process needs at least one COSDictionary object"
                    )
                );
            } else {
                var actionsDict = (COSDictionary)vPath.Peek();
                var aaEntryAuth = vPath.Count - vPath.GetClosestTypePosition(typeof(PDPage)) == 2;
                var config = context.Config;
                var factory = config.ActionFact;
                var la = factory.GetActionManagers(context, actionsDict);
                foreach (var aMng in la) {
                    aMng.Valid(aaEntryAuth);
                }
            }
        }
    }
}
