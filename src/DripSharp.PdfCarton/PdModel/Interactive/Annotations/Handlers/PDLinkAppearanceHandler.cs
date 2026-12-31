// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/annotation/handlers/PDLinkAppearanceHandler.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.IO;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Graphics.Color;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.PdModel.Interactive.Annotations.Handlers;

public class PDLinkAppearanceHandler : PDAbstractAppearanceHandler {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(PDLinkAppearanceHandler));

    public PDLinkAppearanceHandler(PDAnnotation annotation) : base(annotation) { }

    public PDLinkAppearanceHandler(PDAnnotation annotation, PDDocument document)
        : base(annotation, document) { }

    public override void GenerateNormalAppearance() {
        var annotation = (PDAnnotationLink)Annotation;
        var rect = annotation.Rectangle;
        if (rect == null) {
            return;
        }
        var lineWidth = LineWidth;
        try {
            using (var contentStream = GetNormalAppearanceAsContentStream()) {
                var color = annotation.Color;
                if (color == null) {
                    color = new PDColor(new float[] { 0 }, PDDeviceGray.Instance);
                }
                var hasStroke = contentStream.SetStrokingColorOnDemand(color);
                contentStream.SetBorderLine(lineWidth, annotation.BorderStyle, annotation.Border);
                var borderEdge = GetPaddedRectangle(Rectangle, lineWidth / 2);
                var pathsArray = annotation.QuadPoints;
                if (pathsArray != null) {
                    for (int i = 0; i < pathsArray.Length / 2; ++i) {
                        if (!rect.Contains(pathsArray[i * 2], pathsArray[i * 2 + 1])) {
                            LOG.LogWarning(
                                "At least one /QuadPoints entry ({PathsArray};{PathsArray2}) is outside of rectangle, {Rect}, /QuadPoints are ignored and /Rect is used instead",
                                pathsArray[i * 2],
                                pathsArray[i * 2 + 1],
                                rect
                            );
                            pathsArray = null;
                            break;
                        }
                    }
                }
                if (pathsArray == null) {
                    pathsArray = new float[8];
                    pathsArray[0] = borderEdge.LowerLeftX;
                    pathsArray[1] = borderEdge.LowerLeftY;
                    pathsArray[2] = borderEdge.UpperRightX;
                    pathsArray[3] = pathsArray[1];
                    pathsArray[4] = pathsArray[2];
                    pathsArray[5] = borderEdge.UpperRightY;
                    pathsArray[6] = pathsArray[0];
                    pathsArray[7] = pathsArray[5];
                }
                bool underlined = false;
                if (pathsArray.Length >= 8) {
                    var borderStyleDic = annotation.BorderStyle;
                    if (borderStyleDic != null) {
                        underlined = PDBorderStyleDictionary.StyleUnderline == borderStyleDic.Style;
                    }
                }
                int of = 0;
                while (of + 7 < pathsArray.Length) {
                    contentStream.MoveTo(pathsArray[of], pathsArray[of + 1]);
                    contentStream.LineTo(pathsArray[of + 2], pathsArray[of + 3]);
                    if (!underlined) {
                        contentStream.LineTo(pathsArray[of + 4], pathsArray[of + 5]);
                        contentStream.LineTo(pathsArray[of + 6], pathsArray[of + 7]);
                        contentStream.ClosePath();
                    }
                    of += 8;
                }
                contentStream.DrawShape(lineWidth, hasStroke, false);
            }
        } catch (IOException e) when (ExceptionFilters.CanHandle(e)) {
            LOG.LogError("{E}", e);
        }
    }

    public override void GenerateRolloverAppearance() { }

    public override void GenerateDownAppearance() { }

    internal virtual float LineWidth {
        get {
            var annotation = (PDAnnotationLink)Annotation;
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
