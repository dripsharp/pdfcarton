// Mechanically translated from: org/apache/pdfbox/preflight/annotation/TextAnnotationValidator.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Interactive.Annotations;

namespace DripSharp.PdfCarton.Preflight.Annotations;

public class TextAnnotationValidator : AnnotationValidator {
    protected internal PDAnnotationText PdText;

    public TextAnnotationValidator(PreflightContext ctx, COSDictionary annotDictionary)
        : base(ctx, annotDictionary) {
        this.PdText = null;

        this.PdText = new PDAnnotationText(annotDictionary);
        this.PdAnnot = this.PdText;
    }

    protected internal override bool CheckFlags() {
        var result = base.CheckFlags();
        result = result && this.PdAnnot.IsNoRotate;
        result = result && this.PdAnnot.IsNoZoom;
        if (!result) {
            base.Ctx.AddValidationError(
                new ValidationResult.ValidationError(PreflightConstants.ErrorAnnotNotRecommendedFlag)
            );
        }
        return result;
    }
}
