// Mechanically translated from: org/apache/pdfbox/pdmodel/font/PDFontLike.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Fonts.Util;
using DripSharp.PdfCarton.Util;

namespace DripSharp.PdfCarton.PdModel.Font;

public interface IPDFontLike {
    public string Name { get; }

    public PDFontDescriptor FontDescriptor { get; }

    public Matrix FontMatrix { get; }

    public BoundingBox BoundingBox { get; }

    public Vector GetPositionVector(int code);

    public float GetHeight(int code);

    public float GetWidth(int code);

    public bool HasExplicitWidth(int code);

    public float GetWidthFromFont(int code);

    public bool IsEmbedded { get; }

    public bool IsDamaged { get; }

    public float AverageFontWidth { get; }
}
