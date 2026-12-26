// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/action/PDActionJavaScript.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;

namespace DripSharp.PdfCarton.PdModel.Interactive.Actions;

public class PDActionJavaScript : PDAction {
    public const string SubTypeValue = "JavaScript";

    public PDActionJavaScript() {
        SubType = SubTypeValue;
    }

    public PDActionJavaScript(string js) : this() {
        Action = js;
    }

    public PDActionJavaScript(COSDictionary a) : base(a) { }

    public virtual string Action {
        get {
            var @base = base.action.GetDictionaryObject(COSName.Js);
            if (@base is COSString) {
                return ((COSString)@base).String;
            } else {
                if (@base is COSStream) {
                    return ((COSStream)@base).ToTextString();
                } else {
                    return null;
                }
            }
        }
        set => base.action.SetString(COSName.Js, value);
    }
}
