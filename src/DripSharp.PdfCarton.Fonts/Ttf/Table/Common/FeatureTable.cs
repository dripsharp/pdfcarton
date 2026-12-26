// Mechanically translated from: org/apache/fontbox/ttf/table/common/FeatureTable.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Fonts.Ttf.Table.Common;

public class FeatureTable {
    readonly int featureParams = default;

    readonly int lookupIndexCount = default;

    readonly int[] lookupListIndices = null;

    public FeatureTable(int featureParams, int lookupIndexCount, int[] lookupListIndices) {
        this.featureParams = featureParams;
        this.lookupIndexCount = lookupIndexCount;
        this.lookupListIndices = lookupListIndices;
    }

    public virtual int FeatureParams => this.featureParams;

    public virtual int LookupIndexCount => this.lookupIndexCount;

    public virtual int[] LookupListIndices => this.lookupListIndices;

    public override string ToString() {
        return JavaCompat.JavaStringFormat(
            "FeatureTable[lookupListIndicesCount=%d]",
            this.lookupListIndices.Length
        );
    }
}
