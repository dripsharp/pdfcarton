// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/annotation/handlers/PDSquigglyAppearanceHandler.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.IO;
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.PdfCarton.PdModel.Graphics.Color;
using DripSharp.PdfCarton.PdModel.Graphics.Form;
using DripSharp.PdfCarton.PdModel.Graphics.Pattern;
using DripSharp.PdfCarton.Util;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.PdModel.Interactive.Annotations.Handlers;

public class PDSquigglyAppearanceHandler : PDAbstractAppearanceHandler {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(PDSquigglyAppearanceHandler));

    public PDSquigglyAppearanceHandler(PDAnnotation annotation) : base(annotation) { }

    public PDSquigglyAppearanceHandler(PDAnnotation annotation, PDDocument document)
        : base(annotation, document) { }

    public override void GenerateNormalAppearance() {
        var annotation = (PDAnnotationSquiggly)Annotation;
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
                for (int i = 0; i < pathsArray.Length / 8; ++i) {
                    var height = pathsArray[i * 8 + 1] - pathsArray[i * 8 + 5];
                    cs.Transform(
                        new Matrix(
                            height / 40.0F,
                            0,
                            0,
                            height / 40.0F / 1.8F,
                            pathsArray[i * 8 + 4],
                            pathsArray[i * 8 + 5]
                        )
                    );
                    var form = new PDFormXObject(CreateCOSStream());
                    form.BBox = new PDRectangle(
                        -0.5F,
                        -0.5F,
                        (pathsArray[i * 8 + 2] - pathsArray[i * 8]) / height * 40.0F + 0.5F,
                        13
                    );
                    form.Resources = new PDResources();
                    form.SetMatrix(PathHelpers.Translation(0.5F, 0.5F));
                    cs.DrawForm(form);
                    using (var formCS = new PDFormContentStream(form)) {
                        var pattern = new PDTilingPattern();
                        pattern.BBox = new PDRectangle(0, 0, 10, 12);
                        pattern.XStep = 10;
                        pattern.YStep = 13;
                        pattern.TilingType = PDTilingPattern.TilingConstantSpacingFasterTiling;
                        pattern.SetPaintType(PDTilingPattern.PaintUncolored);

                        using (var patternCS = new PDPatternContentStream(pattern)) {
                            patternCS.SetLineCapStyle(1);
                            patternCS.SetLineJoinStyle(1);
                            patternCS.SetLineWidth(1);
                            patternCS.SetMiterLimit(10);
                            patternCS.MoveTo(0, 1);
                            patternCS.LineTo(5, 11);
                            patternCS.LineTo(10, 1);
                            patternCS.Stroke();
                        }
                        var patternName = form.Resources.Add(pattern);
                        PDColorSpace patternColorSpace =
                            new PDPattern((PDResources)null, PDDeviceRGB.Instance);
                        var patternColor =
                            new PDColor(color.Components, patternName, patternColorSpace);
                        formCS.SetNonStrokingColor(patternColor);
                        formCS.AddRect(
                            0,
                            0,
                            (pathsArray[i * 8 + 2] - pathsArray[i * 8]) / height * 40.0F,
                            12
                        );
                        formCS.Fill();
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
