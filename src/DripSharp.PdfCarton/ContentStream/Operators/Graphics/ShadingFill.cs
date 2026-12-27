// Mechanically translated from: org/apache/pdfbox/contentstream/operator/graphics/ShadingFill.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using DripSharp.PdfCarton.Cos;

namespace DripSharp.PdfCarton.ContentStream.Operators.Graphics;

public sealed class ShadingFill : GraphicsOperatorProcessor {
    public ShadingFill(PDFGraphicsStreamEngine context) : base(context) { }

    public override void Process(Operator @operator, IList<COSBase> operands) {
        if (operands.Count == 0) {
            throw new MissingOperandException(@operator, operands);
        }
        var @base = operands[0];
        if (@base is not COSName) {
            throw new MissingOperandException(@operator, operands);
        }
        GraphicsContext.ShadingFill((COSName)@base);
    }

    public override string Name => OperatorName.ShadingFill;
}
