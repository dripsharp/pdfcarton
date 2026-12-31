// Mechanically translated from: org/apache/pdfbox/pdmodel/graphics/color/PDDeviceN.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using System.Text;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.PdModel.Common.Function;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Graphics.Color;

public class PDDeviceN : PDSpecialColorSpace {
    const int COLORANT_NAMES = 1;

    const int ALTERNATE_CS = 2;

    const int TINT_TRANSFORM = 3;

    const int DEVICEN_ATTRIBUTES = 4;

    PDColorSpace alternateColorSpace;

    PDFunction tintTransform;

    PDDeviceNAttributes attributes = null;

    PDColor initialColor = null;

    int numColorants = default;

    int[] colorantToComponent = null;

    PDColorSpace processColorSpace = null;

    PDSeparation[] spotColorSpaces = null;

    public PDDeviceN() {
        this.alternateColorSpace = null;
        this.tintTransform = null;

        base.Array = new COSArray();
        base.Array.Add(COSName.Devicen);
        base.Array.Add(COSNull.Null);
        base.Array.Add(COSNull.Null);
        base.Array.Add(COSNull.Null);
    }

    public PDDeviceN(COSArray deviceN, PDResources resources) {
        this.alternateColorSpace = null;
        this.tintTransform = null;

        base.Array = deviceN;
        this.alternateColorSpace =
            CheckAlternate(PDColorSpace.Create(base.Array.GetObject(ALTERNATE_CS), resources));
        this.tintTransform = PDFunction.Create(base.Array.GetObject(TINT_TRANSFORM));
        if (base.Array.Count > DEVICEN_ATTRIBUTES) {
            this.attributes =
                new PDDeviceNAttributes((COSDictionary)base.Array.GetObject(DEVICEN_ATTRIBUTES));
        }
        InitColorConversionCache(resources);
        var n = NumberOfComponents;
        var initial = new float[n];
        JavaCompat.Fill(initial, 1);
        this.initialColor = new PDColor(initial, this);
    }

    public PDDeviceN(COSArray deviceN) : this(deviceN, (PDResources)null) { }

    void InitColorConversionCache(PDResources resources) {
        if (this.attributes == null) {
            return;
        }
        var colorantNames = ColorantNames;
        this.numColorants = colorantNames.Count;
        this.colorantToComponent = new int[this.numColorants];
        var process = this.attributes.Process;
        if (process != null) {
            var components = process.GetComponents();
            for (int c = 0; c < this.numColorants; c++) {
                this.colorantToComponent[c] = JavaCompat.ListIndexOf(components, colorantNames[c]);
            }
            this.processColorSpace = process.ColorSpace;
        } else {
            for (int c = 0; c < this.numColorants; c++) {
                this.colorantToComponent[c] = -1;
            }
        }
        this.spotColorSpaces = new PDSeparation[this.numColorants];
        var spotColorants = this.attributes.GetColorants(resources);
        for (int c = 0; c < this.numColorants; c++) {
            var name = colorantNames[c];
            var spot = JavaCompat.MapGet(spotColorants, name);
            if (spot != null) {
                this.spotColorSpaces[c] = spot;
                if (!IsNChannel) {
                    this.colorantToComponent[c] = -1;
                }
            } else {
                this.spotColorSpaces[c] = null;
            }
        }
    }

    public override Bitmap ToRGBImage(Raster raster) {
        if (this.attributes != null) {
            return ToRGBWithAttributes(raster);
        } else {
            return ToRGBWithTintTransform(raster);
        }
    }

