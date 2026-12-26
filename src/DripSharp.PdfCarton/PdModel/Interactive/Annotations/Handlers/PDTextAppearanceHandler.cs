// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/annotation/handlers/PDTextAppearanceHandler.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using System.IO;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.PdfCarton.PdModel.Font;
using DripSharp.PdfCarton.PdModel.Graphics.Blend;
using DripSharp.PdfCarton.PdModel.Graphics.State;
using DripSharp.PdfCarton.Util;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.PdModel.Interactive.Annotations.Handlers;

public class PDTextAppearanceHandler : PDAbstractAppearanceHandler {
    static readonly ILogger LOG;

    static readonly ISet<string> SUPPORTED_NAMES;

    static PDTextAppearanceHandler() {
        LOG = PdfCartonLogger.For(typeof(PDTextAppearanceHandler));
        SUPPORTED_NAMES = new HashSet<string>();
        {
            SUPPORTED_NAMES.Add(PDAnnotationText.NameNote);
            SUPPORTED_NAMES.Add(PDAnnotationText.NameInsert);
            SUPPORTED_NAMES.Add(PDAnnotationText.NameCross);
            SUPPORTED_NAMES.Add(PDAnnotationText.NameHelp);
            SUPPORTED_NAMES.Add(PDAnnotationText.NameCircle);
            SUPPORTED_NAMES.Add(PDAnnotationText.NameParagraph);
            SUPPORTED_NAMES.Add(PDAnnotationText.NameNewParagraph);
            SUPPORTED_NAMES.Add(PDAnnotationText.NameCheck);
            SUPPORTED_NAMES.Add(PDAnnotationText.NameStar);
            SUPPORTED_NAMES.Add(PDAnnotationText.NameRightArrow);
            SUPPORTED_NAMES.Add(PDAnnotationText.NameRightPointer);
            SUPPORTED_NAMES.Add(PDAnnotationText.NameCrossHairs);
            SUPPORTED_NAMES.Add(PDAnnotationText.NameUpArrow);
            SUPPORTED_NAMES.Add(PDAnnotationText.NameUpLeftArrow);
            SUPPORTED_NAMES.Add(PDAnnotationText.NameComment);
            SUPPORTED_NAMES.Add(PDAnnotationText.NameKey);
        }
    }

    public PDTextAppearanceHandler(PDAnnotation annotation) : base(annotation) { }

    public PDTextAppearanceHandler(PDAnnotation annotation, PDDocument document)
        : base(annotation, document) { }

