// Mechanically translated from: org/apache/pdfbox/pdmodel/fdf/FDFPage.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Common;

namespace DripSharp.PdfCarton.PdModel.Fdf;

public class FDFPage : ICOSObjectable {
    readonly COSDictionary page = null;

    public FDFPage() {
        this.page = new COSDictionary();
    }

    public FDFPage(COSDictionary p) {
        this.page = p;
    }

    public virtual COSDictionary COSObject => this.page;

    public virtual IList<FDFTemplate> Templates {
        get {
            var array = this.page.GetCOSArray(COSName.Templates);
            if (array != null) {
                IList<FDFTemplate> objects = new List<FDFTemplate>(array.Count);
                for (int i = 0; i < array.Count; i++) {
                    objects.Add(new FDFTemplate((COSDictionary)array.GetObject(i)));
                }
                return new COSArrayList<FDFTemplate>(objects, array);
            }
            return null;
        }
        set => this.page.SetItem(COSName.Templates, new COSArray(value));
    }

    public virtual FDFPageInfo PageInfo {
        get {
            FDFPageInfo retval = null;
            var dict = this.page.GetCOSDictionary(COSName.Info);
            if (dict != null) {
                retval = new FDFPageInfo(dict);
            }
            return retval;
        }
        set => this.page.SetItem(COSName.Info, value);
    }

    COSBase ICOSObjectable.COSObject => COSObject;
}
