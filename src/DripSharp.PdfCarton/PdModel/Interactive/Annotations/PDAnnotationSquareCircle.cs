// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/annotation/PDAnnotationSquareCircle.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.PdfCarton.PdModel.Graphics.Color;

namespace DripSharp.PdfCarton.PdModel.Interactive.Annotations;

public abstract class PDAnnotationSquareCircle : PDAnnotationMarkup {
    protected internal PDAnnotationSquareCircle(string subType) {
        Subtype = subType;
    }

    protected internal PDAnnotationSquareCircle(COSDictionary dict) : base(dict) { }

    public abstract override void ConstructAppearances();

    public virtual PDColor InteriorColor {
        get => GetColor(COSName.Ic);
        set => COSObject.SetItem(COSName.Ic, value.ToCOSArray());
    }

    public virtual PDBorderEffectDictionary BorderEffect {
        get {
            var borderEffect = COSObject.GetCOSDictionary(COSName.Be);
            return borderEffect != null
                ? new PDBorderEffectDictionary(borderEffect)
                : (PDBorderEffectDictionary)null;
        }
        set => COSObject.SetItem(COSName.Be, value);
    }

    public virtual PDRectangle RectDifference {
        get {
            var difference = COSObject.GetCOSArray(COSName.Rd);
            return difference != null ? new PDRectangle(difference) : (PDRectangle)null;
        }
        set => COSObject.SetItem(COSName.Rd, value);
    }

    public virtual void SetRectDifferences(float difference) {
        SetRectDifferences(difference, difference, difference, difference);
    }

    public virtual void SetRectDifferences(
        float differenceLeft,
        float differenceTop,
        float differenceRight,
        float differenceBottom
    ) {
        var margins = new COSArray();
        margins.Add(new COSFloat(differenceLeft));
        margins.Add(new COSFloat(differenceTop));
        margins.Add(new COSFloat(differenceRight));
        margins.Add(new COSFloat(differenceBottom));
        COSObject.SetItem(COSName.Rd, margins);
    }

    public virtual float[] RectDifferences {
        get {
            var margin = COSObject.GetCOSArray(COSName.Rd);
            return margin != null ? margin.ToFloatArray() : new float[] { };
        }
    }
}
