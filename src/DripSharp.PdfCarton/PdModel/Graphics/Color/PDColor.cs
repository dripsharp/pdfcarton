// Mechanically translated from: org/apache/pdfbox/pdmodel/graphics/color/PDColor.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.PdModel.Graphics.Color;

public sealed class PDColor {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(PDColor));

    readonly float[] components = null;

    readonly COSName patternName = null;

    readonly PDColorSpace colorSpace = null;

    public PDColor(COSArray array, PDColorSpace colorSpace) {
        if (array.Count > 0 && array.Get(array.Count - 1) is COSName) {
            this.components = new float[(array.Count - 1)];
            InitComponents(array);
            var @base = array.Get(array.Count - 1);
            if (@base is COSName) {
                this.patternName = (COSName)@base;
            } else {
                LOG.LogWarning("pattern name in {Array} isn't a name, ignored", array);
                this.patternName = COSName.GetPDFName("Unknown");
            }
        } else {
            this.components = new float[array.Count];
            InitComponents(array);
            this.patternName = null;
        }
        this.colorSpace = colorSpace;
    }

    void InitComponents(COSArray array) {
        for (int i = 0; i < this.components.Length; i++) {
            var @base = array.Get(i);
            if (@base is COSNumber) {
                this.components[i] = ((COSNumber)@base).FloatValue;
            } else {
                LOG.LogWarning("color component {I} in {Array} isn't a number, ignored", i, array);
            }
        }
    }

    public PDColor(float[] components, PDColorSpace colorSpace) {
        this.components = JavaCompat.Clone(components);
        this.patternName = null;
        this.colorSpace = colorSpace;
        if (colorSpace != null && colorSpace.NumberOfComponents != components.Length) {
            LOG.LogWarning(
                "Colorspace component count {NumberOfComponents} doesn't match components length {ComponentsLength}",
                colorSpace.NumberOfComponents,
                components.Length
            );
        }
    }

    public PDColor(COSName patternName, PDColorSpace colorSpace) {
        this.components = new float[0];
        this.patternName = patternName;
        this.colorSpace = colorSpace;
    }

    public PDColor(float[] components, COSName patternName, PDColorSpace colorSpace) {
        this.components = JavaCompat.Clone(components);
        this.patternName = patternName;
        this.colorSpace = colorSpace;
        if (colorSpace is PDPattern) {
            var ucs = ((PDPattern)colorSpace).UnderlyingColorSpace;
            if (ucs != null && ucs.NumberOfComponents != components.Length) {
                LOG.LogWarning(
                    "Pattern colorspace component count {NumberOfComponents} doesn't match components length {ComponentsLength}",
                    ucs.NumberOfComponents,
                    components.Length
                );
            }
        }
    }

    public float[] Components {
        get {
            if (this.colorSpace is PDPattern || this.colorSpace == null) {
                return JavaCompat.Clone(this.components);
            }
            return JavaCompat.CopyOf(this.components, this.colorSpace.NumberOfComponents);
        }
    }

    public COSName PatternName => this.patternName;

    public bool IsPattern => this.patternName != null;

    public int ToRGB() {
        var floats = this.colorSpace.ToRGB(this.components);
        var r = JavaCompat.MathRoundFloat(floats[0] * 255);
        var g = JavaCompat.MathRoundFloat(floats[1] * 255);
        var b = JavaCompat.MathRoundFloat(floats[2] * 255);
        var rgb = r;
        rgb = (rgb << 8) + g;
        rgb = (rgb << 8) + b;
        return rgb;
    }

    public COSArray ToCOSArray() {
        var array = new COSArray();
        array.SetFloatArray(this.components);
        if (this.patternName != null) {
            array.Add(this.patternName);
        }
        return array;
    }

    public PDColorSpace ColorSpace => this.colorSpace;

    public override string ToString() {
        return $"PDColor{{components={JavaCompat.ArrayToString(this.components)}, patternName={this.patternName}, colorSpace={this.colorSpace}}}";
    }
}
