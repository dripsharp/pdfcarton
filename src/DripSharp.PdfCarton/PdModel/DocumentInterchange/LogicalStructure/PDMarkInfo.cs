// Mechanically translated from: org/apache/pdfbox/pdmodel/documentinterchange/logicalstructure/PDMarkInfo.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Common;

namespace DripSharp.PdfCarton.PdModel.DocumentInterchange.LogicalStructure;

public class PDMarkInfo : ICOSObjectable {
    readonly COSDictionary dictionary = null;

    public PDMarkInfo() {
        this.dictionary = new COSDictionary();
    }

    public PDMarkInfo(COSDictionary dic) {
        this.dictionary = dic;
    }

    public virtual COSDictionary COSObject => this.dictionary;

    public virtual bool IsMarked {
        get => this.dictionary.GetBoolean("Marked", false);
        set => this.dictionary.SetBoolean("Marked", value);
    }

    public virtual bool UsesUserProperties => this.dictionary.GetBoolean("UserProperties", false);

    public virtual void SetUserProperties(bool userProps) {
        this.dictionary.SetBoolean("UserProperties", userProps);
    }

    public virtual bool IsSuspect {
        get => this.dictionary.GetBoolean("Suspects", false);
        set => this.dictionary.SetBoolean("Suspects", false);
    }

    COSBase ICOSObjectable.COSObject => COSObject;
}
