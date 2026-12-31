// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/annotation/handlers/PDLineAppearanceHandler.java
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

public class PDLineAppearanceHandler : PDAbstractAppearanceHandler {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(PDLineAppearanceHandler));

    internal const int FONT_SIZE = 9;

    public PDLineAppearanceHandler(PDAnnotation annotation) : base(annotation) { }

    public PDLineAppearanceHandler(PDAnnotation annotation, PDDocument document)
        : base(annotation, document) { }

    public override void GenerateNormalAppearance() {
        var annotation = (PDAnnotationLine)Annotation;
        var rect = annotation.Rectangle;
        if (rect == null) {
            return;
        }
        var pathsArray = annotation.Line;
        if (pathsArray == null) {
            return;
        }
        var ab = AnnotationBorder.GetAnnotationBorder(annotation, annotation.BorderStyle);
        var color = annotation.Color;
        if (color == null || color.Components.Length == 0) {
            return;
        }
        var ll = annotation.LeaderLineLength;
        var lle = annotation.LeaderLineExtensionLength;
        var llo = annotation.LeaderLineOffsetLength;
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
        if (ll < 0) {
            llo = -llo;
            lle = -lle;
        }
        float lineEndingSize = ab.width < 1.0E-5D ? 1 : ab.width;
        var max = Math.Max(lineEndingSize * 10, Math.Abs(llo + ll + lle));
        rect.LowerLeftX = Math.Min(minX - max, rect.LowerLeftX);
        rect.LowerLeftY = Math.Min(minY - max, rect.LowerLeftY);
        rect.UpperRightX = Math.Max(maxX + max, rect.UpperRightX);
        rect.UpperRightY = Math.Max(maxY + max, rect.UpperRightY);
        annotation.Rectangle = rect;
        try {
            using (var cs = GetNormalAppearanceAsContentStream()) {
                SetOpacity(cs, annotation.ConstantOpacity);
                var hasStroke = cs.SetStrokingColorOnDemand(color);
                if (ab.dashArray != null) {
                    cs.SetLineDashPattern(ab.dashArray, 0);
                }
                cs.SetLineWidth(ab.width);
                var x1 = pathsArray[0];
                var y1 = pathsArray[1];
                var x2 = pathsArray[2];
                var y2 = pathsArray[3];
                var y = llo + ll;
                var contents = annotation.Contents;
                if (contents == null) {
                    contents = "";
                }
                cs.SaveGraphicsState();
                var angle = Math.Atan2(y2 - y1, x2 - x1);
                cs.Transform(Matrix.GetRotateInstance(angle, x1, y1));
                var lineLength = (float)Math.Sqrt((x2 - x1) * (x2 - x1) + (y2 - y1) * (y2 - y1));
                cs.MoveTo(0, llo);
                cs.LineTo(0, llo + ll + lle);
                cs.MoveTo(lineLength, llo);
                cs.LineTo(lineLength, llo + ll + lle);
                var startPointEndingStyle = annotation.StartPointEndingStyle;
                var endPointEndingStyle = annotation.EndPointEndingStyle;
                if (annotation.HasCaption && contents.Length != 0) {
                    var font = DefaultFont;
                    float contentLength = 0;
                    try {
                        contentLength = font.GetStringWidth(contents) / 1000 * FONT_SIZE;
                    } catch (ArgumentException ex) {
                        LOG.LogError(ex, "line text '{Contents}' can't be shown", contents);
                    }
                    var xOffset = (lineLength - contentLength) / 2;
                    float yOffset;
                    var captionPositioning = annotation.CaptionPositioning;
                    if (PDAbstractAppearanceHandler.ShortStyles.Contains(startPointEndingStyle)) {
                        cs.MoveTo(lineEndingSize, y);
                    } else {
                        cs.MoveTo(0, y);
                    }
                    if ("Top" == captionPositioning) {
                        yOffset = 1.908F;
                    } else {
                        yOffset = -2.6F;
                        cs.LineTo(xOffset - lineEndingSize, y);
                        cs.MoveTo(lineLength - xOffset + lineEndingSize, y);
                    }
                    if (PDAbstractAppearanceHandler.ShortStyles.Contains(endPointEndingStyle)) {
                        cs.LineTo(lineLength - lineEndingSize, y);
                    } else {
                        cs.LineTo(lineLength, y);
                    }
                    cs.DrawShape(lineEndingSize, hasStroke, false);
                    var captionHorizontalOffset = annotation.CaptionHorizontalOffset;
                    var captionVerticalOffset = annotation.CaptionVerticalOffset;
                    if (contentLength > 0) {
                        cs.BeginText();
                        cs.SetFont(font, FONT_SIZE);
                        cs.NewLineAtOffset(
                            xOffset + captionHorizontalOffset,
                            y + yOffset + captionVerticalOffset
                        );
                        cs.ShowText(contents);
                        cs.EndText();
                    }
                    if (JavaCompat.CompareFloat(captionVerticalOffset, 0) != 0) {
                        cs.MoveTo(0 + lineLength / 2, y);
                        cs.LineTo(0 + lineLength / 2, y + captionVerticalOffset);
                        cs.DrawShape(lineEndingSize, hasStroke, false);
                    }
                } else {
                    if (PDAbstractAppearanceHandler.ShortStyles.Contains(startPointEndingStyle)) {
                        cs.MoveTo(lineEndingSize, y);
                    } else {
                        cs.MoveTo(0, y);
                    }
                    if (PDAbstractAppearanceHandler.ShortStyles.Contains(endPointEndingStyle)) {
                        cs.LineTo(lineLength - lineEndingSize, y);
                    } else {
                        cs.LineTo(lineLength, y);
                    }
                    cs.DrawShape(lineEndingSize, hasStroke, false);
                }
                cs.RestoreGraphicsState();
                var hasBackground = cs.SetNonStrokingColorOnDemand(annotation.InteriorColor);
                if (ab.width < 1.0E-5D) {
                    hasStroke = false;
                }
                if (PDAnnotationLine.LeNone != startPointEndingStyle) {
                    cs.SaveGraphicsState();
                    if (PDAbstractAppearanceHandler.AngledStyles.Contains(startPointEndingStyle)) {
                        cs.Transform(Matrix.GetRotateInstance(angle, x1, y1));
                        DrawStyle(
                            startPointEndingStyle,
                            cs,
                            0,
                            y,
                            lineEndingSize,
                            hasStroke,
                            hasBackground,
                            false
                        );
                    } else {
                        var xx1 = x1 - (float)(y * Math.Sin(angle));
                        var yy1 = y1 + (float)(y * Math.Cos(angle));
                        DrawStyle(
                            startPointEndingStyle,
                            cs,
                            xx1,
                            yy1,
                            lineEndingSize,
                            hasStroke,
                            hasBackground,
                            false
                        );
                    }
                    cs.RestoreGraphicsState();
                }
                if (PDAnnotationLine.LeNone != endPointEndingStyle) {
                    if (PDAbstractAppearanceHandler.AngledStyles.Contains(endPointEndingStyle)) {
                        cs.Transform(Matrix.GetRotateInstance(angle, x2, y2));
                        DrawStyle(
                            endPointEndingStyle,
                            cs,
                            0,
                            y,
                            lineEndingSize,
                            hasStroke,
                            hasBackground,
                            true
                        );
                    } else {
                        var xx2 = x2 - (float)(y * Math.Sin(angle));
                        var yy2 = y2 + (float)(y * Math.Cos(angle));
                        DrawStyle(
                            endPointEndingStyle,
                            cs,
                            xx2,
                            yy2,
                            lineEndingSize,
                            hasStroke,
                            hasBackground,
                            true
                        );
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
