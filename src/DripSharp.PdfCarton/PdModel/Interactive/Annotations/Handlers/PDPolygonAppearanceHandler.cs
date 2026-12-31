// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/annotation/handlers/PDPolygonAppearanceHandler.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.IO;
using DripSharp.PdfCarton.Cos;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.PdModel.Interactive.Annotations.Handlers;

public class PDPolygonAppearanceHandler : PDAbstractAppearanceHandler {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(PDPolygonAppearanceHandler));

    public PDPolygonAppearanceHandler(PDAnnotation annotation) : base(annotation) { }

    public PDPolygonAppearanceHandler(PDAnnotation annotation, PDDocument document)
        : base(annotation, document) { }

    public override void GenerateNormalAppearance() {
        var annotation = (PDAnnotationPolygon)Annotation;
        var lineWidth = LineWidth;
        var rect = annotation.Rectangle;
        if (rect == null) {
            return;
        }
        float minX = float.MaxValue;
        float minY = float.MaxValue;
        float maxX = float.Epsilon;
        float maxY = float.Epsilon;
        var pathArray = GetPathArray(annotation);
        if (pathArray == null) {
            return;
        }
        for (int i = 0; i < pathArray.Length; ++i) {
            for (int j = 0; j < pathArray[i].Length / 2; ++j) {
                var x = pathArray[i][j * 2];
                var y = pathArray[i][j * 2 + 1];
                minX = Math.Min(minX, x);
                minY = Math.Min(minY, y);
                maxX = Math.Max(maxX, x);
                maxY = Math.Max(maxY, y);
            }
        }
        rect.LowerLeftX = Math.Min(minX - lineWidth, rect.LowerLeftX);
        rect.LowerLeftY = Math.Min(minY - lineWidth, rect.LowerLeftY);
        rect.UpperRightX = Math.Max(maxX + lineWidth, rect.UpperRightX);
        rect.UpperRightY = Math.Max(maxY + lineWidth, rect.UpperRightY);
        annotation.Rectangle = rect;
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
                    cloudyBorder.CreateCloudyPolygon(pathArray);
                    annotation.Rectangle = cloudyBorder.Rectangle;
                    var appearanceStream = annotation.GetNormalAppearanceStream();
                    appearanceStream.BBox = cloudyBorder.BBox;
                    appearanceStream.SetMatrix(cloudyBorder.Matrix);
                } else {
                    for (int i = 0; i < pathArray.Length; i++) {
                        var pointsArray = pathArray[i];
                        if (i == 0 && pointsArray.Length == 2) {
                            contentStream.MoveTo(pointsArray[0], pointsArray[1]);
                        } else {
                            if (pointsArray.Length == 2) {
                                contentStream.LineTo(pointsArray[0], pointsArray[1]);
                            } else {
                                if (pointsArray.Length == 6) {
                                    contentStream.CurveTo(
                                        pointsArray[0],
                                        pointsArray[1],
                                        pointsArray[2],
                                        pointsArray[3],
                                        pointsArray[4],
                                        pointsArray[5]
                                    );
                                }
                            }
                        }
                    }
                    contentStream.ClosePath();
                }
                contentStream.DrawShape(lineWidth, hasStroke, hasBackground);
            }
        } catch (IOException e) when (ExceptionFilters.CanHandle(e)) {
            LOG.LogError("{E}", e);
        }
    }

    float[][] GetPathArray(PDAnnotationPolygon annotation) {
        var pathArray = annotation.GetPath();
        if (pathArray == null) {
            var verticesArray = annotation.Vertices;
            if (verticesArray == null) {
                return null;
            }
            var points = verticesArray.Length / 2;
            pathArray = JavaCompat.NewJaggedArray<float>(points, 2);
            for (int i = 0; i < points; ++i) {
                pathArray[i][0] = verticesArray[i * 2];
                pathArray[i][1] = verticesArray[i * 2 + 1];
            }
        }
        return pathArray;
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
