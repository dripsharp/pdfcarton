// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/action/PDActionFactory.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;

namespace DripSharp.PdfCarton.PdModel.Interactive.Actions;

public sealed class PDActionFactory {
    PDActionFactory() { }

    public static PDAction CreateAction(COSDictionary action) {
        PDAction retval = null;
        if (action != null) {
            var type = action.GetNameAsString(COSName.S);
            if (type != null) {
                switch (type) {
                    case PDActionJavaScript.SubTypeValue:
                        retval = new PDActionJavaScript(action);
                        break;
                    case PDActionGoTo.SubTypeValue:
                        retval = new PDActionGoTo(action);
                        break;
                    case PDActionLaunch.SubTypeValue:
                        retval = new PDActionLaunch(action);
                        break;
                    case PDActionRemoteGoTo.SubTypeValue:
                        retval = new PDActionRemoteGoTo(action);
                        break;
                    case PDActionURI.SubTypeValue:
                        retval = new PDActionURI(action);
                        break;
                    case PDActionNamed.SubTypeValue:
                        retval = new PDActionNamed(action);
                        break;
                    case PDActionSound.SubTypeValue:
                        retval = new PDActionSound(action);
                        break;
                    case PDActionMovie.SubTypeValue:
                        retval = new PDActionMovie(action);
                        break;
                    case PDActionImportData.SubTypeValue:
                        retval = new PDActionImportData(action);
                        break;
                    case PDActionResetForm.SubTypeValue:
                        retval = new PDActionResetForm(action);
                        break;
                    case PDActionHide.SubTypeValue:
                        retval = new PDActionHide(action);
                        break;
                    case PDActionSubmitForm.SubTypeValue:
                        retval = new PDActionSubmitForm(action);
                        break;
                    case PDActionThread.SubTypeValue:
                        retval = new PDActionThread(action);
                        break;
                    case PDActionEmbeddedGoTo.SubTypeValue:
                        retval = new PDActionEmbeddedGoTo(action);
                        break;
                    default:
                        break;
                }
            }
        }
        return retval;
    }
}
