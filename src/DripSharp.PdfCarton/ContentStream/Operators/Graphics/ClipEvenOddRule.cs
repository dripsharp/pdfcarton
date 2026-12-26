// Mechanically translated from: org/apache/pdfbox/contentstream/operator/graphics/ClipEvenOddRule.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Drawing;

namespace DripSharp.PdfCarton.ContentStream.Operators.Graphics;

public sealed class ClipEvenOddRule : GraphicsOperatorProcessor {
    public ClipEvenOddRule(PDFGraphicsStreamEngine context) : base(context) { }

    public override void Process(Operator @operator, IList<COSBase> operands) {
        GraphicsContext.Clip(PathIterator.WIND_EVEN_ODD);
    }

    public override string Name => OperatorName.ClipEvenOdd;
}
