// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/annotation/PDExternalDataDictionary.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Common;

namespace DripSharp.PdfCarton.PdModel.Interactive.Annotations;

public class PDExternalDataDictionary : ICOSObjectable {
    readonly COSDictionary dataDictionary = null;

    public PDExternalDataDictionary() {
        this.dataDictionary = new COSDictionary();
        this.dataDictionary.SetName(COSName.Type, "ExData");
    }

    public PDExternalDataDictionary(COSDictionary dictionary) {
        this.dataDictionary = dictionary;
    }

    public virtual COSDictionary COSObject => this.dataDictionary;

    public virtual string Type => COSObject.GetNameAsString(COSName.Type, "ExData");

    public virtual string Subtype {
        get => COSObject.GetNameAsString(COSName.Subtype);
        set => COSObject.SetName(COSName.Subtype, value);
    }

    COSBase ICOSObjectable.COSObject => COSObject;
}
