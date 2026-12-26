// Mechanically translated from: org/apache/pdfbox/util/Matrix.java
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
using SkiaSharp;

namespace DripSharp.PdfCarton.Util;

public sealed class Matrix {
    public const int Size = 9;

    // The nine values in row order, as fields: text and graphics create a few
    // matrices per glyph, and an array would double the number of objects.
    float m0;
    float m1;
    float m2;
    float m3;
    float m4;
    float m5;
    float m6;
    float m7;
    float m8;

    public Matrix() {
        this.m0 = 1;
        this.m4 = 1;
        this.m8 = 1;
    }

    // Leaves every value at 0, for the callers that set them all.
    Matrix(bool _) { }

    Matrix(COSArray array) {
        this.m0 = ((COSNumber)array.GetObject(0)).FloatValue;
        this.m1 = ((COSNumber)array.GetObject(1)).FloatValue;
        this.m3 = ((COSNumber)array.GetObject(2)).FloatValue;
        this.m4 = ((COSNumber)array.GetObject(3)).FloatValue;
        this.m6 = ((COSNumber)array.GetObject(4)).FloatValue;
        this.m7 = ((COSNumber)array.GetObject(5)).FloatValue;
        this.m8 = 1;
    }

    public Matrix(float a, float b, float c, float d, float e, float f) {
        this.m0 = a;
        this.m1 = b;
        this.m3 = c;
        this.m4 = d;
        this.m6 = e;
        this.m7 = f;
        this.m8 = 1;
    }

    public Matrix(SKMatrix at) {
        this.m0 = at.ScaleX;
        this.m1 = at.SkewY;
        this.m3 = at.SkewX;
        this.m4 = at.ScaleY;
        this.m6 = at.TransX;
        this.m7 = at.TransY;
        this.m8 = 1;
    }

    public static Matrix CreateMatrix(COSBase @base) {
        if (@base is not COSArray) {
            return new Matrix();
        }
        var array = (COSArray)@base;
        if (array.Count < 6) {
            return new Matrix();
        }
        for (int i = 0; i < 6; ++i) {
            if (array.GetObject(i) is not COSNumber) {
                return new Matrix();
            }
        }
        return new Matrix(array);
    }

    public SKMatrix CreateAffineTransform() {
        return DrawingHelpers.AffineTransform(this.m0, this.m1, this.m3, this.m4, this.m6, this.m7);
    }

    public float GetValue(int row, int column) {
        switch (row * 3 + column) {
            case 0: return this.m0;
            case 1: return this.m1;
            case 2: return this.m2;
            case 3: return this.m3;
            case 4: return this.m4;
            case 5: return this.m5;
            case 6: return this.m6;
            case 7: return this.m7;
            case 8: return this.m8;
            default: throw new IndexOutOfRangeException();
        }
    }

    public void SetValue(int row, int column, float value) {
        switch (row * 3 + column) {
            case 0: this.m0 = value; break;
            case 1: this.m1 = value; break;
            case 2: this.m2 = value; break;
            case 3: this.m3 = value; break;
            case 4: this.m4 = value; break;
            case 5: this.m5 = value; break;
            case 6: this.m6 = value; break;
            case 7: this.m7 = value; break;
            case 8: this.m8 = value; break;
            default: throw new IndexOutOfRangeException();
        }
    }

    public float[][] Values {
        get {
            var retval = JavaCompat.NewJaggedArray<float>(3, 3);
            retval[0][0] = this.m0;
            retval[0][1] = this.m1;
            retval[0][2] = this.m2;
            retval[1][0] = this.m3;
            retval[1][1] = this.m4;
            retval[1][2] = this.m5;
            retval[2][0] = this.m6;
            retval[2][1] = this.m7;
            retval[2][2] = this.m8;
            return retval;
        }
    }

    public void Concatenate(Matrix matrix) {
        SetProduct(matrix, this);
    }

    public void Translate(Vector vector) {
        Translate(vector.X, vector.Y);
    }

    public void Translate(float tx, float ty) {
        this.m6 += tx * this.m0 + ty * this.m3;
        this.m7 += tx * this.m1 + ty * this.m4;
        this.m8 += tx * this.m2 + ty * this.m5;
        CheckFloatValues();
    }

