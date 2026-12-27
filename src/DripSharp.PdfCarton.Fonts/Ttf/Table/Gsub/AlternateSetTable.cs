// Mechanically translated from: org/apache/fontbox/ttf/table/gsub/AlternateSetTable.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Fonts.Ttf.Table.Gsub;

public class AlternateSetTable {
    readonly int glyphCount = default;

    readonly int[] alternateGlyphIDs = null;

    public AlternateSetTable(int glyphCount, int[] alternateGlyphIDs) {
        this.glyphCount = glyphCount;
        this.alternateGlyphIDs = alternateGlyphIDs;
    }

    public virtual int GlyphCount => this.glyphCount;

    public virtual int[] AlternateGlyphIDs => this.alternateGlyphIDs;

    public override string ToString() {
        return $"AlternateSetTable{{glyphCount={this.glyphCount}, alternateGlyphIDs={JavaCompat.ArrayToString(this.alternateGlyphIDs)}}}";
    }
}
