// Mechanically translated from: org/apache/pdfbox/pdmodel/font/PDCIDSystemInfo.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Common;

namespace DripSharp.PdfCarton.PdModel.Font;

public sealed class PDCIDSystemInfo : ICOSObjectable {
    readonly COSDictionary dictionary = null;

    internal PDCIDSystemInfo(string registry, string ordering, int supplement) {
        this.dictionary = new COSDictionary();
        this.dictionary.SetString(COSName.Registry, registry);
        this.dictionary.SetString(COSName.Ordering, ordering);
        this.dictionary.SetInt(COSName.Supplement, supplement);
    }

    internal PDCIDSystemInfo(COSDictionary dictionary) {
        this.dictionary = dictionary;
    }

    public string Registry => this.dictionary.GetNameAsString(COSName.Registry);

    public string Ordering => this.dictionary.GetNameAsString(COSName.Ordering);

    public int Supplement => this.dictionary.GetInt(COSName.Supplement);

    public COSBase COSObject => this.dictionary;

    public override string ToString() {
        return $"{Registry}-{Ordering}-{Supplement}";
    }
}
