// Mechanically translated from: org/apache/pdfbox/pdmodel/graphics/color/PDDeviceCMYK.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.IO;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Drawing;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Graphics.Color;

public class PDDeviceCMYK : PDDeviceColorSpace {
    public static PDDeviceCMYK Instance = null;

    static PDDeviceCMYK() {
        {
            Instance = new PDDeviceCMYK();
        }
    }

    readonly PDColor initialColor;

    IccColorSpace awtColorSpace = null;

    volatile bool initDone;

    bool usePureJavaCMYKConversion;

    protected internal PDDeviceCMYK() {
        this.initialColor = new PDColor(new float[] { 0, 0, 0, 1 }, this);
        this.initDone = false;
        this.usePureJavaCMYKConversion = false;
    }

    protected internal virtual void Init() {
        if (this.initDone) {
            return;
        }
        lock (this) {
            if (this.initDone) {
                return;
            }
            var iccProfile = GetICCProfile();
            if (iccProfile == null) {
                throw new IOException("Default CMYK color profile could not be loaded");
            }
            this.awtColorSpace = new IccColorSpace(iccProfile);
            this.awtColorSpace.ToRgb(new float[] { 0, 0, 0, 0 });
            this.usePureJavaCMYKConversion = JavaCompat.GetProperty(
                    "org.apache.pdfbox.rendering.UsePureJavaCMYKConversion"
                ) != null;
            this.initDone = true;
        }
    }

    protected internal virtual IccProfile GetICCProfile() {
        string resourceName = "/org/apache/pdfbox/resources/icc/CGATS001Compat-v2-micro.icc";
        var resourceAsStream =
            JavaCompat.ClassGetResourceAsStream(typeof(PDDeviceCMYK), resourceName);
        if (resourceAsStream == null) {
            throw new IOException($"resource '{resourceName}' not found");
        }
        using (Stream @is = new BufferedStream(resourceAsStream)) {
            return DrawingHelpers.GetIccProfile(@is);
        }
    }

    public override string Name => COSName.Devicecmyk.Value;

    public override int NumberOfComponents => 4;

    public override float[] GetDefaultDecode(int bitsPerComponent) {
        return new float[] { 0, 1, 0, 1, 0, 1, 0, 1 };
    }

    public override PDColor InitialColor => this.initialColor;

    public override float[] ToRGB(float[] value) {
        Init();
        return this.awtColorSpace.ToRgb(value);
    }

    public override Bitmap ToRawImage(Raster raster) {
        return null;
    }

    public override Bitmap ToRGBImage(Raster raster) {
        Init();
        return ToRGBImageAWT(raster, this.awtColorSpace);
    }

    protected internal override Bitmap ToRGBImageAWT(Raster raster, ColorSpace colorSpace) {
        if (this.usePureJavaCMYKConversion) {
            var dest = DrawingHelpers.CreateBitmap(
                raster.Width,
                raster.Height,
                DrawingHelpers.TYPE_INT_RGB
            );
            var destCS = DrawingHelpers.GetColorModel(dest).ColorSpace;
            var destRaster = DrawingHelpers.GetRaster(dest);
            var srcValues = new float[4];
            var lastValues = new float[] { -1.0F, -1.0F, -1.0F, -1.0F };
            var destValues = new float[3];
            var startX = raster.MinX;
            var startY = raster.MinY;
            var endX = raster.Width + startX;
            var endY = raster.Height + startY;
            for (int x = startX; x < endX; x++) {
                for (int y = startY; y < endY; y++) {
                    raster.GetPixel(x, y, srcValues);
                    if (!JavaCompat.ArrayEquals(lastValues, srcValues)) {
                        lastValues[0] = srcValues[0];
                        srcValues[0] = srcValues[0] / 255.0F;
                        lastValues[1] = srcValues[1];
                        srcValues[1] = srcValues[1] / 255.0F;
                        lastValues[2] = srcValues[2];
                        srcValues[2] = srcValues[2] / 255.0F;
                        lastValues[3] = srcValues[3];
                        srcValues[3] = srcValues[3] / 255.0F;
                        destValues = destCS.FromCieXyz(colorSpace.ToCieXyz(srcValues));
                        for (int k = 0; k < destValues.Length; k++) {
                            destValues[k] = destValues[k] * 255.0F;
                        }
                    }
                    destRaster.SetPixel(x, y, destValues);
                }
            }
            return dest;
        } else {
            return base.ToRGBImageAWT(raster, colorSpace);
        }
    }
}
