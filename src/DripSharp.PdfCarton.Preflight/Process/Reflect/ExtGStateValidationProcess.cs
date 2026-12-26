// Mechanically translated from: org/apache/pdfbox/preflight/process/reflect/ExtGStateValidationProcess.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using System.IO;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Font;
using DripSharp.PdfCarton.Preflight.Exceptions;
using DripSharp.PdfCarton.Preflight.Utils;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Preflight.Process.Reflect;

public class ExtGStateValidationProcess : AbstractProcess {
    public override void Validate(PreflightContext context) {
        var vPath = context.ValidationPath;
        if (vPath.IsEmpty) {
            return;
        }
        if (!vPath.IsExpectedType(typeof(COSDictionary))) {
            context.AddValidationError(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorGraphicXobjectInvalidType,
                    "ExtGState validation required at least a Resource dictionary"
                )
            );
        } else {
            var extGStatesDict = (COSDictionary)vPath.Peek();
            var listOfExtGState = ExtractExtGStateDictionaries(extGStatesDict);
            ValidateTransparencyRules(context, listOfExtGState);
            ValidateFonts(context, listOfExtGState);
        }
    }

    public virtual IList<COSDictionary> ExtractExtGStateDictionaries(COSDictionary extGStates) {
        IList<COSDictionary> listOfExtGState = new List<COSDictionary>(0);
        if (extGStates != null) {
            foreach (var key in extGStates.KeySet()) {
                var gsDict = extGStates.GetCOSDictionary(key);
                if (gsDict == null) {
                    throw new ValidationException("The Extended Graphics State dictionary is invalid");
                }
                listOfExtGState.Add(gsDict);
            }
        }
        return listOfExtGState;
    }

    protected internal virtual void ValidateTransparencyRules(
        PreflightContext context,
        IList<COSDictionary> listOfExtGState
    ) {
        foreach (var egs in listOfExtGState) {
            CheckSoftMask(context, egs);
            CheckUpperCA(context, egs);
            CheckLowerCA(context, egs);
            CheckBlendMode(context, egs);
            CheckTRKey(context, egs);
            CheckTR2Key(context, egs);
        }
    }

    protected internal virtual void ValidateFonts(
        PreflightContext context,
        IList<COSDictionary> listOfExtGState
    ) {
        foreach (var egs in listOfExtGState) {
            CheckFont(context, egs);
        }
    }

    void CheckFont(PreflightContext context, COSDictionary egs) {
        var @base = egs.GetItem(COSName.Font);
        if (@base == null) {
            return;
        }
        if (@base is not COSArray || ((COSArray)@base).Count != 2) {
            context.AddValidationError(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorSyntaxCommon,
                    "/Font entry in /ExtGState must be an array with 2 elements"
                )
            );
            return;
        }
        var ar = (COSArray)@base;
        var base0 = ar.Get(0);
        if (base0 is not COSObject) {
            context.AddValidationError(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorSyntaxCommon,
                    "1st element in /Font entry in /ExtGState must be an indirect object"
                )
            );
            return;
        }
        var base1 = ar.GetObject(1);
        if (base1 is not COSNumber) {
            context.AddValidationError(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorSyntaxCommon,
                    "2nd element in /Font entry in /ExtGState must be a number"
                )
            );
            return;
        }
        var fontSize = (COSNumber)ar.GetObject(1);
        if (fontSize.FloatValue > PreflightConstants.MaxPositiveFloat
            || fontSize.FloatValue < PreflightConstants.MaxNegativeFloat
        ) {
            context.AddValidationError(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorSyntaxNumericRange,
                    "invalid float range in 2nd element in /Font entry in /ExtGState"
                )
            );
        }
        if (ar.GetObject(0) is COSDictionary) {
            var fontDict = (COSDictionary)ar.GetObject(0);
            try {
                var newFont = PDFontFactory.CreateFont(fontDict);
                ContextHelper.ValidateElement(context, newFont, PreflightConfiguration.FontProcess);
            } catch (IOException e) {
                AddFontError(fontDict, context, e);
            }
        }
    }

    void CheckSoftMask(PreflightContext context, COSDictionary egs) {
        if (egs.ContainsKey(COSName.Smask) && !COSName.None.Equals(egs.GetCOSName(COSName.Smask))) {
            context.AddValidationError(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorTransparencyExtGsSoftMask,
                    "SoftMask must be null or None"
                )
            );
        }
    }

    void CheckBlendMode(PreflightContext context, COSDictionary egs) {
        var bmVal = egs.GetCOSName(COSName.Bm);
        if (bmVal != null && !(COSName.Normal.Equals(bmVal) || COSName.Compatible.Equals(bmVal))) {
            context.AddValidationError(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorTransparencyExtGsBlendMode,
                    "BlendMode value isn't valid (only Normal and Compatible are authorized)"
                )
            );
        }
    }

    void CheckUpperCA(PreflightContext context, COSDictionary egs) {
        var uCA = egs.GetDictionaryObject(COSName.Ca);
        if (uCA != null) {
            float? fca = uCA is COSFloat ? (float?)((COSFloat)uCA).FloatValue : (float?)null;
            int? ica = uCA is COSInteger ? (int?)((COSInteger)uCA).IntValue : (int?)null;
            if (!(fca != null && JavaCompat.CompareFloat(fca.Value, 1.0F) == 0)
                && !(ica != null && ica.Value == 1)
            ) {
                context.AddValidationError(
                    new ValidationResult.ValidationError(
                        PreflightConstants.ErrorTransparencyExtGsCa,
                        "CA entry in a ExtGState is invalid"
                    )
                );
            }
        }
    }

    void CheckLowerCA(PreflightContext context, COSDictionary egs) {
        var lCA = egs.GetDictionaryObject(COSName.CaNs);
        if (lCA != null) {
            float? fca = lCA is COSFloat ? (float?)((COSFloat)lCA).FloatValue : (float?)null;
            int? ica = lCA is COSInteger ? (int?)((COSInteger)lCA).IntValue : (int?)null;
            if (!(fca != null && JavaCompat.CompareFloat(fca.Value, 1.0F) == 0)
                && !(ica != null && ica.Value == 1)
            ) {
                context.AddValidationError(
                    new ValidationResult.ValidationError(
                        PreflightConstants.ErrorTransparencyExtGsCa,
                        "ca entry in a ExtGState is invalid"
                    )
                );
            }
        }
    }

    protected internal virtual void CheckTRKey(PreflightContext context, COSDictionary egs) {
        if (egs.ContainsKey(COSName.Tr)) {
            context.AddValidationError(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorGraphicUnexpectedKey,
                    "No TR key expected in Extended graphics state"
                )
            );
        }
    }

    protected internal virtual void CheckTR2Key(PreflightContext context, COSDictionary egs) {
        if (egs.ContainsKey(COSName.Tr2)) {
            var s = egs.GetNameAsString(COSName.Tr2);
            if ("Default" != s) {
                context.AddValidationError(
                    new ValidationResult.ValidationError(
                        PreflightConstants.ErrorGraphicUnexpectedValueForKey,
                        $"TR2 key only expect 'Default' value, not '{s}'"
                    )
                );
            }
        }
    }
}
