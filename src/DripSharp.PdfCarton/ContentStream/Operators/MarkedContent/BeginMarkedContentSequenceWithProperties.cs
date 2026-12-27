// Mechanically translated from: org/apache/pdfbox/contentstream/operator/markedcontent/BeginMarkedContentSequenceWithProperties.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using DripSharp.PdfCarton.Cos;

namespace DripSharp.PdfCarton.ContentStream.Operators.MarkedContent;

public class BeginMarkedContentSequenceWithProperties : OperatorProcessor {
    public BeginMarkedContentSequenceWithProperties(PDFStreamEngine context) : base(context) { }

    public override void Process(Operator @operator, IList<COSBase> operands) {
        if (operands.Count < 2) {
            throw new MissingOperandException(@operator, operands);
        }
        if (operands[0] is not COSName) {
            return;
        }
        var context = Context;
        var tag = (COSName)operands[0];
        var op1 = operands[1];
        COSDictionary propDict = null;
        if (op1 is COSName) {
            var prop = context.Resources.GetProperties((COSName)op1);
            if (prop != null) {
                propDict = prop.COSObject;
            }
        } else {
            if (op1 is COSDictionary) {
                propDict = (COSDictionary)op1;
            }
        }
        if (propDict == null) {
            return;
        }
        context.BeginMarkedContentSequence(tag, propDict);
    }

    public override string Name => OperatorName.BeginMarkedContentSeq;
}
