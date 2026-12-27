// Mechanically translated from: org/apache/pdfbox/pdmodel/graphics/form/PDTransparencyGroup.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Common;

namespace DripSharp.PdfCarton.PdModel.Graphics.Form;

public class PDTransparencyGroup : PDFormXObject {
    public PDTransparencyGroup(PDStream stream) : base(stream) { }

    public PDTransparencyGroup(COSStream stream, IResourceCache cache) : base(stream, cache) { }

    public PDTransparencyGroup(PDDocument document) : base(document) { }
}
