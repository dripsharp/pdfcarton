// Mechanically translated from: org/apache/pdfbox/contentstream/operator/text/SetTextRenderingMode.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Graphics.State;

namespace DripSharp.PdfCarton.ContentStream.Operators.Text;

public class SetTextRenderingMode : OperatorProcessor {
    public SetTextRenderingMode(PDFStreamEngine context) : base(context) { }

    public override void Process(Operator @operator, IList<COSBase> arguments) {
        if (arguments.Count == 0) {
            throw new MissingOperandException(@operator, arguments);
        }
        var base0 = arguments[0];
        if (base0 is not COSNumber) {
            return;
        }
        var mode = (COSNumber)base0;
        var val = mode.IntValue;
        if (val is < (int)RenderingMode.Fill or > (int)RenderingMode.NeitherClip) {
            return;
        }
        var renderingMode = (RenderingMode)val;
        Context.GraphicsState.TextState.RenderingMode = renderingMode;
    }

    public override string Name => OperatorName.SetTextRenderingmode;
}
