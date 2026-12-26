// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/pagenavigation/PDThreadBead.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Common;

namespace DripSharp.PdfCarton.PdModel.Interactive.PageNavigation;

public class PDThreadBead : ICOSObjectable {
    readonly COSDictionary bead = null;

    public PDThreadBead(COSDictionary b) {
        this.bead = b;
    }

    public PDThreadBead() {
        this.bead = new COSDictionary();
        this.bead.SetItem(COSName.Type, COSName.Bead);
        NextBead = this;
        PreviousBead = this;
    }

    public virtual COSDictionary COSObject => this.bead;

    public virtual PDThread Thread {
        get {
            var dic = this.bead.GetCOSDictionary(COSName.T);
            return dic != null ? new PDThread(dic) : (PDThread)null;
        }
        set => this.bead.SetItem(COSName.T, value);
    }

    public virtual PDThreadBead NextBead {
        get => new PDThreadBead(this.bead.GetCOSDictionary(COSName.N));
        protected internal set => this.bead.SetItem(COSName.N, value);
    }

    public virtual PDThreadBead PreviousBead {
        get => new PDThreadBead(this.bead.GetCOSDictionary(COSName.V));
        protected internal set => this.bead.SetItem(COSName.V, value);
    }

    public virtual void AppendBead(PDThreadBead append) {
        var nextBead = NextBead;
        nextBead.PreviousBead = append;
        append.NextBead = nextBead;
        NextBead = append;
        append.PreviousBead = this;
    }

    public virtual PDPage Page {
        get {
            var dic = this.bead.GetCOSDictionary(COSName.P);
            return dic != null ? new PDPage(dic) : (PDPage)null;
        }
        set => this.bead.SetItem(COSName.P, value);
    }

    public virtual PDRectangle Rectangle {
        get {
            var array = this.bead.GetCOSArray(COSName.R);
            return array != null ? new PDRectangle(array) : (PDRectangle)null;
        }
        set => this.bead.SetItem(COSName.R, value);
    }

    COSBase ICOSObjectable.COSObject => COSObject;
}
