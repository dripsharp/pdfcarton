// Mechanically translated from: org/apache/pdfbox/pdmodel/graphics/color/PDCalRGB.java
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
using DripSharp.PdfCarton.Util;

namespace DripSharp.PdfCarton.PdModel.Graphics.Color;

public class PDCalRGB : PDCIEDictionaryBasedColorSpace {
    readonly PDColor initialColor;

    public PDCalRGB() : base(COSName.Calrgb) {
        this.initialColor = new PDColor(new float[] { 0, 0, 0 }, this);
    }

    public PDCalRGB(COSArray rgb) : base(rgb) {
        this.initialColor = new PDColor(new float[] { 0, 0, 0 }, this);
    }

    public override string Name => COSName.Calrgb.Value;

    public override int NumberOfComponents => 3;

    public override float[] GetDefaultDecode(int bitsPerComponent) {
        return new float[] { 0, 1, 0, 1, 0, 1 };
    }

    public override PDColor InitialColor => this.initialColor;

    public override Bitmap ToRGBImage(Raster raster) {
        // A derived class can convert colours in another way.
        if (!IsWhitePoint || GetType() != typeof(PDCalRGB)) {
            return base.ToRGBImage(raster);
        }
        CheckArrays();
        var gamma = Gamma;
        var matrix = Matrix;
        return ToRGBImage(raster, (value) => ToRGB(value, gamma, matrix));
    }

    public override float[] ToRGB(float[] value) {
        if (IsWhitePoint) {
            CheckArrays();
            return ToRGB(value, Gamma, Matrix);
        } else {
            return new float[] { value[0], value[1], value[2] };
        }
    }

    void CheckArrays() {
        var gamma = base.Dictionary.GetCOSArray(COSName.Gamma);
        var matrix = base.Dictionary.GetCOSArray(COSName.Matrix);
        if (gamma != null
            && !(gamma.Count >= 3
                && gamma.Get(0) is COSNumber
                && gamma.Get(1) is COSNumber
                && gamma.Get(2) is COSNumber
            )
        ) {
            throw new IOException("The Gamma of a CalRGB color space must have 3 numbers");
        }
        if (matrix != null && matrix.Count < 9) {
            throw new IOException("The Matrix of a CalRGB color space must have 9 numbers");
        }
    }

    float[] ToRGB(float[] value, PDGamma gamma, float[] matrix) {
        var a = value[0];
        var b = value[1];
        var c = value[2];
        var powAR = (float)Math.Pow(a, gamma.R);
        var powBG = (float)Math.Pow(b, gamma.G);
        var powCB = (float)Math.Pow(c, gamma.B);
        var mXA = matrix[0];
        var mYA = matrix[1];
        var mZA = matrix[2];
        var mXB = matrix[3];
        var mYB = matrix[4];
        var mZB = matrix[5];
        var mXC = matrix[6];
        var mYC = matrix[7];
        var mZC = matrix[8];
        var x = mXA * powAR + mXB * powBG + mXC * powCB;
        var y = mYA * powAR + mYB * powBG + mYC * powCB;
        var z = mZA * powAR + mZB * powBG + mZC * powCB;
        return ConvXYZtoRGB(x, y, z);
    }

    public PDGamma Gamma {
        get {
            var gammaArray = base.Dictionary.GetCOSArray(COSName.Gamma);
            if (gammaArray == null) {
                gammaArray = new COSArray();
                gammaArray.Add(COSFloat.One);
                gammaArray.Add(COSFloat.One);
                gammaArray.Add(COSFloat.One);
                base.Dictionary.SetItem(COSName.Gamma, gammaArray);
            }
            return new PDGamma(gammaArray);
        }
        set {
            COSArray gammaArray = null;
            if (value != null) {
                gammaArray = value.COSArray;
            }
            base.Dictionary.SetItem(COSName.Gamma, gammaArray);
        }
    }

    public float[] Matrix {
        get {
            var matrix = base.Dictionary.GetCOSArray(COSName.Matrix);
            if (matrix == null) {
                return new float[] { 1, 0, 0, 0, 1, 0, 0, 0, 1 };
            } else {
                return matrix.ToFloatArray();
            }
        }
    }

    public void SetMatrix(Matrix matrix) {
        COSArray matrixArray = null;
        if (matrix != null) {
            var values = matrix.Values;
            matrixArray = new COSArray();
            matrixArray.Add(new COSFloat(values[0][0]));
            matrixArray.Add(new COSFloat(values[0][1]));
            matrixArray.Add(new COSFloat(values[0][2]));
            matrixArray.Add(new COSFloat(values[1][0]));
            matrixArray.Add(new COSFloat(values[1][1]));
            matrixArray.Add(new COSFloat(values[1][2]));
            matrixArray.Add(new COSFloat(values[2][0]));
            matrixArray.Add(new COSFloat(values[2][1]));
            matrixArray.Add(new COSFloat(values[2][2]));
        }
        base.Dictionary.SetItem(COSName.Matrix, matrixArray);
    }
}
