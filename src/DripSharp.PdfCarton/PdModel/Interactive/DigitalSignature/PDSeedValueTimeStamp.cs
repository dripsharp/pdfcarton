// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/digitalsignature/PDSeedValueTimeStamp.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;

namespace DripSharp.PdfCarton.PdModel.Interactive.DigitalSignature;

public class PDSeedValueTimeStamp {
    readonly COSDictionary dictionary = null;

    public PDSeedValueTimeStamp() {
        this.dictionary = new COSDictionary();
        this.dictionary.IsDirect = true;
    }

    public PDSeedValueTimeStamp(COSDictionary dict) {
        this.dictionary = dict;
        this.dictionary.IsDirect = true;
    }

    public virtual COSDictionary COSObject => this.dictionary;

    public virtual string URL {
        get => this.dictionary.GetString(COSName.Url);
        set => this.dictionary.SetString(COSName.Url, value);
    }

    public virtual bool IsTimestampRequired {
        get => this.dictionary.GetInt(COSName.Ff, 0) != 0;
        set => this.dictionary.SetInt(COSName.Ff, value ? 1 : 0);
    }
}
