// Mechanically translated from: org/apache/pdfbox/preflight/annotation/AnnotationValidatorFactory.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Preflight.Actions;
using DripSharp.PdfCarton.Preflight.Exceptions;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Preflight.Annotations;

public abstract class AnnotationValidatorFactory {
    protected internal ActionManagerFactory ActionFact = null;

    protected internal readonly IDictionary<string, Type> ValidatorClasses =
        JavaCompat.NewJavaDictionary<string, Type>();

    public AnnotationValidatorFactory() {
        InitializeClasses();
    }

    public AnnotationValidatorFactory(ActionManagerFactory actionFact) : base() {
        this.ActionFact = actionFact;
    }

    public void SetActionFact(ActionManagerFactory _actionFact) {
        this.ActionFact = _actionFact;
    }

    protected internal abstract void InitializeClasses();

    public AnnotationValidator GetAnnotationValidator(
        PreflightContext ctx,
        COSDictionary annotDic
    ) {
        AnnotationValidator result = null;
        var subtype = annotDic.GetNameAsString(COSName.Subtype);
        var clazz = JavaCompat.MapGet(this.ValidatorClasses, subtype);
        if (clazz == null) {
            ctx.AddValidationError(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorAnnotForbiddenSubtype,
                    $"The subtype isn't authorized : {subtype}"
                )
            );
        } else {
            try {
                var constructor = JavaCompat.ClassGetDeclaredConstructor(
                    clazz,
                    typeof(PreflightContext),
                    typeof(COSDictionary)
                );
                result =
                    JavaCompat.ConstructorInvoke<AnnotationValidator>(constructor, ctx, annotDic);
                result.SetFactory(this);
            } catch (Exception e) when (e is not TypeInitializationException) {
                throw new ValidationException(e.Message, e);
            }
        }
        return result;
    }
}
