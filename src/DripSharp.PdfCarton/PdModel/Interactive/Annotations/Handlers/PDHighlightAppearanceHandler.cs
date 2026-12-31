// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/annotation/handlers/PDHighlightAppearanceHandler.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.IO;
using DripSharp.PdfCarton.PdModel.Graphics.Blend;
using DripSharp.PdfCarton.PdModel.Graphics.Form;
using DripSharp.PdfCarton.PdModel.Graphics.State;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.PdModel.Interactive.Annotations.Handlers;

public class PDHighlightAppearanceHandler : PDAbstractAppearanceHandler {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(PDHighlightAppearanceHandler));

    public PDHighlightAppearanceHandler(PDAnnotation annotation) : base(annotation) { }

    public PDHighlightAppearanceHandler(PDAnnotation annotation, PDDocument document)
        : base(annotation, document) { }

    public override void GenerateNormalAppearance() {
        var annotation = (PDAnnotationHighlight)Annotation;
        var pathsArray = annotation.QuadPoints;
        if (pathsArray == null) {
            return;
        }
        var color = annotation.Color;
        if (color == null || color.Components.Length == 0) {
            return;
        }
        var rect = annotation.Rectangle;
        if (rect == null) {
            return;
        }
        var ab = AnnotationBorder.GetAnnotationBorder(annotation, annotation.BorderStyle);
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
        float maxDelta = 0;
        for (int i = 0; i < pathsArray.Length / 8; ++i) {
            var delta = Math.Max(
                (pathsArray[i + 0] - pathsArray[i + 4]) / 4,
                (pathsArray[i + 1] - pathsArray[i + 5]) / 4
            );
            maxDelta = Math.Max(delta, maxDelta);
        }
        rect.LowerLeftX = Math.Min(minX - ab.width / 2 - maxDelta, rect.LowerLeftX);
        rect.LowerLeftY = Math.Min(minY - ab.width / 2 - maxDelta, rect.LowerLeftY);
        rect.UpperRightX = Math.Max(maxX + ab.width + maxDelta, rect.UpperRightX);
        rect.UpperRightY = Math.Max(maxY + ab.width + maxDelta, rect.UpperRightY);
        annotation.Rectangle = rect;
        try {
            using (var cs = GetNormalAppearanceAsContentStream()) {
                var r0 = new PDExtendedGraphicsState();
                var r1 = new PDExtendedGraphicsState();
                r0.AlphaSourceFlag = false;
                r0.StrokingAlphaConstant = (float?)annotation.ConstantOpacity;
                r0.NonStrokingAlphaConstant = (float?)annotation.ConstantOpacity;
                r1.AlphaSourceFlag = false;
                r1.BlendMode = BlendMode.Multiply;
                cs.SetGraphicsStateParameters(r0);
                cs.SetGraphicsStateParameters(r1);
                var frm1 = new PDFormXObject(CreateCOSStream());
                var frm2 = new PDFormXObject(CreateCOSStream());
                frm1.Resources = new PDResources();
                using (var mwfofrmCS = new PDFormContentStream(frm1)) {
                    mwfofrmCS.DrawForm(frm2);
                }
                frm1.BBox = annotation.Rectangle;
                frm1.Group = new PDTransparencyGroupAttributes();
                cs.DrawForm(frm1);
                frm2.BBox = annotation.Rectangle;
                using (var frm2CS = new PDFormContentStream(frm2)) {
                    frm2CS.SetNonStrokingColor(color);
                    int of = 0;
                    while (of + 7 < pathsArray.Length) {
                        float delta = 0;
                        if (JavaCompat.CompareFloat(pathsArray[of + 0], pathsArray[of + 4]) == 0
                            && JavaCompat.CompareFloat(pathsArray[of + 1], pathsArray[of + 3]) == 0
                            && JavaCompat.CompareFloat(pathsArray[of + 2], pathsArray[of + 6]) == 0
                            && JavaCompat.CompareFloat(pathsArray[of + 5], pathsArray[of + 7]) == 0
                        ) {
                            delta = (pathsArray[of + 1] - pathsArray[of + 5]) / 4;
                        } else {
                            if (JavaCompat.CompareFloat(pathsArray[of + 1], pathsArray[of + 5]) == 0
                                && JavaCompat.CompareFloat(pathsArray[of + 0], pathsArray[of + 2])
                                    == 0
                                && JavaCompat.CompareFloat(pathsArray[of + 3], pathsArray[of + 7])
                                    == 0
                                && JavaCompat.CompareFloat(pathsArray[of + 4], pathsArray[of + 6])
                                    == 0
                            ) {
                                delta = (pathsArray[of + 0] - pathsArray[of + 4]) / 4;
                            }
                        }
                        frm2CS.MoveTo(pathsArray[of + 4], pathsArray[of + 5]);
                        if (JavaCompat.CompareFloat(pathsArray[of + 0], pathsArray[of + 4]) == 0) {
                            frm2CS.CurveTo(
                                pathsArray[of + 4] - delta,
                                pathsArray[of + 5] + delta,
                                pathsArray[of + 0] - delta,
                                pathsArray[of + 1] - delta,
                                pathsArray[of + 0],
                                pathsArray[of + 1]
                            );
                        } else {
                            if (JavaCompat.CompareFloat(pathsArray[of + 5], pathsArray[of + 1]) == 0) {
                                frm2CS.CurveTo(
                                    pathsArray[of + 4] + delta,
                                    pathsArray[of + 5] + delta,
                                    pathsArray[of + 0] - delta,
                                    pathsArray[of + 1] + delta,
                                    pathsArray[of + 0],
                                    pathsArray[of + 1]
                                );
                            } else {
                                frm2CS.LineTo(pathsArray[of + 0], pathsArray[of + 1]);
                            }
                        }
                        frm2CS.LineTo(pathsArray[of + 2], pathsArray[of + 3]);
                        if (JavaCompat.CompareFloat(pathsArray[of + 2], pathsArray[of + 6]) == 0) {
                            frm2CS.CurveTo(
                                pathsArray[of + 2] + delta,
                                pathsArray[of + 3] - delta,
                                pathsArray[of + 6] + delta,
                                pathsArray[of + 7] + delta,
                                pathsArray[of + 6],
                                pathsArray[of + 7]
                            );
                        } else {
                            if (JavaCompat.CompareFloat(pathsArray[of + 3], pathsArray[of + 7]) == 0) {
                                frm2CS.CurveTo(
                                    pathsArray[of + 2] - delta,
                                    pathsArray[of + 3] - delta,
                                    pathsArray[of + 6] + delta,
                                    pathsArray[of + 7] - delta,
                                    pathsArray[of + 6],
                                    pathsArray[of + 7]
                                );
                            } else {
                                frm2CS.LineTo(pathsArray[of + 6], pathsArray[of + 7]);
                            }
                        }
                        frm2CS.Fill();
                        of += 8;
                    }
                }
            }
        } catch (IOException ex) when (ExceptionFilters.CanHandle(ex)) {
            LOG.LogError("{Ex}", ex);
        }
    }

    public override void GenerateRolloverAppearance() { }

    public override void GenerateDownAppearance() { }
}
