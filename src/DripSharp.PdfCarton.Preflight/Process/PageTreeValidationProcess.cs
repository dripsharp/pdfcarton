// Mechanically translated from: org/apache/pdfbox/preflight/process/PageTreeValidationProcess.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel;
using DripSharp.PdfCarton.Preflight.Utils;

namespace DripSharp.PdfCarton.Preflight.Process;

public class PageTreeValidationProcess : AbstractProcess {
    public override void Validate(PreflightContext context) {
        var catalog = context.Document.DocumentCatalog;
        if (catalog != null) {
            var catalogDict = catalog.COSObject;
            if (catalogDict.GetDictionaryObject(COSName.Pages) is not COSDictionary) {
                AddValidationError(
                    context,
                    new ValidationResult.ValidationError(
                        PreflightConstants.ErrorPdfProcessingMissing,
                        "/Pages dictionary entry is missing in document catalog"
                    )
                );
                return;
            }
            int p = 0;
            foreach (var page in context.Document.Pages) {
                context.CurrentPageNumber = (int?)p;
                ValidatePage(context, page);
                if (context.Document.Result.ErrorCount > context.Config.MaxErrors) {
                    context.Document.Result.StopAtLimit(new ValidationResult.ValidationError(
                        PreflightConstants.ErrorUnknownError,
                        $"Over {context.Config.MaxErrors} errors, page tree validation process aborted"
                    ) {
                        PageNumber = context.CurrentPageNumber,
                    });
                    break;
                }
                context.CurrentPageNumber = (int?)null;
                ++p;
            }
        } else {
            context.AddValidationError(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorSyntaxNocatalog,
                    "There are no Catalog entry in the Document"
                )
            );
        }
    }

    void ValidatePage(PreflightContext context, PDPage page) {
        ContextHelper.ValidateInPageTime(
            context,
            () => ContextHelper.ValidateElement(context, page, PreflightConfiguration.PageProcess)
        );
    }
}
