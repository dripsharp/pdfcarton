// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/action/PDActionNamed.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;

namespace DripSharp.PdfCarton.PdModel.Interactive.Actions;

public class PDActionNamed : PDAction {
    public const string SubTypeValue = "Named";

    public PDActionNamed() {
        SubType = SubTypeValue;
    }

    public PDActionNamed(COSDictionary a) : base(a) { }

    public virtual string N {
        get => base.action.GetNameAsString("N");
        set => base.action.SetName("N", value);
    }
}
