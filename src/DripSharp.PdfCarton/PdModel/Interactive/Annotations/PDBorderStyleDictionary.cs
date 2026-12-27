// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/annotation/PDBorderStyleDictionary.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.PdfCarton.PdModel.Graphics;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Interactive.Annotations;

public class PDBorderStyleDictionary : ICOSObjectable {
    public const string StyleSolid = "S";

    public const string StyleDashed = "D";

    public const string StyleBeveled = "B";

    public const string StyleInset = "I";

    public const string StyleUnderline = "U";

    readonly COSDictionary dictionary = null;

    public PDBorderStyleDictionary() {
        this.dictionary = new COSDictionary();
    }

    public PDBorderStyleDictionary(COSDictionary dict) {
        this.dictionary = dict;
    }

    public virtual COSDictionary COSObject => this.dictionary;

    public virtual float Width {
        get {
            if (COSObject.GetDictionaryObject(COSName.W) is COSName) {
                return 0;
            }
            return COSObject.GetFloat(COSName.W, 1);
        }
        set {
            if (JavaCompat.CompareFloat(value, JavaCompat.NumberIntValue(value)) == 0) {
                COSObject.SetInt(COSName.W, JavaCompat.NumberIntValue(value));
            } else {
                COSObject.SetFloat(COSName.W, value);
            }
        }
    }

    public virtual string Style {
        get => COSObject.GetNameAsString(COSName.S, StyleSolid);
        set => COSObject.SetName(COSName.S, value);
    }

    public virtual void SetDashStyle(COSArray dashArray) {
        COSObject.SetItem(COSName.D, dashArray);
    }

    public virtual PDLineDashPattern DashStyle {
        get {
            var d = COSObject.GetCOSArray(COSName.D);
            if (d == null) {
                d = new COSArray();
                d.Add(COSInteger.Three);
                COSObject.SetItem(COSName.D, d);
            }
            return new PDLineDashPattern(d, 0);
        }
    }

    COSBase ICOSObjectable.COSObject => COSObject;
}
