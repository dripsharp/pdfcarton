// Mechanically translated from: org/apache/pdfbox/preflight/annotation/LinkAnnotationValidator.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.IO;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Interactive.Annotations;
using DripSharp.PdfCarton.Preflight.Utils;

namespace DripSharp.PdfCarton.Preflight.Annotations;

public class LinkAnnotationValidator : AnnotationValidator {
    protected internal PDAnnotationLink PdLink;

    public LinkAnnotationValidator(PreflightContext ctx, COSDictionary annotDictionary)
        : base(ctx, annotDictionary) {
        this.PdLink = null;

        this.PdLink = new PDAnnotationLink(annotDictionary);
        this.PdAnnot = this.PdLink;
    }

    public override bool Validate() {
        var isValid = base.Validate();
        isValid = CheckDest() && isValid;
        return isValid;
    }

    protected internal virtual bool CheckDest() {
        try {
            if (this.PdLink.Destination != null && this.PdLink.Action != null) {
                base.Ctx.AddValidationError(
                    new ValidationResult.ValidationError(
                        PreflightConstants.ErrorAnnotForbiddenDest,
                        "Dest can't be used due to A element"
                    )
                );
                return false;
            }
            var dict = this.PdLink.COSObject;
            var dest = dict.GetDictionaryObject(COSName.Dest);
            if (dest != null) {
                ContextHelper.ValidateElement(
                    base.Ctx,
                    dest,
                    PreflightConfiguration.DestinationProcess
                );
            }
        } catch (IOException e) {
            base.Ctx.AddValidationError(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorAnnotInvalidDest,
                    e.Message,
                    e
                )
            );
            return false;
        }
        return true;
    }
}
