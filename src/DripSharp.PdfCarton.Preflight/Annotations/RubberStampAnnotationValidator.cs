// Mechanically translated from: org/apache/pdfbox/preflight/annotation/RubberStampAnnotationValidator.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Interactive.Annotations;

namespace DripSharp.PdfCarton.Preflight.Annotations;

public class RubberStampAnnotationValidator : AnnotationValidator {
    protected internal PDAnnotationRubberStamp PdRStamp;

    public RubberStampAnnotationValidator(PreflightContext ctx, COSDictionary annotDictionary)
        : base(ctx, annotDictionary) {
        this.PdRStamp = null;

        this.PdRStamp = new PDAnnotationRubberStamp(annotDictionary);
        this.PdAnnot = this.PdRStamp;
    }
}
