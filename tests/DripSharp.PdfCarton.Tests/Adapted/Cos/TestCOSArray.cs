// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.Runtime;
using DripSharp.Testing;
using Xunit;

namespace DripSharp.PdfCarton.Cos;

public class TestCOSArray {
    [Fact]
    public void TestCreate() {
        var cosArray = new COSArray();
        JavaAssertions.Equal(0, cosArray.Count, null);
        JavaAssertions.Throws<ArgumentException>(
            () => new COSArray((IList<ICOSObjectable>)null),
            "Constructor should have thrown an exception"
        );
        cosArray = new COSArray(JavaCompat.AsList(COSName.A, COSName.B, COSName.C));
        JavaAssertions.Equal(3, cosArray.Count, null);
        JavaAssertions.Equal(COSName.A, cosArray.Get(0), null);
        JavaAssertions.Equal(COSName.B, cosArray.Get(1), null);
        JavaAssertions.Equal(COSName.C, cosArray.Get(2), null);
    }

    [Fact]
    public void TestConvertString2COSNameAndBack() {
        var cosArray = COSArray.OfCOSNames(
            JavaCompat.AsList(COSName.A.Value, COSName.B.Value, COSName.C.Value)
        );
        JavaAssertions.Equal(3, cosArray.Count, null);
        JavaAssertions.Equal(COSName.A, cosArray.Get(0), null);
        JavaAssertions.Equal(COSName.B, cosArray.Get(1), null);
        JavaAssertions.Equal(COSName.C, cosArray.Get(2), null);
        var cosNameStringList = cosArray.ToCOSNameStringList();
        JavaAssertions.Equal(3, cosNameStringList.Count, null);
        JavaAssertions.Equal(COSName.A.Value, cosNameStringList[0], null);
        JavaAssertions.Equal(COSName.B.Value, cosNameStringList[1], null);
        JavaAssertions.Equal(COSName.C.Value, cosNameStringList[2], null);
    }

    [Fact]
    public void TestConvertString2COSStringAndBack() {
        var cosArray = COSArray.OfCOSStrings(JavaCompat.AsList("A", "B", "C"));
        JavaAssertions.Equal(3, cosArray.Count, null);
        JavaAssertions.Equal("A", cosArray.GetString(0), null);
        JavaAssertions.Equal("B", cosArray.GetString(1), null);
        JavaAssertions.Equal("C", cosArray.GetString(2), null);
        var cosStringStringList = cosArray.ToCOSStringStringList();
        JavaAssertions.Equal(3, cosStringStringList.Count, null);
        JavaAssertions.Equal("A", cosStringStringList[0], null);
        JavaAssertions.Equal("B", cosStringStringList[1], null);
        JavaAssertions.Equal("C", cosStringStringList[2], null);
    }

    [Fact]
    public void TestConvertInteger2COSStringAndBack() {
        var cosArray = COSArray.OfCOSIntegers(JavaCompat.AsList(1, 2, 3));
        JavaAssertions.Equal(3, cosArray.Count, null);
        JavaAssertions.Equal(1, cosArray.GetInt(0), null);
        JavaAssertions.Equal(2, cosArray.GetInt(1), null);
        JavaAssertions.Equal(3, cosArray.GetInt(2), null);
        var cosNumberIntegerList = JavaCompat.CastList<int?>(cosArray.ToCOSNumberIntegerList());
        JavaAssertions.Equal(3, cosNumberIntegerList.Count, null);
        JavaAssertions.Equal(1, (int)cosNumberIntegerList[0], null);
        JavaAssertions.Equal(2, (int)cosNumberIntegerList[1], null);
        JavaAssertions.Equal(3, (int)cosNumberIntegerList[2], null);
        cosArray = new COSArray(
            JavaCompat.AsList(COSInteger.Get(1), (COSInteger?)null, COSInteger.Get(3))
        );
        JavaAssertions.Equal(3, cosArray.Count, null);
        JavaAssertions.Equal(1, cosArray.GetInt(0), null);
        JavaAssertions.Null(cosArray.Get(1), null);
        JavaAssertions.Equal(3, cosArray.GetInt(2), null);
        cosNumberIntegerList = JavaCompat.CastList<int?>(cosArray.ToCOSNumberIntegerList());
        JavaAssertions.Equal(3, cosNumberIntegerList.Count, null);
        JavaAssertions.Equal(1, (int)cosNumberIntegerList[0], null);
        JavaAssertions.Null(cosNumberIntegerList[1], null);
        JavaAssertions.Equal(3, (int)cosNumberIntegerList[2], null);
    }

