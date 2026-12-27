// Mechanically translated from: org/apache/pdfbox/preflight/process/FileSpecificationValidationProcess.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Preflight.Process;

public class FileSpecificationValidationProcess : AbstractProcess {
    public override void Validate(PreflightContext ctx) {
        var cDoc = ctx.Document.Document;
        JavaCompat.ForEach(
            cDoc.GetObjectsByType(COSName.Filespec, COSName.F),
            (o) => ValidateFileSpecification(ctx, (COSDictionary)o.GetObject())
        );
    }

    public virtual void ValidateFileSpecification(PreflightContext ctx, COSDictionary fileSpec) {
        if (fileSpec.GetItem(COSName.Ef) != null) {
            AddValidationError(
                ctx,
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorSyntaxEmbeddedFiles,
                    "EmbeddedFile entry is present in a FileSpecification dictionary"
                )
            );
        }
    }
}
