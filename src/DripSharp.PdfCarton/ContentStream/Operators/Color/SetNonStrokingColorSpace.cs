// Mechanically translated from: org/apache/pdfbox/contentstream/operator/color/SetNonStrokingColorSpace.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using DripSharp.PdfCarton.Cos;

namespace DripSharp.PdfCarton.ContentStream.Operators.Color;

public class SetNonStrokingColorSpace : OperatorProcessor {
    public SetNonStrokingColorSpace(PDFStreamEngine context) : base(context) { }

    public override void Process(Operator @operator, IList<COSBase> arguments) {
        if (arguments.Count == 0) {
            return;
        }
        var @base = arguments[0];
        if (@base is not COSName) {
            return;
        }
        var context = Context;
        if (!context.IsShouldProcessColorOperators) {
            return;
        }
        var cs = context.Resources.GetColorSpace((COSName)@base);
        context.GraphicsState.NonStrokingColorSpace = cs;
        context.GraphicsState.NonStrokingColor = cs.InitialColor;
    }

    public override string Name => OperatorName.NonStrokingColorspace;
}
