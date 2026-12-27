// Mechanically translated from: org/apache/pdfbox/contentstream/operator/text/SetFontAndSize.java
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

namespace DripSharp.PdfCarton.ContentStream.Operators.Text;

public class SetFontAndSize : OperatorProcessor {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(SetFontAndSize));

    public SetFontAndSize(PDFStreamEngine context) : base(context) { }

    public override void Process(Operator @operator, IList<COSBase> arguments) {
        if (arguments.Count < 2) {
            throw new MissingOperandException(@operator, arguments);
        }
        var base0 = arguments[0];
        var base1 = arguments[1];
        if (base0 is not COSName) {
            return;
        }
        if (base1 is not COSNumber) {
            return;
        }
        var fontName = (COSName)base0;
        var fontSize = ((COSNumber)base1).FloatValue;
        var context = Context;
        var textState = context.GraphicsState.TextState;
        textState.FontSize = fontSize;
        var font = context.Resources.GetFont(fontName);
        if (font == null) {
            LOG.LogWarning("font '{FontNameValue}' not found in resources", fontName.Value);
        }
        textState.Font = font;
    }

    public override string Name => OperatorName.SetFontAndSize;
}
