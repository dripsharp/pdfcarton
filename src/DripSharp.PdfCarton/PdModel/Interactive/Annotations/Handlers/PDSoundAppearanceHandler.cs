// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/annotation/handlers/PDSoundAppearanceHandler.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
namespace DripSharp.PdfCarton.PdModel.Interactive.Annotations.Handlers;

public class PDSoundAppearanceHandler : PDAbstractAppearanceHandler {
    public PDSoundAppearanceHandler(PDAnnotation annotation) : base(annotation) { }

    public PDSoundAppearanceHandler(PDAnnotation annotation, PDDocument document)
        : base(annotation, document) { }

    public override void GenerateNormalAppearance() { }

    public override void GenerateRolloverAppearance() { }

    public override void GenerateDownAppearance() { }
}
