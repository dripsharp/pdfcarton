// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/documentnavigation/outline/PDDocumentOutline.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;

namespace DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline;

public sealed class PDDocumentOutline : PDOutlineNode {
    public PDDocumentOutline() {
        COSObject.SetName(COSName.Type, COSName.Outlines.Value);
    }

    public PDDocumentOutline(COSDictionary dic) : base(dic) {
        COSObject.SetName(COSName.Type, COSName.Outlines.Value);
    }

    public override bool IsNodeOpen => true;

    public override void OpenNode() { }

    public override void CloseNode() { }
}
