// Mechanically translated from: org/apache/pdfbox/contentstream/operator/state/SetLineWidth.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using DripSharp.PdfCarton.Cos;

namespace DripSharp.PdfCarton.ContentStream.Operators.State;

public class SetLineWidth : OperatorProcessor {
    public SetLineWidth(PDFStreamEngine context) : base(context) { }

    public override void Process(Operator @operator, IList<COSBase> arguments) {
        if (arguments.Count == 0) {
            throw new MissingOperandException(@operator, arguments);
        }
        if (!CheckArrayTypesClass(arguments, typeof(COSNumber))) {
            return;
        }
        var width = (COSNumber)arguments[0];
        Context.GraphicsState.LineWidth = width.FloatValue;
    }

    public override string Name => OperatorName.SetLineWidth;
}