    [Fact]
    public void TestConvertFloat2COSStringAndBack() {
        var floatArrayStart = new float[] { 1.0F, 0.1F, 0.02F };
        var cosArray = new COSArray();
        cosArray.SetFloatArray(floatArrayStart);
        JavaAssertions.Equal(3, cosArray.Count, null);
        JavaAssertions.Equal(COSFloat.One, cosArray.Get(0), null);
        JavaAssertions.Equal(new COSFloat(0.1F), cosArray.Get(1), null);
        JavaAssertions.Equal(new COSFloat(0.02F), cosArray.Get(2), null);
        var cosNumberFloatList = JavaCompat.CastList<float?>(cosArray.ToCOSNumberFloatList());
        JavaAssertions.Equal(3, cosNumberFloatList.Count, null);
        JavaAssertions.Equal(1.0F, cosNumberFloatList[0].Value, null, (float)0);
        JavaAssertions.Equal(0.1F, cosNumberFloatList[1].Value, null, (float)0);
        JavaAssertions.Equal(0.02F, cosNumberFloatList[2].Value, null, (float)0);
        var floatArrayEnd = cosArray.ToFloatArray();
        JavaAssertions.Equal(1.0F, cosNumberFloatList[0].Value, null, (float)0);
        JavaAssertions.Equal(0.1F, cosNumberFloatList[1].Value, null, (float)0);
        JavaAssertions.Equal(0.02F, cosNumberFloatList[2].Value, null, (float)0);
        JavaAssertions.Equal(floatArrayStart, floatArrayEnd, null, (float)0);
        cosArray =
            new COSArray(JavaCompat.AsList(COSFloat.One, (COSFloat?)null, new COSFloat(0.02F)));
        JavaAssertions.Equal(3, cosArray.Count, null);
        JavaAssertions.Equal(COSFloat.One, cosArray.Get(0), null);
        JavaAssertions.Null(cosArray.Get(1), null);
        JavaAssertions.Equal(new COSFloat(0.02F), cosArray.Get(2), null);
        cosNumberFloatList = JavaCompat.CastList<float?>(cosArray.ToCOSNumberFloatList());
        JavaAssertions.Equal(3, cosNumberFloatList.Count, null);
        JavaAssertions.Equal(1.0F, cosNumberFloatList[0].Value, null, (float)0);
        JavaAssertions.Null(cosNumberFloatList[1], null);
        JavaAssertions.Equal(0.02F, cosNumberFloatList[2].Value, null, (float)0);
        floatArrayEnd = cosArray.ToFloatArray();
        JavaAssertions.Equal(new float[] { 1.0F, 0, 0.02F }, floatArrayEnd, null, (float)0);
    }

    [Fact]
    public void TestGetSetName() {
        var cosArray = new COSArray();
        cosArray.GrowToSize(3);
        cosArray.SetName(0, "A");
        cosArray.SetName(1, "B");
        cosArray.SetName(2, "C");
        JavaAssertions.Equal(3, cosArray.Count, null);
        JavaAssertions.Equal("A", cosArray.GetName(0), null);
        JavaAssertions.Equal("B", cosArray.GetName(1), null);
        JavaAssertions.Equal("C", cosArray.GetName(2), null);
        JavaAssertions.Equal("NULL", cosArray.GetName(3, "NULL"), null);
        JavaAssertions.Equal(0, cosArray.IndexOf(COSName.A), null);
        JavaAssertions.Equal(1, cosArray.IndexOf(COSName.B), null);
        JavaAssertions.Equal(2, cosArray.IndexOf(COSName.C), null);
        JavaAssertions.Equal(-1, cosArray.IndexOf(COSName.D), null);
        cosArray.SetName(1, "D");
        JavaAssertions.Equal(3, cosArray.Count, null);
        JavaAssertions.Equal("D", cosArray.GetName(1), null);
    }

    [Fact]
    public void TestGetSetInt() {
        var cosArray = new COSArray();
        cosArray.GrowToSize(3);
        cosArray.SetInt(0, 0);
        cosArray.SetInt(1, 1);
        cosArray.SetInt(2, 2);
        JavaAssertions.Equal(3, cosArray.Count, null);
        JavaAssertions.Equal(0, cosArray.GetInt(0), null);
        JavaAssertions.Equal(1, cosArray.GetInt(1), null);
        JavaAssertions.Equal(2, cosArray.GetInt(2), null);
        JavaAssertions.Equal(0, cosArray.GetInt(3, 0), null);
        JavaAssertions.Equal(0, cosArray.IndexOf(COSInteger.Get(0)), null);
        JavaAssertions.Equal(1, cosArray.IndexOf(COSInteger.Get(1)), null);
        JavaAssertions.Equal(2, cosArray.IndexOf(COSInteger.Get(2)), null);
        JavaAssertions.Equal(-1, cosArray.IndexOf(COSInteger.Get(3)), null);
        cosArray.SetInt(1, 3);
        JavaAssertions.Equal(3, cosArray.Count, null);
        JavaAssertions.Equal(3, cosArray.GetInt(1), null);
    }

