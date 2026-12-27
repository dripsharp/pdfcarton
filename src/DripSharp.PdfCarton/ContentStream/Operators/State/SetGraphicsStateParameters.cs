// Mechanically translated from: org/apache/pdfbox/contentstream/operator/state/SetGraphicsStateParameters.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using DripSharp.PdfCarton.Cos;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.ContentStream.Operators.State;

public class SetGraphicsStateParameters : OperatorProcessor {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(SetGraphicsStateParameters));

    public SetGraphicsStateParameters(PDFStreamEngine context) : base(context) { }

    public override void Process(Operator @operator, IList<COSBase> arguments) {
        if (arguments.Count == 0) {
            throw new MissingOperandException(@operator, arguments);
        }
        var base0 = arguments[0];
        if (base0 is not COSName) {
            return;
        }
        var graphicsName = (COSName)base0;
        var context = Context;
        var gs = context.Resources.GetExtGState(graphicsName);
        if (gs == null) {
            LOG.LogError(
                "name for 'gs' operator not found in resources: /{GraphicsNameValue}",
                graphicsName.Value
            );
            return;
        }
        gs.CopyIntoGraphicsState(context.GraphicsState);
    }

    public override string Name => OperatorName.SetGraphicsStateParams;
}
