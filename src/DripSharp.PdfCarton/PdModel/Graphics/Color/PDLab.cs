// Mechanically translated from: org/apache/pdfbox/pdmodel/graphics/color/PDLab.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.PdModel.Common;

namespace DripSharp.PdfCarton.PdModel.Graphics.Color;

public sealed class PDLab : PDCIEDictionaryBasedColorSpace {
    PDColor initialColor = null;

    public PDLab() : base(COSName.Lab) { }

    public PDLab(COSArray lab) : base(lab) { }

    public override string Name => COSName.Lab.Value;

    public override Bitmap ToRGBImage(Raster raster) {
        var width = raster.Width;
        var height = raster.Height;
        var rgbImage = DrawingHelpers.CreateBitmap(width, height, DrawingHelpers.TYPE_INT_RGB);
        var rgbRaster = DrawingHelpers.GetRaster(rgbImage);
        var aRange = ARange;
        var bRange = BRange;
        var minA = aRange.Min;
        var maxA = aRange.Max;
        var minB = bRange.Min;
        var maxB = bRange.Max;
        var deltaA = maxA - minA;
        var deltaB = maxB - minB;
        var abc = new float[3];
        for (int y = 0; y < height; y++) {
            for (int x = 0; x < width; x++) {
                raster.GetPixel(x, y, abc);
                abc[0] /= 255;
                abc[1] /= 255;
                abc[2] /= 255;
                abc[0] *= 100;
                abc[1] = minA + abc[1] * deltaA;
                abc[2] = minB + abc[2] * deltaB;
                var rgb = ToRGB(abc);
                rgb[0] *= 255;
                rgb[1] *= 255;
                rgb[2] *= 255;
                rgbRaster.SetPixel(x, y, rgb);
            }
        }
        return rgbImage;
    }

    public override Bitmap ToRawImage(Raster raster) {
        return null;
    }

    public override float[] ToRGB(float[] value) {
        var lstar = (value[0] + 16.0F) * (1.0F / 116.0F);
        var x = base.WpX * Inverse(lstar + value[1] * (1.0F / 500.0F));
        var y = base.WpY * Inverse(lstar);
        var z = base.WpZ * Inverse(lstar - value[2] * (1.0F / 200.0F));
        return ConvXYZtoRGB(x, y, z);
    }

    float Inverse(float x) {
        if (x > 6.0D / 29.0D) {
            return x * x * x;
        } else {
            return 108.0F / 841.0F * (x - 4.0F / 29.0F);
        }
    }

    public override int NumberOfComponents => 3;

    public override float[] GetDefaultDecode(int bitsPerComponent) {
        var a = ARange;
        var b = BRange;
        return new float[] { 0, 100, a.Min, a.Max, b.Min, b.Max };
    }

    public override PDColor InitialColor {
        get {
            if (this.initialColor == null) {
                this.initialColor = new PDColor(
                    new float[] { 0, Math.Max(0, ARange.Min), Math.Max(0, BRange.Min) },
                    this
                );
            }
            return this.initialColor;
        }
    }

    COSArray DefaultRangeArray {
        get {
            var minus100 = new COSFloat(-100.0F);
            var plus100 = new COSFloat(100.0F);
            var range = new COSArray();
            range.Add(minus100);
            range.Add(plus100);
            range.Add(minus100);
            range.Add(plus100);
            return range;
        }
    }

    public PDRange ARange {
        get {
            var rangeArray = base.Dictionary.GetCOSArray(COSName.Range);
            if (rangeArray == null) {
                rangeArray = DefaultRangeArray;
            }
            return new PDRange(rangeArray, 0);
        }
        set => SetComponentRangeArray(value, 0);
    }

    public PDRange BRange {
        get {
            var rangeArray = base.Dictionary.GetCOSArray(COSName.Range);
            if (rangeArray == null) {
                rangeArray = DefaultRangeArray;
            }
            return new PDRange(rangeArray, 1);
        }
        set => SetComponentRangeArray(value, 2);
    }

    void SetComponentRangeArray(PDRange range, int index) {
        var rangeArray = base.Dictionary.GetCOSArray(COSName.Range);
        if (rangeArray == null) {
            rangeArray = DefaultRangeArray;
        }
        if (range == null) {
            rangeArray.Set(index, new COSFloat(-100));
            rangeArray.Set(index + 1, new COSFloat(100));
        } else {
            rangeArray.Set(index, new COSFloat(range.Min));
            rangeArray.Set(index + 1, new COSFloat(range.Max));
        }
        base.Dictionary.SetItem(COSName.Range, rangeArray);
        this.initialColor = null;
    }
}
