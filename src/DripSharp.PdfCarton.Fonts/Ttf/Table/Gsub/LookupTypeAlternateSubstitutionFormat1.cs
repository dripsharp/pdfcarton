// Mechanically translated from: org/apache/fontbox/ttf/table/gsub/LookupTypeAlternateSubstitutionFormat1.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using DripSharp.PdfCarton.Fonts.Ttf.Table.Common;

namespace DripSharp.PdfCarton.Fonts.Ttf.Table.Gsub;

public class LookupTypeAlternateSubstitutionFormat1 : LookupSubTable {
    readonly AlternateSetTable[] alternateSetTables = null;

    public LookupTypeAlternateSubstitutionFormat1(
        int substFormat,
        CoverageTable coverageTable,
        AlternateSetTable[] alternateSetTables
    )
        : base(substFormat, coverageTable) {
        this.alternateSetTables = alternateSetTables;
    }

    public virtual AlternateSetTable[] AlternateSetTables => this.alternateSetTables;

    public override int DoSubstitution(int gid, int coverageIndex) {
        throw new NotSupportedException("not applicable");
    }
}
