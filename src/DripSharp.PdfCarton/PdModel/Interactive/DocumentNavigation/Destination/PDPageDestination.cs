// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/documentnavigation/destination/PDPageDestination.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using DripSharp.PdfCarton.Cos;

namespace DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Destination;

public abstract class PDPageDestination : PDDestination {
    protected internal readonly COSArray Array = null;

    protected internal PDPageDestination() {
        this.Array = new COSArray();
    }

    protected internal PDPageDestination(COSArray arr) {
        this.Array = arr;
    }

    public virtual PDPage Page {
        get {
            PDPage retval = null;
            if (this.Array.Count > 0) {
                var page = this.Array.GetObject(0);
                if (page is COSDictionary) {
                    retval = new PDPage((COSDictionary)page);
                }
            }
            return retval;
        }
        set => this.Array.Set(0, value);
    }

    public virtual int PageNumber {
        get {
            int retval = -1;
            if (this.Array.Count > 0) {
                var page = this.Array.GetObject(0);
                if (page is COSNumber) {
                    retval = ((COSNumber)page).IntValue;
                }
            }
            return retval;
        }
        set => this.Array.Set(0, value);
    }

    public virtual int RetrievePageNumber() {
        int retval = -1;
        if (this.Array.Count > 0) {
            var page = this.Array.GetObject(0);
            if (page is COSNumber) {
                retval = ((COSNumber)page).IntValue;
            } else {
                if (page is COSDictionary) {
                    return IndexOfPageTree((COSDictionary)page);
                }
            }
        }
        return retval;
    }

    int IndexOfPageTree(COSDictionary pageDict) {
        var parent = pageDict;
        var seen = new HashSet<COSDictionary>();
        while (true) {
            if (!seen.Add(parent)) {
                // The parents are a cycle, so there is no root to count from.
                return -1;
            }
            var prevParent = parent.GetCOSDictionary(COSName.Parent, COSName.P);
            if (prevParent == null) {
                break;
            }
            parent = prevParent;
        }
        if (parent.ContainsKey(COSName.Kids) && COSName.Pages.Equals(parent.GetCOSName(COSName.Type))) {
            var pages = new PDPageTree(parent);
            return pages.IndexOf(new PDPage(pageDict));
        }
        return -1;
    }

    public override COSBase COSObject => this.Array;
}
