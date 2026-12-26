// Mechanically translated from: org/apache/fontbox/ttf/table/common/RangeRecord.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Fonts.Ttf.Table.Common;

public class RangeRecord {
    readonly int startGlyphID = default;

    readonly int endGlyphID = default;

    readonly int startCoverageIndex = default;

    public RangeRecord(int startGlyphID, int endGlyphID, int startCoverageIndex) {
        this.startGlyphID = startGlyphID;
        this.endGlyphID = endGlyphID;
        this.startCoverageIndex = startCoverageIndex;
    }

    public virtual int StartGlyphID => this.startGlyphID;

    public virtual int EndGlyphID => this.endGlyphID;

    public virtual int StartCoverageIndex => this.startCoverageIndex;

    public override string ToString() {
        return JavaCompat.JavaStringFormat(
            "RangeRecord[startGlyphID=%d,endGlyphID=%d,startCoverageIndex=%d]",
            this.startGlyphID,
            this.endGlyphID,
            this.startCoverageIndex
        );
    }
}
