// Mechanically translated from: org/apache/fontbox/ttf/table/common/ScriptTable.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Fonts.Ttf.Table.Common;

public class ScriptTable {
    readonly LangSysTable defaultLangSysTable = null;

    readonly IDictionary<string, LangSysTable> langSysTables = null;

    public ScriptTable(
        LangSysTable defaultLangSysTable,
        IDictionary<string, LangSysTable> langSysTables
    ) {
        this.defaultLangSysTable = defaultLangSysTable;
        this.langSysTables = langSysTables;
    }

    public virtual LangSysTable DefaultLangSysTable => this.defaultLangSysTable;

    public virtual IDictionary<string, LangSysTable> LangSysTables => this.langSysTables;

    public override string ToString() {
        return JavaCompat.JavaStringFormat(
            "ScriptTable[hasDefault=%s,langSysRecordsCount=%d]",
            this.defaultLangSysTable != null,
            this.langSysTables.Count
        );
    }
}
