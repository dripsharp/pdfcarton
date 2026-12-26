// Mechanically translated from: org/apache/pdfbox/pdmodel/common/PDImmutableRectangle.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;

namespace DripSharp.PdfCarton.PdModel.Common;

public sealed class PDImmutableRectangle : PDRectangle {
    public PDImmutableRectangle(float width, float height) : base(width, height) { }

    public override float UpperRightY {
        set { throw new NotSupportedException("Immutable class"); }
    }

    public override float UpperRightX {
        set { throw new NotSupportedException("Immutable class"); }
    }

    public override float LowerLeftY {
        set { throw new NotSupportedException("Immutable class"); }
    }

    public override float LowerLeftX {
        set { throw new NotSupportedException("Immutable class"); }
    }
}
