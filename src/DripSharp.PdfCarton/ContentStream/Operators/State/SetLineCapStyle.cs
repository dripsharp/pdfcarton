// Mechanically translated from: org/apache/pdfbox/contentstream/operator/state/SetLineCapStyle.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using DripSharp.PdfCarton.Cos;

namespace DripSharp.PdfCarton.ContentStream.Operators.State;

public class SetLineCapStyle : OperatorProcessor {
    public SetLineCapStyle(PDFStreamEngine context) : base(context) { }

    public override void Process(Operator @operator, IList<COSBase> arguments) {
        if (arguments.Count == 0) {
            throw new MissingOperandException(@operator, arguments);
        }
        if (!CheckArrayTypesClass(arguments, typeof(COSNumber))) {
            return;
        }
        var lineCapStyle = ((COSNumber)arguments[0]).IntValue;
        Context.GraphicsState.LineCap = lineCapStyle;
    }

    public override string Name => OperatorName.SetLineCapstyle;
}
