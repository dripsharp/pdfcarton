// Mechanically translated from: org/apache/fontbox/ttf/table/common/LookupSubTable.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
namespace DripSharp.PdfCarton.Fonts.Ttf.Table.Common;

public abstract class LookupSubTable {
    readonly int substFormat = default;

    readonly CoverageTable coverageTable = null;

    public LookupSubTable(int substFormat, CoverageTable coverageTable) {
        this.substFormat = substFormat;
        this.coverageTable = coverageTable;
    }

    public abstract int DoSubstitution(int gid, int coverageIndex);

    public virtual int SubstFormat => this.substFormat;

    public virtual CoverageTable CoverageTable => this.coverageTable;
}
