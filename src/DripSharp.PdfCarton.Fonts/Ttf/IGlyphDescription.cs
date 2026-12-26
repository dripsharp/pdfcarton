// Mechanically translated from: org/apache/fontbox/ttf/GlyphDescription.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
namespace DripSharp.PdfCarton.Fonts.Ttf;

public interface IGlyphDescription {
    public int GetEndPtOfContours(int i);

    public byte GetFlags(int i);

    public short GetXCoordinate(int i);

    public short GetYCoordinate(int i);

    public bool IsComposite { get; }

    public int PointCount { get; }

    public int ContourCount { get; }

    public void Resolve();
}
