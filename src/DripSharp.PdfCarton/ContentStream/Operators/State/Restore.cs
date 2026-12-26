// Mechanically translated from: org/apache/pdfbox/contentstream/operator/state/Restore.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using DripSharp.PdfCarton.Cos;

namespace DripSharp.PdfCarton.ContentStream.Operators.State;

public class Restore : OperatorProcessor {
    public Restore(PDFStreamEngine context) : base(context) { }

    public override void Process(Operator @operator, IList<COSBase> arguments) {
        var context = Context;
        if (context.GraphicsStackSize > 1) {
            context.RestoreGraphicsState();
        } else {
            throw new EmptyGraphicsStackException();
        }
    }

    public override string Name => OperatorName.Restore;
}