    public override void GenerateNormalAppearance() {
        var annotation = (PDAnnotationText)Annotation;
        if (!SUPPORTED_NAMES.Contains(annotation.Name)) {
            return;
        }
        try {
            using (var contentStream = GetNormalAppearanceAsContentStream()) {
                var bgColor = Color;
                if (bgColor == null) {
                    contentStream.SetNonStrokingColor(1.0F);
                } else {
                    contentStream.SetNonStrokingColor(bgColor);
                }
                SetOpacity(contentStream, annotation.ConstantOpacity);
                switch (annotation.Name) {
                    case var __case_108_22_0
                        when object.Equals(__case_108_22_0, PDAnnotationText.NameNote):
                        DrawNote(annotation, contentStream);
                        break;
                    case var __case_111_22_0
                        when object.Equals(__case_111_22_0, PDAnnotationText.NameCross):
                        DrawZapf(annotation, contentStream, 19, 0, "a22");
                        break;
                    case var __case_114_22_0
                        when object.Equals(__case_114_22_0, PDAnnotationText.NameCircle):
                        DrawCircles(annotation, contentStream);
                        break;
                    case var __case_117_22_0
                        when object.Equals(__case_117_22_0, PDAnnotationText.NameInsert):
                        DrawInsert(annotation, contentStream);
                        break;
                    case var __case_120_22_0
                        when object.Equals(__case_120_22_0, PDAnnotationText.NameHelp):
                        DrawHelp(annotation, contentStream);
                        break;
                    case var __case_123_22_0
                        when object.Equals(__case_123_22_0, PDAnnotationText.NameParagraph):
                        DrawParagraph(annotation, contentStream);
                        break;
                    case var __case_126_22_0
                        when object.Equals(__case_126_22_0, PDAnnotationText.NameNewParagraph):
                        DrawNewParagraph(annotation, contentStream);
                        break;
                    case var __case_129_22_0
                        when object.Equals(__case_129_22_0, PDAnnotationText.NameStar):
                        DrawZapf(annotation, contentStream, 19, 0, "a35");
                        break;
                    case var __case_132_22_0
                        when object.Equals(__case_132_22_0, PDAnnotationText.NameCheck):
                        DrawZapf(annotation, contentStream, 19, 50, "a20");
                        break;
                    case var __case_135_22_0
                        when object.Equals(__case_135_22_0, PDAnnotationText.NameRightArrow):
                        DrawRightArrow(annotation, contentStream);
                        break;
                    case var __case_138_22_0
                        when object.Equals(__case_138_22_0, PDAnnotationText.NameRightPointer):
                        DrawZapf(annotation, contentStream, 17, 50, "a174");
                        break;
                    case var __case_141_22_0
                        when object.Equals(__case_141_22_0, PDAnnotationText.NameCrossHairs):
                        DrawCrossHairs(annotation, contentStream);
                        break;
                    case var __case_144_22_0
                        when object.Equals(__case_144_22_0, PDAnnotationText.NameUpArrow):
                        DrawUpArrow(annotation, contentStream);
                        break;
                    case var __case_147_22_0
                        when object.Equals(__case_147_22_0, PDAnnotationText.NameUpLeftArrow):
                        DrawUpLeftArrow(annotation, contentStream);
                        break;
                    case var __case_150_22_0
                        when object.Equals(__case_150_22_0, PDAnnotationText.NameComment):
                        DrawComment(annotation, contentStream);
                        break;
                    case var __case_153_22_0
                        when object.Equals(__case_153_22_0, PDAnnotationText.NameKey):
                        DrawKey(annotation, contentStream);
                        break;
                    default:
                        break;
                }
            }
        } catch (IOException e) {
            LOG.LogError("{E}", e);
        }
    }

    PDRectangle AdjustRectAndBBox(PDAnnotationText annotation, float width, float height) {
        var rect = Rectangle;
        PDRectangle bbox;
        if (!annotation.IsNoZoom) {
            rect.UpperRightX = rect.LowerLeftX + width;
            rect.LowerLeftY = rect.UpperRightY - height;
            annotation.Rectangle = rect;
        }
        if (!annotation.COSObject.ContainsKey(COSName.F)) {
            annotation.IsNoRotate = true;
            annotation.IsNoZoom = true;
        }
        bbox = new PDRectangle(width, height);
        annotation.GetNormalAppearanceStream().BBox = bbox;
        return bbox;
    }

    void DrawNote(PDAnnotationText annotation, PDAppearanceContentStream contentStream) {
        var bbox = AdjustRectAndBBox(annotation, 18, 20);
        contentStream.SetMiterLimit(4);
        contentStream.SetLineJoinStyle(1);
        contentStream.SetLineCapStyle(0);
        contentStream.SetLineWidth(0.61F);
        var width = bbox.Width;
        var height = bbox.Height;
        contentStream.AddRect(1, 1, width - 2, height - 2);
        contentStream.MoveTo(width / 4, height / 7 * 2);
        contentStream.LineTo(width * 3 / 4 - 1, height / 7 * 2);
        contentStream.MoveTo(width / 4, height / 7 * 3);
        contentStream.LineTo(width * 3 / 4 - 1, height / 7 * 3);
        contentStream.MoveTo(width / 4, height / 7 * 4);
        contentStream.LineTo(width * 3 / 4 - 1, height / 7 * 4);
        contentStream.MoveTo(width / 4, height / 7 * 5);
        contentStream.LineTo(width * 3 / 4 - 1, height / 7 * 5);
        contentStream.FillAndStroke();
    }

