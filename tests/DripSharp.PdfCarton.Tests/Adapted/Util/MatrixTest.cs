// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using System.Text;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.Util;

public class MatrixTest {
    internal virtual void TestConstructionAndCopy() {
        var m1 = new Matrix();
        AssertMatrixIsPristine(m1);
        var m2 = m1.Clone();
        JavaAssertions.NotSame(m1, m2, null);
        AssertMatrixIsPristine(m2);
    }

    internal virtual void TestGetScalingFactor() {
        var m1 = new Matrix();
        JavaAssertions.Equal((float)1, m1.ScalingFactorX, null, (float)0);
        JavaAssertions.Equal((float)1, m1.ScalingFactorY, null, (float)0);
        var m2 = new Matrix(2, 4, 4, 2, 0, 0);
        JavaAssertions.Equal((float)Math.Sqrt(20), m2.ScalingFactorX, null, (float)0);
        JavaAssertions.Equal((float)Math.Sqrt(20), m2.ScalingFactorY, null, (float)0);
    }

    internal virtual void TestCreateMatrixUsingInvalidInput() {
        var createMatrix = Matrix.CreateMatrix(COSName.A);
        AssertMatrixIsPristine(createMatrix);
        var cosArray = new COSArray();
        cosArray.Add(COSName.A);
        createMatrix = Matrix.CreateMatrix(cosArray);
        AssertMatrixIsPristine(createMatrix);
        cosArray = new COSArray();
        for (int i = 0; i < 6; i++) {
            cosArray.Add(COSName.A);
        }
        createMatrix = Matrix.CreateMatrix(cosArray);
        AssertMatrixIsPristine(createMatrix);
    }

    internal virtual void TestMultiplication() {
        var const1 = new Matrix();
        var const2 = new Matrix();
        for (int x = 0; x < 3; x++) {
            for (int y = 0; y < 3; y++) {
                const1.SetValue(x, y, x + y);
                const2.SetValue(x, y, 8 + x + y);
            }
        }
        var m1MultipliedByM1 = new float[] { 5, 8, 11, 8, 14, 20, 11, 20, 29 };
        var m1MultipliedByM2 = new float[] { 29, 32, 35, 56, 62, 68, 83, 92, 101 };
        var m2MultipliedByM1 = new float[] { 29, 56, 83, 32, 62, 92, 35, 68, 101 };
        var var1 = const1.Clone();
        var var2 = const2.Clone();
        var result = var1.Multiply(var2);
        JavaAssertions.Equal(const1, var1, null);
        JavaAssertions.Equal(const2, var2, null);
        AssertMatrixValuesEqualTo(m1MultipliedByM2, result);
        result = var1.Multiply(var2);
        JavaAssertions.Equal(const1, var1, null);
        JavaAssertions.Equal(const2, var2, null);
        AssertMatrixValuesEqualTo(m1MultipliedByM2, result);
        var1 = const1.Clone();
        var2 = const2.Clone();
        var1.Concatenate(var2);
        JavaAssertions.Equal(const2, var2, null);
        AssertMatrixValuesEqualTo(m2MultipliedByM1, var1);
        var1 = const1.Clone();
        var2 = const2.Clone();
        result = Matrix.Concatenate(var1, var2);
        JavaAssertions.Equal(const1, var1, null);
        JavaAssertions.Equal(const2, var2, null);
        AssertMatrixValuesEqualTo(m2MultipliedByM1, result);
        var1 = const1.Clone();
        result = var1.Multiply(var1);
        JavaAssertions.Equal(const1, var1, null);
        AssertMatrixValuesEqualTo(m1MultipliedByM1, result);
    }

