// Mechanically translated from: org/apache/pdfbox/pdmodel/graphics/color/PDDeviceGray.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Drawing;

namespace DripSharp.PdfCarton.PdModel.Graphics.Color;

public sealed class PDDeviceGray : PDDeviceColorSpace {
    public static readonly PDDeviceGray Instance;

    readonly PDColor initialColor;

    PDDeviceGray() {
        this.initialColor = new PDColor(new float[] { 0 }, this);
    }

    public override string Name => COSName.Devicegray.Value;

    public override int NumberOfComponents => 1;

    public override float[] GetDefaultDecode(int bitsPerComponent) {
        return new float[] { 0, 1 };
    }

    public override PDColor InitialColor => this.initialColor;

    public override float[] ToRGB(float[] value) {
        return new float[] { value[0], value[0], value[0] };
    }

    public override Bitmap ToRawImage(Raster raster) {
        return null;
    }

    public override Bitmap ToRGBImage(Raster raster) {
        var width = raster.Width;
        var height = raster.Height;
        var image = DrawingHelpers.CreateBitmap(width, height, DrawingHelpers.TYPE_INT_RGB);
        var dstRaster = DrawingHelpers.GetRaster(image);
        var gray = new int[width];
        var rgb = new int[checked(width * 3)];
        for (int y = 0; y < height; y++) {
            raster.GetPixels(0, y, width, 1, gray);
            for (int x = 0; x < width; x++) {
                rgb[x * 3] = gray[x];
                rgb[x * 3 + 1] = gray[x];
                rgb[x * 3 + 2] = gray[x];
            }
            dstRaster.SetPixels(0, y, width, 1, rgb);
        }
        return image;
    }

    static PDDeviceGray() {
        Instance = new PDDeviceGray();
    }
}