    [Fact]
    public void TestGetSetString() {
        var cosArray = new COSArray();
        cosArray.GrowToSize(3);
        cosArray.SetString(0, "Test1");
        cosArray.SetString(1, "Test2");
        cosArray.SetString(2, "Test3");
        JavaAssertions.Equal(3, cosArray.Count, null);
        JavaAssertions.Equal("Test1", cosArray.GetString(0), null);
        JavaAssertions.Equal("Test2", cosArray.GetString(1), null);
        JavaAssertions.Equal("Test3", cosArray.GetString(2), null);
        JavaAssertions.Equal("NULL", cosArray.GetString(3, "NULL"), null);
        JavaAssertions.Equal(0, cosArray.IndexOf(new COSString("Test1")), null);
        JavaAssertions.Equal(1, cosArray.IndexOf(new COSString("Test2")), null);
        JavaAssertions.Equal(2, cosArray.IndexOf(new COSString("Test3")), null);
        JavaAssertions.Equal(-1, cosArray.IndexOf(new COSString("Test4")), null);
        cosArray.SetString(1, "Test4");
        JavaAssertions.Equal(3, cosArray.Count, null);
        JavaAssertions.Equal("Test4", cosArray.GetString(1), null);
    }

    [Fact]
    public void TestRemove() {
        var cosArray = COSArray.OfCOSIntegers(JavaCompat.AsList(1, 2, 3, 4, 5, 6));
        cosArray.Clear();
        JavaAssertions.Equal(0, cosArray.Count, null);
        cosArray = COSArray.OfCOSIntegers(JavaCompat.AsList(1, 2, 3, 4, 5, 6));
        JavaAssertions.Equal(COSInteger.Get(3), cosArray.Remove(2), null);
        JavaAssertions.Equal(5, cosArray.Count, null);
        JavaAssertions.Equal(1, cosArray.GetInt(0), null);
        JavaAssertions.Equal(4, cosArray.GetInt(2), null);
        JavaAssertions.True(cosArray.RemoveObject(COSInteger.Get(5)), null);
        JavaAssertions.Equal(4, cosArray.Count, null);
        JavaAssertions.Equal(1, cosArray.GetInt(0), null);
        JavaAssertions.Equal(4, cosArray.GetInt(2), null);
        JavaAssertions.Equal(6, cosArray.GetInt(3), null);
        cosArray = COSArray.OfCOSIntegers(JavaCompat.AsList(1, 2, 3, 4, 5, 6));
        cosArray.RemoveAll(JavaCompat.AsList<COSBase>(COSInteger.Get(3), COSInteger.Get(4)));
        JavaAssertions.Equal(4, cosArray.Count, null);
        JavaAssertions.Equal(2, cosArray.GetInt(1), null);
        JavaAssertions.Equal(5, cosArray.GetInt(2), null);
        cosArray = COSArray.OfCOSIntegers(JavaCompat.AsList(1, 2, 3, 4, 5, 6));
        cosArray.RetainAll(JavaCompat.AsList<COSBase>(COSInteger.Get(3), COSInteger.Get(4)));
        JavaAssertions.Equal(2, cosArray.Count, null);
        JavaAssertions.Equal(3, cosArray.GetInt(0), null);
        JavaAssertions.Equal(4, cosArray.GetInt(1), null);
    }

    [Fact]
    public void TestGrowToSize() {
        var cosArray = new COSArray();
        JavaAssertions.Equal(0, cosArray.Count, null);
        cosArray.GrowToSize(2);
        JavaAssertions.Equal(2, cosArray.Count, null);
        cosArray.GrowToSize(2, COSInteger.Get(0));
        JavaAssertions.Equal(2, cosArray.Count, null);
        cosArray.GrowToSize(4, COSInteger.Get(1));
        JavaAssertions.Equal(4, cosArray.Count, null);
        var cosNumberIntegerList = JavaCompat.CastList<int?>(cosArray.ToCOSNumberIntegerList());
        JavaAssertions.Equal(4, cosNumberIntegerList.Count, null);
        JavaAssertions.Null(cosNumberIntegerList[0], null);
        JavaAssertions.Equal(1, (int)cosNumberIntegerList[2], null);
        JavaAssertions.Equal(1, (int)cosNumberIntegerList[3], null);
    }

    [Fact]
    public void TestToList() {
        var cosArray = COSArray.OfCOSIntegers(JavaCompat.AsList(0, 1, 2, 3, 4, 5));
        var list = cosArray.ToList();
        JavaAssertions.Equal(6, list.Count, null);
        JavaAssertions.Equal(COSInteger.Get(0), list[0], null);
        JavaAssertions.Equal(COSInteger.Get(5), list[5], null);
    }
}
