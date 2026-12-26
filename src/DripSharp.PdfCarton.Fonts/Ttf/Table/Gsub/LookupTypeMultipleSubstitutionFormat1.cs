// Mechanically translated from: org/apache/fontbox/ttf/table/gsub/LookupTypeMultipleSubstitutionFormat1.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using DripSharp.PdfCarton.Fonts.Ttf.Table.Common;

namespace DripSharp.PdfCarton.Fonts.Ttf.Table.Gsub;

public class LookupTypeMultipleSubstitutionFormat1 : LookupSubTable {
    readonly SequenceTable[] sequenceTables = null;

    public LookupTypeMultipleSubstitutionFormat1(
        int substFormat,
        CoverageTable coverageTable,
        SequenceTable[] sequenceTables
    )
        : base(substFormat, coverageTable) {
        this.sequenceTables = sequenceTables;
    }

    public virtual SequenceTable[] SequenceTables => this.sequenceTables;

    public override int DoSubstitution(int gid, int coverageIndex) {
        throw new NotSupportedException("not applicable");
    }
}
