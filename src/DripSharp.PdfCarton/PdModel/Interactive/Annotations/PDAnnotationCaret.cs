// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/annotation/PDAnnotationCaret.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Interactive.Annotations.Handlers;

namespace DripSharp.PdfCarton.PdModel.Interactive.Annotations;

public class PDAnnotationCaret : PDAnnotationMarkup {
    public const string SubType = "Caret";

    IPDAppearanceHandler customAppearanceHandler = null;

    public PDAnnotationCaret() {
        COSObject.SetName(COSName.Subtype, SubType);
    }

    public PDAnnotationCaret(COSDictionary field) : base(field) { }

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

    public virtual void SetCustomAppearanceHandler(IPDAppearanceHandler appearanceHandler) {
        this.customAppearanceHandler = appearanceHandler;
    }

    public override void ConstructAppearances() {
        ConstructAppearances((PDDocument)null);
    }

    public override void ConstructAppearances(PDDocument document) {
        if (this.customAppearanceHandler == null) {
            var appearanceHandler = new PDCaretAppearanceHandler(this, document);
            ((IPDAppearanceHandler)appearanceHandler).GenerateAppearanceStreams();
        } else {
            this.customAppearanceHandler.GenerateAppearanceStreams();
        }
    }
}
