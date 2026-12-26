// Mechanically translated from: org/apache/pdfbox/contentstream/operator/color/SetColor.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Graphics.Color;

namespace DripSharp.PdfCarton.ContentStream.Operators.Color;

public abstract class SetColor : OperatorProcessor {
    protected internal SetColor(PDFStreamEngine context) : base(context) { }

    public override void Process(Operator @operator, IList<COSBase> arguments) {
        var colorSpace = ColorSpace;
        if (colorSpace is not PDPattern) {
            if (arguments.Count < colorSpace.NumberOfComponents) {
                throw new MissingOperandException(@operator, arguments);
            }
            if (!CheckArrayTypesClass(arguments, typeof(COSNumber))) {
                ApplyColor(new PDColor(new float[0], (PDColorSpace)null));
                return;
            }
        }
        var array = new COSArray();
        array.AddAll(arguments);
        ApplyColor(new PDColor(array, colorSpace));
    }

    protected internal abstract PDColor Color { get; }

    protected internal abstract void ApplyColor(PDColor color);

    protected internal abstract PDColorSpace ColorSpace { get; }
}
