// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/action/PDURIDictionary.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Common;

namespace DripSharp.PdfCarton.PdModel.Interactive.Actions;

public class PDURIDictionary : ICOSObjectable {
    readonly COSDictionary uriDictionary = null;

    public PDURIDictionary() {
        this.uriDictionary = new COSDictionary();
    }

    public PDURIDictionary(COSDictionary dictionary) {
        this.uriDictionary = dictionary;
    }

    public virtual COSDictionary COSObject => this.uriDictionary;

    public virtual string Base {
        get => COSObject.GetString("Base");
        set => COSObject.SetString("Base", value);
    }

    COSBase ICOSObjectable.COSObject => COSObject;
}
