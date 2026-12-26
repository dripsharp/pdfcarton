// Mechanically translated from: org/apache/fontbox/ttf/table/common/LookupTable.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Fonts.Ttf.Table.Common;

public class LookupTable {
    readonly int lookupType = default;

    readonly int lookupFlag = default;

    readonly int markFilteringSet = default;

    readonly LookupSubTable[] subTables = null;

    public LookupTable(
        int lookupType,
        int lookupFlag,
        int markFilteringSet,
        LookupSubTable[] subTables
    ) {
        this.lookupType = lookupType;
        this.lookupFlag = lookupFlag;
        this.markFilteringSet = markFilteringSet;
        this.subTables = subTables;
    }

    public virtual int LookupType => this.lookupType;

    public virtual int LookupFlag => this.lookupFlag;

    public virtual int MarkFilteringSet => this.markFilteringSet;

    public virtual LookupSubTable[] SubTables => this.subTables;

    public override string ToString() {
        return JavaCompat.JavaStringFormat(
            "LookupTable[lookupType=%d,lookupFlag=%d,markFilteringSet=%d]",
            this.lookupType,
            this.lookupFlag,
            this.markFilteringSet
        );
    }
}
