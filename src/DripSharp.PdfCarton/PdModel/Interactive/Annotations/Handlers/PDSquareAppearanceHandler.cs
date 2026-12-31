// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/annotation/handlers/PDSquareAppearanceHandler.java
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

public class PDSquareAppearanceHandler : PDAbstractAppearanceHandler {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(PDSquareAppearanceHandler));

    public PDSquareAppearanceHandler(PDAnnotation annotation) : base(annotation) { }

    public PDSquareAppearanceHandler(PDAnnotation annotation, PDDocument document)
        : base(annotation, document) { }

    public override void GenerateNormalAppearance() {
        var lineWidth = LineWidth;
        var annotation = (PDAnnotationSquare)Annotation;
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
                    cloudyBorder.CreateCloudyRectangle(annotation.RectDifference);
                    annotation.Rectangle = cloudyBorder.Rectangle;
                    annotation.RectDifference = cloudyBorder.RectDifference;
                    var appearanceStream = annotation.GetNormalAppearanceStream();
                    appearanceStream.BBox = cloudyBorder.BBox;
                    appearanceStream.SetMatrix(cloudyBorder.Matrix);
                } else {
                    var borderBox = HandleBorderBox(annotation, lineWidth);
                    contentStream.AddRect(
                        borderBox.LowerLeftX,
                        borderBox.LowerLeftY,
                        borderBox.Width,
                        borderBox.Height
                    );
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
