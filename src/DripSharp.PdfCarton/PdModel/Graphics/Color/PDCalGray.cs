// Mechanically translated from: org/apache/pdfbox/pdmodel/graphics/color/PDCalGray.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using DripSharp.PdfCarton.Cos;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Graphics.Color;

public sealed class PDCalGray : PDCIEDictionaryBasedColorSpace {
    readonly PDColor initialColor;

    readonly IDictionary<float, float[]> map1;

    public PDCalGray() : base(COSName.Calgray) {
        this.initialColor = new PDColor(new float[] { 0 }, this);
        this.map1 = JavaCompat.NewJavaDictionary<float, float[]>();
    }

    public PDCalGray(COSArray array) : base(array) {
        this.initialColor = new PDColor(new float[] { 0 }, this);
        this.map1 = JavaCompat.NewJavaDictionary<float, float[]>();
    }

    public override string Name => COSName.Calgray.Value;

    public override int NumberOfComponents => 1;

    public override float[] GetDefaultDecode(int bitsPerComponent) {
        return new float[] { 0, 1 };
    }

    public override PDColor InitialColor => this.initialColor;

    public override float[] ToRGB(float[] value) {
        if (IsWhitePoint) {
            var a = value[0];
            var result = JavaCompat.MapGet(this.map1, a);
            if (result != null) {
                return JavaCompat.Clone(result);
            }
            var gamma = Gamma;
            var powAG = (float)Math.Pow(a, gamma);
            result = ConvXYZtoRGB(powAG, powAG, powAG);
            this.map1[a] = JavaCompat.Clone(result);
            return result;
        } else {
            return new float[] { value[0], value[0], value[0] };
        }
    }

    public float Gamma {
        get => base.Dictionary.GetFloat(COSName.Gamma, 1.0F);
        set => base.Dictionary.SetItem(COSName.Gamma, new COSFloat(value));
    }
}
