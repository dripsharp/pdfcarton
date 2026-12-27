// Mechanically translated from: org/apache/pdfbox/preflight/process/reflect/TilingPatternValidationProcess.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel;
using DripSharp.PdfCarton.PdModel.Graphics.Pattern;
using DripSharp.PdfCarton.Preflight.Content;
using DripSharp.PdfCarton.Preflight.Utils;

namespace DripSharp.PdfCarton.Preflight.Process.Reflect;

public class TilingPatternValidationProcess : AbstractProcess {
    public override void Validate(PreflightContext context) {
        var vPath = context.ValidationPath;
        if (vPath.IsEmpty) {
            return;
        } else {
            if (!vPath.IsExpectedType(typeof(PDTilingPattern))) {
                context.AddValidationError(
                    new ValidationResult.ValidationError(
                        PreflightConstants.ErrorGraphicMissingObject,
                        "Tiling pattern validation required at least a PDPage"
                    )
                );
            } else {
                var tilingPattern = (PDTilingPattern)vPath.Peek();
                var page = vPath.GetClosestPathElement<PDPage>(typeof(PDPage));
                CheckMandatoryFields(context, page, tilingPattern);
                ParseResources(context, page, tilingPattern);
                ParsePatternContent(context, page, tilingPattern);
            }
        }
    }

    protected internal virtual void ParseResources(
        PreflightContext context,
        PDPage page,
        PDTilingPattern pattern
    ) {
        var resources = pattern.Resources;
        if (resources != null) {
            ContextHelper.ValidateElement(
                context,
                resources,
                PreflightConfiguration.ResourcesProcess
            );
        }
    }

    protected internal virtual void ParsePatternContent(
        PreflightContext context,
        PDPage page,
        PDTilingPattern pattern
    ) {
        var csWrapper = new PreflightContentStream(context, page);
        csWrapper.ValidatePatternContentStream(pattern);
    }

    protected internal virtual void CheckMandatoryFields(
        PreflightContext context,
        PDPage page,
        PDTilingPattern pattern
    ) {
        var dictionary = pattern.COSObject;
        var res = dictionary.GetItem(COSName.Resources) != null;
        res = res && dictionary.GetItem(COSName.Bbox) != null;
        res = res && dictionary.GetItem(COSName.PaintType) != null;
        res = res && dictionary.GetItem(COSName.TilingType) != null;
        res = res && dictionary.GetItem(COSName.XStep) != null;
        res = res && dictionary.GetItem(COSName.YStep) != null;
        if (!res) {
            context.AddValidationError(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorGraphicInvalidPatternDefinition
                )
            );
        }
    }
}
