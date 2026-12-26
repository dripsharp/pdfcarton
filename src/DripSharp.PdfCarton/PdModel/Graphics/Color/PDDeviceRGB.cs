// Mechanically translated from: org/apache/pdfbox/pdmodel/graphics/color/PDDeviceRGB.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Drawing;

namespace DripSharp.PdfCarton.PdModel.Graphics.Color;

public sealed class PDDeviceRGB : PDDeviceColorSpace {
    public static readonly PDDeviceRGB Instance;

    readonly PDColor initialColor;

    PDDeviceRGB() {
        this.initialColor = new PDColor(new float[] { 0, 0, 0 }, this);
    }

    public override string Name => COSName.Devicergb.Value;

    public override int NumberOfComponents => 3;

    public override float[] GetDefaultDecode(int bitsPerComponent) {
        return new float[] { 0, 1, 0, 1, 0, 1 };
    }

    public override PDColor InitialColor => this.initialColor;

    public override float[] ToRGB(float[] value) {
        return value;
    }

    public override Bitmap ToRGBImage(Raster raster) {
        var image =
            DrawingHelpers.CreateBitmap(raster.Width, raster.Height, DrawingHelpers.TYPE_INT_RGB);
        DrawingHelpers.SetImageData(image, raster);
        return image;
    }

    public override Bitmap ToRawImage(Raster raster) {
        return null;
    }

    static PDDeviceRGB() {
        Instance = new PDDeviceRGB();
    }
}
