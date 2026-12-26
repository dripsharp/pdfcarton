// Mechanically translated from: org/apache/fontbox/ttf/table/common/FeatureRecord.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Fonts.Ttf.Table.Common;

public class FeatureRecord {
    readonly string featureTag = null;

    readonly FeatureTable featureTable = null;

    public FeatureRecord(string featureTag, FeatureTable featureTable) {
        this.featureTag = featureTag;
        this.featureTable = featureTable;
    }

    public virtual string FeatureTag => this.featureTag;

    public virtual FeatureTable FeatureTable => this.featureTable;

    public override string ToString() {
        return JavaCompat.JavaStringFormat("FeatureRecord[featureTag=%s]", this.featureTag);
    }
}
