// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/annotation/PDAnnotationSound.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Interactive.Annotations.Handlers;

namespace DripSharp.PdfCarton.PdModel.Interactive.Annotations;

public class PDAnnotationSound : PDAnnotationMarkup {
    public const string SubType = "Sound";

    IPDAppearanceHandler customAppearanceHandler = null;

    public PDAnnotationSound() {
        COSObject.SetName(COSName.Subtype, SubType);
    }

    public PDAnnotationSound(COSDictionary field) : base(field) { }

    public virtual void SetCustomAppearanceHandler(IPDAppearanceHandler appearanceHandler) {
        this.customAppearanceHandler = appearanceHandler;
    }

    public override void ConstructAppearances() {
        ConstructAppearances((PDDocument)null);
    }

    public override void ConstructAppearances(PDDocument document) {
        if (this.customAppearanceHandler == null) {
            var appearanceHandler = new PDSoundAppearanceHandler(this, document);
            ((IPDAppearanceHandler)appearanceHandler).GenerateAppearanceStreams();
        } else {
            this.customAppearanceHandler.GenerateAppearanceStreams();
        }
    }
}