    void DrawCircles(PDAnnotationText annotation, PDAppearanceContentStream contentStream) {
        var bbox = AdjustRectAndBBox(annotation, 20, 20);
        float smallR = 6.36F;
        float largeR = 9.756F;
        contentStream.Transform(Matrix.GetScaleInstance(0.95F, 0.95F));
        contentStream.Transform(Matrix.GetTranslateInstance(0, 0.5F));
        contentStream.SetMiterLimit(4);
        contentStream.SetLineJoinStyle(1);
        contentStream.SetLineCapStyle(0);
        contentStream.SaveGraphicsState();
        contentStream.SetLineWidth(1);
        var gs = new PDExtendedGraphicsState();
        gs.AlphaSourceFlag = false;
        gs.StrokingAlphaConstant = (float?)0.6F;
        gs.NonStrokingAlphaConstant = (float?)0.6F;
        gs.BlendMode = BlendMode.Normal;
        contentStream.SetGraphicsStateParameters(gs);
        contentStream.SetNonStrokingColor(1.0F);
        var width = bbox.Width / 2;
        var height = bbox.Height / 2;
        DrawCircle(contentStream, width, height, smallR);
        contentStream.Fill();
        contentStream.RestoreGraphicsState();
        contentStream.SetLineWidth(0.59F);
        DrawCircle(contentStream, width, height, smallR);
        DrawCircle2(contentStream, width, height, largeR);
        contentStream.FillAndStroke();
    }

    void DrawInsert(PDAnnotationText annotation, PDAppearanceContentStream contentStream) {
        var bbox = AdjustRectAndBBox(annotation, 17, 20);
        contentStream.SetMiterLimit(4);
        contentStream.SetLineJoinStyle(0);
        contentStream.SetLineCapStyle(0);
        contentStream.SetLineWidth(0.59F);
        contentStream.MoveTo(bbox.Width / 2 - 1, bbox.Height - 2);
        contentStream.LineTo(1, 1);
        contentStream.LineTo(bbox.Width - 2, 1);
        contentStream.CloseAndFillAndStroke();
    }

    void DrawHelp(PDAnnotationText annotation, PDAppearanceContentStream contentStream) {
        var bbox = AdjustRectAndBBox(annotation, 20, 20);
        var min = Math.Min(bbox.Width, bbox.Height);
        contentStream.SetMiterLimit(4);
        contentStream.SetLineJoinStyle(1);
        contentStream.SetLineCapStyle(0);
        contentStream.SetLineWidth(0.59F);
        contentStream.SaveGraphicsState();
        contentStream.SetLineWidth(1);
        var gs = new PDExtendedGraphicsState();
        gs.AlphaSourceFlag = false;
        gs.StrokingAlphaConstant = (float?)0.6F;
        gs.NonStrokingAlphaConstant = (float?)0.6F;
        gs.BlendMode = BlendMode.Normal;
        contentStream.SetGraphicsStateParameters(gs);
        contentStream.SetNonStrokingColor(1.0F);
        DrawCircle2(contentStream, min / 2, min / 2, min / 2 - 1);
        contentStream.Fill();
        contentStream.RestoreGraphicsState();
        contentStream.SaveGraphicsState();
        contentStream.Transform(
            Matrix.GetScaleInstance(0.001F * min / 2.25F, 0.001F * min / 2.25F)
        );
        contentStream.Transform(Matrix.GetTranslateInstance(500, 375));
        var path = Standard14Fonts.GetGlyphPath(Standard14Fonts.FontName.HelveticaBold, "question");
        AddPath(contentStream, path);
        contentStream.RestoreGraphicsState();
        DrawCircle2(contentStream, min / 2, min / 2, min / 2 - 1);
        contentStream.FillAndStroke();
    }

