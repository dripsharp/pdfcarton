// Mechanically translated from: org/apache/pdfbox/contentstream/operator/color/SetNonStrokingColor.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.PdModel.Graphics.Color;

namespace DripSharp.PdfCarton.ContentStream.Operators.Color;

public class SetNonStrokingColor : SetColor {
    public SetNonStrokingColor(PDFStreamEngine context) : base(context) { }

    protected internal override PDColor Color => Context.GraphicsState.NonStrokingColor;

    protected internal override void ApplyColor(PDColor color) {
        Context.GraphicsState.NonStrokingColor = color;
    }

    protected internal override PDColorSpace ColorSpace =>
        Context.GraphicsState.NonStrokingColorSpace;

    public override string Name => OperatorName.NonStrokingColor;
}
