// Mechanically translated from: org/apache/pdfbox/preflight/annotation/AnnotationValidator.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Graphics.Form;
using DripSharp.PdfCarton.PdModel.Interactive.Annotations;
using DripSharp.PdfCarton.Preflight.Graphic;
using DripSharp.PdfCarton.Preflight.Utils;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Preflight.Annotations;

public abstract class AnnotationValidator {
    AnnotationValidatorFactory annotFact = null;

    protected internal PreflightContext Ctx = null;

    protected internal COSDictionary AnnotDictionary = null;

    protected internal PDAnnotation PdAnnot = null;

    public AnnotationValidator(PreflightContext context, COSDictionary annotDictionary) {
        this.Ctx = context;
        this.AnnotDictionary = annotDictionary;
    }

    protected internal virtual bool CheckFlags() {
        var result = this.PdAnnot.IsPrinted;
        result = result && !this.PdAnnot.IsHidden;
        result = result && !this.PdAnnot.IsInvisible;
        result = result && !this.PdAnnot.IsNoView;
        if (!result) {
            this.Ctx.AddValidationError(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorAnnotForbiddenFlag,
                    $"Flags of {this.PdAnnot.Subtype} annotation are invalid"
                )
            );
        }
        return result;
    }

    protected internal virtual bool CheckCA() {
        var ca = this.PdAnnot.COSObject.GetDictionaryObject(COSName.Ca);
        if (ca is COSFloat) {
            var caf = ((COSFloat)ca).FloatValue;
            if (JavaCompat.CompareFloat(caf, 1.0F) != 0) {
                this.Ctx.AddValidationError(
                    new ValidationResult.ValidationError(
                        PreflightConstants.ErrorAnnotInvalidCa,
                        $"CA entry is invalid. Expected 1.0 / Read {JavaCompat.StringValueOf(caf)}"
                    )
                );
                return false;
            }
        }
        return true;
    }

    protected internal virtual bool CheckColors() {
        if (this.PdAnnot.Color != null && !SearchRGBProfile()) {
            this.Ctx.AddValidationError(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorAnnotForbiddenColor,
                    "Annotation uses a Color profile which isn't the same than the profile contained by the OutputIntent"
                )
            );
            return false;
        }
        return true;
    }

    protected internal virtual bool SearchRGBProfile() {
        var iccpw = ICCProfileWrapper.GetOrSearchICCProfile(this.Ctx);
        if (iccpw != null) {
            return iccpw.IsRGBColorSpace;
        }
        return false;
    }

    protected internal virtual bool CheckAP() {
        var isValid = true;
        var ap = this.PdAnnot.Appearance;
        if (ap != null) {
            var apDict = ap.COSObject;
            if (apDict.GetItem(COSName.D) != null || apDict.GetItem(COSName.R) != null) {
                this.Ctx.AddValidationError(
                    new ValidationResult.ValidationError(
                        PreflightConstants.ErrorAnnotInvalidApContent,
                        "Only the N Appearance is authorized"
                    )
                );
                return false;
            } else {
                if (apDict.GetItem(COSName.N) == null) {
                    this.Ctx.AddValidationError(
                        new ValidationResult.ValidationError(
                            PreflightConstants.ErrorAnnotMissingApNContent,
                            "The N Appearance must be present"
                        )
                    );
                    return false;
                } else {
                    var apn = apDict.GetDictionaryObject(COSName.N);
                    var subtype = this.AnnotDictionary.GetCOSName(COSName.Subtype);
                    // Without a type, the rest of the appearance is still checked.
                    isValid = FindFieldType(out var ft);
                    if (COSName.Widget.Equals(subtype) && COSName.Btn.Equals(ft)) {
                        if (apn is COSStream) {
                            this.Ctx.AddValidationError(
                                new ValidationResult.ValidationError(
                                    PreflightConstants.ErrorAnnotInvalidApContent,
                                    "The N Appearance of a Btn widget must not be a stream, but an appearance subdictionary"
                                )
                            );
                            ContextHelper.ValidateElement(
                                this.Ctx,
                                new PDFormXObject((COSStream)apn),
                                PreflightConfiguration.GraphicProcess
                            );
                            return false;
                        }
                        if (apn is COSDictionary) {
                            if (this.PdAnnot.AppearanceState == null) {
                                this.Ctx.AddValidationError(
                                    new ValidationResult.ValidationError(
                                        PreflightConstants.ErrorAnnotInvalidApContent,
                                        "The appearance state is required if the appearance contains a subdictionary"
                                    )
                                );
                                return false;
                            }
                            if (((COSDictionary)apn).Count == 0) {
                                this.Ctx.AddValidationError(
                                    new ValidationResult.ValidationError(
                                        PreflightConstants.ErrorAnnotInvalidApContent,
                                        "The N Appearance of a Btn widget must not be empty"
                                    )
                                );
                                return false;
                            }
                            foreach (var val2 in ((COSDictionary)apn).Values) {
                                var val = val2;
                                {
                                    if (val is COSObject) {
                                        val = ((COSObject)val).GetObject();
                                    }
                                    if (val is not COSStream) {
                                        this.Ctx.AddValidationError(
                                            new ValidationResult.ValidationError(
                                                PreflightConstants.ErrorAnnotInvalidApContent,
                                                "The N Appearance of a Btn widget must be a stream"
                                            )
                                        );
                                        return false;
                                    }
                                    ContextHelper.ValidateElement(
                                        this.Ctx,
                                        new PDFormXObject((COSStream)val),
                                        PreflightConfiguration.GraphicProcess
                                    );
                                }
                            }
                        } else {
                            this.Ctx.AddValidationError(
                                new ValidationResult.ValidationError(
                                    PreflightConstants.ErrorAnnotInvalidApContent,
                                    "The N Appearance must be an appearance subdictionary"
                                )
                            );
                            return false;
                        }
                    } else {
                        if (apn is COSStream) {
                            ContextHelper.ValidateElement(
                                this.Ctx,
                                new PDFormXObject((COSStream)apn),
                                PreflightConfiguration.GraphicProcess
                            );
                        } else {
                            this.Ctx.AddValidationError(
                                new ValidationResult.ValidationError(
                                    PreflightConstants.ErrorAnnotInvalidApContent,
                                    "The N Appearance must be a Stream"
                                )
                            );
                            return false;
                        }
                    }
                }
            }
        } else {
            if (this.PdAnnot is PDAnnotationWidget && this.PdAnnot.Appearance == null) {
                this.Ctx.AddValidationError(
                    new ValidationResult.ValidationError(
                        PreflightConstants.ErrorAnnotInvalidApContent,
                        "widget annotation lacks an appearance dictionary"
                    )
                );
                return false;
            }
        }
        return isValid;
    }

    protected internal virtual bool CheckActions() {
        ContextHelper.ValidateElement(
            this.Ctx,
            this.AnnotDictionary,
            PreflightConfiguration.ActionsProcess
        );
        return true;
    }

    protected internal virtual bool CheckPopup() {
        var cosPopup =
            this.AnnotDictionary.GetDictionaryObject(COSName.GetPDFName(PDAnnotationPopup.SubType));
        if (cosPopup != null) {
            if (cosPopup is not COSDictionary) {
                this.Ctx.AddValidationError(
                    new ValidationResult.ValidationError(
                        PreflightConstants.ErrorSyntaxDictInvalid,
                        "An Annotation has a Popup entry, but the value is missing or isn't a dictionary"
                    )
                );
                return false;
            }
            var annotations = this.Ctx.AnnotationsOfPopup;
            var added = annotations.Add(this.AnnotDictionary);
            try {
                var isCycle = annotations.Contains((COSDictionary)cosPopup);
                if (isCycle || annotations.Count >= Nesting.Limit) {
                    this.Ctx.AddValidationError(
                        new ValidationResult.ValidationError(
                            PreflightConstants.ErrorSyntaxDictInvalid,
                            isCycle
                                ? "The Popup entries of an Annotation are a cycle"
                                : Nesting.Message("Popup annotations")
                        )
                    );
                    return false;
                }
                var popupVal =
                    this.annotFact.GetAnnotationValidator(this.Ctx, (COSDictionary)cosPopup);
                return popupVal.Validate();
            } finally {
                if (added) {
                    annotations.Remove(this.AnnotDictionary);
                }
            }
        }
        return true;
    }

    public virtual bool Validate() {
        var isValid = CheckMandatoryFields();
        isValid = CheckFlags() && isValid;
        isValid = CheckColors() && isValid;
        isValid = CheckAP() && isValid;
        isValid = CheckCA() && isValid;
        isValid = CheckActions() && isValid;
        isValid = CheckPopup() && isValid;
        return isValid;
    }

    protected internal virtual bool CheckMandatoryFields() {
        var subtype = this.AnnotDictionary.ContainsKey(COSName.Subtype);
        var rect = this.AnnotDictionary.ContainsKey(COSName.Rect);
        var result = subtype && rect && CheckSpecificMandatoryFields();
        if (!result) {
            this.Ctx.AddValidationError(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorAnnotMissingFields,
                    $"A mandatory field for the {this.PdAnnot.Subtype} annotation is missing"
                )
            );
        }
        return result;
    }

    protected internal virtual bool CheckSpecificMandatoryFields() {
        return true;
    }

    public void SetFactory(AnnotationValidatorFactory fact) {
        this.annotFact = fact;
    }

    /// <summary>
    /// Finds the type of the field, which can be in a parent. Returns false, after adding an
    /// error, when the parents are a cycle.
    /// </summary>
    bool FindFieldType(out COSBase ft) {
        var types = this.Ctx.FieldTypes;
        var seen = new HashSet<COSDictionary>();
        var node = this.AnnotDictionary;
        var isCycle = false;
        ft = null;
        while (ft == null && node != null) {
            if (types.TryGetValue(node, out var known)) {
                (ft, isCycle) = known;
                break;
            }
            if (!seen.Add(node)) {
                isCycle = true;
                break;
            }
            ft = node.GetDictionaryObject(COSName.Ft);
            node = node.GetDictionaryObject(COSName.Parent) as COSDictionary;
        }
        foreach (var dictionary in seen) {
            types[dictionary] = (ft, isCycle);
        }
        if (isCycle) {
            this.Ctx.AddValidationError(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorSyntaxDictInvalid,
                    "The Parent entries of an Annotation are a cycle"
                )
            );
        }
        return !isCycle;
    }
}