    void DrawParagraph(PDAnnotationText annotation, PDAppearanceContentStream contentStream) {
        var bbox = AdjustRectAndBBox(annotation, 20, 20);
        var min = Math.Min(bbox.Width, bbox.Height);
        contentStream.SetMiterLimit(4);
        contentStream.SetLineJoinStyle(1);
        contentStream.SetLineCapStyle(0);
        contentStream.SetLineWidth(0.59F);
        contentStream.SaveGraphicsState();
        contentStream.SetLineWidth(1);
        var gs = new PDExtendedGraphicsState();
        gs.AlphaSourceFlag = false;
        gs.StrokingAlphaConstant = (float?)0.6F;
        gs.NonStrokingAlphaConstant = (float?)0.6F;
        gs.BlendMode = BlendMode.Normal;
        contentStream.SetGraphicsStateParameters(gs);
        contentStream.SetNonStrokingColor(1.0F);
        DrawCircle2(contentStream, min / 2, min / 2, min / 2 - 1);
        contentStream.Fill();
        contentStream.RestoreGraphicsState();
        contentStream.SaveGraphicsState();
        contentStream.Transform(Matrix.GetScaleInstance(0.001F * min / 3, 0.001F * min / 3));
        contentStream.Transform(Matrix.GetTranslateInstance(850, 900));
        var path = Standard14Fonts.GetGlyphPath(Standard14Fonts.FontName.Helvetica, "paragraph");
        AddPath(contentStream, path);
        contentStream.RestoreGraphicsState();
        contentStream.FillAndStroke();
        DrawCircle(contentStream, min / 2, min / 2, min / 2 - 1);
        contentStream.Stroke();
    }

    void DrawNewParagraph(PDAnnotationText annotation, PDAppearanceContentStream contentStream) {
        AdjustRectAndBBox(annotation, 13, 20);
        contentStream.SetMiterLimit(4);
        contentStream.SetLineJoinStyle(0);
        contentStream.SetLineCapStyle(0);
        contentStream.SetLineWidth(0.59F);
        contentStream.MoveTo(6.4995F, 20);
        contentStream.LineTo(0.295F, 7.287F);
        contentStream.LineTo(12.705F, 7.287F);
        contentStream.CloseAndFillAndStroke();
        contentStream.Transform(Matrix.GetScaleInstance(0.001F * 4, 0.001F * 4));
        contentStream.Transform(Matrix.GetTranslateInstance(200, 0));
        AddPath(
            contentStream,
            Standard14Fonts.GetGlyphPath(Standard14Fonts.FontName.HelveticaBold, "N")
        );
        contentStream.Transform(Matrix.GetTranslateInstance(1300, 0));
        AddPath(
            contentStream,
            Standard14Fonts.GetGlyphPath(Standard14Fonts.FontName.HelveticaBold, "P")
        );
        contentStream.Fill();
    }

    void DrawCrossHairs(PDAnnotationText annotation, PDAppearanceContentStream contentStream) {
        var fontMatrix = new PDType1Font(Standard14Fonts.FontName.Symbol).FontBoxFont.FontMatrix;
        var xScale = (float)fontMatrix[0];
        var yScale = (float)fontMatrix[3];
        var bbox = AdjustRectAndBBox(annotation, 20, 20);
        var min = Math.Min(bbox.Width, bbox.Height);
        contentStream.SetMiterLimit(4);
        contentStream.SetLineJoinStyle(0);
        contentStream.SetLineCapStyle(0);
        contentStream.SetLineWidth(0.61F);
        contentStream.Transform(
            Matrix.GetScaleInstance(xScale * min * 1.3333F, yScale * min * 1.3333F)
        );
        contentStream.Transform(Matrix.GetTranslateInstance(0, 50));
        var path = Standard14Fonts.GetGlyphPath(Standard14Fonts.FontName.Symbol, "circleplus");
        AddPath(contentStream, path);
        contentStream.FillAndStroke();
    }

