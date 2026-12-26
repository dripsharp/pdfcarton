// Mechanically translated from: org/apache/pdfbox/pdmodel/fdf/FDFOptionElement.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Common;

namespace DripSharp.PdfCarton.PdModel.Fdf;

public class FDFOptionElement : ICOSObjectable {
    readonly COSArray option = null;

    public FDFOptionElement() {
        this.option = new COSArray();
        this.option.Add(new COSString(""));
        this.option.Add(new COSString(""));
    }

    public FDFOptionElement(COSArray o) {
        this.option = o;
    }

    public virtual COSBase COSObject => this.option;

    public virtual COSArray COSArray => this.option;

    public virtual string Option {
        get => ((COSString)this.option.GetObject(0)).String;
        set => this.option.Set(0, new COSString(value));
    }

    public virtual string DefaultAppearanceString {
        get => ((COSString)this.option.GetObject(1)).String;
        set => this.option.Set(1, new COSString(value));
    }
}
