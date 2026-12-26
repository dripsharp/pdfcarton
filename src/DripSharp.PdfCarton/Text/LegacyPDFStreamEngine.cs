// Mechanically translated from: org/apache/pdfbox/text/LegacyPDFStreamEngine.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using System.IO;
using DripSharp.PdfCarton.ContentStream;
using DripSharp.PdfCarton.ContentStream.Operators;
using DripSharp.PdfCarton.ContentStream.Operators.State;
using DripSharp.PdfCarton.ContentStream.Operators.Text;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Fonts.Ttf;
using DripSharp.PdfCarton.PdModel;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.PdfCarton.PdModel.Font;
using DripSharp.PdfCarton.PdModel.Font.Encodings;
using DripSharp.PdfCarton.Util;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.Text;

public class LegacyPDFStreamEngine : PDFStreamEngine {
    static readonly ILogger LOG;

    int pageRotation = default;

    PDRectangle pageSize = null;

    Matrix translateMatrix = null;

    // Where the next glyph starts. Reused, as it is needed once for every glyph.
    readonly Matrix nextTextRenderingMatrix = new Matrix();

    readonly Matrix displacementMatrix = new Matrix();

    readonly Matrix translatedMatrix = new Matrix();

    COSDictionary lastFont = null;

    float lastFontHeight;

    TextPosition.Run lastRun;

    static readonly GlyphList GLYPHLIST = null;

    readonly IDictionary<COSDictionary, float> fontHeightMap;

    static LegacyPDFStreamEngine() {
        LOG = PdfCartonLogger.For(typeof(LegacyPDFStreamEngine));
        {
            string path = "/org/apache/pdfbox/resources/glyphlist/additional.txt";
            try {
                using (var input = JavaCompat.ClassGetResourceAsStream(typeof(GlyphList), path)) {
                    GLYPHLIST = new GlyphList(GlyphList.AdobeGlyphList, input);
                }
            } catch (IOException ex) {
                throw new Exception(null, ex);
            }
        }
    }

    internal LegacyPDFStreamEngine() {
        // Our ShowGlyph does not keep the matrix it gets, but one in a user's class could.
        Action<Matrix, PDFont, int, Vector> showGlyph = ShowGlyph;
        this.ReusesGlyphMatrix = showGlyph.Method.DeclaringType == typeof(LegacyPDFStreamEngine);
        this.fontHeightMap = new JavaWeakHashMap<COSDictionary, float>();

        AddOperator(new BeginText(this));
        AddOperator(new Concatenate(this));
        AddOperator(new DrawObject(this));
        AddOperator(new EndText(this));
        AddOperator(new SetGraphicsStateParameters(this));
        AddOperator(new Save(this));
        AddOperator(new Restore(this));
        AddOperator(new NextLine(this));
        AddOperator(new SetCharSpacing(this));
        AddOperator(new MoveText(this));
        AddOperator(new MoveTextSetLeading(this));
        AddOperator(new SetFontAndSize(this));
        AddOperator(new ShowText(this));
        AddOperator(new ShowTextAdjusted(this));
        AddOperator(new SetTextLeading(this));
        AddOperator(new SetMatrix(this));
        AddOperator(new SetTextRenderingMode(this));
        AddOperator(new SetTextRise(this));
        AddOperator(new SetWordSpacing(this));
        AddOperator(new SetTextHorizontalScaling(this));
        AddOperator(new ShowTextLine(this));
        AddOperator(new ShowTextLineAndSpace(this));
    }

    // Characters found on this page.
    long characters;

    private protected void CountCharacters(int count) {
        this.characters += count;
        PdfCartonSettings.CheckPageCharacters(this.characters);
    }

    public override void ProcessPage(PDPage page) {
        this.characters = 0;
        this.pageRotation = page.Rotation;
        this.pageSize = page.CropBox;
        if (JavaCompat.CompareFloat(this.pageSize.LowerLeftX, 0) == 0
            && JavaCompat.CompareFloat(this.pageSize.LowerLeftY, 0) == 0
        ) {
            this.translateMatrix = null;
        } else {
            this.translateMatrix =
                Matrix.GetTranslateInstance(-this.pageSize.LowerLeftX, -this.pageSize.LowerLeftY);
        }
        base.ProcessPage(page);
    }

