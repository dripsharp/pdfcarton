// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/annotation/PDAnnotationFreeText.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.PdfCarton.PdModel.Interactive.Annotations.Handlers;

namespace DripSharp.PdfCarton.PdModel.Interactive.Annotations;

public class PDAnnotationFreeText : PDAnnotationMarkup {
    public const string SubType = "FreeText";

    public const string ItFreeText = "FreeText";

    public const string ItFreeTextCallout = "FreeTextCallout";

    public const string ItFreeTextTypeWriter = "FreeTextTypeWriter";

    IPDAppearanceHandler customAppearanceHandler = null;

    public PDAnnotationFreeText() {
        COSObject.SetName(COSName.Subtype, SubType);
    }

    public PDAnnotationFreeText(COSDictionary field) : base(field) { }

    public virtual string DefaultAppearance {
        get => COSObject.GetString(COSName.Da);
        set => COSObject.SetString(COSName.Da, value);
    }

    public virtual string DefaultStyleString {
        get => COSObject.GetString(COSName.Ds);
        set => COSObject.SetString(COSName.Ds, value);
    }

    public virtual int Q {
        get => COSObject.GetInt(COSName.Q, 0);
        set => COSObject.SetInt(COSName.Q, value);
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

    public virtual float[] Callout {
        get {
            var callout = COSObject.GetCOSArray(COSName.Cl);
            return callout != null ? callout.ToFloatArray() : (float[])null;
        }
        set {
            var newCallout = new COSArray();
            newCallout.SetFloatArray(value);
            COSObject.SetItem(COSName.Cl, newCallout);
        }
    }

    public virtual string LineEndingStyle {
        get => COSObject.GetNameAsString(COSName.Le, PDAnnotationLine.LeNone);
        set => COSObject.SetName(COSName.Le, value);
    }

    public virtual PDBorderEffectDictionary BorderEffect {
        get {
            var effectDict = COSObject.GetCOSDictionary(COSName.Be);
            return effectDict != null
                ? new PDBorderEffectDictionary(effectDict)
                : (PDBorderEffectDictionary)null;
        }
        set => COSObject.SetItem(COSName.Be, value);
    }

    public virtual PDRectangle RectDifference {
        get {
            var rectDifference = COSObject.GetCOSArray(COSName.Rd);
            return rectDifference != null ? new PDRectangle(rectDifference) : (PDRectangle)null;
        }
        set => COSObject.SetItem(COSName.Rd, value);
    }

    public virtual void SetCustomAppearanceHandler(IPDAppearanceHandler appearanceHandler) {
        this.customAppearanceHandler = appearanceHandler;
    }

    public override void ConstructAppearances() {
        ConstructAppearances((PDDocument)null);
    }

    public override void ConstructAppearances(PDDocument document) {
        if (this.customAppearanceHandler == null) {
            var appearanceHandler = new PDFreeTextAppearanceHandler(this, document);
            ((IPDAppearanceHandler)appearanceHandler).GenerateAppearanceStreams();
        } else {
            this.customAppearanceHandler.GenerateAppearanceStreams();
        }
    }
}
