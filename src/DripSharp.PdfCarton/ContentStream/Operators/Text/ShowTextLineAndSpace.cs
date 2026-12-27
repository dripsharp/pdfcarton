// Mechanically translated from: org/apache/pdfbox/contentstream/operator/text/ShowTextLineAndSpace.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using DripSharp.PdfCarton.Cos;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.ContentStream.Operators.Text;

public class ShowTextLineAndSpace : OperatorProcessor {
    public ShowTextLineAndSpace(PDFStreamEngine context) : base(context) { }

    public override void Process(Operator @operator, IList<COSBase> arguments) {
        if (arguments.Count < 3) {
            throw new MissingOperandException(@operator, arguments);
        }
        var context = Context;
        context.ProcessOperator(OperatorName.SetWordSpacing, JavaCompat.SubList(arguments, 0, 1));
        context.ProcessOperator(OperatorName.SetCharSpacing, JavaCompat.SubList(arguments, 1, 2));
        context.ProcessOperator(OperatorName.ShowTextLine, JavaCompat.SubList(arguments, 2, 3));
    }

    public override string Name => OperatorName.ShowTextLineAndSpace;
}
