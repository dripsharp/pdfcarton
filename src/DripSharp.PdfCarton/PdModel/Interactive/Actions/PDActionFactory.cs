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
                    case var __case_56_26_0
                        when object.Equals(__case_56_26_0, PDActionJavaScript.SubTypeValue):
                        retval = new PDActionJavaScript(action);
                        break;
                    case var __case_59_26_0
                        when object.Equals(__case_59_26_0, PDActionGoTo.SubTypeValue):
                        retval = new PDActionGoTo(action);
                        break;
                    case var __case_62_26_0
                        when object.Equals(__case_62_26_0, PDActionLaunch.SubTypeValue):
                        retval = new PDActionLaunch(action);
                        break;
                    case var __case_65_26_0
                        when object.Equals(__case_65_26_0, PDActionRemoteGoTo.SubTypeValue):
                        retval = new PDActionRemoteGoTo(action);
                        break;
                    case var __case_68_26_0
                        when object.Equals(__case_68_26_0, PDActionURI.SubTypeValue):
                        retval = new PDActionURI(action);
                        break;
                    case var __case_71_26_0
                        when object.Equals(__case_71_26_0, PDActionNamed.SubTypeValue):
                        retval = new PDActionNamed(action);
                        break;
                    case var __case_74_26_0
                        when object.Equals(__case_74_26_0, PDActionSound.SubTypeValue):
                        retval = new PDActionSound(action);
                        break;
                    case var __case_77_26_0
                        when object.Equals(__case_77_26_0, PDActionMovie.SubTypeValue):
                        retval = new PDActionMovie(action);
                        break;
                    case var __case_80_26_0
                        when object.Equals(__case_80_26_0, PDActionImportData.SubTypeValue):
                        retval = new PDActionImportData(action);
                        break;
                    case var __case_83_26_0
                        when object.Equals(__case_83_26_0, PDActionResetForm.SubTypeValue):
                        retval = new PDActionResetForm(action);
                        break;
                    case var __case_86_26_0
                        when object.Equals(__case_86_26_0, PDActionHide.SubTypeValue):
                        retval = new PDActionHide(action);
                        break;
                    case var __case_89_26_0
                        when object.Equals(__case_89_26_0, PDActionSubmitForm.SubTypeValue):
                        retval = new PDActionSubmitForm(action);
                        break;
                    case var __case_92_26_0
                        when object.Equals(__case_92_26_0, PDActionThread.SubTypeValue):
                        retval = new PDActionThread(action);
                        break;
                    case var __case_95_26_0
                        when object.Equals(__case_95_26_0, PDActionEmbeddedGoTo.SubTypeValue):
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
