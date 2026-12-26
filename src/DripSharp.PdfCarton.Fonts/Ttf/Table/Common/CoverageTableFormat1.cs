// Mechanically translated from: org/apache/fontbox/ttf/table/common/CoverageTableFormat1.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Fonts.Ttf.Table.Common;

public class CoverageTableFormat1 : CoverageTable {
    readonly int[] glyphArray = null;

    public CoverageTableFormat1(int coverageFormat, int[] glyphArray) : base(coverageFormat) {
        this.glyphArray = glyphArray;
    }

    public override int GetCoverageIndex(int gid) {
        return JavaCompat.BinarySearch(this.glyphArray, gid);
    }

    public override int GetGlyphId(int index) {
        return this.glyphArray[index];
    }

    public override int Size => this.glyphArray.Length;

    public virtual int[] GlyphArray => this.glyphArray;

    public override string ToString() {
        return JavaCompat.JavaStringFormat(
            "CoverageTableFormat1[coverageFormat=%d,glyphArray=%s]",
            CoverageFormat,
            JavaCompat.ArrayToString(this.glyphArray)
        );
    }
}
