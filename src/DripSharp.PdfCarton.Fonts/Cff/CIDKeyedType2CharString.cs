// Mechanically translated from: org/apache/fontbox/cff/CIDKeyedType2CharString.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using System.Globalization;
using DripSharp.PdfCarton.Fonts.Type1;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Fonts.Cff;

public class CIDKeyedType2CharString : Type2CharString {
    readonly int cid = default;

    public CIDKeyedType2CharString(
        IType1CharStringReader font,
        string fontName,
        int cid,
        int gid,
        IList<object> sequence,
        int defaultWidthX,
        int nomWidthX
    )
        : base(
            font,
            fontName,
            JavaCompat.JavaStringFormat(CultureInfo.InvariantCulture, "%04x", cid),
            gid,
            sequence,
            defaultWidthX,
            nomWidthX) {
        this.cid = cid;
    }

    public virtual int CID => this.cid;
}
