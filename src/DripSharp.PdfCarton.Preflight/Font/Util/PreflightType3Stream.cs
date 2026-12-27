// Mechanically translated from: org/apache/pdfbox/preflight/font/util/PreflightType3Stream.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using System.IO;
using DripSharp.PdfCarton.ContentStream.Operators;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.Fonts.Util;
using DripSharp.PdfCarton.PdModel;
using DripSharp.PdfCarton.PdModel.Font;
using DripSharp.PdfCarton.PdModel.Graphics.Image;
using DripSharp.PdfCarton.Preflight.Content;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Preflight.Font.Util;

public class PreflightType3Stream : PreflightStreamEngine {
    readonly PDType3CharProc charProc = null;

    bool firstOperator;

    float width;

    PDInlineImage image;

    BoundingBox box;

    public PreflightType3Stream(PreflightContext context, PDPage page, PDType3CharProc charProc)
        : base(context, page) {
        this.firstOperator = true;
        this.width = 0;
        this.image = null;
        this.box = null;

        this.charProc = charProc;
    }

    public virtual void ShowType3Character(PDType3CharProc charProc) {
        ProcessChildStream(charProc, new PDPage());
    }

    public virtual Bitmap CreateImage() {
        ShowType3Character(this.charProc);
        return this.image.Image;
    }

    protected internal override void ProcessOperator(Operator @operator, IList<COSBase> operands) {
        base.ProcessOperator(@operator, operands);
        var operation = @operator.Name;
        if (operation == OperatorName.BeginInlineImage) {
            this.image =
                new PDInlineImage(@operator.ImageParameters, @operator.ImageData, Resources);
            ValidateInlineImageFilter(@operator);
            ValidateInlineImageColorSpace(@operator);
        }
        if (operation == OperatorName.Type3D0) {
            CheckType3FirstOperator(operands);
        } else {
            if (operation == OperatorName.Type3D1) {
                var llx = (COSNumber)operands[2];
                var lly = (COSNumber)operands[3];
                var urx = (COSNumber)operands[4];
                var ury = (COSNumber)operands[5];
                this.box = new BoundingBox();
                this.box.LowerLeftX = llx.FloatValue;
                this.box.LowerLeftY = lly.FloatValue;
                this.box.UpperRightX = urx.FloatValue;
                this.box.UpperRightY = ury.FloatValue;
                CheckType3FirstOperator(operands);
            }
        }
        CheckColorOperators(operation);
        ValidateRenderingIntent(@operator, operands);
        CheckSetColorSpaceOperators(@operator, operands);
        ValidateNumberOfGraphicStates(@operator);
        this.firstOperator = false;
    }

    void CheckType3FirstOperator(IList<COSBase> arguments) {
        if (!this.firstOperator) {
            throw new IOException("Type3 CharProc : First operator must be d0 or d1");
        }
        var obj = arguments[0];
        if (obj is COSNumber) {
            this.width = ((COSNumber)obj).FloatValue;
        } else {
            throw new IOException(
                $"Unexpected argument type. Expected : COSInteger or Number / Received : {JavaCompat.ClassName(((object)obj).GetType(),
        "DripSharp.PdfCarton.Preflight", "org.apache.pdfbox.preflight")}"
            );
        }
    }

    public virtual float Width => this.width;
}
