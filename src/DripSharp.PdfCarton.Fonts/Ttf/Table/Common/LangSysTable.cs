// Mechanically translated from: org/apache/fontbox/ttf/table/common/LangSysTable.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Fonts.Ttf.Table.Common;

public class LangSysTable {
    readonly int lookupOrder = default;

    readonly int requiredFeatureIndex = default;

    readonly int featureIndexCount = default;

    readonly int[] featureIndices = null;

    public LangSysTable(
        int lookupOrder,
        int requiredFeatureIndex,
        int featureIndexCount,
        int[] featureIndices
    ) {
        this.lookupOrder = lookupOrder;
        this.requiredFeatureIndex = requiredFeatureIndex;
        this.featureIndexCount = featureIndexCount;
        this.featureIndices = featureIndices;
    }

    public virtual int LookupOrder => this.lookupOrder;

    public virtual int RequiredFeatureIndex => this.requiredFeatureIndex;

    public virtual int FeatureIndexCount => this.featureIndexCount;

    public virtual int[] FeatureIndices => this.featureIndices;

    public override string ToString() {
        return JavaCompat.JavaStringFormat(
            "LangSysTable[requiredFeatureIndex=%d]",
            this.requiredFeatureIndex
        );
    }
}