    void DrawUpArrow(PDAnnotationText annotation, PDAppearanceContentStream contentStream) {
        AdjustRectAndBBox(annotation, 17, 20);
        contentStream.SetMiterLimit(4);
        contentStream.SetLineJoinStyle(1);
        contentStream.SetLineCapStyle(0);
        contentStream.SetLineWidth(0.59F);
        contentStream.MoveTo(1, 7);
        contentStream.LineTo(5, 7);
        contentStream.LineTo(5, 1);
        contentStream.LineTo(12, 1);
        contentStream.LineTo(12, 7);
        contentStream.LineTo(16, 7);
        contentStream.LineTo(8.5F, 19);
        contentStream.CloseAndFillAndStroke();
    }

    void DrawUpLeftArrow(PDAnnotationText annotation, PDAppearanceContentStream contentStream) {
        AdjustRectAndBBox(annotation, 17, 17);
        contentStream.SetMiterLimit(4);
        contentStream.SetLineJoinStyle(1);
        contentStream.SetLineCapStyle(0);
        contentStream.SetLineWidth(0.59F);
        contentStream.Transform(Matrix.GetRotateInstance(JavaCompat.ToRadians(45), 8, -4));
        contentStream.MoveTo(1, 7);
        contentStream.LineTo(5, 7);
        contentStream.LineTo(5, 1);
        contentStream.LineTo(12, 1);
        contentStream.LineTo(12, 7);
        contentStream.LineTo(16, 7);
        contentStream.LineTo(8.5F, 19);
        contentStream.CloseAndFillAndStroke();
    }

    void DrawRightArrow(PDAnnotationText annotation, PDAppearanceContentStream contentStream) {
        var bbox = AdjustRectAndBBox(annotation, 20, 20);
        var min = Math.Min(bbox.Width, bbox.Height);
        contentStream.SetMiterLimit(4);
        contentStream.SetLineJoinStyle(1);
        contentStream.SetLineCapStyle(0);
        contentStream.SetLineWidth(0.59F);
        contentStream.SaveGraphicsState();
        contentStream.SetLineWidth(1);
        var gs = new PDExtendedGraphicsState();
        gs.AlphaSourceFlag = false;
        gs.StrokingAlphaConstant = (float?)0.6F;
        gs.NonStrokingAlphaConstant = (float?)0.6F;
        gs.BlendMode = BlendMode.Normal;
        contentStream.SetGraphicsStateParameters(gs);
        contentStream.SetNonStrokingColor(1.0F);
        DrawCircle2(contentStream, min / 2, min / 2, min / 2 - 1);
        contentStream.Fill();
        contentStream.RestoreGraphicsState();
        contentStream.SaveGraphicsState();
        contentStream.MoveTo(8, 17.5F);
        contentStream.LineTo(8, 13.5F);
        contentStream.LineTo(3, 13.5F);
        contentStream.LineTo(3, 6.5F);
        contentStream.LineTo(8, 6.5F);
        contentStream.LineTo(8, 2.5F);
        contentStream.LineTo(18, 10);
        contentStream.ClosePath();
        contentStream.RestoreGraphicsState();
        DrawCircle(contentStream, min / 2, min / 2, min / 2 - 1);
        contentStream.FillAndStroke();
    }

