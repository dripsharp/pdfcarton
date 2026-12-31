// Mechanically translated from: org/apache/pdfbox/preflight/process/AcroFormValidationProcess.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Fixup;
using DripSharp.PdfCarton.PdModel.Interactive.Annotations;
using DripSharp.PdfCarton.PdModel.Interactive.Form;
using DripSharp.PdfCarton.Preflight.Exceptions;
using DripSharp.PdfCarton.Preflight.Utils;

namespace DripSharp.PdfCarton.Preflight.Process;

public class AcroFormValidationProcess : AbstractProcess {
    public override void Validate(PreflightContext ctx) {
        var catalog = ctx.Document.DocumentCatalog;
        if (catalog != null) {
            var acroForm = catalog.GetAcroForm((IPDDocumentFixup)null);
            if (acroForm != null) {
                CheckNeedAppearences(ctx, acroForm);
                try {
                    // The appearances of all fields together get the time of one page.
                    ContextHelper.ValidateInPageTime(
                        ctx,
                        () => ExploreFields(ctx, acroForm.Fields)
                    );
                } catch (IOException e) {
                    throw new ValidationException(
                        $"Unable to get the list of fields : {e.Message}",
                        e
                    );
                }
            }
        } else {
            ctx.AddValidationError(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorSyntaxNocatalog,
                    "There is no Catalog entry in the Document"
                )
            );
        }
    }

    protected internal virtual void CheckNeedAppearences(
        PreflightContext ctx,
        PDAcroForm acroForm
    ) {
        if (acroForm.NeedAppearances) {
            AddValidationError(
                ctx,
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorSyntaxDictInvalid,
                    "NeedAppearance is present with the value \"true\""
                )
            );
        }
    }

    protected internal virtual bool ExploreFields(PreflightContext ctx, IList<PDField> fields) {
        foreach (var field in fields) {
            if (!ValidateField(ctx, field)) {
                return false;
            }
        }
        return true;
    }

    protected internal virtual bool ExploreWidgets(
        PreflightContext ctx,
        IList<PDAnnotationWidget> widgets
    ) {
        foreach (var widget in widgets) {
            ContextHelper.ValidateElement(
                ctx,
                widget.COSObject,
                PreflightConfiguration.AnnotationsProcess
            );
        }
        return true;
    }

    protected internal virtual bool ValidateField(PreflightContext ctx, PDField field) {
        RuntimeHelpers.EnsureSufficientExecutionStack();
        bool res = true;
        var aa = field.Actions;
        if (aa != null) {
            AddValidationError(
                ctx,
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorActionForbiddenAdditionalActionsField,
                    "\"AA\" must not be used in a Field dictionary"
                )
            );
            res = false;
        }
        if (field is PDTerminalField) {
            var widgets = field.Widgets;
            if (res && widgets != null) {
                foreach (var widget in widgets) {
                    ContextHelper.ValidateElement(
                        ctx,
                        widget.COSObject,
                        PreflightConfiguration.AnnotationsProcess
                    );
                    var act = widget.COSObject.GetDictionaryObject(COSName.A);
                    if (act != null) {
                        AddValidationError(
                            ctx,
                            new ValidationResult.ValidationError(
                                PreflightConstants.ErrorActionForbiddenWidgetActionField,
                                "\"A\" must not be used in a widget annotation"
                            )
                        );
                        return false;
                    }
                }
            }
            return ExploreWidgets(ctx, field.Widgets);
        } else {
            return res && ExploreFields(ctx, ((PDNonTerminalField)field).Children);
        }
    }
}
