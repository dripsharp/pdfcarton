// Mechanically translated from: org/apache/pdfbox/pdmodel/documentinterchange/markedcontent/PDPropertyList.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.PdfCarton.PdModel.Graphics.OptionalContent;

namespace DripSharp.PdfCarton.PdModel.DocumentInterchange.MarkedContent;

public class PDPropertyList : ICOSObjectable {
    protected internal readonly COSDictionary Dict = null;

    public static PDPropertyList Create(COSDictionary dict) {
        var item = dict.GetItem(COSName.Type);
        if (COSName.Ocg.Equals(item)) {
            return new PDOptionalContentGroup(dict);
        } else {
            if (COSName.Ocmd.Equals(item)) {
                return new PDOptionalContentMembershipDictionary(dict);
            } else {
                return new PDPropertyList(dict);
            }
        }
    }

    protected internal PDPropertyList() {
        this.Dict = new COSDictionary();
    }

    protected internal PDPropertyList(COSDictionary dict) {
        this.Dict = dict;
    }

    public virtual COSDictionary COSObject => this.Dict;

    COSBase ICOSObjectable.COSObject => COSObject;
}
