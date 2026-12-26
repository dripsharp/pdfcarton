// Mechanically translated from: org/apache/pdfbox/contentstream/operator/state/SetMatrix.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Util;

namespace DripSharp.PdfCarton.ContentStream.Operators.State;

public class SetMatrix : OperatorProcessor {
    public SetMatrix(PDFStreamEngine context) : base(context) { }

    public override void Process(Operator @operator, IList<COSBase> arguments) {
        if (arguments.Count < 6) {
            throw new MissingOperandException(@operator, arguments);
        }
        if (!CheckArrayTypesClass(arguments, typeof(COSNumber))) {
            return;
        }
        var a = (COSNumber)arguments[0];
        var b = (COSNumber)arguments[1];
        var c = (COSNumber)arguments[2];
        var d = (COSNumber)arguments[3];
        var e = (COSNumber)arguments[4];
        var f = (COSNumber)arguments[5];
        var matrix = new Matrix(
            a.FloatValue,
            b.FloatValue,
            c.FloatValue,
            d.FloatValue,
            e.FloatValue,
            f.FloatValue
        );
        var context = Context;
        context.TextMatrix = matrix;
        context.TextLineMatrix = matrix.Clone();
    }

    public override string Name => OperatorName.SetMatrix;
}
