// Mechanically translated from: org/apache/pdfbox/pdmodel/graphics/color/PDJPXColorSpace.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Drawing;

namespace DripSharp.PdfCarton.PdModel.Graphics.Color;

public sealed class PDJPXColorSpace : PDColorSpace {
    readonly ColorSpace awtColorSpace = null;

    public PDJPXColorSpace(ColorSpace colorSpace) {
        this.awtColorSpace = colorSpace;
    }

    public override string Name => "JPX";

    public override int NumberOfComponents => this.awtColorSpace.NumberOfComponents;

    public override float[] GetDefaultDecode(int bitsPerComponent) {
        var n = NumberOfComponents;
        var decode = new float[(n * 2)];
        for (int i = 0; i < n; i++) {
            decode[i * 2] = this.awtColorSpace.GetMinValue(i);
            decode[i * 2 + 1] = this.awtColorSpace.GetMaxValue(i);
        }
        return decode;
    }

    public override PDColor InitialColor {
        get { throw new NotSupportedException("JPX color spaces don't support drawing"); }
    }

    public override float[] ToRGB(float[] value) {
        return this.awtColorSpace.ToRgb(value);
    }

    public override Bitmap ToRGBImage(Raster raster) {
        return ToRGBImageAWT(raster, this.awtColorSpace);
    }

    public override Bitmap ToRawImage(Raster raster) {
        return ToRawImage(raster, this.awtColorSpace);
    }

    public override COSBase COSObject {
        get { throw new NotSupportedException("JPX color spaces don't have COS objects"); }
    }
}
