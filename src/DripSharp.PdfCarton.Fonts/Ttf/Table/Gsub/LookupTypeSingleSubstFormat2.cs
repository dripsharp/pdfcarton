// Mechanically translated from: org/apache/fontbox/ttf/table/gsub/LookupTypeSingleSubstFormat2.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Fonts.Ttf.Table.Common;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Fonts.Ttf.Table.Gsub;

public class LookupTypeSingleSubstFormat2 : LookupSubTable {
    readonly int[] substituteGlyphIDs = null;

    public LookupTypeSingleSubstFormat2(
        int substFormat,
        CoverageTable coverageTable,
        int[] substituteGlyphIDs
    )
        : base(substFormat, coverageTable) {
        this.substituteGlyphIDs = substituteGlyphIDs;
    }

    public override int DoSubstitution(int gid, int coverageIndex) {
        return coverageIndex < 0 ? gid : this.substituteGlyphIDs[coverageIndex];
    }

    public virtual int[] SubstituteGlyphIDs => this.substituteGlyphIDs;

    public override string ToString() {
        return JavaCompat.JavaStringFormat(
            "LookupTypeSingleSubstFormat2[substFormat=%d,substituteGlyphIDs=%s]",
            SubstFormat,
            JavaCompat.ArrayToString(this.substituteGlyphIDs)
        );
    }
}