    Bitmap ToRGBWithAttributes(Raster raster) {
        var width = raster.Width;
        var height = raster.Height;
        var rgbImage = DrawingHelpers.CreateBitmap(width, height, DrawingHelpers.TYPE_INT_RGB);
        var rgbRaster = DrawingHelpers.GetRaster(rgbImage);
        var g = DrawingHelpers.CreateGraphics(rgbImage);
        g.Background = RgbColor.White;
        g.ClearRect(0, 0, width, height);
        g.Dispose();
        for (int c = 0; c < this.numColorants; c++) {
            PDColorSpace componentColorSpace;
            if (this.colorantToComponent[c] >= 0) {
                componentColorSpace = this.processColorSpace;
            } else {
                if (this.spotColorSpaces[c] == null) {
                    return ToRGBWithTintTransform(raster);
                } else {
                    componentColorSpace = this.spotColorSpaces[c];
                }
            }
            var numberOfComponents = componentColorSpace.NumberOfComponents;
            var componentRaster = DrawingHelpers.CreateBandedRaster(
                DrawingHelpers.DATA_BUFFER_TYPE_BYTE,
                width,
                height,
                numberOfComponents,
                new PixelPoint(0, 0)
            );
            var samples = new int[width];
            var isProcessColorant = this.colorantToComponent[c] >= 0;
            var componentIndex = this.colorantToComponent[c];
            for (int y = 0; y < height; y++) {
                raster.GetSamples(0, y, width, 1, c, samples);
                componentRaster.SetSamples(
                    0,
                    y,
                    width,
                    1,
                    isProcessColorant ? componentIndex : 0,
                    samples
                );
            }
            var rgbComponentImage = componentColorSpace.ToRGBImage(componentRaster);
            var rgbComponentRaster = DrawingHelpers.GetRaster(rgbComponentImage);
            var rgbChannels = new int[3 * width];
            var rgbComposite = new int[3 * width];
            for (int y = 0; y < height; y++) {
                rgbComponentRaster.GetPixels(0, y, width, 1, rgbChannels);
                rgbRaster.GetPixels(0, y, width, 1, rgbComposite);
                for (int i = 0; i < rgbComposite.Length; i++) {
                    rgbComposite[i] = rgbChannels[i] * rgbComposite[i] >> 8;
                }
                rgbRaster.SetPixels(0, y, width, 1, rgbComposite);
            }
        }
        return rgbImage;
    }

    Bitmap ToRGBWithTintTransform(Raster raster) {
        if (ColorantNames.Count is > 0 and <= 8 && raster.NumberOfBands == ColorantNames.Count) {
            return ToRGBWithPackedColorants(raster);
        }
        IDictionary<string, int[]> map1 = JavaCompat.NewJavaDictionary<string, int[]>();
        string key;
        var keyBuilder = new StringBuilder();
        var width = raster.Width;
        var height = raster.Height;
        var rgbImage = DrawingHelpers.CreateBitmap(width, height, DrawingHelpers.TYPE_INT_RGB);
        var rgbRaster = DrawingHelpers.GetRaster(rgbImage);
        var numSrcComponents = ColorantNames.Count;
        var src = new float[numSrcComponents];
        for (int y = 0; y < height; y++) {
            for (int x = 0; x < width; x++) {
                raster.GetPixel(x, y, src);
                JavaCompat.StringBuilderAppendInvariant(keyBuilder, src[0]);
                for (int s = 1; s < numSrcComponents; s++) {
                    JavaCompat.StringBuilderAppendInvariant(keyBuilder.Append('#'), src[s]);
                }
                key = keyBuilder.ToString();
                keyBuilder.Length = 0;
                var pxl = JavaCompat.MapGet(map1, key);
                if (pxl != null) {
                    rgbRaster.SetPixel(x, y, pxl);
                    continue;
                }
                var rgb = SamplesToRGB(src);
                map1[key] = rgb;
                rgbRaster.SetPixel(x, y, rgb);
            }
        }
        return rgbImage;
    }

    int[] SamplesToRGB(float[] src) {
        for (int s = 0; s < src.Length; s++) {
            src[s] = src[s] / 255;
        }
        var result = this.tintTransform.Eval(src);
        var rgbFloat = this.alternateColorSpace.ToRGB(result);
        return new int[] {
            JavaCompat.NumberIntValue(rgbFloat[0] * 255.0F),
            JavaCompat.NumberIntValue(rgbFloat[1] * 255.0F),
            JavaCompat.NumberIntValue(rgbFloat[2] * 255.0F),
        };
    }

    // The samples of up to eight colorants are one number, and the colours of
    // one number are converted once.
    Bitmap ToRGBWithPackedColorants(Raster raster) {
        var width = raster.Width;
        var height = raster.Height;
        var rgbImage = DrawingHelpers.CreateBitmap(width, height, DrawingHelpers.TYPE_INT_RGB);
        var rgbRaster = DrawingHelpers.GetRaster(rgbImage);
        var src = new float[raster.NumberOfBands];
        var samples = new int[width * src.Length];
        var row = new int[width * 3];
        var converted = new Dictionary<ulong, int[]>();
        ulong last = 0;
        int[] rgb = null;
        for (int y = 0; y < height; y++) {
            raster.GetPixels(0, y, width, 1, samples);
            for (int x = 0; x < width; x++) {
                ulong colorants = 0;
                bool isByte = true;
                for (int s = 0; s < src.Length; s++) {
                    var sample = samples[x * src.Length + s];
                    colorants = colorants << 8 | (byte)sample;
                    isByte &= (uint)sample <= 255;
                }
                if (rgb == null || colorants != last || !isByte) {
                    if (!isByte || !converted.TryGetValue(colorants, out rgb)) {
                        for (int s = 0; s < src.Length; s++) {
                            src[s] = samples[x * src.Length + s];
                        }
                        rgb = SamplesToRGB(src);
                        if (isByte) {
                            converted[colorants] = rgb;
                        }
                    }
                    last = colorants;
                }
                row[x * 3] = rgb[0];
                row[x * 3 + 1] = rgb[1];
                row[x * 3 + 2] = rgb[2];
                if (!isByte) {
                    rgb = null;
                }
            }
            rgbRaster.SetPixels(0, y, width, 1, row);
        }
        return rgbImage;
    }

