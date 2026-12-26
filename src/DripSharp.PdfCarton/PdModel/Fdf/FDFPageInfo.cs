// Mechanically translated from: org/apache/pdfbox/pdmodel/fdf/FDFPageInfo.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Common;

namespace DripSharp.PdfCarton.PdModel.Fdf;

public class FDFPageInfo : ICOSObjectable {
    readonly COSDictionary pageInfo = null;

    public FDFPageInfo() {
        this.pageInfo = new COSDictionary();
    }

    public FDFPageInfo(COSDictionary p) {
        this.pageInfo = p;
    }

    public virtual COSDictionary COSObject => this.pageInfo;

    COSBase ICOSObjectable.COSObject => COSObject;
}
