// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/action/PDAdditionalActions.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Common;

namespace DripSharp.PdfCarton.PdModel.Interactive.Actions;

public class PDAdditionalActions : ICOSObjectable {
    readonly COSDictionary actions = null;

    public PDAdditionalActions() {
        this.actions = new COSDictionary();
    }

    public PDAdditionalActions(COSDictionary a) {
        this.actions = a;
    }

    public virtual COSDictionary COSObject => this.actions;

    public virtual PDAction F {
        get => PDActionFactory.CreateAction(this.actions.GetCOSDictionary(COSName.F));
        set => this.actions.SetItem(COSName.F, value);
    }

    COSBase ICOSObjectable.COSObject => COSObject;
}
