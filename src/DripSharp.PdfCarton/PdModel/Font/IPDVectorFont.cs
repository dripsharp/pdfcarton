// Mechanically translated from: org/apache/pdfbox/pdmodel/font/PDVectorFont.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Drawing;

namespace DripSharp.PdfCarton.PdModel.Font;

public interface IPDVectorFont {
    public Path2D GetPath(int code);

    public Path2D GetNormalizedPath(int code);

    public bool HasGlyph(int code);
}
