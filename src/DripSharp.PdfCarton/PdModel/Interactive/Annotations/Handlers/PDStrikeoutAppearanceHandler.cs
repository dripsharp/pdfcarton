// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/annotation/handlers/PDStrikeoutAppearanceHandler.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.IO;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.PdModel.Interactive.Annotations.Handlers;

public class PDStrikeoutAppearanceHandler : PDAbstractAppearanceHandler {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(PDStrikeoutAppearanceHandler));

    public PDStrikeoutAppearanceHandler(PDAnnotation annotation) : base(annotation) { }

    public PDStrikeoutAppearanceHandler(PDAnnotation annotation, PDDocument document)
        : base(annotation, document) { }

    public override void GenerateNormalAppearance() {
        var annotation = (PDAnnotationStrikeout)Annotation;
        var rect = annotation.Rectangle;
        if (rect == null) {
            return;
        }
        var pathsArray = annotation.QuadPoints;
        if (pathsArray == null) {
            return;
        }
        var ab = AnnotationBorder.GetAnnotationBorder(annotation, annotation.BorderStyle);
        var color = annotation.Color;
        if (color == null || color.Components.Length == 0) {
            return;
        }
        if (JavaCompat.CompareFloat(ab.width, 0) == 0) {
            ab.width = 1.5F;
        }
        float minX = float.MaxValue;
        float minY = float.MaxValue;
        float maxX = float.Epsilon;
        float maxY = float.Epsilon;
        for (int i = 0; i < pathsArray.Length / 2; ++i) {
            var x = pathsArray[i * 2];
            var y = pathsArray[i * 2 + 1];
            minX = Math.Min(minX, x);
            minY = Math.Min(minY, y);
            maxX = Math.Max(maxX, x);
            maxY = Math.Max(maxY, y);
        }
        rect.LowerLeftX = Math.Min(minX - ab.width / 2, rect.LowerLeftX);
        rect.LowerLeftY = Math.Min(minY - ab.width / 2, rect.LowerLeftY);
        rect.UpperRightX = Math.Max(maxX + ab.width / 2, rect.UpperRightX);
        rect.UpperRightY = Math.Max(maxY + ab.width / 2, rect.UpperRightY);
        annotation.Rectangle = rect;
        try {
            using (var cs = GetNormalAppearanceAsContentStream()) {
                SetOpacity(cs, annotation.ConstantOpacity);
                cs.SetStrokingColor(color);
                if (ab.dashArray != null) {
                    cs.SetLineDashPattern(ab.dashArray, 0);
                }
                cs.SetLineWidth(ab.width);
                for (int i = 0; i < pathsArray.Length / 8; ++i) {
                    var len0 = (float)
                        Math.Sqrt(
                            Math.Pow(pathsArray[i * 8] - pathsArray[i * 8 + 4], 2)
                                + Math.Pow(pathsArray[i * 8 + 1] - pathsArray[i * 8 + 5], 2)
                        );
                    var x0 = pathsArray[i * 8 + 4];
                    var y0 = pathsArray[i * 8 + 5];
                    if (JavaCompat.CompareFloat(len0, 0) != 0) {
                        x0 += (pathsArray[i * 8] - pathsArray[i * 8 + 4]) / len0 * (len0 / 2 - ab.width);
                        y0 += (pathsArray[i * 8 + 1] - pathsArray[i * 8 + 5])
                            / len0
                            * (len0 / 2 - ab.width);
                    }
                    var len1 = (float)
                        Math.Sqrt(
                            Math.Pow(pathsArray[i * 8 + 2] - pathsArray[i * 8 + 6], 2)
                                + Math.Pow(pathsArray[i * 8 + 3] - pathsArray[i * 8 + 7], 2)
                        );
                    var x1 = pathsArray[i * 8 + 6];
                    var y1 = pathsArray[i * 8 + 7];
                    if (JavaCompat.CompareFloat(len1, 0) != 0) {
                        x1 += (pathsArray[i * 8 + 2] - pathsArray[i * 8 + 6])
                            / len1
                            * (len1 / 2 - ab.width);
                        y1 += (pathsArray[i * 8 + 3] - pathsArray[i * 8 + 7])
                            / len1
                            * (len1 / 2 - ab.width);
                    }
                    cs.MoveTo(x0, y0);
                    cs.LineTo(x1, y1);
                }
                cs.Stroke();
            }
        } catch (IOException ex) when (ExceptionFilters.CanHandle(ex)) {
            LOG.LogError("{Ex}", ex);
        }
    }

    public override void GenerateRolloverAppearance() { }

    public override void GenerateDownAppearance() { }
}