    internal virtual void TestOldMultiplication() {
        var testMatrix = new Matrix();
        for (int x = 0; x < 3; x++) {
            for (int y = 0; y < 3; y++) {
                testMatrix.SetValue(x, y, x + y);
            }
        }
        var m1 = testMatrix.Clone();
        var m2 = testMatrix.Clone();
        var product = m1.Multiply(m2);
        JavaAssertions.NotSame(m1, product, null);
        JavaAssertions.NotSame(m2, product, null);
        AssertMatrixValuesEqualTo(new float[] { 0, 1, 2, 1, 2, 3, 2, 3, 4 }, m1);
        AssertMatrixValuesEqualTo(new float[] { 0, 1, 2, 1, 2, 3, 2, 3, 4 }, m2);
        AssertMatrixValuesEqualTo(new float[] { 5, 8, 11, 8, 14, 20, 11, 20, 29 }, product);
        var retVal = m1.Multiply(m2);
        AssertMatrixValuesEqualTo(new float[] { 0, 1, 2, 1, 2, 3, 2, 3, 4 }, m1);
        AssertMatrixValuesEqualTo(new float[] { 0, 1, 2, 1, 2, 3, 2, 3, 4 }, m2);
        AssertMatrixValuesEqualTo(new float[] { 5, 8, 11, 8, 14, 20, 11, 20, 29 }, retVal);
        m1 = testMatrix.Clone();
        retVal = m1.Multiply(m1);
        AssertMatrixValuesEqualTo(new float[] { 0, 1, 2, 1, 2, 3, 2, 3, 4 }, m1);
        AssertMatrixValuesEqualTo(new float[] { 5, 8, 11, 8, 14, 20, 11, 20, 29 }, retVal);
    }

    internal virtual void TestIllegalValueNaN1() {
        var m = new Matrix();
        m.SetValue(0, 0, float.MaxValue);
        JavaAssertions.Throws<ArgumentException>(() => m.Multiply(m), null);
    }

    internal virtual void TestIllegalValueNaN2() {
        var m = new Matrix();
        m.SetValue(0, 0, float.NaN);
        JavaAssertions.Throws<ArgumentException>(() => m.Multiply(m), null);
    }

    internal virtual void TestIllegalValuePositiveInfinity() {
        var m = new Matrix();
        m.SetValue(0, 0, float.PositiveInfinity);
        JavaAssertions.Throws<ArgumentException>(() => m.Multiply(m), null);
    }

    internal virtual void TestIllegalValueNegativeInfinity() {
        var m = new Matrix();
        m.SetValue(0, 0, float.NegativeInfinity);
        JavaAssertions.Throws<ArgumentException>(() => m.Multiply(m), null);
    }

    internal virtual void TestPdfbox2872() {
        var m = new Matrix(2, 4, 5, 8, 2, 0);
        var toCOSArray = m.ToCOSArray();
        JavaAssertions.Equal(new COSFloat(2), toCOSArray.Get(0), null);
        JavaAssertions.Equal(new COSFloat(4), toCOSArray.Get(1), null);
        JavaAssertions.Equal(new COSFloat(5), toCOSArray.Get(2), null);
        JavaAssertions.Equal(new COSFloat(8), toCOSArray.Get(3), null);
        JavaAssertions.Equal(new COSFloat(2), toCOSArray.Get(4), null);
        JavaAssertions.Equal(COSFloat.Zero, toCOSArray.Get(5), null);
    }

    internal virtual void TestGetValues() {
        var m = new Matrix(2, 4, 4, 2, 15, 30);
        var values = m.Values;
        JavaAssertions.Equal((float)2, values[0][0], null, (float)0);
        JavaAssertions.Equal((float)4, values[0][1], null, (float)0);
        JavaAssertions.Equal((float)0, values[0][2], null, (float)0);
        JavaAssertions.Equal((float)4, values[1][0], null, (float)0);
        JavaAssertions.Equal((float)2, values[1][1], null, (float)0);
        JavaAssertions.Equal((float)0, values[1][2], null, (float)0);
        JavaAssertions.Equal((float)15, values[2][0], null, (float)0);
        JavaAssertions.Equal((float)30, values[2][1], null, (float)0);
        JavaAssertions.Equal((float)1, values[2][2], null, (float)0);
    }