    public void Scale(float sx, float sy) {
        this.m0 *= sx;
        this.m1 *= sx;
        this.m2 *= sx;
        this.m3 *= sy;
        this.m4 *= sy;
        this.m5 *= sy;
        CheckFloatValues();
    }

    public void Rotate(double theta) {
        Concatenate(GetRotateInstance(theta, 0, 0));
    }

    public Matrix Multiply(Matrix other) {
        var product = new Matrix(false);
        product.SetProduct(this, other);
        return product;
    }

    /// <summary>
    /// a × b × c, with the same rounding and checks as two calls of Multiply, but
    /// without the matrix in between.
    /// </summary>
    internal static Matrix Multiply(Matrix a, Matrix b, Matrix c) {
        var product = new Matrix(false);
        product.SetProduct(a, b, c);
        return product;
    }

    /// <summary>Sets this matrix, which must be none of the three, to a × b × c.</summary>
    internal void SetProduct(Matrix a, Matrix b, Matrix c) {
        SetProduct(a, b);
        SetProduct(this, c);
    }

    /// <summary>Sets every value, as the constructor with the same arguments does.</summary>
    internal void Set(float a, float b, float c, float d, float e, float f) {
        this.m0 = a;
        this.m1 = b;
        this.m2 = 0;
        this.m3 = c;
        this.m4 = d;
        this.m5 = 0;
        this.m6 = e;
        this.m7 = f;
        this.m8 = 1;
    }

    void CheckFloatValues() {
        if (!(IsFinite(this.m0)
            && IsFinite(this.m1)
            && IsFinite(this.m2)
            && IsFinite(this.m3)
            && IsFinite(this.m4)
            && IsFinite(this.m5)
            && IsFinite(this.m6)
            && IsFinite(this.m7)
            && IsFinite(this.m8)
        )) {
            throw new ArgumentException("Multiplying two matrices produces illegal values");
        }
    }

    static bool IsFinite(float value) {
        return Math.Abs(value) <= float.MaxValue;
    }

    // Sets this matrix to a × b, where either may be this matrix itself. It stays
    // as it was if the product has a value that is not finite.
    internal void SetProduct(Matrix a, Matrix b) {
        float a0 = a.m0,
            a1 = a.m1,
            a2 = a.m2,
            a3 = a.m3,
            a4 = a.m4,
            a5 = a.m5,
            a6 = a.m6,
            a7 = a.m7,
            a8 = a.m8;
        float b0 = b.m0,
            b1 = b.m1,
            b2 = b.m2,
            b3 = b.m3,
            b4 = b.m4,
            b5 = b.m5,
            b6 = b.m6,
            b7 = b.m7,
            b8 = b.m8;
        var c0 = a0 * b0 + a1 * b3 + a2 * b6;
        var c1 = a0 * b1 + a1 * b4 + a2 * b7;
        var c2 = a0 * b2 + a1 * b5 + a2 * b8;
        var c3 = a3 * b0 + a4 * b3 + a5 * b6;
        var c4 = a3 * b1 + a4 * b4 + a5 * b7;
        var c5 = a3 * b2 + a4 * b5 + a5 * b8;
        var c6 = a6 * b0 + a7 * b3 + a8 * b6;
        var c7 = a6 * b1 + a7 * b4 + a8 * b7;
        var c8 = a6 * b2 + a7 * b5 + a8 * b8;
        if (!(IsFinite(c0)
            && IsFinite(c1)
            && IsFinite(c2)
            && IsFinite(c3)
            && IsFinite(c4)
            && IsFinite(c5)
            && IsFinite(c6)
            && IsFinite(c7)
            && IsFinite(c8)
        )) {
            throw new ArgumentException("Multiplying two matrices produces illegal values");
        }
        this.m0 = c0;
        this.m1 = c1;
        this.m2 = c2;
        this.m3 = c3;
        this.m4 = c4;
        this.m5 = c5;
        this.m6 = c6;
        this.m7 = c7;
        this.m8 = c8;
    }

    public void Transform(Point2D point) {
        var x = (float)point.X;
        var y = (float)point.Y;
        var a = this.m0;
        var b = this.m1;
        var c = this.m3;
        var d = this.m4;
        var e = this.m6;
        var f = this.m7;
        point.SetLocation(x * a + y * c + e, x * b + y * d + f);
    }

