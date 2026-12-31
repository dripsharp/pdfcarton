// Mechanically translated from: org/apache/pdfbox/preflight/utils/ContextHelper.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.IO;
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
        // Before the element counts as processed, so that another page can still validate it.
        PageBudget.Check();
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
        try {
            var config = context.Config;
            var process = config.GetInstanceOfProcess(processName);
            process.Validate(context);
        } finally {
            // Callers report an exception and go on, with the elements of the path that are theirs.
            if (needPop) {
                validationPath.Pop();
            }
        }
    }

    /// <summary>
    /// Validates something in the time of one page. If that is not enough, the rest of it is
    /// left out and a validation error says so, whatever became of the exception.
    /// </summary>
    internal static void ValidateInPageTime(PreflightContext context, Action validate) {
        using var budget = PageBudget.Begin();
        try {
            try {
                validate();
            } catch (IOException) when (budget.Exceeded) { }
            budget.Complete();
        } catch (PageLimitException e) {
            context.AddValidationError(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorUnknownError,
                    e.Message,
                    e
                )
            );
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
