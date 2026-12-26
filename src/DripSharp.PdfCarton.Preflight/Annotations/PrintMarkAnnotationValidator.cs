// Mechanically translated from: org/apache/pdfbox/preflight/annotation/PrintMarkAnnotationValidator.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Interactive.Annotations;

namespace DripSharp.PdfCarton.Preflight.Annotations;

public class PrintMarkAnnotationValidator : AnnotationValidator {
    protected internal PDAnnotationUnknown PdUnk;

    public PrintMarkAnnotationValidator(PreflightContext ctx, COSDictionary annotDictionary)
        : base(ctx, annotDictionary) {
        this.PdUnk = null;

        this.PdUnk = new PDAnnotationUnknown(annotDictionary);
        this.PdAnnot = this.PdUnk;
    }
}
