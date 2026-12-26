// Mechanically translated from: org/apache/pdfbox/contentstream/operator/graphics/AppendRectangleToPath.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using DripSharp.PdfCarton.Cos;

namespace DripSharp.PdfCarton.ContentStream.Operators.Graphics;

public sealed class AppendRectangleToPath : GraphicsOperatorProcessor {
    public AppendRectangleToPath(PDFGraphicsStreamEngine context) : base(context) { }

    public override void Process(Operator @operator, IList<COSBase> operands) {
        if (operands.Count < 4) {
            throw new MissingOperandException(@operator, operands);
        }
        if (!CheckArrayTypesClass(operands, typeof(COSNumber))) {
            return;
        }
        var x = (COSNumber)operands[0];
        var y = (COSNumber)operands[1];
        var w = (COSNumber)operands[2];
        var h = (COSNumber)operands[3];
        var x1 = x.FloatValue;
        var y1 = y.FloatValue;
        var x2 = w.FloatValue + x1;
        var y2 = h.FloatValue + y1;
        var context = GraphicsContext;
        var p0 = context.TransformedPoint(x1, y1);
        var p1 = context.TransformedPoint(x2, y1);
        var p2 = context.TransformedPoint(x2, y2);
        var p3 = context.TransformedPoint(x1, y2);
        context.AppendRectangle(p0, p1, p2, p3);
    }

    public override string Name => OperatorName.AppendRect;
}
