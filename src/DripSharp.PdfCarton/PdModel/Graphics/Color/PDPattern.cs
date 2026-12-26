// Mechanically translated from: org/apache/pdfbox/pdmodel/graphics/color/PDPattern.java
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
using DripSharp.PdfCarton.PdModel.Graphics.Pattern;

namespace DripSharp.PdfCarton.PdModel.Graphics.Color;

public sealed class PDPattern : PDSpecialColorSpace {
    static readonly PDColor EMPTY_PATTERN = new PDColor(new float[] { }, (PDColorSpace)null);

    readonly PDResources resources = null;

    PDColorSpace underlyingColorSpace = null;

    public PDPattern(PDResources resources) {
        this.resources = resources;
        base.Array = new COSArray();
        base.Array.Add(COSName.Pattern);
    }

    public PDPattern(PDResources resources, PDColorSpace colorSpace) {
        this.resources = resources;
        this.underlyingColorSpace = colorSpace;
        base.Array = new COSArray();
        base.Array.Add(COSName.Pattern);
        base.Array.Add(colorSpace);
    }

    public override string Name => COSName.Pattern.Value;

    public override int NumberOfComponents {
        get { throw new NotSupportedException(); }
    }

    public override float[] GetDefaultDecode(int bitsPerComponent) {
        throw new NotSupportedException();
    }

    public override PDColor InitialColor => EMPTY_PATTERN;

    public override float[] ToRGB(float[] value) {
        throw new NotSupportedException();
    }

    public override Bitmap ToRGBImage(Raster raster) {
        throw new NotSupportedException();
    }

    public override Bitmap ToRawImage(Raster raster) {
        throw new NotSupportedException();
    }

    public PDAbstractPattern GetPattern(PDColor color) {
        var pattern = this.resources.GetPattern(color.PatternName);
        if (pattern == null) {
            throw new IOException($"pattern {color.PatternName} was not found");
        } else {
            return pattern;
        }
    }

    public PDColorSpace UnderlyingColorSpace => this.underlyingColorSpace;

    public override string ToString() {
        return "Pattern";
    }
}
