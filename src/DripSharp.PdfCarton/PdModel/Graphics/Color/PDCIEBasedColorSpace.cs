// Mechanically translated from: org/apache/pdfbox/pdmodel/graphics/color/PDCIEBasedColorSpace.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Drawing;

namespace DripSharp.PdfCarton.PdModel.Graphics.Color;

public abstract class PDCIEBasedColorSpace : PDColorSpace {
    public override Bitmap ToRGBImage(Raster raster) {
        var width = raster.Width;
        var height = raster.Height;
        var rgbImage = DrawingHelpers.CreateBitmap(width, height, DrawingHelpers.TYPE_INT_RGB);
        var rgbRaster = DrawingHelpers.GetRaster(rgbImage);
        var abc = new float[3];
        for (int y = 0; y < height; y++) {
            for (int x = 0; x < width; x++) {
                raster.GetPixel(x, y, abc);
                abc[0] /= 255;
                abc[1] /= 255;
                abc[2] /= 255;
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

    public override string ToString() {
        return Name;
    }

    public PDCIEBasedColorSpace() { }
}