    internal virtual void TestScaling() {
        var m = new Matrix(2, 4, 4, 2, 15, 30);
        m.Scale(2, 3);
        JavaAssertions.Equal((float)4, m.GetValue(0, 0), null, (float)0);
        JavaAssertions.Equal((float)8, m.GetValue(0, 1), null, (float)0);
        JavaAssertions.Equal((float)0, m.GetValue(0, 2), null, (float)0);
        JavaAssertions.Equal((float)12, m.GetValue(1, 0), null, (float)0);
        JavaAssertions.Equal((float)6, m.GetValue(1, 1), null, (float)0);
        JavaAssertions.Equal((float)0, m.GetValue(1, 2), null, (float)0);
        JavaAssertions.Equal((float)15, m.GetValue(2, 0), null, (float)0);
        JavaAssertions.Equal((float)30, m.GetValue(2, 1), null, (float)0);
        JavaAssertions.Equal((float)1, m.GetValue(2, 2), null, (float)0);
    }

    internal virtual void TestTranslation() {
        var m = new Matrix(2, 4, 4, 2, 15, 30);
        m.Translate(2, 3);
        JavaAssertions.Equal((float)2, m.GetValue(0, 0), null, (float)0);
        JavaAssertions.Equal((float)4, m.GetValue(0, 1), null, (float)0);
        JavaAssertions.Equal((float)0, m.GetValue(0, 2), null, (float)0);
        JavaAssertions.Equal((float)4, m.GetValue(1, 0), null, (float)0);
        JavaAssertions.Equal((float)2, m.GetValue(1, 1), null, (float)0);
        JavaAssertions.Equal((float)0, m.GetValue(1, 2), null, (float)0);
        JavaAssertions.Equal((float)31, m.GetValue(2, 0), null, (float)0);
        JavaAssertions.Equal((float)44, m.GetValue(2, 1), null, (float)0);
        JavaAssertions.Equal((float)1, m.GetValue(2, 2), null, (float)0);
    }

    void AssertMatrixIsPristine(Matrix m) {
        AssertMatrixValuesEqualTo(new float[] { 1, 0, 0, 0, 1, 0, 0, 0, 1 }, m);
    }

    void AssertMatrixValuesEqualTo(float[] values, Matrix m) {
        float delta = 1.0E-5F;
        for (int i = 0; i < values.Length; i++) {
            var row = i / 3;
            var column = i % 3;
            var failureMsg = new StringBuilder();
            failureMsg
                .Append("Incorrect value for matrix[")
                .Append(row)
                .Append(",")
                .Append(column)
                .Append("]");
            JavaAssertions.Equal(
                values[i],
                m.GetValue(row, column),
                Support.TestPath("pdfbox", failureMsg.ToString()),
                delta
            );
        }
    }

    internal virtual void TestMultiplicationPerformance() {
        var start = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        Matrix c;
        Matrix d;
        for (int i = 0; i < 100000000; i++) {
            c = new Matrix(15, 3, 235, 55, 422, 1);
            d = new Matrix(45, 345, 23, 551, 66, 832);
            c.Multiply(d);
            c.Concatenate(d);
        }
        var stop = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        JavaCompat.@out.WriteLine(
            Support.TestPath("pdfbox", $"Matrix multiplication took {stop - start}ms.")
        );
    }

    [Xunit.Fact]
    public void __Upstream_3915532777_b1d8c119ced35a85() {
        try {
            TestConstructionAndCopy();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1805110504_2c34644839910972() {
        try {
            TestCreateMatrixUsingInvalidInput();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3486695602_b11693fe84a78cf6() {
        try {
            TestGetScalingFactor();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3689389990_efdc12bf7a9c457f() {
        try {
            TestGetValues();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3999469955_e7533fcfe75f0479() {
        try {
            TestIllegalValueNaN1();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3999469956_ec534024ec9c8f46() {
        try {
            TestIllegalValueNaN2();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0374895850_e4eeef7141ae8d46() {
        try {
            TestIllegalValueNegativeInfinity();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1720450734_fbdca7c7df20725d() {
        try {
            TestIllegalValuePositiveInfinity();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1563848888_fb00ad8e9542c452() {
        try {
            TestMultiplication();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0563897115_09dca67b54182ff9() {
        try {
            TestOldMultiplication();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2286223596_3ef06332adea044a() {
        try {
            TestPdfbox2872();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3665782421_30d1c24e4204aca4() {
        try {
            TestScaling();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3942327999_1926a1c9765d87be() {
        try {
            TestTranslation();
        } finally { }
    }
}
