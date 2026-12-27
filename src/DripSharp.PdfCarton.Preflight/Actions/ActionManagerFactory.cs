// Mechanically translated from: org/apache/pdfbox/preflight/action/ActionManagerFactory.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Interactive.Actions;
using DripSharp.PdfCarton.Preflight.Exceptions;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Preflight.Actions;

public class ActionManagerFactory {
    public IList<AbstractActionManager> GetActionManagers(
        PreflightContext ctx,
        COSDictionary dictionary
    ) {
        IList<AbstractActionManager> result = new List<AbstractActionManager>(0);
        IDictionary<COSObjectKey, bool> alreadyCreated =
            JavaCompat.NewJavaDictionary<COSObjectKey, bool>();
        var aDict = dictionary.GetDictionaryObject(COSName.A);
        if (aDict != null) {
            CallCreateAction(aDict, ctx, result, alreadyCreated);
        }
        var oaDict = dictionary.GetDictionaryObject(COSName.OpenAction);
        if (oaDict != null && oaDict is not COSArray) {
            CallCreateAction(oaDict, ctx, result, alreadyCreated);
        }
        var aaDict = dictionary.GetCOSDictionary(COSName.Aa);
        if (aaDict != null) {
            foreach (var name in aaDict.KeySet()) {
                CallCreateAction(
                    aaDict.GetDictionaryObject(name),
                    ctx,
                    result,
                    name.Value,
                    alreadyCreated
                );
            }
        }
        return result;
    }

    void CallCreateAction(
        COSBase aDict,
        PreflightContext ctx,
        IList<AbstractActionManager> result,
        IDictionary<COSObjectKey, bool> alreadyCreated
    ) {
        CallCreateAction(aDict, ctx, result, (string)null, alreadyCreated);
    }

    void CallCreateAction(
        COSBase aDict,
        PreflightContext ctx,
        IList<AbstractActionManager> result,
        string additionActionKey,
        IDictionary<COSObjectKey, bool> alreadyCreated
    ) {
        if (aDict is COSDictionary
            || (aDict is COSObject && ((COSObject)aDict).GetObject() is COSDictionary)
        ) {
            if (aDict is COSObject) {
                var cosObj = (COSObject)aDict;
                var cok = cosObj.Key;
                var indirectDict = (COSDictionary)cosObj.GetObject();
                if (!JavaCompat.MapContainsKey(alreadyCreated, cok)) {
                    result.Add(CreateActionManager(ctx, indirectDict, additionActionKey));
                    alreadyCreated[cok] = true;
                }
            } else {
                result.Add(CreateActionManager(ctx, (COSDictionary)aDict, additionActionKey));
            }
        } else {
            ctx.AddValidationError(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorActionInvalidType,
                    "Action entry isn't an instance of COSDictionary"
                )
            );
        }
    }

    public IList<AbstractActionManager> GetNextActions(
        PreflightContext ctx,
        COSDictionary actionDictionary
    ) {
        IList<AbstractActionManager> result = new List<AbstractActionManager>(0);
        IDictionary<COSObjectKey, bool> alreadyCreated =
            JavaCompat.NewJavaDictionary<COSObjectKey, bool>();
        var nextDict = actionDictionary.GetDictionaryObject(COSName.Next);
        if (nextDict != null) {
            if (nextDict is COSArray) {
                var array = (COSArray)nextDict;
                for (int i = 0; i < array.Count; ++i) {
                    CallCreateAction(array.GetObject(i), ctx, result, alreadyCreated);
                }
            } else {
                CallCreateAction(nextDict, ctx, result, alreadyCreated);
            }
        }
        return result;
    }

    protected internal virtual AbstractActionManager CreateActionManager(
        PreflightContext ctx,
        COSDictionary action,
        string aaKey
    ) {
        var type = action.GetNameAsString(COSName.Type);
        if (type != null && PDAction.TypeValue != type) {
            throw new ValidationException("The given dictionary isn't the dictionary of an Action");
        }
        var s = action.GetNameAsString(COSName.S);
        if (PDActionGoTo.SubTypeValue == s) {
            return new GoToAction(this, action, ctx, aaKey);
        }
        if (PDActionRemoteGoTo.SubTypeValue == s) {
            return new GoToRemoteAction(this, action, ctx, aaKey);
        }
        if (PDActionThread.SubTypeValue == s) {
            return new ThreadAction(this, action, ctx, aaKey);
        }
        if (PDActionURI.SubTypeValue == s) {
            return new UriAction(this, action, ctx, aaKey);
        }
        if (PDActionHide.SubTypeValue == s) {
            return new HideAction(this, action, ctx, aaKey);
        }
        if (PDActionNamed.SubTypeValue == s) {
            return new NamedAction(this, action, ctx, aaKey);
        }
        if (PDActionSubmitForm.SubTypeValue == s) {
            return new SubmitAction(this, action, ctx, aaKey);
        }
        if (PDActionLaunch.SubTypeValue == s
            || PDActionSound.SubTypeValue == s
            || PDActionMovie.SubTypeValue == s
            || PDActionResetForm.SubTypeValue == s
            || PDActionImportData.SubTypeValue == s
            || PDActionJavaScript.SubTypeValue == s
            || PreflightConstants.ActionDictionaryValueAtypeSetstate == s
            || PreflightConstants.ActionDictionaryValueAtypeNoop == s
        ) {
            return new InvalidAction(this, action, ctx, aaKey, s);
        }
        return new UndefAction(this, action, ctx, aaKey, s);
    }
}
