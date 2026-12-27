// Mechanically translated from: org/apache/fontbox/ttf/table/gsub/LookupTypeLigatureSubstitutionSubstFormat1.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using DripSharp.PdfCarton.Fonts.Ttf.Table.Common;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Fonts.Ttf.Table.Gsub;

public class LookupTypeLigatureSubstitutionSubstFormat1 : LookupSubTable {
    readonly LigatureSetTable[] ligatureSetTables = null;

    public LookupTypeLigatureSubstitutionSubstFormat1(
        int substFormat,
        CoverageTable coverageTable,
        LigatureSetTable[] ligatureSetTables
    )
        : base(substFormat, coverageTable) {
        this.ligatureSetTables = ligatureSetTables;
    }

    public override int DoSubstitution(int gid, int coverageIndex) {
        throw new NotSupportedException("not applicable");
    }

    public virtual LigatureSetTable[] LigatureSetTables => this.ligatureSetTables;

    public override string ToString() {
        return JavaCompat.JavaStringFormat(
            "%s[substFormat=%d]",
            typeof(LookupTypeLigatureSubstitutionSubstFormat1).Name,
            SubstFormat
        );
    }
}
