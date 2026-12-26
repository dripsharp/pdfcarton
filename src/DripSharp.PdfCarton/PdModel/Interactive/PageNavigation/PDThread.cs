// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/pagenavigation/PDThread.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Common;

namespace DripSharp.PdfCarton.PdModel.Interactive.PageNavigation;

public class PDThread : ICOSObjectable {
    readonly COSDictionary thread = null;

    public PDThread(COSDictionary t) {
        this.thread = t;
    }

    public PDThread() {
        this.thread = new COSDictionary();
        this.thread.SetItem(COSName.Type, COSName.Thread);
    }

    public virtual COSDictionary COSObject => this.thread;

    public virtual PDDocumentInformation ThreadInfo {
        get {
            var info = this.thread.GetCOSDictionary(COSName.I);
            return info != null ? new PDDocumentInformation(info) : (PDDocumentInformation)null;
        }
        set => this.thread.SetItem(COSName.I, value);
    }

    public virtual PDThreadBead FirstBead {
        get {
            var bead = this.thread.GetCOSDictionary(COSName.F);
            return bead != null ? new PDThreadBead(bead) : (PDThreadBead)null;
        }
        set {
            if (value != null) {
                value.Thread = this;
            }
            this.thread.SetItem(COSName.F, value);
        }
    }

    COSBase ICOSObjectable.COSObject => COSObject;
}
