// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/annotation/handlers/PDPolylineAppearanceHandler.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.IO;
using DripSharp.PdfCarton.Util;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.PdModel.Interactive.Annotations.Handlers;

public class PDPolylineAppearanceHandler : PDAbstractAppearanceHandler {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(PDPolylineAppearanceHandler));

    public PDPolylineAppearanceHandler(PDAnnotation annotation) : base(annotation) { }

    public PDPolylineAppearanceHandler(PDAnnotation annotation, PDDocument document)
        : base(annotation, document) { }

    public override void GenerateNormalAppearance() {
        var annotation = (PDAnnotationPolyline)Annotation;
        var rect = annotation.Rectangle;
        if (rect == null) {
            return;
        }
        var pathsArray = annotation.Vertices;
        if (pathsArray == null || pathsArray.Length < 4) {
            return;
        }
        var ab = AnnotationBorder.GetAnnotationBorder(annotation, annotation.BorderStyle);
        var color = annotation.Color;
        if (color == null || color.Components.Length == 0 || JavaCompat.CompareFloat(ab.width, 0) == 0) {
            return;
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
        rect.LowerLeftX = Math.Min(minX - ab.width * 10, rect.LowerLeftX);
        rect.LowerLeftY = Math.Min(minY - ab.width * 10, rect.LowerLeftY);
        rect.UpperRightX = Math.Max(maxX + ab.width * 10, rect.UpperRightX);
        rect.UpperRightY = Math.Max(maxY + ab.width * 10, rect.UpperRightY);
        annotation.Rectangle = rect;
        try {
            using (var cs = GetNormalAppearanceAsContentStream()) {
                var hasBackground = cs.SetNonStrokingColorOnDemand(annotation.InteriorColor);
                SetOpacity(cs, annotation.ConstantOpacity);
                var hasStroke = cs.SetStrokingColorOnDemand(color);
                if (ab.dashArray != null) {
                    cs.SetLineDashPattern(ab.dashArray, 0);
                }
                cs.SetLineWidth(ab.width);
                var startPointEndingStyle = annotation.StartPointEndingStyle;
                var endPointEndingStyle = annotation.EndPointEndingStyle;
                for (int i = 0; i < pathsArray.Length / 2; ++i) {
                    var x = pathsArray[i * 2];
                    var y = pathsArray[i * 2 + 1];
                    if (i == 0) {
                        if (PDAbstractAppearanceHandler.ShortStyles.Contains(startPointEndingStyle)) {
                            var x1 = pathsArray[2];
                            var y1 = pathsArray[3];
                            var len = (float)Math.Sqrt(Math.Pow(x - x1, 2) + Math.Pow(y - y1, 2));
                            if (JavaCompat.CompareFloat(len, 0) != 0) {
                                x += (x1 - x) / len * ab.width;
                                y += (y1 - y) / len * ab.width;
                            }
                        }
                        cs.MoveTo(x, y);
                    } else {
                        if (i == pathsArray.Length / 2 - 1
                            && PDAbstractAppearanceHandler.ShortStyles.Contains(endPointEndingStyle)
                        ) {
                            var x0 = pathsArray[pathsArray.Length - 4];
                            var y0 = pathsArray[pathsArray.Length - 3];
                            var len = (float)Math.Sqrt(Math.Pow(x0 - x, 2) + Math.Pow(y0 - y, 2));
                            if (JavaCompat.CompareFloat(len, 0) != 0) {
                                x -= (x - x0) / len * ab.width;
                                y -= (y - y0) / len * ab.width;
                            }
                        }
                        cs.LineTo(x, y);
                    }
                }
                cs.Stroke();
                if (PDAnnotationLine.LeNone != startPointEndingStyle) {
                    var x2 = pathsArray[2];
                    var y2 = pathsArray[3];
                    var x1 = pathsArray[0];
                    var y1 = pathsArray[1];
                    cs.SaveGraphicsState();
                    if (PDAbstractAppearanceHandler.AngledStyles.Contains(startPointEndingStyle)) {
                        var angle = Math.Atan2(y2 - y1, x2 - x1);
                        cs.Transform(Matrix.GetRotateInstance(angle, x1, y1));
                    } else {
                        cs.Transform(Matrix.GetTranslateInstance(x1, y1));
                    }
                    DrawStyle(
                        startPointEndingStyle,
                        cs,
                        0,
                        0,
                        ab.width,
                        hasStroke,
                        hasBackground,
                        false
                    );
                    cs.RestoreGraphicsState();
                }
                if (PDAnnotationLine.LeNone != endPointEndingStyle) {
                    var x1 = pathsArray[pathsArray.Length - 4];
                    var y1 = pathsArray[pathsArray.Length - 3];
                    var x2 = pathsArray[pathsArray.Length - 2];
                    var y2 = pathsArray[pathsArray.Length - 1];
                    if (PDAbstractAppearanceHandler.AngledStyles.Contains(endPointEndingStyle)) {
                        var angle = Math.Atan2(y2 - y1, x2 - x1);
                        cs.Transform(Matrix.GetRotateInstance(angle, x2, y2));
                    } else {
                        cs.Transform(Matrix.GetTranslateInstance(x2, y2));
                    }
                    DrawStyle(
                        endPointEndingStyle,
                        cs,
                        0,
                        0,
                        ab.width,
                        hasStroke,
                        hasBackground,
                        true
                    );
                }
            }
        } catch (IOException ex) when (ExceptionFilters.CanHandle(ex)) {
            LOG.LogError("{Ex}", ex);
        }
    }

    public override void GenerateRolloverAppearance() { }

    public override void GenerateDownAppearance() { }
}
