// Mechanically translated from: org/apache/pdfbox/pdmodel/documentinterchange/prepress/PDBoxStyle.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.PdfCarton.PdModel.Graphics;
using DripSharp.PdfCarton.PdModel.Graphics.Color;

namespace DripSharp.PdfCarton.PdModel.DocumentInterchange.Prepress;

public class PDBoxStyle : ICOSObjectable {
    public const string GuidelineStyleSolid = "S";

    public const string GuidelineStyleDashed = "D";

    readonly COSDictionary dictionary = null;

    public PDBoxStyle() {
        this.dictionary = new COSDictionary();
    }

    public PDBoxStyle(COSDictionary dic) {
        this.dictionary = dic;
    }

    public virtual COSDictionary COSObject => this.dictionary;

    public virtual PDColor GuidelineColor {
        get {
            var colorValues = this.dictionary.GetCOSArray(COSName.C);
            if (colorValues == null) {
                colorValues = new COSArray();
                colorValues.Add(COSInteger.Zero);
                colorValues.Add(COSInteger.Zero);
                colorValues.Add(COSInteger.Zero);
                this.dictionary.SetItem(COSName.C, colorValues);
            }
            return new PDColor(colorValues.ToFloatArray(), PDDeviceRGB.Instance);
        }
    }

    public virtual void SetGuideLineColor(PDColor color) {
        COSArray values = null;
        if (color != null) {
            values = color.ToCOSArray();
        }
        this.dictionary.SetItem(COSName.C, values);
    }

    public virtual float GuidelineWidth {
        get => this.dictionary.GetFloat(COSName.W, 1);
        set => this.dictionary.SetFloat(COSName.W, value);
    }

    public virtual string GuidelineStyle {
        get => this.dictionary.GetNameAsString(COSName.S, GuidelineStyleSolid);
        set => this.dictionary.SetName(COSName.S, value);
    }

    public virtual PDLineDashPattern LineDashPattern {
        get {
            var d = this.dictionary.GetCOSArray(COSName.D);
            if (d == null) {
                d = new COSArray();
                d.Add(COSInteger.Three);
                this.dictionary.SetItem(COSName.D, d);
            }
            var lineArray = new COSArray();
            lineArray.Add(d);
            return new PDLineDashPattern(lineArray, 0);
        }
    }

    public virtual void SetLineDashPattern(COSArray dashArray) {
        COSArray array = null;
        if (dashArray != null) {
            array = dashArray;
        }
        this.dictionary.SetItem(COSName.D, array);
    }

    COSBase ICOSObjectable.COSObject => COSObject;
}
