// Mechanically translated from: org/apache/fontbox/ttf/table/common/LookupListTable.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Fonts.Ttf.Table.Common;

public class LookupListTable {
    readonly int lookupCount = default;

    readonly LookupTable[] lookups = null;

    public LookupListTable(int lookupCount, LookupTable[] lookups) {
        this.lookupCount = lookupCount;
        this.lookups = lookups;
    }

    public virtual int LookupCount => this.lookupCount;

    public virtual LookupTable[] Lookups => this.lookups;

    public override string ToString() {
        return JavaCompat.JavaStringFormat(
            "%s[lookupCount=%d]",
            typeof(LookupListTable).Name,
            this.lookupCount
        );
    }
}
