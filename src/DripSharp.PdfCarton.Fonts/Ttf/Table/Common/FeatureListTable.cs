// Mechanically translated from: org/apache/fontbox/ttf/table/common/FeatureListTable.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Fonts.Ttf.Table.Common;

public class FeatureListTable {
    readonly int featureCount = default;

    readonly FeatureRecord[] featureRecords = null;

    public FeatureListTable(int featureCount, FeatureRecord[] featureRecords) {
        this.featureCount = featureCount;
        this.featureRecords = featureRecords;
    }

    public virtual int FeatureCount => this.featureCount;

    public virtual FeatureRecord[] FeatureRecords => this.featureRecords;

    public override string ToString() {
        return JavaCompat.JavaStringFormat(
            "%s[featureCount=%d]",
            typeof(FeatureListTable).Name,
            this.featureCount
        );
    }
}
