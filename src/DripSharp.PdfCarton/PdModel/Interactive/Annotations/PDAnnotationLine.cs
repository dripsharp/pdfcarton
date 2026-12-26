// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/annotation/PDAnnotationLine.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Graphics.Color;
using DripSharp.PdfCarton.PdModel.Interactive.Annotations.Handlers;

namespace DripSharp.PdfCarton.PdModel.Interactive.Annotations;

public class PDAnnotationLine : PDAnnotationMarkup {
    IPDAppearanceHandler customAppearanceHandler = null;

    public const string ItLineArrow = "LineArrow";

    public const string ItLineDimension = "LineDimension";

    public const string LeSquare = "Square";

    public const string LeCircle = "Circle";

    public const string LeDiamond = "Diamond";

    public const string LeOpenArrow = "OpenArrow";

    public const string LeClosedArrow = "ClosedArrow";

    public const string LeNone = "None";

    public const string LeButt = "Butt";

    public const string LeROpenArrow = "ROpenArrow";

    public const string LeRClosedArrow = "RClosedArrow";

    public const string LeSlash = "Slash";

    public const string SubType = "Line";

    public PDAnnotationLine() {
        COSObject.SetName(COSName.Subtype, SubType);
        Line = new float[] { 0, 0, 0, 0 };
    }

    public PDAnnotationLine(COSDictionary field) : base(field) { }

    public virtual float[] Line {
        get {
            var l = COSObject.GetCOSArray(COSName.L);
            return l != null ? l.ToFloatArray() : (float[])null;
        }
        set {
            var newL = new COSArray();
            newL.SetFloatArray(value);
            COSObject.SetItem(COSName.L, newL);
        }
    }

    public virtual string StartPointEndingStyle {
        get {
            var array = COSObject.GetCOSArray(COSName.Le);
            if (array != null && array.Count >= 2) {
                return array.GetName(0, LeNone);
            }
            return LeNone;
        }
        set {
            string actualStyle = value == null ? LeNone : value;
            var array = COSObject.GetCOSArray(COSName.Le);
            if (array == null || array.Count == 0) {
                array = new COSArray();
                array.Add(COSName.GetPDFName(actualStyle));
                array.Add(COSName.GetPDFName(LeNone));
                COSObject.SetItem(COSName.Le, array);
            } else {
                array.SetName(0, actualStyle);
            }
        }
    }

    public virtual string EndPointEndingStyle {
        get {
            var array = COSObject.GetCOSArray(COSName.Le);
            if (array != null && array.Count >= 2) {
                return array.GetName(1, LeNone);
            }
            return LeNone;
        }
        set {
            string actualStyle = value == null ? LeNone : value;
            var array = COSObject.GetCOSArray(COSName.Le);
            if (array == null || array.Count < 2) {
                array = new COSArray();
                array.Add(COSName.GetPDFName(LeNone));
                array.Add(COSName.GetPDFName(actualStyle));
                COSObject.SetItem(COSName.Le, array);
            } else {
                array.SetName(1, actualStyle);
            }
        }
    }

    public virtual PDColor InteriorColor {
        get => GetColor(COSName.Ic);
        set => COSObject.SetItem(COSName.Ic, value.ToCOSArray());
    }

    public virtual bool HasCaption {
        get => COSObject.GetBoolean(COSName.Cap, false);
        set => COSObject.SetBoolean(COSName.Cap, value);
    }

    public virtual float LeaderLineLength {
        get => COSObject.GetFloat(COSName.Ll, 0);
        set => COSObject.SetFloat(COSName.Ll, value);
    }

    public virtual float LeaderLineExtensionLength {
        get => COSObject.GetFloat(COSName.Lle, 0);
        set => COSObject.SetFloat(COSName.Lle, value);
    }

    public virtual float LeaderLineOffsetLength {
        get => COSObject.GetFloat(COSName.Llo, 0);
        set => COSObject.SetFloat(COSName.Llo, value);
    }

    public virtual string CaptionPositioning {
        get => COSObject.GetNameAsString(COSName.Cp);
        set => COSObject.SetName(COSName.Cp, value);
    }

    public virtual float CaptionHorizontalOffset {
        get {
            var array = COSObject.GetCOSArray(COSName.Co);
            return array != null ? array.ToFloatArray()[0] : 0.0F;
        }
        set {
            var array = COSObject.GetCOSArray(COSName.Co);
            if (array == null) {
                array = new COSArray();
                array.SetFloatArray(new float[] { value, 0.0F });
                COSObject.SetItem(COSName.Co, array);
            } else {
                array.Set(0, new COSFloat(value));
            }
        }
    }

    public virtual float CaptionVerticalOffset {
        get {
            var array = COSObject.GetCOSArray(COSName.Co);
            return array != null ? array.ToFloatArray()[1] : 0.0F;
        }
        set {
            var array = COSObject.GetCOSArray(COSName.Co);
            if (array == null) {
                array = new COSArray();
                array.SetFloatArray(new float[] { 0.0F, value });
                COSObject.SetItem(COSName.Co, array);
            } else {
                array.Set(1, new COSFloat(value));
            }
        }
    }

    public virtual void SetCustomAppearanceHandler(IPDAppearanceHandler appearanceHandler) {
        this.customAppearanceHandler = appearanceHandler;
    }

    public override void ConstructAppearances() {
        ConstructAppearances((PDDocument)null);
    }

    public override void ConstructAppearances(PDDocument document) {
        if (this.customAppearanceHandler == null) {
            var appearanceHandler = new PDLineAppearanceHandler(this, document);
            ((IPDAppearanceHandler)appearanceHandler).GenerateAppearanceStreams();
        } else {
            this.customAppearanceHandler.GenerateAppearanceStreams();
        }
    }
}
