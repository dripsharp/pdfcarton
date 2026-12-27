// Mechanically translated from: org/apache/pdfbox/contentstream/operator/markedcontent/MarkedContentPoint.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using DripSharp.PdfCarton.Cos;

namespace DripSharp.PdfCarton.ContentStream.Operators.MarkedContent;

public class MarkedContentPoint : OperatorProcessor {
    public MarkedContentPoint(PDFStreamEngine context) : base(context) { }

    public override void Process(Operator @operator, IList<COSBase> operands) {
        if (operands.Count == 0) {
            throw new MissingOperandException(@operator, operands);
        }
        var base0 = operands[0];
        if (base0 is not COSName) {
            return;
        }
        Context.MarkedContentPoint((COSName)base0, (COSDictionary)null);
    }

    public override string Name => OperatorName.MarkedContentPoint;
}
