// Mechanically translated from: org/apache/pdfbox/pdmodel/graphics/color/PDCIEBasedColorSpace.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using DripSharp.PdfCarton.Drawing;

namespace DripSharp.PdfCarton.PdModel.Graphics.Color;

public abstract class PDCIEBasedColorSpace : PDColorSpace {
    public override Bitmap ToRGBImage(Raster raster) {
        return ToRGBImage(raster, ToRGB);
    }

    // Images repeat colours, so each stays converted until another one needs
    // its place in the table.
    internal static Bitmap ToRGBImage(Raster raster, Func<float[], float[]> toRGB) {
        var width = raster.Width;
        var height = raster.Height;
        var rgbImage = DrawingHelpers.CreateBitmap(width, height, DrawingHelpers.TYPE_INT_RGB);
        var rgbRaster = DrawingHelpers.GetRaster(rgbImage);
        var bands = raster.NumberOfBands;
        var samples = new int[width * bands];
        var row = new int[width * 3];
        // The samples of a colour below a 1, so that no colour is zero.
        var colors = new uint[1 << 12];
        var converted = new int[colors.Length * 3];
        var abc = new float[3];
        for (int y = 0; y < height; y++) {
            raster.GetPixels(0, y, width, 1, samples);
            for (int x = 0; x < width; x++) {
                uint color = 1;
                bool isByte = true;
                for (int band = 0; band < bands; band++) {
                    var sample = samples[x * bands + band];
                    color = color << 8 | (byte)sample;
                    isByte &= (uint)sample <= 255;
                }
                var place = (int)((color * 2654435761) >> 20);
                if (colors[place] != color || !isByte) {
                    for (int band = 0; band < bands; band++) {
                        abc[band] = samples[x * bands + band];
                        abc[band] /= 255;
                    }
                    var rgb = toRGB(abc);
                    for (int c = 0; c < 3; c++) {
                        rgb[c] *= 255;
                        converted[place * 3 + c] = (byte)(int)rgb[c];
                    }
                    colors[place] = isByte ? color : 0;
                }
                row[x * 3] = converted[place * 3];
                row[x * 3 + 1] = converted[place * 3 + 1];
                row[x * 3 + 2] = converted[place * 3 + 2];
            }
            rgbRaster.SetPixels(0, y, width, 1, row);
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
