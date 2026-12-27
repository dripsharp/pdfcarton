// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/annotation/PDAppearanceStream.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Graphics.Form;

namespace DripSharp.PdfCarton.PdModel.Interactive.Annotations;

public class PDAppearanceStream : PDFormXObject {
    public PDAppearanceStream(COSStream stream) : base(stream) { }

    public PDAppearanceStream(PDDocument document) : base(document) { }
}
