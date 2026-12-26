// Mechanically translated from: org/apache/pdfbox/pdmodel/graphics/color/PDTristimulus.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Common;

namespace DripSharp.PdfCarton.PdModel.Graphics.Color;

public sealed class PDTristimulus : ICOSObjectable {
    readonly COSArray values = null;

    public PDTristimulus() {
        this.values = new COSArray();
        this.values.Add(COSFloat.Zero);
        this.values.Add(COSFloat.Zero);
        this.values.Add(COSFloat.Zero);
    }

    public PDTristimulus(COSArray array) {
        this.values = array;
    }

    public PDTristimulus(float[] array) {
        this.values = new COSArray();
        for (int i = 0; i < array.Length && i < 3; i++) {
            this.values.Add(new COSFloat(array[i]));
        }
    }

    public COSBase COSObject => this.values;

    public float X {
        get => ((COSNumber)this.values.Get(0)).FloatValue;
        set => this.values.Set(0, new COSFloat(value));
    }

    public float Y {
        get => ((COSNumber)this.values.Get(1)).FloatValue;
        set => this.values.Set(1, new COSFloat(value));
    }

    public float Z {
        get => ((COSNumber)this.values.Get(2)).FloatValue;
        set => this.values.Set(2, new COSFloat(value));
    }
}
