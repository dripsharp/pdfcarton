// Mechanically translated from: org/apache/pdfbox/contentstream/operator/graphics/LineTo.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using DripSharp.PdfCarton.Cos;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.ContentStream.Operators.Graphics;

public class LineTo : GraphicsOperatorProcessor {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(LineTo));

    public LineTo(PDFGraphicsStreamEngine context) : base(context) { }

    public override void Process(Operator @operator, IList<COSBase> operands) {
        if (operands.Count < 2) {
            throw new MissingOperandException(@operator, operands);
        }
        var base0 = operands[0];
        if (base0 is not COSNumber) {
            return;
        }
        var base1 = operands[1];
        if (base1 is not COSNumber) {
            return;
        }
        var x = (COSNumber)base0;
        var y = (COSNumber)base1;
        var context = GraphicsContext;
        var pos = context.TransformedPoint(x.FloatValue, y.FloatValue);
        if (context.CurrentPoint == null) {
            LOG.LogWarning("LineTo ({X},{Y}) without initial MoveTo", (float)pos.X, (float)pos.Y);
            context.MoveTo((float)pos.X, (float)pos.Y);
        } else {
            context.LineTo((float)pos.X, (float)pos.Y);
        }
    }

    public override string Name => OperatorName.LineTo;
}