    void DrawComment(PDAnnotationText annotation, PDAppearanceContentStream contentStream) {
        AdjustRectAndBBox(annotation, 18, 18);
        contentStream.SetMiterLimit(4);
        contentStream.SetLineJoinStyle(1);
        contentStream.SetLineCapStyle(0);
        contentStream.SetLineWidth(200);
        contentStream.SaveGraphicsState();
        contentStream.SetLineWidth(1);
        var gs = new PDExtendedGraphicsState();
        gs.AlphaSourceFlag = false;
        gs.StrokingAlphaConstant = (float?)0.6F;
        gs.NonStrokingAlphaConstant = (float?)0.6F;
        gs.BlendMode = BlendMode.Normal;
        contentStream.SetGraphicsStateParameters(gs);
        contentStream.SetNonStrokingColor(1.0F);
        contentStream.AddRect(0.3F, 0.3F, 18 - 0.6F, 18 - 0.6F);
        contentStream.Fill();
        contentStream.RestoreGraphicsState();
        contentStream.Transform(Matrix.GetScaleInstance(0.003F, 0.003F));
        contentStream.Transform(Matrix.GetTranslateInstance(500, -300));
        contentStream.MoveTo(2549, 5269);
        contentStream.CurveTo(1307, 5269, 300, 4451, 300, 3441);
        contentStream.CurveTo(300, 3023, 474, 2640, 764, 2331);
        contentStream.CurveTo(633, 1985, 361, 1691, 357, 1688);
        contentStream.CurveTo(299, 1626, 283, 1537, 316, 1459);
        contentStream.CurveTo(350, 1382, 426, 1332, 510, 1332);
        contentStream.CurveTo(1051, 1332, 1477, 1558, 1733, 1739);
        contentStream.CurveTo(1987, 1659, 2261, 1613, 2549, 1613);
        contentStream.CurveTo(3792, 1613, 4799, 2431, 4799, 3441);
        contentStream.CurveTo(4799, 4451, 3792, 5269, 2549, 5269);
        contentStream.ClosePath();
        contentStream.MoveTo(0.3F / 0.003F - 500, 0.3F / 0.003F + 300);
        contentStream.LineTo(0.3F / 0.003F - 500, 0.3F / 0.003F + 300 + 17.4F / 0.003F);
        contentStream.LineTo(
            0.3F / 0.003F - 500 + 17.4F / 0.003F,
            0.3F / 0.003F + 300 + 17.4F / 0.003F
        );
        contentStream.LineTo(0.3F / 0.003F - 500 + 17.4F / 0.003F, 0.3F / 0.003F + 300);
        contentStream.CloseAndFillAndStroke();
    }

    void DrawKey(PDAnnotationText annotation, PDAppearanceContentStream contentStream) {
        AdjustRectAndBBox(annotation, 13, 18);
        contentStream.SetMiterLimit(4);
        contentStream.SetLineJoinStyle(1);
        contentStream.SetLineCapStyle(0);
        contentStream.SetLineWidth(200);
        contentStream.Transform(Matrix.GetScaleInstance(0.003F, 0.003F));
        contentStream.Transform(Matrix.GetRotateInstance(JavaCompat.ToRadians(45), 2500, -800));
        contentStream.MoveTo(4799, 4004);
        contentStream.CurveTo(4799, 3149, 4107, 2457, 3253, 2457);
        contentStream.CurveTo(3154, 2457, 3058, 2466, 2964, 2484);
        contentStream.LineTo(2753, 2246);
        contentStream.CurveTo(2713, 2201, 2656, 2175, 2595, 2175);
        contentStream.LineTo(2268, 2175);
        contentStream.LineTo(2268, 1824);
        contentStream.CurveTo(2268, 1707, 2174, 1613, 2057, 1613);
        contentStream.LineTo(1706, 1613);
        contentStream.LineTo(1706, 1261);
        contentStream.CurveTo(1706, 1145, 1611, 1050, 1495, 1050);
        contentStream.LineTo(510, 1050);
        contentStream.CurveTo(394, 1050, 300, 1145, 300, 1261);
        contentStream.LineTo(300, 1947);
        contentStream.CurveTo(300, 2003, 322, 2057, 361, 2097);
        contentStream.LineTo(1783, 3519);
        contentStream.CurveTo(1733, 3671, 1706, 3834, 1706, 4004);
        contentStream.CurveTo(1706, 4858, 2398, 5550, 3253, 5550);
        contentStream.CurveTo(4109, 5550, 4799, 4860, 4799, 4004);
        contentStream.ClosePath();
        contentStream.MoveTo(3253, 4425);
        contentStream.CurveTo(3253, 4192, 3441, 4004, 3674, 4004);
        contentStream.CurveTo(3907, 4004, 4096, 4192, 4096, 4425);
        contentStream.CurveTo(4096, 4658, 3907, 4847, 3674, 4847);
        contentStream.CurveTo(3441, 4847, 3253, 4658, 3253, 4425);
        contentStream.FillAndStroke();
    }

