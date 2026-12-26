// Mechanically translated from: org/apache/pdfbox/cos/UnmodifiableCOSDictionary.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Cos;

sealed class UnmodifiableCOSDictionary : COSDictionary {
    internal UnmodifiableCOSDictionary(COSDictionary dict) : base() {
        base.Items =
            JavaCompat.UnmodifiableMap(JavaCompat.CastDictionary<COSName, COSBase>(dict.Items));
    }

    public override bool IsNeedToBeUpdated {
        set { throw new NotSupportedException(); }
    }
}
