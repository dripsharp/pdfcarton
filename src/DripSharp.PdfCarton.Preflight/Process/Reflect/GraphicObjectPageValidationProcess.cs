// Mechanically translated from: org/apache/pdfbox/preflight/process/reflect/GraphicObjectPageValidationProcess.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Graphics;
using DripSharp.PdfCarton.PdModel.Graphics.Form;
using DripSharp.PdfCarton.PdModel.Graphics.Image;
using DripSharp.PdfCarton.Preflight.XObject;

namespace DripSharp.PdfCarton.Preflight.Process.Reflect;

public class GraphicObjectPageValidationProcess : AbstractProcess {
    public override void Validate(PreflightContext context) {
        var vPath = context.ValidationPath;
        IXObjectValidator validator = null;
        if (!vPath.IsEmpty && vPath.IsExpectedType(typeof(PDImageXObject))) {
            validator = new XObjImageValidator(context, (PDImageXObject)vPath.Peek());
        } else {
            if (!vPath.IsEmpty && vPath.IsExpectedType(typeof(PDFormXObject))) {
                validator = new XObjFormValidator(context, (PDFormXObject)vPath.Peek());
            } else {
                if (!vPath.IsEmpty && vPath.IsExpectedType(typeof(PDPostScriptXObject))) {
                    validator =
                        new XObjPostscriptValidator(context, (PDPostScriptXObject)vPath.Peek());
                } else {
                    if (!vPath.IsEmpty && vPath.IsExpectedType(typeof(COSStream))) {
                        context.AddValidationError(
                            new ValidationResult.ValidationError(
                                PreflightConstants.ErrorGraphicXobjectInvalidType,
                                "Invalid XObject subtype"
                            )
                        );
                    } else {
                        context.AddValidationError(
                            new ValidationResult.ValidationError(
                                PreflightConstants.ErrorGraphicMissingObject,
                                "Graphic validation process needs at least one PDXObject"
                            )
                        );
                    }
                }
            }
        }
        if (validator != null) {
            validator.Validate();
        }
    }
}
