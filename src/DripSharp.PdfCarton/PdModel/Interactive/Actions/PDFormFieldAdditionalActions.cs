// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/action/PDFormFieldAdditionalActions.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Common;

namespace DripSharp.PdfCarton.PdModel.Interactive.Actions;

public class PDFormFieldAdditionalActions : ICOSObjectable {
    readonly COSDictionary actions = null;

    public PDFormFieldAdditionalActions() {
        this.actions = new COSDictionary();
    }

    public PDFormFieldAdditionalActions(COSDictionary a) {
        this.actions = a;
    }

    public virtual COSDictionary COSObject => this.actions;

    public virtual PDAction K {
        get {
            var k = this.actions.GetCOSDictionary(COSName.K);
            return k != null ? PDActionFactory.CreateAction(k) : (PDAction)null;
        }
        set => this.actions.SetItem(COSName.K, value);
    }

    public virtual PDAction F {
        get {
            var f = this.actions.GetCOSDictionary(COSName.F);
            return f != null ? PDActionFactory.CreateAction(f) : (PDAction)null;
        }
        set => this.actions.SetItem(COSName.F, value);
    }

    public virtual PDAction V {
        get {
            var v = this.actions.GetCOSDictionary(COSName.V);
            return v != null ? PDActionFactory.CreateAction(v) : (PDAction)null;
        }
        set => this.actions.SetItem(COSName.V, value);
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
