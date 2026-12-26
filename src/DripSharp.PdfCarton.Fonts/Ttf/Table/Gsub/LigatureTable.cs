// Mechanically translated from: org/apache/fontbox/ttf/table/gsub/LigatureTable.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Fonts.Ttf.Table.Gsub;

public class LigatureTable {
    readonly int ligatureGlyph = default;

    readonly int componentCount = default;

    readonly int[] componentGlyphIDs = null;

    public LigatureTable(int ligatureGlyph, int componentCount, int[] componentGlyphIDs) {
        this.ligatureGlyph = ligatureGlyph;
        this.componentCount = componentCount;
        this.componentGlyphIDs = componentGlyphIDs;
    }

    public virtual int LigatureGlyph => this.ligatureGlyph;

    public virtual int ComponentCount => this.componentCount;

    public virtual int[] ComponentGlyphIDs => this.componentGlyphIDs;

    public override string ToString() {
        return JavaCompat.JavaStringFormat(
            "%s[ligatureGlyph=%d, componentCount=%d]",
            typeof(LigatureTable).Name,
            this.ligatureGlyph,
            this.componentCount
        );
    }
}
