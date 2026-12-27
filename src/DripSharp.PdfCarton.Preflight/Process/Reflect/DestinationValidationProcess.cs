// Mechanically translated from: org/apache/pdfbox/preflight/process/reflect/DestinationValidationProcess.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.IO;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Destination;

namespace DripSharp.PdfCarton.Preflight.Process.Reflect;

public class DestinationValidationProcess : AbstractProcess {
    public override void Validate(PreflightContext ctx) {
        var vPath = ctx.ValidationPath;
        if (vPath.IsEmpty) {
            return;
        }
        if (!vPath.IsExpectedType(typeof(COSBase))) {
            ctx.AddValidationError(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorActionInvalidType,
                    "Destination validation process needs at least one COSBase object"
                )
            );
            return;
        }
        var dest = (COSBase)vPath.Peek();
        if (!(dest is COSName || dest is COSString || dest is COSArray)) {
            ctx.AddValidationError(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorSyntaxDictInvalid,
                    $"Destination type entry {((object)dest).GetType().Name} is invalid"
                )
            );
            return;
        }
        if (dest is COSArray) {
            var ar = (COSArray)dest;
            if (ar.Count < 2) {
                ctx.AddValidationError(
                    new ValidationResult.ValidationError(
                        PreflightConstants.ErrorSyntaxDictInvalid,
                        "Destination array must have at least 2 elements"
                    )
                );
                return;
            }
            if (ar.Get(1) is not COSName) {
                ctx.AddValidationError(
                    new ValidationResult.ValidationError(
                        PreflightConstants.ErrorSyntaxDictInvalid,
                        "Second element of destination array must be a name"
                    )
                );
                return;
            }
            ValidateExplicitDestination(ctx, ar);
        }
        try {
            PDDestination.Create(dest);
        } catch (IOException e) {
            ctx.AddValidationError(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorSyntaxDictInvalid,
                    e.Message,
                    e
                )
            );
        }
    }

    internal virtual void ValidateExplicitDestination(PreflightContext ctx, COSArray ar) {
        var cosObject = ar.GetObject(0);
        if (cosObject is COSDictionary) {
            var type = ((COSDictionary)cosObject).GetCOSName(COSName.Type);
            if (COSName.Page.Equals(type)) {
                try {
                    PDDestination.Create(ar);
                } catch (IOException e) {
                    ctx.AddValidationError(
                        new ValidationResult.ValidationError(
                            PreflightConstants.ErrorSyntaxDictInvalid,
                            e.Message,
                            e
                        )
                    );
                }
                return;
            }
        }
        ctx.AddValidationError(
            new ValidationResult.ValidationError(
                PreflightConstants.ErrorSyntaxDictInvalid,
                $"First element in Destination array entry must be an indirect reference to a dictionary of /Type /Page, but is {ar.GetName(0)}"
            )
        );
    }
}
