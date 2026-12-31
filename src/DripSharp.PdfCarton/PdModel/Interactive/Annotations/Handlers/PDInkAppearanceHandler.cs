// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/annotation/handlers/PDInkAppearanceHandler.java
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

public class PDInkAppearanceHandler : PDAbstractAppearanceHandler {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(PDInkAppearanceHandler));

    public PDInkAppearanceHandler(PDAnnotation annotation) : base(annotation) { }

    public PDInkAppearanceHandler(PDAnnotation annotation, PDDocument document)
        : base(annotation, document) { }

    public override void GenerateNormalAppearance() {
        var ink = (PDAnnotationInk)Annotation;
        var color = ink.Color;
        if (color == null || color.Components.Length == 0) {
            return;
        }
        var ab = AnnotationBorder.GetAnnotationBorder(ink, ink.BorderStyle);
        if (JavaCompat.CompareFloat(ab.width, 0) == 0) {
            return;
        }
        float minX = float.MaxValue;
        float minY = float.MaxValue;
        float maxX = float.Epsilon;
        float maxY = float.Epsilon;
        foreach (var pathArray in ink.InkList) {
            var nPoints = pathArray.Length / 2;
            for (int i = 0; i < nPoints; ++i) {
                var x = pathArray[i * 2];
                var y = pathArray[i * 2 + 1];
                minX = Math.Min(minX, x);
                minY = Math.Min(minY, y);
                maxX = Math.Max(maxX, x);
                maxY = Math.Max(maxY, y);
            }
        }
        var rect = ink.Rectangle;
        if (rect == null) {
            return;
        }
        rect.LowerLeftX = Math.Min(minX - ab.width * 2, rect.LowerLeftX);
        rect.LowerLeftY = Math.Min(minY - ab.width * 2, rect.LowerLeftY);
        rect.UpperRightX = Math.Max(maxX + ab.width * 2, rect.UpperRightX);
        rect.UpperRightY = Math.Max(maxY + ab.width * 2, rect.UpperRightY);
        ink.Rectangle = rect;
        try {
            using (var cs = GetNormalAppearanceAsContentStream()) {
                SetOpacity(cs, ink.ConstantOpacity);
                cs.SetStrokingColor(color);
                if (ab.dashArray != null) {
                    cs.SetLineDashPattern(ab.dashArray, 0);
                }
                cs.SetLineWidth(ab.width);
                foreach (var pathArray in ink.InkList) {
                    var nPoints = pathArray.Length / 2;
                    for (int i = 0; i < nPoints; ++i) {
                        var x = pathArray[i * 2];
                        var y = pathArray[i * 2 + 1];
                        if (i == 0) {
                            cs.MoveTo(x, y);
                        } else {
                            cs.LineTo(x, y);
                        }
                    }
                    cs.Stroke();
                }
            }
        } catch (IOException ex) when (ExceptionFilters.CanHandle(ex)) {
            LOG.LogError("{Ex}", ex);
        }
    }

    public override void GenerateRolloverAppearance() { }

    public override void GenerateDownAppearance() { }
}
