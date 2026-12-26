// Mechanically translated from: org/apache/pdfbox/preflight/annotation/SquareCircleAnnotationValidator.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.PdModel.Interactive.Annotations;

namespace DripSharp.PdfCarton.Preflight.Annotations;

public abstract class SquareCircleAnnotationValidator : AnnotationValidator {
    protected internal PDAnnotationSquareCircle PdSquareCircle;

    public SquareCircleAnnotationValidator(
        PreflightContext ctx,
        PDAnnotationSquareCircle annotation
    )
        : base(ctx, annotation.COSObject) {
        this.PdSquareCircle = null;

        this.PdSquareCircle = annotation;
        this.PdAnnot = this.PdSquareCircle;
    }

    public override bool Validate() {
        var isValid = base.Validate();
        isValid = CheckIColors() && isValid;
        return isValid;
    }

    protected internal virtual bool CheckIColors() {
        if (this.PdSquareCircle.InteriorColor != null && !SearchRGBProfile()) {
            base.Ctx.AddValidationError(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorAnnotForbiddenColor,
                    "Annotation uses a Color profile which isn't the same than the profile contained by the OutputIntent"
                )
            );
            return false;
        }
        return true;
    }
}
