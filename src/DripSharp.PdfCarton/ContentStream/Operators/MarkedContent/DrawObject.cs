// Mechanically translated from: org/apache/pdfbox/contentstream/operator/markedcontent/DrawObject.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Graphics.Form;
using DripSharp.PdfCarton.Text;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.ContentStream.Operators.MarkedContent;

public class DrawObject : OperatorProcessor {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(DrawObject));

    public DrawObject(PDFStreamEngine context) : base(context) { }

    public override void Process(Operator @operator, IList<COSBase> arguments) {
        if (arguments.Count == 0) {
            throw new MissingOperandException(@operator, arguments);
        }
        var base0 = arguments[0];
        if (base0 is not COSName) {
            return;
        }
        var name = (COSName)base0;
        var context = Context;
        var xobject = context.Resources.GetXObject(name);
        ((PDFMarkedContentExtractor)context).Xobject(xobject);
        if (xobject is PDFormXObject) {
            try {
                context.IncreaseLevel();
                if (context.Level > 50) {
                    LOG.LogError("recursion is too deep, skipping form XObject");
                    return;
                }
                if (xobject is PDTransparencyGroup) {
                    context.ShowTransparencyGroup((PDTransparencyGroup)xobject);
                } else {
                    context.ShowForm((PDFormXObject)xobject);
                }
            } finally {
                context.DecreaseLevel();
            }
        }
    }

    public override string Name => OperatorName.DrawObject;
}
