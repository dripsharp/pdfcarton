// Mechanically translated from: org/apache/pdfbox/contentstream/operator/text/NextLine.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using DripSharp.PdfCarton.Cos;

namespace DripSharp.PdfCarton.ContentStream.Operators.Text;

public class NextLine : OperatorProcessor {
    public NextLine(PDFStreamEngine context) : base(context) { }

    public override void Process(Operator @operator, IList<COSBase> arguments) {
        IList<COSBase> args = new List<COSBase>(2);
        args.Add(COSFloat.Zero);
        var context = Context;
        args.Add(new COSFloat(-context.GraphicsState.TextState.Leading));
        context.ProcessOperator(OperatorName.MoveText, args);
    }

    public override string Name => OperatorName.NextLine;
}
