// Mechanically translated from: org/apache/fontbox/ttf/table/gsub/LigatureSetTable.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Fonts.Ttf.Table.Gsub;

public class LigatureSetTable {
    readonly int ligatureCount = default;

    readonly LigatureTable[] ligatureTables = null;

    public LigatureSetTable(int ligatureCount, LigatureTable[] ligatureTables) {
        this.ligatureCount = ligatureCount;
        this.ligatureTables = ligatureTables;
    }

    public virtual int LigatureCount => this.ligatureCount;

    public virtual LigatureTable[] LigatureTables => this.ligatureTables;

    public override string ToString() {
        return JavaCompat.JavaStringFormat(
            "%s[ligatureCount=%d]",
            typeof(LigatureSetTable).Name,
            this.ligatureCount
        );
    }
}
