// Mechanically translated from: org/apache/pdfbox/pdmodel/graphics/color/PDGamma.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Common;

namespace DripSharp.PdfCarton.PdModel.Graphics.Color;

public sealed class PDGamma : ICOSObjectable {
    readonly COSArray values = null;

    public PDGamma() {
        this.values = new COSArray();
        this.values.Add(COSFloat.Zero);
        this.values.Add(COSFloat.Zero);
        this.values.Add(COSFloat.Zero);
    }

    public PDGamma(COSArray array) {
        this.values = array;
    }

    public COSBase COSObject => this.values;

    public COSArray COSArray => this.values;

    public float R {
        get => ((COSNumber)this.values.Get(0)).FloatValue;
        set => this.values.Set(0, new COSFloat(value));
    }

    public float G {
        get => ((COSNumber)this.values.Get(1)).FloatValue;
        set => this.values.Set(1, new COSFloat(value));
    }

    public float B {
        get => ((COSNumber)this.values.Get(2)).FloatValue;
        set => this.values.Set(2, new COSFloat(value));
    }
}
