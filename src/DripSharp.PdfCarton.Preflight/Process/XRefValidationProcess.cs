// Mechanically translated from: org/apache/pdfbox/preflight/process/XRefValidationProcess.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
namespace DripSharp.PdfCarton.Preflight.Process;

public class XRefValidationProcess : AbstractProcess {
    public override void Validate(PreflightContext ctx) {
        var document = ctx.Document.Document;
        if (document.IsXRefStream) {
            AddValidationError(
                ctx,
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorSyntaxTrailer,
                    "/XRef cross reference streams are not allowed"
                )
            );
        }
        if (document.XrefTable.Count > PreflightConstants.MaxIndirectObj) {
            AddValidationError(
                ctx,
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorSyntaxIndirectObjRange,
                    "Too many indirect objects"
                )
            );
        }
    }
}
