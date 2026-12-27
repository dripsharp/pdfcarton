// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/action/PDPageAdditionalActions.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Common;

namespace DripSharp.PdfCarton.PdModel.Interactive.Actions;

public class PDPageAdditionalActions : ICOSObjectable {
    readonly COSDictionary actions = null;

    public PDPageAdditionalActions() {
        this.actions = new COSDictionary();
    }

    public PDPageAdditionalActions(COSDictionary a) {
        this.actions = a;
    }

    public virtual COSDictionary COSObject => this.actions;

    public virtual PDAction O {
        get {
            var o = this.actions.GetCOSDictionary(COSName.O);
            return o != null ? PDActionFactory.CreateAction(o) : (PDAction)null;
        }
        set => this.actions.SetItem(COSName.O, value);
    }

    public virtual PDAction C {
        get {
            var c = this.actions.GetCOSDictionary(COSName.C);
            return c != null ? PDActionFactory.CreateAction(c) : (PDAction)null;
        }
        set => this.actions.SetItem(COSName.C, value);
    }

    COSBase ICOSObjectable.COSObject => COSObject;
}
