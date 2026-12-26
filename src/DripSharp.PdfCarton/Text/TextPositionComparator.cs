// Mechanically translated from: org/apache/pdfbox/text/TextPositionComparator.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Text;

public class TextPositionComparator : IComparer<TextPosition> {
    public virtual int Compare(TextPosition pos1, TextPosition pos2) {
        var cmp1 = JavaCompat.CompareFloat(pos1.Dir, pos2.Dir);
        if (cmp1 != 0) {
            return cmp1;
        }
        var x1 = pos1.XDirAdj;
        var x2 = pos2.XDirAdj;
        var pos1YBottom = pos1.YDirAdj;
        var pos2YBottom = pos2.YDirAdj;
        var pos1YTop = pos1YBottom - pos1.HeightDir;
        var pos2YTop = pos2YBottom - pos2.HeightDir;
        var yDifference = Math.Abs(pos1YBottom - pos2YBottom);
        if (yDifference < 0.1D
            || (pos2YBottom >= pos1YTop && pos2YBottom <= pos1YBottom)
            || (pos1YBottom >= pos2YTop && pos1YBottom <= pos2YBottom)
        ) {
            return JavaCompat.CompareFloat(x1, x2);
        } else {
            if (pos1YBottom < pos2YBottom) {
                return -1;
            } else {
                return 1;
            }
        }
    }
}
