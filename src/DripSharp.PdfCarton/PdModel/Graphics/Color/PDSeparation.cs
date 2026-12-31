// Mechanically translated from: org/apache/pdfbox/pdmodel/graphics/color/PDSeparation.java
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
using DripSharp.PdfCarton.PdModel.Common.Function;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Graphics.Color;

public class PDSeparation : PDSpecialColorSpace {
    readonly PDColor initialColor;

    const int COLORANT_NAMES = 1;

    const int ALTERNATE_CS = 2;

    const int TINT_TRANSFORM = 3;

    PDColorSpace alternateColorSpace;

    PDFunction tintTransform;

    IDictionary<int, float[]> toRGBMap;

    public PDSeparation() {
        this.initialColor = new PDColor(new float[] { 1 }, this);
        this.alternateColorSpace = null;
        this.tintTransform = null;
        this.toRGBMap = null;

        base.Array = new COSArray();
        base.Array.Add(COSName.Separation);
        base.Array.Add(COSName.GetPDFName(""));
        base.Array.Add(COSNull.Null);
        base.Array.Add(COSNull.Null);
    }

    public PDSeparation(COSArray separation, PDResources resources) {
        this.initialColor = new PDColor(new float[] { 1 }, this);
        this.alternateColorSpace = null;
        this.tintTransform = null;
        this.toRGBMap = null;

        base.Array = separation;
        this.alternateColorSpace =
            CheckAlternate(PDColorSpace.Create(base.Array.GetObject(ALTERNATE_CS), resources));
        this.tintTransform = PDFunction.Create(base.Array.GetObject(TINT_TRANSFORM));
        var numberOfOutputParameters = this.tintTransform.NumberOfOutputParameters;
        if (numberOfOutputParameters > 0
            && numberOfOutputParameters < this.alternateColorSpace.NumberOfComponents
        ) {
            throw new IOException(
                $"The tint transform function has less output parameters ({this.tintTransform.NumberOfOutputParameters}) than the alternate colorspace {this.alternateColorSpace.Name} ({this.alternateColorSpace.NumberOfComponents})"
            );
        }
    }

    public PDSeparation(COSArray separation) : this(separation, (PDResources)null) { }

    public override string Name => COSName.Separation.Value;

    public override int NumberOfComponents => 1;

    public override float[] GetDefaultDecode(int bitsPerComponent) {
        return new float[] { 0, 1 };
    }

    public override PDColor InitialColor => this.initialColor;

    public override float[] ToRGB(float[] value) {
        if (this.toRGBMap == null) {
            this.toRGBMap = JavaCompat.NewJavaDictionary<int, float[]>();
        }
        var key = JavaCompat.NumberIntValue(value[0] * 255);
        var retval = JavaCompat.MapGet(this.toRGBMap, key);
        if (retval != null) {
            return retval;
        }
        var altColor = this.tintTransform.Eval(value);
        retval = this.alternateColorSpace.ToRGB(altColor);
        this.toRGBMap[key] = retval;
        return retval;
    }

    public override Bitmap ToRGBImage(Raster raster) {
        if (this.alternateColorSpace is PDLab) {
            return ToRGBImage2(raster);
        } else {
            if (this.alternateColorSpace is PDICCBased) {
                var iccAlternateColorSpace = ((PDICCBased)this.alternateColorSpace).AlternateColorSpace;
                if (iccAlternateColorSpace is PDLab) {
                    return ToRGBImage2(raster);
                }
            }
        }
        var numAltComponents = this.alternateColorSpace.NumberOfComponents;
        var altRaster = DrawingHelpers.CreateBandedRaster(
            DrawingHelpers.DATA_BUFFER_TYPE_BYTE,
            raster.Width,
            raster.Height,
            numAltComponents,
            new PixelPoint(0, 0)
        );
        ConvertSamples(
            raster,
            altRaster,
            (samples) => {
                var alt = new int[numAltComponents];
                TintTransform(samples, alt);
                return alt;
            }
        );
        return this.alternateColorSpace.ToRGBImage(altRaster);
    }

    Bitmap ToRGBImage2(Raster raster) {
        var width = raster.Width;
        var height = raster.Height;
        var rgbImage = DrawingHelpers.CreateBitmap(width, height, DrawingHelpers.TYPE_INT_RGB);
        var rgbRaster = DrawingHelpers.GetRaster(rgbImage);
        ConvertSamples(
            raster,
            rgbRaster,
            (samples) => {
                samples[0] /= 255;
                var altColor = this.tintTransform.Eval(samples);
                var fltab = this.alternateColorSpace.ToRGB(altColor);
                var rgb = new int[3];
                rgb[0] = JavaCompat.NumberIntValue(fltab[0] * 255);
                rgb[1] = JavaCompat.NumberIntValue(fltab[1] * 255);
                rgb[2] = JavaCompat.NumberIntValue(fltab[2] * 255);
                return rgb;
            }
        );
        return rgbImage;
    }

    // Converts each value of a byte sample once.
    static void ConvertSamples(Raster raster, Raster output, Func<float[], int[]> convert) {
        var width = raster.Width;
        var bands = output.NumberOfBands;
        var samples = new int[width];
        var row = new int[width * bands];
        var sample = new float[1];
        var calculatedValues = new int[256][];
        for (int y = 0; y < raster.Height; y++) {
            raster.GetSamples(0, y, width, 1, 0, samples);
            for (int x = 0; x < width; x++) {
                var isByte = (uint)samples[x] <= 255;
                var converted = isByte ? calculatedValues[samples[x]] : null;
                if (converted == null) {
                    sample[0] = samples[x];
                    converted = convert(sample);
                    if (isByte) {
                        calculatedValues[samples[x]] = converted;
                    }
                }
                for (int band = 0; band < bands; band++) {
                    row[x * bands + band] = converted[band];
                }
            }
            output.SetPixels(0, y, width, 1, row);
        }
    }

    protected internal virtual void TintTransform(float[] samples, int[] alt) {
        samples[0] /= 255;
        var result = this.tintTransform.Eval(samples);
        for (int s = 0; s < alt.Length; s++) {
            alt[s] = JavaCompat.NumberIntValue(result[s] * 255);
        }
    }

    public override Bitmap ToRawImage(Raster raster) {
        return ToRawImage(raster, DrawingHelpers.GetColorSpace(ColorSpace.CS_GRAY));
    }

    public virtual PDColorSpace AlternateColorSpace {
        get => this.alternateColorSpace;
        set {
            this.alternateColorSpace = value;
            COSBase space = null;
            if (value != null) {
                space = value.COSObject;
            }
            base.Array.Set(ALTERNATE_CS, space);
        }
    }

    public virtual string ColorantName {
        get {
            var name = (COSName)base.Array.GetObject(COLORANT_NAMES);
            return name.Value;
        }
        set => base.Array.Set(1, COSName.GetPDFName(value));
    }

    public virtual void SetTintTransform(PDFunction tint) {
        this.tintTransform = tint;
        base.Array.Set(TINT_TRANSFORM, tint);
    }

    public override string ToString() {
        return $"{Name}{{\"{ColorantName}\" {this.alternateColorSpace.Name} {this.tintTransform}}}";
    }
}
