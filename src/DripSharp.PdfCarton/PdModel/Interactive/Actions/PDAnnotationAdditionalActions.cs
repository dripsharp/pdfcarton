// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/action/PDAnnotationAdditionalActions.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Common;

namespace DripSharp.PdfCarton.PdModel.Interactive.Actions;

public class PDAnnotationAdditionalActions : ICOSObjectable {
    readonly COSDictionary actions = null;

    public PDAnnotationAdditionalActions() {
        this.actions = new COSDictionary();
    }

    public PDAnnotationAdditionalActions(COSDictionary a) {
        this.actions = a;
    }

    public virtual COSDictionary COSObject => this.actions;

    public virtual PDAction E {
        get {
            var e = this.actions.GetCOSDictionary(COSName.E);
            return e != null ? PDActionFactory.CreateAction(e) : (PDAction)null;
        }
        set => this.actions.SetItem(COSName.E, value);
    }

    public virtual PDAction X {
        get {
            var x = this.actions.GetCOSDictionary(COSName.X);
            return x != null ? PDActionFactory.CreateAction(x) : (PDAction)null;
        }
        set => this.actions.SetItem(COSName.X, value);
    }

    public virtual PDAction D {
        get {
            var d = this.actions.GetCOSDictionary(COSName.D);
            return d != null ? PDActionFactory.CreateAction(d) : (PDAction)null;
        }
        set => this.actions.SetItem(COSName.D, value);
    }

    public virtual PDAction U {
        get {
            var u = this.actions.GetCOSDictionary(COSName.U);
            return u != null ? PDActionFactory.CreateAction(u) : (PDAction)null;
        }
        set => this.actions.SetItem(COSName.U, value);
    }

    public virtual PDAction Fo {
        get {
            var fo = this.actions.GetCOSDictionary(COSName.Fo);
            return fo != null ? PDActionFactory.CreateAction(fo) : (PDAction)null;
        }
        set => this.actions.SetItem(COSName.Fo, value);
    }

    public virtual PDAction Bl {
        get {
            var bl = this.actions.GetCOSDictionary(COSName.Bl);
            return bl != null ? PDActionFactory.CreateAction(bl) : (PDAction)null;
        }
        set => this.actions.SetItem(COSName.Bl, value);
    }

    public virtual PDAction PO {
        get {
            var po = this.actions.GetCOSDictionary(COSName.Po);
            return po != null ? PDActionFactory.CreateAction(po) : (PDAction)null;
        }
        set => this.actions.SetItem(COSName.Po, value);
    }

    public virtual PDAction PC {
        get {
            var pc = this.actions.GetCOSDictionary(COSName.Pc);
            return pc != null ? PDActionFactory.CreateAction(pc) : (PDAction)null;
        }
        set => this.actions.SetItem(COSName.Pc, value);
    }

    public virtual PDAction PV {
        get {
            var pv = this.actions.GetCOSDictionary(COSName.Pv);
            return pv != null ? PDActionFactory.CreateAction(pv) : (PDAction)null;
        }
        set => this.actions.SetItem(COSName.Pv, value);
    }

    public virtual PDAction PI {
        get {
            var pi = this.actions.GetCOSDictionary(COSName.Pi);
            return pi != null ? PDActionFactory.CreateAction(pi) : (PDAction)null;
        }
        set => this.actions.SetItem(COSName.Pi, value);
    }

    COSBase ICOSObjectable.COSObject => COSObject;
}
