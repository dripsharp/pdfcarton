// Mechanically translated from: org/apache/pdfbox/preflight/utils/ContextHelper.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Runtime.CompilerServices;
using DripSharp.PdfCarton.PdModel;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.PdfCarton.PdModel.Graphics.Form;

namespace DripSharp.PdfCarton.Preflight.Utils;

public sealed class ContextHelper {
    ContextHelper() { }

    public static void ValidateElement(
        PreflightContext context,
        object element,
        string processName
    ) {
        if (element == null) {
            context.AddValidationError(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorPdfProcessingMissing,
                    "Unable to process an element if it is null."
                )
            );
        } else {
            CallValidation(context, element, processName);
        }
    }

    static void CallValidation(PreflightContext context, object element, string processName) {
        RuntimeHelpers.EnsureSufficientExecutionStack();
        var validationPath = context.ValidationPath;
        if (HasRecursion(context, element, validationPath)) {
            return;
        }
        if (element is ICOSObjectable
            && (PreflightConfiguration.GraphicProcess == processName
                || PreflightConfiguration.FontProcess == processName
            )
        ) {
            var cos = ((ICOSObjectable)element).COSObject;
            if (context.IsInProcessedSet(cos)) {
                return;
            }
            context.AddToProcessedSet(cos);
        }
        var needPop = validationPath.PushObject(element);
        var config = context.Config;
        var process = config.GetInstanceOfProcess(processName);
        process.Validate(context);
        if (needPop) {
            validationPath.Pop();
        }
    }

    static bool HasRecursion(
        PreflightContext context,
        object element,
        PreflightPath validationPath
    ) {
        if (element is PDResources || element is PDFormXObject) {
            for (int i = 0; i < validationPath.Count; ++i) {
                var obj = validationPath.GetPathElement<object>(i, typeof(object));
                if (obj is ICOSObjectable) {
                    var cos = (ICOSObjectable)obj;
                    if (cos.COSObject == ((ICOSObjectable)element).COSObject) {
                        context.AddValidationError(
                            new ValidationResult.ValidationError(
                                PreflightConstants.ErrorPdfProcessing,
                                $"{element.GetType().Name} recursion"
                            )
                        );
                        return true;
                    }
                }
            }
        }
        return false;
    }

    public static void ValidateElement(PreflightContext context, string processName) {
        CallValidation(context, (object)null, processName);
    }
}
