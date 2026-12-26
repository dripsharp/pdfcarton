// Mechanically translated from: org/apache/pdfbox/preflight/annotation/WidgetAnnotationValidator.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Interactive.Annotations;

namespace DripSharp.PdfCarton.Preflight.Annotations;

public class WidgetAnnotationValidator : AnnotationValidator {
    protected internal PDAnnotationWidget PdWidget;

    public WidgetAnnotationValidator(PreflightContext ctx, COSDictionary annotDictionary)
        : base(ctx, annotDictionary) {
        this.PdWidget = null;

        this.PdWidget = new PDAnnotationWidget(annotDictionary);
        this.PdAnnot = this.PdWidget;
    }

    public override bool Validate() {
        var isValid = base.Validate();
        return CheckAAField() && isValid;
    }

    protected internal virtual bool CheckAAField() {
        if (this.PdWidget.Actions != null) {
            base.Ctx.AddValidationError(
                new ValidationResult.ValidationError(PreflightConstants.ErrorAnnotForbiddenAa)
            );
            return false;
        }
        return true;
    }
}
