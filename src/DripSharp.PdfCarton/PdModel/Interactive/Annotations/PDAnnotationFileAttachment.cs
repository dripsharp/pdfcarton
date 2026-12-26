// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/annotation/PDAnnotationFileAttachment.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Common.FileSpecification;
using DripSharp.PdfCarton.PdModel.Interactive.Annotations.Handlers;

namespace DripSharp.PdfCarton.PdModel.Interactive.Annotations;

public class PDAnnotationFileAttachment : PDAnnotationMarkup {
    public const string AttachmentNamePushPin = "PushPin";

    public const string AttachmentNameGraph = "Graph";

    public const string AttachmentNamePaperclip = "Paperclip";

    public const string AttachmentNameTag = "Tag";

    public const string SubType = "FileAttachment";

    IPDAppearanceHandler customAppearanceHandler = null;

    public PDAnnotationFileAttachment() {
        COSObject.SetName(COSName.Subtype, SubType);
    }

    public PDAnnotationFileAttachment(COSDictionary field) : base(field) { }

    public virtual PDFileSpecification File {
        get => PDFileSpecification.CreateFS(COSObject.GetDictionaryObject(COSName.Fs));
        set => COSObject.SetItem(COSName.Fs, value);
    }

    public virtual string AttachmentName {
        get => COSObject.GetNameAsString(COSName.Name, AttachmentNamePushPin);
        set => COSObject.SetName(COSName.Name, value);
    }

    public virtual void SetCustomAppearanceHandler(IPDAppearanceHandler appearanceHandler) {
        this.customAppearanceHandler = appearanceHandler;
    }

    public override void ConstructAppearances() {
        ConstructAppearances((PDDocument)null);
    }

    public override void ConstructAppearances(PDDocument document) {
        if (this.customAppearanceHandler == null) {
            var appearanceHandler = new PDFileAttachmentAppearanceHandler(this, document);
            ((IPDAppearanceHandler)appearanceHandler).GenerateAppearanceStreams();
        } else {
            this.customAppearanceHandler.GenerateAppearanceStreams();
        }
    }
}