    public override float[] ToRGB(float[] value) {
        if (this.attributes != null) {
            return ToRGBWithAttributes(value);
        } else {
            return ToRGBWithTintTransform(value);
        }
    }

    float[] ToRGBWithAttributes(float[] value) {
        var rgbValue = new float[] { 1, 1, 1 };
        for (int c = 0; c < this.numColorants; c++) {
            PDColorSpace componentColorSpace;
            var isProcessColorant = this.colorantToComponent[c] >= 0;
            if (isProcessColorant) {
                componentColorSpace = this.processColorSpace;
            } else {
                if (this.spotColorSpaces[c] == null) {
                    return ToRGBWithTintTransform(value);
                } else {
                    componentColorSpace = this.spotColorSpaces[c];
                }
            }
            var componentSamples = new float[componentColorSpace.NumberOfComponents];
            if (isProcessColorant) {
                var componentIndex = this.colorantToComponent[c];
                componentSamples[componentIndex] = value[c];
            } else {
                componentSamples[0] = value[c];
            }
            var rgbComponent = componentColorSpace.ToRGB(componentSamples);
            rgbValue[0] *= rgbComponent[0];
            rgbValue[1] *= rgbComponent[1];
            rgbValue[2] *= rgbComponent[2];
        }
        return rgbValue;
    }

    float[] ToRGBWithTintTransform(float[] value) {
        var altValue = this.tintTransform.Eval(value);
        return this.alternateColorSpace.ToRGB(altValue);
    }

    public override Bitmap ToRawImage(Raster raster) {
        return null;
    }

    public virtual bool IsNChannel => this.attributes != null && this.attributes.IsNChannel;

    public override string Name => COSName.Devicen.Value;

    public override int NumberOfComponents => ColorantNames.Count;

    public override float[] GetDefaultDecode(int bitsPerComponent) {
        var n = NumberOfComponents;
        var decode = new float[(n * 2)];
        for (int i = 0; i < n; i++) {
            decode[i * 2 + 1] = 1;
        }
        return decode;
    }

    public override PDColor InitialColor => this.initialColor;

    public virtual IList<string> ColorantNames {
        get => ((COSArray)base.Array.GetObject(COLORANT_NAMES)).ToCOSNameStringList();
        set {
            var namesArray = COSArray.OfCOSNames(value);
            base.Array.Set(COLORANT_NAMES, namesArray);
        }
    }

    public virtual PDDeviceNAttributes Attributes {
        get => this.attributes;
        set {
            this.attributes = value;
            if (value == null) {
                base.Array.Remove(DEVICEN_ATTRIBUTES);
            } else {
                while (base.Array.Count <= DEVICEN_ATTRIBUTES) {
                    base.Array.Add(COSNull.Null);
                }
                base.Array.Set(DEVICEN_ATTRIBUTES, value.COSDictionary);
            }
        }
    }

    public virtual PDColorSpace AlternateColorSpace {
        get {
            if (this.alternateColorSpace == null) {
                this.alternateColorSpace = PDColorSpace.Create(base.Array.GetObject(ALTERNATE_CS));
            }
            return this.alternateColorSpace;
        }
        set {
            this.alternateColorSpace = value;
            COSBase space = null;
            if (value != null) {
                space = value.COSObject;
            }
            base.Array.Set(ALTERNATE_CS, space);
        }
    }

    public virtual PDFunction TintTransform {
        get {
            if (this.tintTransform == null) {
                this.tintTransform = PDFunction.Create(base.Array.GetObject(TINT_TRANSFORM));
            }
            return this.tintTransform;
        }
        set {
            this.tintTransform = value;
            base.Array.Set(TINT_TRANSFORM, value);
        }
    }

    public override string ToString() {
        var sb = new StringBuilder(Name);
        sb.Append('{');
        foreach (var col in ColorantNames) {
            sb.Append('"');
            sb.Append(col);
            sb.Append("\" ");
        }
        sb.Append(this.alternateColorSpace.Name);
        sb.Append(' ');
        sb.Append(JavaCompat.StringValueOf(this.tintTransform));
        sb.Append(' ');
        if (this.attributes != null) {
            sb.Append(JavaCompat.StringValueOf(this.attributes));
        }
        sb.Append('}');
        return sb.ToString();
    }
}