    public Point2D TransformPoint(float x, float y) {
        var a = this.m0;
        var b = this.m1;
        var c = this.m3;
        var d = this.m4;
        var e = this.m6;
        var f = this.m7;
        return new Point2D(x * a + y * c + e, x * b + y * d + f);
    }

    public Vector Transform(Vector vector) {
        var a = this.m0;
        var b = this.m1;
        var c = this.m3;
        var d = this.m4;
        var e = this.m6;
        var f = this.m7;
        var x = vector.X;
        var y = vector.Y;
        return new Vector(x * a + y * c + e, x * b + y * d + f);
    }

    public static Matrix GetScaleInstance(float x, float y) {
        return new Matrix(x, 0, 0, y, 0, 0);
    }

    public static Matrix GetTranslateInstance(float x, float y) {
        return new Matrix(1, 0, 0, 1, x, y);
    }

    public static Matrix GetRotateInstance(double theta, float tx, float ty) {
        var cosTheta = (float)Math.Cos(theta);
        var sinTheta = (float)Math.Sin(theta);
        return new Matrix(cosTheta, sinTheta, -sinTheta, cosTheta, tx, ty);
    }

    public static Matrix Concatenate(Matrix a, Matrix b) {
        return b.Multiply(a);
    }

    public Matrix Clone() {
        var copy = new Matrix(false);
        copy.m0 = this.m0;
        copy.m1 = this.m1;
        copy.m2 = this.m2;
        copy.m3 = this.m3;
        copy.m4 = this.m4;
        copy.m5 = this.m5;
        copy.m6 = this.m6;
        copy.m7 = this.m7;
        copy.m8 = this.m8;
        return copy;
    }

    public float ScalingFactorX => ScalingFactor(this.m0, this.m1);

    internal static float ScalingFactor(float scale, float shear) {
        if (JavaCompat.CompareFloat(shear, 0.0F) != 0) {
            return (float)Math.Sqrt(Math.Pow(scale, 2) + Math.Pow(shear, 2));
        }
        return scale;
    }

    internal bool IsAffine => this.m2 == 0 && this.m5 == 0 && this.m8 == 1;

    public float ScalingFactorY => ScalingFactor(this.m4, this.m3);

    public float ScaleX => this.m0;

    public float ShearY => this.m1;

    public float ShearX => this.m3;

    public float ScaleY => this.m4;

    public float TranslateX => this.m6;

    public float TranslateY => this.m7;

    public COSArray ToCOSArray() {
        var array = new COSArray();
        array.Add(new COSFloat(this.m0));
        array.Add(new COSFloat(this.m1));
        array.Add(new COSFloat(this.m3));
        array.Add(new COSFloat(this.m4));
        array.Add(new COSFloat(this.m6));
        array.Add(new COSFloat(this.m7));
        return array;
    }

    public override string ToString() {
        return $"[{JavaCompat.StringValueOf(this.m0)},{JavaCompat.StringValueOf(this.m1)},{JavaCompat.StringValueOf(this.m3)},{JavaCompat.StringValueOf(this.m4)},{JavaCompat.StringValueOf(this.m6)},{JavaCompat.StringValueOf(this.m7)}]";
    }

    public override int GetHashCode() {
        return JavaCompat.ArrayHash(ToArray());
    }

    public override bool Equals(object obj) {
        if (this == obj) {
            return true;
        }
        if (obj == null) {
            return false;
        }
        if (((object)this).GetType() != obj.GetType()) {
            return false;
        }
        var other = (Matrix)obj;
        return this.m0.Equals(other.m0)
            && this.m1.Equals(other.m1)
            && this.m2.Equals(other.m2)
            && this.m3.Equals(other.m3)
            && this.m4.Equals(other.m4)
            && this.m5.Equals(other.m5)
            && this.m6.Equals(other.m6)
            && this.m7.Equals(other.m7)
            && this.m8.Equals(other.m8);
    }

    float[] ToArray() {
        return new float[] {
            this.m0,
            this.m1,
            this.m2,
            this.m3,
            this.m4,
            this.m5,
            this.m6,
            this.m7,
            this.m8,
        };
    }
}
