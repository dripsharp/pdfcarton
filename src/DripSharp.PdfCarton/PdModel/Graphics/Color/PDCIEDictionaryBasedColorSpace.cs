// Mechanically translated from: org/apache/pdfbox/pdmodel/graphics/color/PDCIEDictionaryBasedColorSpace.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Drawing;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Graphics.Color;

public abstract class PDCIEDictionaryBasedColorSpace : PDCIEBasedColorSpace {
    protected internal readonly COSDictionary Dictionary = null;

    static readonly ColorSpace CIEXYZ = DrawingHelpers.GetColorSpace(ColorSpace.CS_CIEXYZ);

    protected internal float WpX;

    protected internal float WpY;

    protected internal float WpZ;

    protected internal PDCIEDictionaryBasedColorSpace(COSName cosName) {
        this.WpX = 1;
        this.WpY = 1;
        this.WpZ = 1;

        base.Array = new COSArray();
        this.Dictionary = new COSDictionary();
        base.Array.Add(cosName);
        base.Array.Add(this.Dictionary);
        FillWhitepointCache(Whitepoint);
    }

    protected internal PDCIEDictionaryBasedColorSpace(COSArray rgb) {
        this.WpX = 1;
        this.WpY = 1;
        this.WpZ = 1;

        base.Array = rgb;
        this.Dictionary = (COSDictionary)base.Array.GetObject(1);
        FillWhitepointCache(Whitepoint);
    }

    protected internal virtual bool IsWhitePoint => JavaCompat.CompareFloat(this.WpX, 1) == 0
        && JavaCompat.CompareFloat(this.WpY, 1) == 0
        && JavaCompat.CompareFloat(this.WpZ, 1) == 0;

    void FillWhitepointCache(PDTristimulus whitepoint) {
        this.WpX = whitepoint.X;
        this.WpY = whitepoint.Y;
        this.WpZ = whitepoint.Z;
    }

    protected internal virtual float[] ConvXYZtoRGB(float x, float y, float z) {
        if (x < 0) {
            x = 0;
        }
        if (y < 0) {
            y = 0;
        }
        if (z < 0) {
            z = 0;
        }
        return CIEXYZ.ToRgb(new float[] { x, y, z });
    }

    public PDTristimulus Whitepoint {
        get {
            var wp = this.Dictionary.GetCOSArray(COSName.WhitePoint);
            if (wp == null) {
                wp = new COSArray();
                wp.Add(COSFloat.One);
                wp.Add(COSFloat.One);
                wp.Add(COSFloat.One);
            }
            return new PDTristimulus(wp);
        }
    }

    public virtual PDTristimulus BlackPoint {
        get {
            var bp = this.Dictionary.GetCOSArray(COSName.BlackPoint);
            if (bp == null) {
                bp = new COSArray();
                bp.Add(COSFloat.Zero);
                bp.Add(COSFloat.Zero);
                bp.Add(COSFloat.Zero);
            }
            return new PDTristimulus(bp);
        }
        set => this.Dictionary.SetItem(COSName.BlackPoint, value);
    }

    public virtual void SetWhitePoint(PDTristimulus whitepoint) {
        if (whitepoint == null) {
            throw new ArgumentException("Whitepoint may not be null");
        }
        this.Dictionary.SetItem(COSName.WhitePoint, whitepoint);
        FillWhitepointCache(whitepoint);
    }
}
