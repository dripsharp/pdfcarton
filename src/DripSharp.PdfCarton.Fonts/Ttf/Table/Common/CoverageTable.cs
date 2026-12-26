// Mechanically translated from: org/apache/fontbox/ttf/table/common/CoverageTable.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
namespace DripSharp.PdfCarton.Fonts.Ttf.Table.Common;

public abstract class CoverageTable {
    readonly int coverageFormat = default;

    public CoverageTable(int coverageFormat) {
        this.coverageFormat = coverageFormat;
    }

    public abstract int GetCoverageIndex(int gid);

    public abstract int GetGlyphId(int index);

    public abstract int Size { get; }

    public virtual int CoverageFormat => this.coverageFormat;
}
