// Mechanically translated from: org/apache/pdfbox/contentstream/operator/text/ShowTextAdjusted.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using DripSharp.PdfCarton.Cos;

namespace DripSharp.PdfCarton.ContentStream.Operators.Text;

public class ShowTextAdjusted : OperatorProcessor {
    public ShowTextAdjusted(PDFStreamEngine context) : base(context) { }

    public override void Process(Operator @operator, IList<COSBase> arguments) {
        if (arguments.Count == 0) {
            return;
        }
        var @base = arguments[0];
        if (@base is not COSArray) {
            return;
        }
        var context = Context;
        if (context.TextMatrix == null) {
            return;
        }
        var array = (COSArray)@base;
        context.ShowTextStrings(array);
    }

    public override string Name => OperatorName.ShowTextAdjusted;
}
