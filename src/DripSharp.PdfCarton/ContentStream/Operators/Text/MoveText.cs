// Mechanically translated from: org/apache/pdfbox/contentstream/operator/text/MoveText.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Util;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.ContentStream.Operators.Text;

public class MoveText : OperatorProcessor {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(MoveText));

    public MoveText(PDFStreamEngine context) : base(context) { }

    public override void Process(Operator @operator, IList<COSBase> arguments) {
        if (arguments.Count < 2) {
            throw new MissingOperandException(@operator, arguments);
        }
        var context = Context;
        var textLineMatrix = context.TextLineMatrix;
        if (textLineMatrix == null) {
            LOG.LogWarning("TextLineMatrix is null, {Name} operator will be ignored", Name);
            return;
        }
        var base0 = arguments[0];
        var base1 = arguments[1];
        if (base0 is not COSNumber) {
            return;
        }
        if (base1 is not COSNumber) {
            return;
        }
        var x = (COSNumber)base0;
        var y = (COSNumber)base1;
        var matrix = new Matrix(1, 0, 0, 1, x.FloatValue, y.FloatValue);
        textLineMatrix.Concatenate(matrix);
        context.TextMatrix = textLineMatrix.Clone();
    }

    public override string Name => OperatorName.MoveText;
}
