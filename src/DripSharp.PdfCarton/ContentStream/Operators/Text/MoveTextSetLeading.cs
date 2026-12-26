// Mechanically translated from: org/apache/pdfbox/contentstream/operator/text/MoveTextSetLeading.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using DripSharp.PdfCarton.Cos;

namespace DripSharp.PdfCarton.ContentStream.Operators.Text;

public class MoveTextSetLeading : OperatorProcessor {
    public MoveTextSetLeading(PDFStreamEngine context) : base(context) { }

    public override void Process(Operator @operator, IList<COSBase> arguments) {
        if (arguments.Count < 2) {
            throw new MissingOperandException(@operator, arguments);
        }
        var base1 = arguments[1];
        if (base1 is not COSNumber) {
            return;
        }
        var y = (COSNumber)base1;
        IList<COSBase> args = new List<COSBase>();
        args.Add(new COSFloat(-y.FloatValue));
        var context = Context;
        context.ProcessOperator(OperatorName.SetTextLeading, args);
        context.ProcessOperator(OperatorName.MoveText, arguments);
    }

    public override string Name => OperatorName.MoveTextSetLeading;
}
