// Mechanically translated from: org/apache/fontbox/ttf/table/gsub/SequenceTable.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Fonts.Ttf.Table.Gsub;

public class SequenceTable {
    readonly int glyphCount = default;

    readonly int[] substituteGlyphIDs = null;

    public SequenceTable(int glyphCount, int[] substituteGlyphIDs) {
        this.glyphCount = glyphCount;
        this.substituteGlyphIDs = substituteGlyphIDs;
    }

    public virtual int GlyphCount => this.glyphCount;

    public virtual int[] SubstituteGlyphIDs => this.substituteGlyphIDs;

    public override string ToString() {
        return $"SequenceTable{{glyphCount={this.glyphCount}, substituteGlyphIDs={JavaCompat.ArrayToString(this.substituteGlyphIDs)}}}";
    }
}
