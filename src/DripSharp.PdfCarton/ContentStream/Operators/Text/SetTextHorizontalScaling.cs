// Mechanically translated from: org/apache/pdfbox/contentstream/operator/text/SetTextHorizontalScaling.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using DripSharp.PdfCarton.Cos;

namespace DripSharp.PdfCarton.ContentStream.Operators.Text;

public class SetTextHorizontalScaling : OperatorProcessor {
    public SetTextHorizontalScaling(PDFStreamEngine context) : base(context) { }

    public override void Process(Operator @operator, IList<COSBase> arguments) {
        if (arguments.Count == 0) {
            throw new MissingOperandException(@operator, arguments);
        }
        var @base = arguments[0];
        if (@base is not COSNumber) {
            return;
        }
        var scaling = (COSNumber)@base;
        Context.GraphicsState.TextState.HorizontalScaling = scaling.FloatValue;
    }

    public override string Name => OperatorName.SetTextHorizontalScaling;
}
