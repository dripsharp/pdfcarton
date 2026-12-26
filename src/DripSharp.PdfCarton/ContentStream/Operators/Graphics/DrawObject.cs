// Mechanically translated from: org/apache/pdfbox/contentstream/operator/graphics/DrawObject.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel;
using DripSharp.PdfCarton.PdModel.Graphics.Form;
using DripSharp.PdfCarton.PdModel.Graphics.Image;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.ContentStream.Operators.Graphics;

public sealed class DrawObject : GraphicsOperatorProcessor {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(DrawObject));

    public DrawObject(PDFGraphicsStreamEngine context) : base(context) { }

    public override void Process(Operator @operator, IList<COSBase> operands) {
        if (operands.Count == 0) {
            throw new MissingOperandException(@operator, operands);
        }
        var base0 = operands[0];
        if (base0 is not COSName) {
            return;
        }
        var objectName = (COSName)base0;
        var context = GraphicsContext;
        var xobject = context.Resources.GetXObject(objectName);
        if (xobject == null) {
            throw new MissingResourceException($"Missing XObject: {objectName.Value}");
        } else {
            if (xobject is PDImageXObject) {
                var image = (PDImageXObject)xobject;
                if (!image.IsStencil && !context.IsShouldProcessColorOperators) {
                    return;
                }
                context.DrawImage(image);
            } else {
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
        }
    }

    public override string Name => OperatorName.DrawObject;
}
