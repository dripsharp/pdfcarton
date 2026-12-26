// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/annotation/handlers/PDFreeTextAppearanceHandler.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.IO;
using System.Text.RegularExpressions;
using DripSharp.PdfCarton.ContentStream.Operators;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdfParser;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.PdfCarton.PdModel.Font;
using DripSharp.PdfCarton.PdModel.Graphics.Color;
using DripSharp.PdfCarton.PdModel.Interactive.Annotations.Layout;
using DripSharp.PdfCarton.Util;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.PdModel.Interactive.Annotations.Handlers;

public class PDFreeTextAppearanceHandler : PDAbstractAppearanceHandler {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(PDFreeTextAppearanceHandler));

    static readonly Regex COLOR_PATTERN = JavaCompat.CompileRegex("color:\\s*+#([0-9a-fA-F]{6})");

    float fontSize;

    COSName fontName;

    public PDFreeTextAppearanceHandler(PDAnnotation annotation) : base(annotation) {
        this.fontSize = 10;
        this.fontName = COSName.Helv;
    }

    public PDFreeTextAppearanceHandler(PDAnnotation annotation, PDDocument document)
        : base(annotation, document) {
        this.fontSize = 10;
        this.fontName = COSName.Helv;
    }

    public override void GenerateNormalAppearance() {
        var annotation = (PDAnnotationFreeText)Annotation;
        float[] pathsArray;
        if (PDAnnotationFreeText.ItFreeTextCallout == annotation.Intent) {
            pathsArray = annotation.Callout;
            if (pathsArray == null || (pathsArray.Length != 4 && pathsArray.Length != 6)) {
                pathsArray = new float[0];
            }
        } else {
            pathsArray = new float[0];
        }
        var ab = AnnotationBorder.GetAnnotationBorder(annotation, annotation.BorderStyle);
        try {
            using (var cs = GetNormalAppearanceAsContentStream(true)) {
                var hasBackground = cs.SetNonStrokingColorOnDemand(annotation.Color);
                SetOpacity(cs, annotation.ConstantOpacity);
                var strokingColor = ExtractNonStrokingColor(annotation);
                var hasStroke = cs.SetStrokingColorOnDemand(strokingColor);
                var textColor = strokingColor;
                var defaultStyleString = annotation.DefaultStyleString;
                if (defaultStyleString != null) {
                    var m = JavaCompat.RegexMatcher(COLOR_PATTERN, defaultStyleString);
                    if (m.Find()) {
                        var color = JavaCompat.ParseInt(m.Group(1), 16);
                        var r = ((color >> 16) & 255) / 255.0F;
                        var g = ((color >> 8) & 255) / 255.0F;
                        var b = (color & 255) / 255.0F;
                        textColor = new PDColor(new float[] { r, g, b }, PDDeviceRGB.Instance);
                    }
                }
                if (ab.dashArray != null) {
                    cs.SetLineDashPattern(ab.dashArray, 0);
                }
                cs.SetLineWidth(ab.width);
                var lineEndingStyle = annotation.LineEndingStyle;
                for (int i = 0; i < pathsArray.Length / 2; ++i) {
                    var x = pathsArray[i * 2];
                    var y = pathsArray[i * 2 + 1];
                    if (i == 0) {
                        if (PDAbstractAppearanceHandler.ShortStyles.Contains(lineEndingStyle)) {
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
                        cs.LineTo(x, y);
                    }
                }
                if (pathsArray.Length > 0) {
                    cs.Stroke();
                }
                if (PDAnnotationFreeText.ItFreeTextCallout == annotation.Intent
                    && PDAnnotationLine.LeNone != lineEndingStyle
                    && pathsArray.Length >= 4
                ) {
                    var x2 = pathsArray[2];
                    var y2 = pathsArray[3];
                    var x1 = pathsArray[0];
                    var y1 = pathsArray[1];
                    cs.SaveGraphicsState();
                    if (PDAbstractAppearanceHandler.AngledStyles.Contains(lineEndingStyle)) {
                        var angle = Math.Atan2(y2 - y1, x2 - x1);
                        cs.Transform(Matrix.GetRotateInstance(angle, x1, y1));
                    } else {
                        cs.Transform(Matrix.GetTranslateInstance(x1, y1));
                    }
                    DrawStyle(lineEndingStyle, cs, 0, 0, ab.width, hasStroke, hasBackground, false);
                    cs.RestoreGraphicsState();
                }
                PDRectangle borderBox;
                var borderEffect = annotation.BorderEffect;
                if (borderEffect != null && borderEffect.Style == PDBorderEffectDictionary.StyleCloudy) {
                    borderBox = ApplyRectDifferences(Rectangle, annotation.RectDifferences);
                    var cloudyBorder =
                        new CloudyBorder(cs, borderEffect.Intensity, ab.width, Rectangle);
                    cloudyBorder.CreateCloudyRectangle(annotation.RectDifference);
                    annotation.Rectangle = cloudyBorder.Rectangle;
                    annotation.RectDifference = cloudyBorder.RectDifference;
                    var appearanceStream = annotation.GetNormalAppearanceStream();
                    appearanceStream.BBox = cloudyBorder.BBox;
                    appearanceStream.SetMatrix(cloudyBorder.Matrix);
                } else {
                    borderBox = ApplyRectDifferences(Rectangle, annotation.RectDifferences);
                    annotation.GetNormalAppearanceStream().BBox = borderBox;
                    var paddedRectangle = GetPaddedRectangle(borderBox, ab.width / 2);
                    cs.AddRect(
                        paddedRectangle.LowerLeftX,
                        paddedRectangle.LowerLeftY,
                        paddedRectangle.Width,
                        paddedRectangle.Height
                    );
                }
                cs.DrawShape(ab.width, hasStroke, hasBackground);
                var rotation = annotation.COSObject.GetInt(COSName.Rotate, 0);
                cs.Transform(Matrix.GetRotateInstance(JavaCompat.ToRadians(rotation), 0, 0));
                float xOffset;
                float yOffset;
                float width = rotation == 90 || rotation == 270 ? borderBox.Height : borderBox.Width;
                PDFont font = null;
                float clipY;
                var clipWidth = width - ab.width * 4;
                float clipHeight = rotation == 90 || rotation == 270
                    ? borderBox.Width - ab.width * 4
                    : borderBox.Height - ab.width * 4;
                ExtractFontDetails(annotation);
                if (base.Document != null) {
                    var acroForm = base.Document.DocumentCatalog.AcroForm;
                    if (acroForm != null) {
                        var defaultResources = acroForm.DefaultResources;
                        if (defaultResources != null) {
                            var defaultResourcesFont = defaultResources.GetFont(this.fontName);
                            if (defaultResourcesFont != null) {
                                font = defaultResourcesFont;
                            }
                        }
                    }
                }
                if (font == null) {
                    font = DefaultFont;
                }
                float yDelta = 0.7896F;
                switch (rotation) {
                    case var __case_266_22_0 when __case_266_22_0 == 180:
                        xOffset = -borderBox.UpperRightX + ab.width * 2;
                        yOffset = -borderBox.LowerLeftY - ab.width * 2 - yDelta * this.fontSize;
                        clipY = -borderBox.UpperRightY + ab.width * 2;
                        break;
                    case var __case_271_22_0 when __case_271_22_0 == 90:
                        xOffset = borderBox.LowerLeftY + ab.width * 2;
                        yOffset = -borderBox.LowerLeftX - ab.width * 2 - yDelta * this.fontSize;
                        clipY = -borderBox.UpperRightX + ab.width * 2;
                        break;
                    case var __case_276_22_0 when __case_276_22_0 == 270:
                        xOffset = -borderBox.UpperRightY + ab.width * 2;
                        yOffset = borderBox.UpperRightX - ab.width * 2 - yDelta * this.fontSize;
                        clipY = borderBox.LowerLeftX + ab.width * 2;
                        break;
                    case var __case_281_22_0 when __case_281_22_0 == 0:
                    default:
                        xOffset = borderBox.LowerLeftX + ab.width * 2;
                        yOffset = borderBox.UpperRightY - ab.width * 2 - yDelta * this.fontSize;
                        clipY = borderBox.LowerLeftY + ab.width * 2;
                        break;
                }
                cs.AddRect(xOffset, clipY, clipWidth, clipHeight);
                cs.Clip();
                var annotationContents = annotation.Contents;
                if (annotationContents != null) {
                    cs.BeginText();
                    cs.SetFont(font, this.fontSize);
                    cs.SetNonStrokingColor(textColor.Components);
                    var appearanceStyle = new AppearanceStyle();
                    appearanceStyle.Font = font;
                    appearanceStyle.FontSize = this.fontSize;
                    var formatter = new PlainTextFormatter.Builder(cs)
                        .Style(appearanceStyle)
                        .Text(new PlainText(annotationContents))
                        .Width(width - ab.width * 4)
                        .WrapLines(true)
                        .InitialOffset(xOffset, yOffset)
                        .Build();
                    try {
                        formatter.Format();
                    } catch (ArgumentException ex) {
                        throw new IOException(null, ex);
                    } finally {
                        cs.EndText();
                    }
                }
                if (pathsArray.Length > 0) {
                    var rect = Rectangle;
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
                    annotation.GetNormalAppearanceStream().BBox = Rectangle;
                }
            }
        } catch (IOException ex) {
            LOG.LogError("{Ex}", ex);
        }
    }

    PDColor ExtractNonStrokingColor(PDAnnotationFreeText annotation) {
        var strokingColor = new PDColor(new float[] { 0 }, PDDeviceGray.Instance);
        var defaultAppearance = annotation.DefaultAppearance;
        if (defaultAppearance == null) {
            return strokingColor;
        }
        try {
            var parser = new PDFStreamParser(
                JavaCompat.StringGetBytes(defaultAppearance, JavaStandardCharsets.USASCII)
            );
            var arguments = new COSArray();
            COSArray colors = null;
            Operator graphicOp = null;
            for (object token = parser.ParseNextToken(); token != null; token = parser.ParseNextToken()) {
                if (token is Operator) {
                    var op = (Operator)token;
                    var name = op.Name;
                    if (OperatorName.NonStrokingGray == name
                        || OperatorName.NonStrokingRgb == name
                        || OperatorName.NonStrokingCmyk == name
                    ) {
                        graphicOp = op;
                        colors = arguments;
                    }
                    arguments = new COSArray();
                } else {
                    arguments.Add((COSBase)token);
                }
            }
            if (graphicOp != null) {
                switch (graphicOp.Name) {
                    case var __case_412_26_0
                        when object.Equals(__case_412_26_0, OperatorName.NonStrokingGray):
                        strokingColor = new PDColor(colors, PDDeviceGray.Instance);
                        break;
                    case var __case_415_26_0
                        when object.Equals(__case_415_26_0, OperatorName.NonStrokingRgb):
                        strokingColor = new PDColor(colors, PDDeviceRGB.Instance);
                        break;
                    case var __case_418_26_0
                        when object.Equals(__case_418_26_0, OperatorName.NonStrokingCmyk):
                        strokingColor = new PDColor(colors, PDDeviceCMYK.Instance);
                        break;
                    default:
                        break;
                }
            }
        } catch (IOException ex) {
            LOG.LogWarning(ex, "Problem parsing /DA, will use default black");
        }
        return strokingColor;
    }

    void ExtractFontDetails(PDAnnotationFreeText annotation) {
        var defaultAppearance = annotation.DefaultAppearance;
        if (defaultAppearance == null && base.Document != null) {
            var pdAcroForm = base.Document.DocumentCatalog.AcroForm;
            if (pdAcroForm != null) {
                defaultAppearance = pdAcroForm.DefaultAppearance;
            }
        }
        if (defaultAppearance == null) {
            return;
        }
        try {
            var parser = new PDFStreamParser(
                JavaCompat.StringGetBytes(defaultAppearance, JavaStandardCharsets.USASCII)
            );
            var arguments = new COSArray();
            var fontArguments = new COSArray();
            for (object token = parser.ParseNextToken(); token != null; token = parser.ParseNextToken()) {
                if (token is Operator) {
                    var op = (Operator)token;
                    var name = op.Name;
                    if (OperatorName.SetFontAndSize == name) {
                        fontArguments = arguments;
                    }
                    arguments = new COSArray();
                } else {
                    arguments.Add((COSBase)token);
                }
            }
            if (fontArguments.Count >= 2) {
                var @base = fontArguments.Get(0);
                if (@base is COSName) {
                    this.fontName = (COSName)@base;
                }
                @base = fontArguments.Get(1);
                if (@base is COSNumber) {
                    this.fontSize = ((COSNumber)@base).FloatValue;
                }
            }
        } catch (IOException ex) {
            LOG.LogWarning(ex, "Problem parsing /DA, will use default 'Helv 10'");
        }
    }

    public override void GenerateRolloverAppearance() { }

    public override void GenerateDownAppearance() { }
}
