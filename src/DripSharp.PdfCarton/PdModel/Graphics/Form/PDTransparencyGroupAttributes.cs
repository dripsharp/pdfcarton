// Mechanically translated from: org/apache/pdfbox/pdmodel/graphics/form/PDTransparencyGroupAttributes.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.PdfCarton.PdModel.Graphics.Color;

namespace DripSharp.PdfCarton.PdModel.Graphics.Form;

public sealed class PDTransparencyGroupAttributes : ICOSObjectable {
    readonly COSDictionary dictionary = null;

    PDColorSpace colorSpace = null;

    public PDTransparencyGroupAttributes() {
        this.dictionary = new COSDictionary();
        this.dictionary.SetItem(COSName.S, COSName.Transparency);
    }

    public PDTransparencyGroupAttributes(COSDictionary dic) {
        this.dictionary = dic;
    }

    public COSDictionary COSObject => this.dictionary;

    public PDColorSpace ColorSpace => GetColorSpace((PDResources)null);

    public PDColorSpace GetColorSpace(PDResources resources) {
        if (this.colorSpace == null && COSObject.ContainsKey(COSName.Cs)) {
            this.colorSpace =
                PDColorSpace.Create(COSObject.GetDictionaryObject(COSName.Cs), resources);
        }
        return this.colorSpace;
    }

    public bool IsIsolated => COSObject.GetBoolean(COSName.I, false);

    public bool IsKnockout => COSObject.GetBoolean(COSName.K, false);

    COSBase ICOSObjectable.COSObject => COSObject;
}
