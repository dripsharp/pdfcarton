// Mechanically translated from: org/apache/pdfbox/contentstream/operator/graphics/BeginInlineImage.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Graphics.Image;

namespace DripSharp.PdfCarton.ContentStream.Operators.Graphics;

public sealed class BeginInlineImage : GraphicsOperatorProcessor {
    public BeginInlineImage(PDFGraphicsStreamEngine context) : base(context) { }

    public override void Process(Operator @operator, IList<COSBase> operands) {
        if (@operator.ImageData == null || @operator.ImageData.Length == 0) {
            return;
        }
        var context = GraphicsContext;
        IPDImage image =
            new PDInlineImage(@operator.ImageParameters, @operator.ImageData, context.Resources);
        if (image.IsEmpty) {
            return;
        }
        if (!image.IsStencil && !context.IsShouldProcessColorOperators) {
            return;
        }
        context.DrawImage(image);
    }

    public override string Name => OperatorName.BeginInlineImage;
}
