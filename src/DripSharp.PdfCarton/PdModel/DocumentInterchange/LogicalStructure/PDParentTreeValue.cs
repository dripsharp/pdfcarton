// Mechanically translated from: org/apache/pdfbox/pdmodel/documentinterchange/logicalstructure/PDParentTreeValue.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.DocumentInterchange.LogicalStructure;

public class PDParentTreeValue : ICOSObjectable {
    internal readonly ICOSObjectable obj = null;

    public PDParentTreeValue(COSArray obj) {
        this.obj = obj;
    }

    public PDParentTreeValue(COSDictionary obj) {
        this.obj = obj;
    }

    public virtual COSBase COSObject => this.obj.COSObject;

    public override string ToString() {
        return JavaCompat.StringValueOf(this.obj);
    }
}
