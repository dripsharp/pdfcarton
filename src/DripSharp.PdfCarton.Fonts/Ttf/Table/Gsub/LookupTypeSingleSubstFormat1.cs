// Mechanically translated from: org/apache/fontbox/ttf/table/gsub/LookupTypeSingleSubstFormat1.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Fonts.Ttf.Table.Common;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Fonts.Ttf.Table.Gsub;

public class LookupTypeSingleSubstFormat1 : LookupSubTable {
    readonly short deltaGlyphID = default;

    public LookupTypeSingleSubstFormat1(
        int substFormat,
        CoverageTable coverageTable,
        short deltaGlyphID
    )
        : base(substFormat, coverageTable) {
        this.deltaGlyphID = deltaGlyphID;
    }

    public override int DoSubstitution(int gid, int coverageIndex) {
        return coverageIndex < 0 ? gid : gid + this.deltaGlyphID;
    }

    public virtual short DeltaGlyphID => this.deltaGlyphID;

    public override string ToString() {
        return JavaCompat.JavaStringFormat(
            "LookupTypeSingleSubstFormat1[substFormat=%d,deltaGlyphID=%d]",
            SubstFormat,
            this.deltaGlyphID
        );
    }
}
