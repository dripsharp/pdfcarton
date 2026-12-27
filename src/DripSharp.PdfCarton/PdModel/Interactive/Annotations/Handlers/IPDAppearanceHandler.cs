// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/annotation/handlers/PDAppearanceHandler.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
namespace DripSharp.PdfCarton.PdModel.Interactive.Annotations.Handlers;

public interface IPDAppearanceHandler {
    public void GenerateAppearanceStreams();

    public void GenerateNormalAppearance();

    public void GenerateRolloverAppearance();

    public void GenerateDownAppearance();
}
