// Mechanically translated from: org/apache/pdfbox/pdmodel/graphics/color/PDIndexed.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.IO;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.PdfCarton.PdModel.Common.Function.Type4;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Graphics.Color;

public sealed class PDIndexed : PDSpecialColorSpace {
    readonly PDColor initialColor;

    PDColorSpace baseColorSpace;

    byte[] lookupData = null;

    float[][] colorTable = null;

    int actualMaxIndex = default;

    int[][] rgbColorTable = null;

    public PDIndexed() {
        this.initialColor = new PDColor(new float[] { 0 }, this);
        this.baseColorSpace = null;

        base.Array = new COSArray();
        base.Array.Add(COSName.Indexed);
        base.Array.Add(COSName.Devicergb);
        base.Array.Add(COSInteger.Get(255));
        base.Array.Add(COSNull.Null);
    }

    public PDIndexed(COSArray indexedArray) : this(indexedArray, (PDResources)null) { }

    public PDIndexed(COSArray indexedArray, PDResources resources) {
        this.initialColor = new PDColor(new float[] { 0 }, this);
        this.baseColorSpace = null;

        base.Array = indexedArray;
        this.baseColorSpace = PDColorSpace.Create(base.Array.Get(1), resources);
        ReadColorTable();
        try {
            InitRgbColorTable();
        } catch (CalculatorFunctionException) {
            // It fails again when something is painted, which is then left out. If the space were
            // refused here, that would be painted in the color before it.
        }
    }

    public static PDIndexed Create(PDColorSpace @base, int hival, byte[] lookupData) {
        if (@base == null) {
            throw new ArgumentException("base must not be null");
        }
        if (lookupData == null) {
            throw new ArgumentException("lookupData must not be null");
        }
        if (hival < 0 || hival > 255) {
            throw new ArgumentException(" hival has to be a positive value <= 255");
        }
        var expected = (hival + 1) * @base.NumberOfComponents;
        if (lookupData.Length < expected) {
            throw new ArgumentException(
                $"lookupData too short: expected at least {expected} bytes ((hival+1) * components), got {lookupData.Length}"
            );
        }
        var pdIndexed = new PDIndexed();
        pdIndexed.baseColorSpace = @base;
        pdIndexed.Array.Set(1, @base.COSObject);
        pdIndexed.Array.Set(2, hival);
        pdIndexed.lookupData = JavaCompat.CopyOf(lookupData, lookupData.Length);
        var cosLookupData = new COSString(pdIndexed.lookupData, true);
        pdIndexed.Array.Set(3, cosLookupData);
        pdIndexed.ReadColorTable();
        pdIndexed.InitRgbColorTable();
        return pdIndexed;
    }

    public override string Name => COSName.Indexed.Value;

    public override int NumberOfComponents => 1;

    public override float[] GetDefaultDecode(int bitsPerComponent) {
        return new float[] { 0, (float)Math.Pow(2, bitsPerComponent) - 1 };
    }

    public override PDColor InitialColor => this.initialColor;

    int[][] RgbColorTable {
        get {
            if (this.rgbColorTable == null) {
                InitRgbColorTable();
            }
            return this.rgbColorTable;
        }
    }

    void InitRgbColorTable() {
        var numBaseComponents = this.baseColorSpace.NumberOfComponents;
        Raster baseRaster;
        try {
            baseRaster = DrawingHelpers.CreateBandedRaster(
                DrawingHelpers.DATA_BUFFER_TYPE_BYTE,
                this.actualMaxIndex + 1,
                1,
                numBaseComponents,
                new PixelPoint(0, 0)
            );
        } catch (ArgumentException ex) {
            throw new IOException(null, ex);
        }
        var @base = new int[numBaseComponents];
        for (int i = 0, n = this.actualMaxIndex; i <= n; i++) {
            for (int c = 0; c < numBaseComponents; c++) {
                @base[c] = JavaCompat.NumberIntValue(this.colorTable[i][c] * 255.0F);
            }
            baseRaster.SetPixel(i, 0, @base);
        }
        var rgbImage = this.baseColorSpace.ToRGBImage(baseRaster);
        var rgbRaster = DrawingHelpers.GetRaster(rgbImage);
        this.rgbColorTable = JavaCompat.NewJaggedArray<int>(this.actualMaxIndex + 1, 3);
        int[] nil = null;
        for (int i = 0, n = this.actualMaxIndex; i <= n; i++) {
            this.rgbColorTable[i] = rgbRaster.GetPixel(i, 0, nil);
        }
    }

