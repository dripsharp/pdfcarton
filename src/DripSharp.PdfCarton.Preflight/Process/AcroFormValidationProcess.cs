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
    // The fields seen so far and their arrays of kids, and whether the walk is inside them now.
    // Fields can share kids, so that going through them each time would take exponential time.
    readonly Dictionary<COSBase, bool> visited = new Dictionary<COSBase, bool>();

    // The widgets, and arrays of them, seen by each of the two loops over the widgets of a field.
    readonly HashSet<COSBase> checkedWidgets = new HashSet<COSBase>();

    readonly HashSet<COSBase> exploredWidgets = new HashSet<COSBase>();

    // Which arrays of kids have one with a name. Fields can share them.
    NamedKids namedKids = new NamedKids();

    // The number of fields inside each other that are being validated now.
    int depth;

    public override void Validate(PreflightContext ctx) {
        this.visited.Clear();
        this.checkedWidgets.Clear();
        this.exploredWidgets.Clear();
        this.namedKids = new NamedKids();
        this.depth = 0;
        var catalog = ctx.Document.DocumentCatalog;
        if (catalog != null) {
            var acroForm = catalog.GetAcroForm((IPDDocumentFixup)null);
            if (acroForm != null) {
                CheckNeedAppearences(ctx, acroForm);
                try {
                    // The appearances of all fields together get the time of one page.
                    ContextHelper.ValidateInPageTime(
                        ctx,
                        () => ExploreFields(
                            ctx,
                            NewFields(
                                ctx,
                                acroForm,
                                acroForm.COSObject.GetCOSArray(COSName.Fields),
                                (PDNonTerminalField)null
                            )
                        )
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
        if (!Enter(ctx, field.COSObject)) {
            return true;
        }
        if (this.depth >= Nesting.Limit) {
            this.visited[field.COSObject] = false;
            ReportNesting(ctx);
            return true;
        }
        this.depth++;
        try {
            return ValidateNewField(ctx, field);
        } finally {
            this.depth--;
            this.visited[field.COSObject] = false;
        }
    }

    void ReportNesting(PreflightContext ctx) => AddValidationError(
        ctx,
        new ValidationResult.ValidationError(
            PreflightConstants.ErrorPdfProcessing,
            Nesting.Message("Fields")
        )
    );

    bool ValidateNewField(PreflightContext ctx, PDField field) {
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
            if (res) {
                foreach (var widget in NewWidgets(field, this.checkedWidgets)) {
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
            return ExploreWidgets(ctx, NewWidgets(field, this.exploredWidgets));
        } else {
            return res && ExploreKids(ctx, (PDNonTerminalField)field);
        }
    }

    bool ExploreKids(PreflightContext ctx, PDNonTerminalField field) {
        var kids = field.COSObject.GetCOSArray(COSName.Kids);
        if (kids == null || !Enter(ctx, kids)) {
            return true;
        }
        var result = ExploreFields(ctx, NewFields(ctx, field.AcroForm, kids, field));
        this.visited[kids] = false;
        return result;
    }

    // Whether a field or an array of kids is new. If the walk is inside it, a field is below itself.
    bool Enter(PreflightContext ctx, COSBase node) {
        if (this.visited.TryGetValue(node, out var isInside)) {
            if (isInside) {
                AddValidationError(
                    ctx,
                    new ValidationResult.ValidationError(
                        PreflightConstants.ErrorPdfProcessing,
                        "A field is one of its own descendants"
                    )
                );
            }
            return false;
        }
        this.visited[node] = true;
        return true;
    }

    // As PDAcroForm.Fields and PDNonTerminalField.Children, without the fields that are done.
    IList<PDField> NewFields(
        PreflightContext ctx,
        PDAcroForm form,
        COSArray array,
        PDNonTerminalField parent
    ) {
        var fields = new List<PDField>();
        var listed = new HashSet<COSDictionary>();
        for (int i = 0; array != null && i < array.Count; i++) {
            if (array.GetObject(i) is COSDictionary dictionary
                && dictionary != parent?.COSObject
                && (!this.visited.TryGetValue(dictionary, out var isInside) || isInside)
                && listed.Add(dictionary)
            ) {
                if (HasTooManyParents(dictionary)) {
                    ReportNesting(ctx);
                    continue;
                }
                var field = PDField.FromDictionary(form, dictionary, parent, this.namedKids);
                if (field != null) {
                    fields.Add(field);
                }
            }
        }
        return fields;
    }

    // Whether the type of the field, which can be in a parent, is too far away to look for.
    static bool HasTooManyParents(COSDictionary field) {
        var node = field;
        for (int level = 0; node != null && node.GetNameAsString(COSName.Ft) == null; level++) {
            if (level >= Nesting.Limit) {
                return true;
            }
            node = node.GetCOSDictionary(COSName.Parent, COSName.P);
        }
        return false;
    }

    static IList<PDAnnotationWidget> NewWidgets(PDField field, HashSet<COSBase> seen) {
        var widgets = new List<PDAnnotationWidget>();
        var kids = field.COSObject.GetCOSArray(COSName.Kids);
        if (kids == null || seen.Add(kids)) {
            foreach (var widget in field.Widgets) {
                if (seen.Add(widget.COSObject)) {
                    widgets.Add(widget);
                }
            }
        }
        return widgets;
    }
}
