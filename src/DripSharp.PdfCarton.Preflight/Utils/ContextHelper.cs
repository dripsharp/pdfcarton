// Mechanically translated from: org/apache/pdfbox/preflight/utils/ContextHelper.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.PdfCarton.PdModel.Graphics.Form;
using DripSharp.PdfCarton.PdModel.Graphics.Pattern;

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
        if (validationPath.Count >= Nesting.Limit) {
            context.AddValidationError(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorPdfProcessing,
                    Nesting.Message("Objects")
                )
            );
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
        var validated = context.ValidatedOnPage;
        var use = validated == null ? null : UseOnPage(element, processName, validationPath);
        if (use != null && !validated.Add(use.Value)) {
            // It is done, or is being validated and leads to itself, which is still an error.
            if (element is PDTilingPattern pattern && pattern.Resources is { } resources) {
                HasRecursion(context, resources, validationPath);
            }
            return;
        }
        var done = false;
        var needPop = validationPath.PushObject(element);
        try {
            var config = context.Config;
            var process = config.GetInstanceOfProcess(processName);
            process.Validate(context);
            done = true;
        } finally {
            // Not a catch that throws again: at each level of a deep file, that overflows the stack.
            if (use != null && !done) {
                validated.Remove(use.Value);
            }
            // Callers report an exception and go on, with the elements of the path that are theirs.
            if (needPop) {
                validationPath.Pop();
            }
        }
    }

    /// <summary>
    /// What decides the outcome of a validation on one page, or null if it is not one that is
    /// done only once there. Colors in a pattern or shading are checked with the default color
    /// spaces of the resources it is found in, so with others it is validated again.
    /// </summary>
    static (string Process, COSBase Element, COSDictionary ColorSpaces)? UseOnPage(
        object element,
        string processName,
        PreflightPath validationPath
    ) {
        if (element is not ICOSObjectable objectable) {
            return null;
        }
        switch (processName) {
            case PreflightConfiguration.ResourcesProcess:
            case PreflightConfiguration.ExtgstateProcess:
                return (processName, objectable.COSObject, null);
            case PreflightConfiguration.ShadingPatternProcess:
            case PreflightConfiguration.TilingPatternProcess:
                return (processName, objectable.COSObject, DefaultColorSpaces(validationPath));
            default:
                return null;
        }
    }

    /// <summary>
    /// The color spaces of the resources that something is validated in, if they have a default one.
    /// </summary>
    internal static COSDictionary DefaultColorSpaces(PreflightPath validationPath) {
        var resources = validationPath.GetClosestPathElement<PDResources>(typeof(PDResources));
        var hasDefault = resources != null
            && (resources.HasColorSpace(COSName.DefaultGray)
                || resources.HasColorSpace(COSName.DefaultRgb)
                || resources.HasColorSpace(COSName.DefaultCmyk)
            );
        return hasDefault ? resources.COSObject.GetCOSDictionary(COSName.Colorspace) : null;
    }

    /// <summary>
    /// Validates something in the time of one page. If that is not enough, the rest of it is
    /// left out and a validation error says so, whatever became of the exception.
    /// </summary>
    internal static void ValidateInPageTime(PreflightContext context, Action validate) {
        using var budget = PageBudget.Begin();
        context.ValidatedOnPage = new HashSet<(string, COSBase, COSDictionary)>();
        context.Memory.StartPage();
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
        } finally {
            context.ValidatedOnPage = null;
            context.Memory.EndPage();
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
