// Mechanically translated from: org/apache/pdfbox/pdmodel/graphics/pattern/PDAbstractPattern.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.IO;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.PdfCarton.Util;
using SkiaSharp;

namespace DripSharp.PdfCarton.PdModel.Graphics.Pattern;

public abstract class PDAbstractPattern : COSObjectable {
    public const int TypeTilingPattern = 1;

    public const int TypeShadingPattern = 2;

    public static PDAbstractPattern Create(COSDictionary dictionary, ResourceCache resourceCache) {
        PDAbstractPattern pattern;
        var patternType = dictionary.GetInt(COSName.PatternType, 0);
        switch (patternType) {
            case var __case_54_18_0 when __case_54_18_0 == TypeTilingPattern:
                pattern = new PDTilingPattern(dictionary, resourceCache);
                break;
            case var __case_57_18_0 when __case_57_18_0 == TypeShadingPattern:
                pattern = new PDShadingPattern(dictionary);
                break;
            default:
                throw new IOException($"Error: Unknown pattern type {patternType}");
        }
        return pattern;
    }

    readonly COSDictionary patternDictionary = null;

    public PDAbstractPattern() {
        this.patternDictionary = new COSDictionary();
        this.patternDictionary.SetName(COSName.Type, COSName.Pattern.Value);
    }

    public PDAbstractPattern(COSDictionary dictionary) {
        this.patternDictionary = dictionary;
    }

    public virtual COSDictionary COSObject => this.patternDictionary;

    public virtual void SetPaintType(int paintType) {
        this.patternDictionary.SetInt(COSName.PaintType, paintType);
    }

    public virtual string Type => COSName.Pattern.Value;

    public abstract int PatternType { get; }

    public virtual void SetPatternType(int value) =>
        this.patternDictionary.SetInt(COSName.PatternType, value);

    public virtual Matrix Matrix =>
        Matrix.CreateMatrix(COSObject.GetDictionaryObject(COSName.Matrix));

    public virtual void SetMatrix(SKMatrix transform) {
        var matrix = new COSArray();
        var values = new double[6];
        DrawingHelpers.GetMatrix(transform, values);
        foreach (var v in values) {
            matrix.Add(new COSFloat((float)v));
        }
        COSObject.SetItem(COSName.Matrix, matrix);
    }

    COSBase COSObjectable.COSObject => COSObject;
}