    public override float[] ToRGB(float[] value) {
        if (value.Length != 1) {
            throw new ArgumentException("Indexed color spaces must have one color value");
        }
        var index = JavaCompat.MathRoundFloat(value[0]);
        index = Math.Max(index, 0);
        index = Math.Min(index, this.actualMaxIndex);
        var rgb = RgbColorTable[index];
        return new float[] { rgb[0] / 255.0F, rgb[1] / 255.0F, rgb[2] / 255.0F };
    }

    public override Bitmap ToRGBImage(Raster raster) {
        var width = raster.Width;
        var height = raster.Height;
        var rgbImage = DrawingHelpers.CreateBitmap(width, height, DrawingHelpers.TYPE_INT_RGB);
        var rgbRaster = DrawingHelpers.GetRaster(rgbImage);
        var src = new int[width];
        var colors = RgbColorTable;
        for (int y = 0; y < height; y++) {
            raster.GetPixels(0, y, width, 1, src);
            for (int x = 0; x < width; x++) {
                var index = Math.Min(src[x], this.actualMaxIndex);
                rgbRaster.SetPixel(x, y, colors[index]);
            }
        }
        return rgbImage;
    }

    public override Bitmap ToRawImage(Raster raster) {
        if (this.baseColorSpace is PDICCBased && ((PDICCBased)this.baseColorSpace).IsSRGB) {
            var r = new byte[this.colorTable.Length];
            var g = new byte[this.colorTable.Length];
            var b = new byte[this.colorTable.Length];
            for (int i = 0; i < this.colorTable.Length; i++) {
                r[i] = (byte)(JavaCompat.NumberIntValue(this.colorTable[i][0] * 255) & 255);
                g[i] = (byte)(JavaCompat.NumberIntValue(this.colorTable[i][1] * 255) & 255);
                b[i] = (byte)(JavaCompat.NumberIntValue(this.colorTable[i][2] * 255) & 255);
            }
            var colorModel = DrawingHelpers.IndexColorModel(8, this.colorTable.Length, r, g, b);
            return DrawingHelpers.CreateImage(
                colorModel,
                raster,
                false,
                (JavaHashtable<object, object>)null
            );
        }
        return null;
    }

    public PDColorSpace BaseColorSpace {
        get => this.baseColorSpace;
        set {
            base.Array.Set(1, value.COSObject);
            this.baseColorSpace = value;
        }
    }

    int Hival => ((COSNumber)base.Array.GetObject(2)).IntValue;

    void ReadLookupData() {
        if (this.lookupData == null) {
            var lookupTable = base.Array.GetObject(3);
            if (lookupTable is COSString) {
                this.lookupData = ((COSString)lookupTable).GetBytes();
            } else {
                if (lookupTable is COSStream) {
                    this.lookupData = new PDStream((COSStream)lookupTable).ToByteArray();
                } else {
                    if (lookupTable == null) {
                        this.lookupData = new byte[0];
                    } else {
                        throw new IOException(
                            $"Error: Unknown type for lookup table {lookupTable.ShortText}"
                        );
                    }
                }
            }
        }
    }

    void ReadColorTable() {
        ReadLookupData();
        var maxIndex = Math.Min(Hival, 255);
        var numComponents = this.baseColorSpace.NumberOfComponents;
        if (JavaCompat.IntegralDivide(this.lookupData.Length, numComponents) < maxIndex + 1) {
            maxIndex = JavaCompat.IntegralDivide(this.lookupData.Length, numComponents) - 1;
        }
        this.actualMaxIndex = maxIndex;
        this.colorTable = JavaCompat.NewJaggedArray<float>(maxIndex + 1, numComponents);
        for (int i = 0, offset = 0; i <= maxIndex; i++) {
            for (int c = 0; c < numComponents; c++) {
                this.colorTable[i][c] = this.lookupData[offset] / 255.0F;
                offset++;
            }
        }
    }

    public void SetHighValue(int high) {
        base.Array.Set(2, high);
    }

    public override string ToString() {
        return $"Indexed{{base:{this.baseColorSpace} hival:{Hival} lookup:({this.colorTable.Length} entries)}}";
    }
}
