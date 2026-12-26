// Mechanically translated from: org/apache/pdfbox/contentstream/operator/graphics/CurveToReplicateInitialPoint.java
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

public class CurveToReplicateInitialPoint : GraphicsOperatorProcessor {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(CurveToReplicateInitialPoint));

    public CurveToReplicateInitialPoint(PDFGraphicsStreamEngine context) : base(context) { }

    public override void Process(Operator @operator, IList<COSBase> operands) {
        if (operands.Count < 4) {
            throw new MissingOperandException(@operator, operands);
        }
        if (!CheckArrayTypesClass(operands, typeof(COSNumber))) {
            return;
        }
        var x2 = (COSNumber)operands[0];
        var y2 = (COSNumber)operands[1];
        var x3 = (COSNumber)operands[2];
        var y3 = (COSNumber)operands[3];
        var context = GraphicsContext;
        var currentPoint = context.CurrentPoint;
        var point2 = context.TransformedPoint(x2.FloatValue, y2.FloatValue);
        var point3 = context.TransformedPoint(x3.FloatValue, y3.FloatValue);
        if (currentPoint == null) {
            LOG.LogWarning(
                "curveTo ({X},{Y}) without initial MoveTo",
                (float)point3.X,
                (float)point3.Y
            );
            context.MoveTo((float)point3.X, (float)point3.Y);
        } else {
            context.CurveTo(
                (float)currentPoint.X,
                (float)currentPoint.Y,
                (float)point2.X,
                (float)point2.Y,
                (float)point3.X,
                (float)point3.Y
            );
        }
    }

    public override string Name => OperatorName.CurveToReplicateInitialPoint;
}
