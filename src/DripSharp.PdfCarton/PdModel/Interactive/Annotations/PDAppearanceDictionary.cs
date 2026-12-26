// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/annotation/PDAppearanceDictionary.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Common;

namespace DripSharp.PdfCarton.PdModel.Interactive.Annotations;

public class PDAppearanceDictionary : ICOSObjectable {
    readonly COSDictionary dictionary = null;

    public PDAppearanceDictionary() {
        this.dictionary = new COSDictionary();
        this.dictionary.SetItem(COSName.N, new COSDictionary());
    }

    public PDAppearanceDictionary(COSDictionary dictionary) {
        this.dictionary = dictionary;
    }

    public virtual COSDictionary COSObject => this.dictionary;

    public virtual PDAppearanceEntry NormalAppearance {
        get {
            var entry = this.dictionary.GetCOSDictionary(COSName.N);
            return entry != null ? new PDAppearanceEntry(entry) : (PDAppearanceEntry)null;
        }
        set => this.dictionary.SetItem(COSName.N, value);
    }

    public virtual void SetNormalAppearance(PDAppearanceStream ap) {
        this.dictionary.SetItem(COSName.N, ap);
    }

    public virtual PDAppearanceEntry RolloverAppearance {
        get {
            var entry = this.dictionary.GetCOSDictionary(COSName.R);
            return entry != null ? new PDAppearanceEntry(entry) : NormalAppearance;
        }
        set => this.dictionary.SetItem(COSName.R, value);
    }

    public virtual void SetRolloverAppearance(PDAppearanceStream ap) {
        this.dictionary.SetItem(COSName.R, ap);
    }

    public virtual PDAppearanceEntry DownAppearance {
        get {
            var entry = this.dictionary.GetCOSDictionary(COSName.D);
            return entry != null ? new PDAppearanceEntry(entry) : NormalAppearance;
        }
        set => this.dictionary.SetItem(COSName.D, value);
    }

    public virtual void SetDownAppearance(PDAppearanceStream ap) {
        this.dictionary.SetItem(COSName.D, ap);
    }

    COSBase ICOSObjectable.COSObject => COSObject;
}
