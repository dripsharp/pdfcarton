// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/annotation/handlers/PDCircleAppearanceHandler.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.IO;
using DripSharp.PdfCarton.Cos;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.PdModel.Interactive.Annotations.Handlers;

public class PDCircleAppearanceHandler : PDAbstractAppearanceHandler {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(PDCircleAppearanceHandler));

    public PDCircleAppearanceHandler(PDAnnotation annotation) : base(annotation) { }

    public PDCircleAppearanceHandler(PDAnnotation annotation, PDDocument document)
        : base(annotation, document) { }

    public override void GenerateNormalAppearance() {
        var lineWidth = LineWidth;
        var annotation = (PDAnnotationCircle)Annotation;
        try {
            using (var contentStream = GetNormalAppearanceAsContentStream()) {
                var hasStroke = contentStream.SetStrokingColorOnDemand(Color);
                var hasBackground = contentStream.SetNonStrokingColorOnDemand(annotation.InteriorColor);
                SetOpacity(contentStream, annotation.ConstantOpacity);
                contentStream.SetBorderLine(lineWidth, annotation.BorderStyle, annotation.Border);
                var borderEffect = annotation.BorderEffect;
                if (borderEffect != null && borderEffect.Style == PDBorderEffectDictionary.StyleCloudy) {
                    var cloudyBorder = new CloudyBorder(
                        contentStream,
                        borderEffect.Intensity,
                        lineWidth,
                        Rectangle
                    );
                    cloudyBorder.CreateCloudyEllipse(annotation.RectDifference);
                    annotation.Rectangle = cloudyBorder.Rectangle;
                    annotation.RectDifference = cloudyBorder.RectDifference;
                    var appearanceStream = annotation.GetNormalAppearanceStream();
                    appearanceStream.BBox = cloudyBorder.BBox;
                    appearanceStream.SetMatrix(cloudyBorder.Matrix);
                } else {
                    var borderBox = HandleBorderBox(annotation, lineWidth);
                    var x0 = borderBox.LowerLeftX;
                    var y0 = borderBox.LowerLeftY;
                    var x1 = borderBox.UpperRightX;
                    var y1 = borderBox.UpperRightY;
                    var xm = x0 + borderBox.Width / 2;
                    var ym = y0 + borderBox.Height / 2;
                    float magic = 0.55555415F;
                    var vOffset = borderBox.Height / 2 * magic;
                    var hOffset = borderBox.Width / 2 * magic;
                    contentStream.MoveTo(xm, y1);
                    contentStream.CurveTo(xm + hOffset, y1, x1, ym + vOffset, x1, ym);
                    contentStream.CurveTo(x1, ym - vOffset, xm + hOffset, y0, xm, y0);
                    contentStream.CurveTo(xm - hOffset, y0, x0, ym - vOffset, x0, ym);
                    contentStream.CurveTo(x0, ym + vOffset, xm - hOffset, y1, xm, y1);
                    contentStream.ClosePath();
                }
                contentStream.DrawShape(lineWidth, hasStroke, hasBackground);
            }
        } catch (IOException e) when (ExceptionFilters.CanHandle(e)) {
            LOG.LogError("{E}", e);
        }
    }

    public override void GenerateRolloverAppearance() { }

    public override void GenerateDownAppearance() { }

    internal virtual float LineWidth {
        get {
            var annotation = (PDAnnotationMarkup)Annotation;
            var bs = annotation.BorderStyle;
            if (bs != null) {
                return bs.Width;
            }
            var borderCharacteristics = annotation.Border;
            if (borderCharacteristics.Count >= 3) {
                var @base = borderCharacteristics.GetObject(2);
                if (@base is COSNumber) {
                    return ((COSNumber)@base).FloatValue;
                }
            }
            return 1;
        }
    }
}
