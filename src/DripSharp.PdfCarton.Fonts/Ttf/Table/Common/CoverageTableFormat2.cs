// Mechanically translated from: org/apache/fontbox/ttf/table/common/CoverageTableFormat2.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Fonts.Ttf.Table.Common;

public class CoverageTableFormat2 : CoverageTableFormat1 {
    readonly RangeRecord[] rangeRecords = null;

    public CoverageTableFormat2(int coverageFormat, RangeRecord[] rangeRecords)
        : base(coverageFormat, GetRangeRecordsAsArray(rangeRecords)) {
        this.rangeRecords = rangeRecords;
    }

    public virtual RangeRecord[] RangeRecords => this.rangeRecords;

    static int[] GetRangeRecordsAsArray(RangeRecord[] rangeRecords) {
        IList<int> glyphIds = new List<int>();
        foreach (var rangeRecord in rangeRecords) {
            for (int glyphId = rangeRecord.StartGlyphID; glyphId <= rangeRecord.EndGlyphID; glyphId++) {
                glyphIds.Add(glyphId);
            }
        }
        var glyphArray = new int[glyphIds.Count];
        for (int i = 0; i < glyphArray.Length; i++) {
            glyphArray[i] = JavaCompat.UnboxObject<int>(glyphIds[i]);
        }
        return glyphArray;
    }

    public override string ToString() {
        return JavaCompat.JavaStringFormat(
            "CoverageTableFormat2[coverageFormat=%d]",
            CoverageFormat
        );
    }
}