    protected internal override void ShowGlyph(
        Matrix textRenderingMatrix,
        PDFont font,
        int code,
        Vector displacement
    ) {
        var state = GraphicsState;
        var ctm = state.CurrentTransformationMatrix;
        var fontSize = state.TextState.FontSize;
        var horizontalScaling = state.TextState.HorizontalScaling / 100.0F;
        var textMatrix = TextMatrix;
        var displacementX = displacement.X;
        if (font.IsVertical) {
            displacementX = font.GetWidth(code) / 1000;
            TrueTypeFont ttf = null;
            if (font is PDTrueTypeFont) {
                ttf = ((PDTrueTypeFont)font).TrueTypeFont;
            } else {
                if (font is PDType0Font) {
                    var cidFont = ((PDType0Font)font).DescendantFont;
                    if (cidFont is PDCIDFontType2) {
                        ttf = ((PDCIDFontType2)cidFont).TrueTypeFont;
                    }
                }
            }
            if (ttf != null && ttf.UnitsPerEm != 1000) {
                displacementX *= 1000.0F / ttf.UnitsPerEm;
            }
        }
        var tx = displacementX * fontSize * horizontalScaling;
        var ty = displacement.Y * fontSize;
        this.displacementMatrix.SetValue(2, 0, tx);
        this.displacementMatrix.SetValue(2, 1, ty);
        this.nextTextRenderingMatrix.SetProduct(this.displacementMatrix, textMatrix);
        this.nextTextRenderingMatrix.SetProduct(this.nextTextRenderingMatrix, ctm);
        var nextX = this.nextTextRenderingMatrix.TranslateX;
        var nextY = this.nextTextRenderingMatrix.TranslateY;
        var dxDisplay = nextX - textRenderingMatrix.TranslateX;
        var dyDisplay = GetFontHeight(font) * textRenderingMatrix.ScalingFactorY;
        float glyphSpaceToTextSpaceFactor = 1 / 1000.0F;
        if (font is PDType3Font) {
            glyphSpaceToTextSpaceFactor = font.FontMatrix.ScaleX;
        }
        float spaceWidthText = 0;
        try {
            spaceWidthText = font.SpaceWidth * glyphSpaceToTextSpaceFactor;
        } catch (Exception exception) when (exception is not TypeInitializationException) {
            LOG.LogWarning(exception, "{Exception}", exception);
        }
        if (JavaCompat.CompareFloat(spaceWidthText, 0) == 0) {
            spaceWidthText = font.AverageFontWidth * glyphSpaceToTextSpaceFactor;
            spaceWidthText *= 0.8F;
        }
        if (JavaCompat.CompareFloat(spaceWidthText, 0) == 0) {
            spaceWidthText = 1.0F;
        }
        var spaceWidthDisplay = spaceWidthText * textRenderingMatrix.ScalingFactorX;
        var unicode = font.ToUnicode(code, GLYPHLIST);
        if (unicode == null) {
            if (font is PDSimpleFont) {
                var c = (char)code;
                unicode = new string(new char[] { c });
            } else {
                return;
            }
        }
        CountCharacters(Math.Max(1, unicode.Length));
        Matrix translatedTextRenderingMatrix;
        if (this.translateMatrix == null) {
            translatedTextRenderingMatrix = textRenderingMatrix;
        } else {
            translatedTextRenderingMatrix = this.translatedMatrix;
            translatedTextRenderingMatrix.SetProduct(textRenderingMatrix, this.translateMatrix);
            nextX -= this.pageSize.LowerLeftX;
            nextY -= this.pageSize.LowerLeftY;
        }
        this.lastRun = TextPosition.Run.For(
            this.lastRun,
            this.pageRotation,
            this.pageSize.Width,
            this.pageSize.Height,
            translatedTextRenderingMatrix,
            Math.Abs(dyDisplay),
            Math.Abs(spaceWidthDisplay),
            font,
            fontSize,
            JavaCompat.NumberIntValue(fontSize * textMatrix.ScalingFactorX)
        );
        ProcessTextPosition(
            new TextPosition(
                this.lastRun,
                translatedTextRenderingMatrix,
                nextX,
                nextY,
                dxDisplay,
                unicode,
                code
            )
        );
    }

    float GetFontHeight(PDFont font) {
        var dictionary = font.COSObject;
        if (!ReferenceEquals(dictionary, this.lastFont)) {
            var fontHeight = JavaCompat.MapGetNullable(this.fontHeightMap, dictionary);
            if (fontHeight == null) {
                fontHeight = ComputeFontHeight(font);
                this.fontHeightMap[dictionary] = fontHeight.Value;
            }
            this.lastFont = dictionary;
            this.lastFontHeight = fontHeight.Value;
        }
        return this.lastFontHeight;
    }

    protected internal virtual float ComputeFontHeight(PDFont font) {
        var bbox = font.BoundingBox;
        if (bbox.LowerLeftY < short.MinValue) {
            bbox.LowerLeftY = -(bbox.LowerLeftY + 65536);
        }
        var glyphHeight = bbox.Height / 2;
        var fontDescriptor = font.FontDescriptor;
        if (fontDescriptor != null) {
            var capHeight = fontDescriptor.CapHeight;
            if (JavaCompat.CompareFloat(capHeight, 0) != 0
                && (capHeight < glyphHeight || JavaCompat.CompareFloat(glyphHeight, 0) == 0)
            ) {
                glyphHeight = capHeight;
            }
            var ascent = fontDescriptor.Ascent;
            var descent = fontDescriptor.Descent;
            if (capHeight > ascent
                && ascent > 0
                && descent < 0
                && ((ascent - descent) / 2 < glyphHeight
                    || JavaCompat.CompareFloat(glyphHeight, 0) == 0
                )
            ) {
                glyphHeight = (ascent - descent) / 2;
            }
        }
        float height;
        if (font is PDType3Font) {
            height = (float)font.FontMatrix.TransformPoint(0, glyphHeight).Y;
        } else {
            height = glyphHeight / 1000;
        }
        return height;
    }

    protected internal virtual void ProcessTextPosition(TextPosition text) { }
}
