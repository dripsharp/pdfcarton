// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/annotation/PDBorderEffectDictionary.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Common;

namespace DripSharp.PdfCarton.PdModel.Interactive.Annotations;

public class PDBorderEffectDictionary : ICOSObjectable {
    public const string StyleSolid = "S";

    public const string StyleCloudy = "C";

    readonly COSDictionary dictionary = null;

    public PDBorderEffectDictionary() {
        this.dictionary = new COSDictionary();
    }

    public PDBorderEffectDictionary(COSDictionary dict) {
        this.dictionary = dict;
    }

    public virtual COSDictionary COSObject => this.dictionary;

    public virtual float Intensity {
        get => COSObject.GetFloat("I", 0);
        set => COSObject.SetFloat("I", value);
    }

    public virtual string Style {
        get => COSObject.GetNameAsString("S", StyleSolid);
        set => COSObject.SetName("S", value);
    }

    COSBase ICOSObjectable.COSObject => COSObject;
}
