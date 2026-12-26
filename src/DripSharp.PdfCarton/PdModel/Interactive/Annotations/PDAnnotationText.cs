// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/annotation/PDAnnotationText.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Interactive.Annotations.Handlers;

namespace DripSharp.PdfCarton.PdModel.Interactive.Annotations;

public class PDAnnotationText : PDAnnotationMarkup {
    IPDAppearanceHandler customAppearanceHandler = null;

    public const string NameComment = "Comment";

    public const string NameKey = "Key";

    public const string NameNote = "Note";

    public const string NameHelp = "Help";

    public const string NameNewParagraph = "NewParagraph";

    public const string NameParagraph = "Paragraph";

    public const string NameInsert = "Insert";

    public const string NameCircle = "Circle";

    public const string NameCross = "Cross";

    public const string NameStar = "Star";

    public const string NameCheck = "Check";

    public const string NameRightArrow = "RightArrow";

    public const string NameRightPointer = "RightPointer";

    public const string NameUpArrow = "UpArrow";

    public const string NameUpLeftArrow = "UpLeftArrow";

    public const string NameCrossHairs = "CrossHairs";

    public const string SubType = "Text";

    public PDAnnotationText() {
        COSObject.SetName(COSName.Subtype, SubType);
    }

    public PDAnnotationText(COSDictionary field) : base(field) { }

    public virtual bool Open {
        get => COSObject.GetBoolean(COSName.GetPDFName("Open"), false);
        set => COSObject.SetBoolean(COSName.GetPDFName("Open"), value);
    }

    public virtual string Name {
        get => COSObject.GetNameAsString(COSName.Name, NameNote);
        set => COSObject.SetName(COSName.Name, value);
    }

    public virtual string State {
        get => COSObject.GetString(COSName.State);
        set => COSObject.SetString(COSName.State, value);
    }

    public virtual string StateModel {
        get => COSObject.GetString(COSName.StateModel);
        set => COSObject.SetString(COSName.StateModel, value);
    }

    public virtual void SetCustomAppearanceHandler(IPDAppearanceHandler appearanceHandler) {
        this.customAppearanceHandler = appearanceHandler;
    }

    public override void ConstructAppearances() {
        ConstructAppearances((PDDocument)null);
    }

    public override void ConstructAppearances(PDDocument document) {
        if (this.customAppearanceHandler == null) {
            var appearanceHandler = new PDTextAppearanceHandler(this, document);
            ((IPDAppearanceHandler)appearanceHandler).GenerateAppearanceStreams();
        } else {
            this.customAppearanceHandler.GenerateAppearanceStreams();
        }
    }
}