    void DrawZapf(
        PDAnnotationText annotation,
        PDAppearanceContentStream contentStream,
        int by,
        int ty,
        string glyphName
    ) {
        var bbox = AdjustRectAndBBox(annotation, 20, by);
        var min = Math.Min(bbox.Width, bbox.Height);
        contentStream.SetMiterLimit(4);
        contentStream.SetLineJoinStyle(1);
        contentStream.SetLineCapStyle(0);
        contentStream.SetLineWidth(0.59F);
        var fontMatrix = new PDType1Font(Standard14Fonts.FontName.ZapfDingbats).FontBoxFont.FontMatrix;
        var xScale = (float)fontMatrix[0];
        var yScale = (float)fontMatrix[3];
        contentStream.Transform(Matrix.GetScaleInstance(xScale * min / 0.8F, yScale * min / 0.8F));
        contentStream.Transform(Matrix.GetTranslateInstance(0, ty));
        var path = Standard14Fonts.GetGlyphPath(Standard14Fonts.FontName.ZapfDingbats, glyphName);
        AddPath(contentStream, path);
        contentStream.FillAndStroke();
    }

    void AddPath(PDAppearanceContentStream contentStream, Path2D path) {
        double curX = 0;
        double curY = 0;
        var it = PathHelpers.PathIterator(path, DrawingHelpers.Identity());
        var coords = new double[6];
        while (!it.IsDone) {
            var type = it.CurrentSegment(coords);
            switch (type) {
                case var __case_628_22_0 when __case_628_22_0 == PathIterator.SEG_CLOSE:
                    contentStream.ClosePath();
                    break;
                case var __case_631_22_0 when __case_631_22_0 == PathIterator.SEG_CUBICTO:
                    contentStream.CurveTo(
                        (float)coords[0],
                        (float)coords[1],
                        (float)coords[2],
                        (float)coords[3],
                        (float)coords[4],
                        (float)coords[5]
                    );
                    curX = coords[4];
                    curY = coords[5];
                    break;
                case var __case_637_22_0 when __case_637_22_0 == PathIterator.SEG_QUADTO:
                    var cp1x = curX + 2.0D / 3.0D * (coords[0] - curX);
                    var cp1y = curY + 2.0D / 3.0D * (coords[1] - curY);
                    var cp2x = coords[2] + 2.0D / 3.0D * (coords[0] - coords[2]);
                    var cp2y = coords[3] + 2.0D / 3.0D * (coords[1] - coords[3]);
                    contentStream.CurveTo(
                        (float)cp1x,
                        (float)cp1y,
                        (float)cp2x,
                        (float)cp2y,
                        (float)coords[2],
                        (float)coords[3]
                    );
                    curX = coords[2];
                    curY = coords[3];
                    break;
                case var __case_652_22_0 when __case_652_22_0 == PathIterator.SEG_LINETO:
                    contentStream.LineTo((float)coords[0], (float)coords[1]);
                    curX = coords[0];
                    curY = coords[1];
                    break;
                case var __case_657_22_0 when __case_657_22_0 == PathIterator.SEG_MOVETO:
                    contentStream.MoveTo((float)coords[0], (float)coords[1]);
                    curX = coords[0];
                    curY = coords[1];
                    break;
                default:
                    break;
            }
            it.Next();
        }
    }

    public override void GenerateRolloverAppearance() { }

    public override void GenerateDownAppearance() { }
}
