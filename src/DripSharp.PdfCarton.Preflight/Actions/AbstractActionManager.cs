// Mechanically translated from: org/apache/pdfbox/preflight/action/AbstractActionManager.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Runtime.CompilerServices;
using DripSharp.PdfCarton.Cos;

namespace DripSharp.PdfCarton.Preflight.Actions;

public abstract class AbstractActionManager {
    ActionManagerFactory actionFact = null;

    string aaKey = null;

    protected internal COSDictionary actionDictionary = null;

    protected internal PreflightContext Context = null;

    internal AbstractActionManager(
        ActionManagerFactory amFact,
        COSDictionary adict,
        PreflightContext ctx,
        string aaKey
    ) {
        this.actionFact = amFact;
        this.actionDictionary = adict;
        this.aaKey = aaKey;
        this.Context = ctx;
    }

    public virtual bool IsAdditionalAction => this.aaKey != null;

    public virtual COSDictionary ActionDictionary => this.actionDictionary;

    public virtual string AdditionalActionKey => this.aaKey;

    protected internal virtual bool ValidNextActions() {
        var lActions = this.actionFact.GetNextActions(this.Context, this.actionDictionary);
        foreach (var nAction in lActions) {
            if (!nAction.InnerValid()) {
                return false;
            }
        }
        return true;
    }

    public virtual bool IsValid {
        get {
            RuntimeHelpers.EnsureSufficientExecutionStack();
            return Valid(false);
        }
    }

    public virtual bool Valid(bool additionalActionAuth) {
        RuntimeHelpers.EnsureSufficientExecutionStack();
        if (IsAdditionalAction && !additionalActionAuth) {
            this.Context.AddValidationError(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorActionForbiddenAdditionalAction,
                    "Additional Action are forbidden"
                )
            );
            return false;
        }
        if (InnerValid()) {
            return ValidNextActions();
        }
        return true;
    }

    protected internal abstract bool InnerValid();
}
