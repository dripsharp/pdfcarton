// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/action/PDDocumentCatalogAdditionalActions.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Common;

namespace DripSharp.PdfCarton.PdModel.Interactive.Actions;

public class PDDocumentCatalogAdditionalActions : ICOSObjectable {
    readonly COSDictionary actions = null;

    public PDDocumentCatalogAdditionalActions() {
        this.actions = new COSDictionary();
    }

    public PDDocumentCatalogAdditionalActions(COSDictionary a) {
        this.actions = a;
    }

    public virtual COSDictionary COSObject => this.actions;

    public virtual PDAction WC {
        get {
            var wc = this.actions.GetCOSDictionary(COSName.Wc);
            return wc != null ? PDActionFactory.CreateAction(wc) : (PDAction)null;
        }
        set => this.actions.SetItem(COSName.Wc, value);
    }

    public virtual PDAction WS {
        get {
            var ws = this.actions.GetCOSDictionary(COSName.Ws);
            return ws != null ? PDActionFactory.CreateAction(ws) : (PDAction)null;
        }
        set => this.actions.SetItem(COSName.Ws, value);
    }

    public virtual PDAction DS {
        get {
            var ds = this.actions.GetCOSDictionary(COSName.Ds);
            return ds != null ? PDActionFactory.CreateAction(ds) : (PDAction)null;
        }
        set => this.actions.SetItem(COSName.Ds, value);
    }

    public virtual PDAction WP {
        get {
            var wp = this.actions.GetCOSDictionary(COSName.Wp);
            return wp != null ? PDActionFactory.CreateAction(wp) : (PDAction)null;
        }
        set => this.actions.SetItem(COSName.Wp, value);
    }

    public virtual PDAction DP {
        get {
            var dp = this.actions.GetCOSDictionary(COSName.Dp);
            return dp != null ? PDActionFactory.CreateAction(dp) : (PDAction)null;
        }
        set => this.actions.SetItem(COSName.Dp, value);
    }

    COSBase ICOSObjectable.COSObject => COSObject;
}
