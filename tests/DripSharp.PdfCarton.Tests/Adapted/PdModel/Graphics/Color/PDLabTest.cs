// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.PdModel.Graphics.Color;

public class PDLabTest {
    internal virtual void TestLAB() {
        var pdLab = new PDLab();
        var cosArray = (COSArray)pdLab.COSObject;
        var dict = (COSDictionary)cosArray.GetObject(1);
        JavaAssertions.Equal("Lab", pdLab.Name, null);
        JavaAssertions.Equal(3, pdLab.NumberOfComponents, null);
        JavaAssertions.NotNull(pdLab.InitialColor, null);
        JavaAssertions.True(
            JavaCompat.ArrayEquals(new float[] { 0, 0, 0 }, pdLab.InitialColor.Components),
            null
        );
        JavaAssertions.Equal(0.0F, pdLab.BlackPoint.X, null, 0.0F);
        JavaAssertions.Equal(0.0F, pdLab.BlackPoint.Y, null, 0.0F);
        JavaAssertions.Equal(0.0F, pdLab.BlackPoint.Z, null, 0.0F);
        JavaAssertions.Equal(1.0F, pdLab.Whitepoint.X, null, 0.0F);
        JavaAssertions.Equal(1.0F, pdLab.Whitepoint.Y, null, 0.0F);
        JavaAssertions.Equal(1.0F, pdLab.Whitepoint.Z, null, 0.0F);
        JavaAssertions.Equal(-100.0F, pdLab.ARange.Min, null, 0.0F);
        JavaAssertions.Equal(100.0F, pdLab.ARange.Max, null, 0.0F);
        JavaAssertions.Equal(-100.0F, pdLab.BRange.Min, null, 0.0F);
        JavaAssertions.Equal(100.0F, pdLab.BRange.Max, null, 0.0F);
        JavaAssertions.Equal(
            0,
            dict.Count,
            Support.TestPath("pdfbox", "read operations should not change the size of /Lab objects")
        );
        dict.ToString();
        var pdRange = new PDRange();
        pdRange.Min = -1;
        pdRange.Max = 2;
        pdLab.ARange = pdRange;
        pdRange = new PDRange();
        pdRange.Min = 3;
        pdRange.Max = 4;
        pdLab.BRange = pdRange;
        JavaAssertions.Equal(-1.0F, pdLab.ARange.Min, null, 0.0F);
        JavaAssertions.Equal(2.0F, pdLab.ARange.Max, null, 0.0F);
        JavaAssertions.Equal(3.0F, pdLab.BRange.Min, null, 0.0F);
        JavaAssertions.Equal(4.0F, pdLab.BRange.Max, null, 0.0F);
        var pdTristimulus = new PDTristimulus();
        pdTristimulus.X = 5;
        pdTristimulus.Y = 6;
        pdTristimulus.Z = 7;
        pdLab.SetWhitePoint(pdTristimulus);
        pdTristimulus = new PDTristimulus();
        pdTristimulus.X = 8;
        pdTristimulus.Y = 9;
        pdTristimulus.Z = 10;
        pdLab.BlackPoint = pdTristimulus;
        JavaAssertions.Equal(5.0F, pdLab.Whitepoint.X, null, 0.0F);
        JavaAssertions.Equal(6.0F, pdLab.Whitepoint.Y, null, 0.0F);
        JavaAssertions.Equal(7.0F, pdLab.Whitepoint.Z, null, 0.0F);
        JavaAssertions.Equal(8.0F, pdLab.BlackPoint.X, null, 0.0F);
        JavaAssertions.Equal(9.0F, pdLab.BlackPoint.Y, null, 0.0F);
        JavaAssertions.Equal(10.0F, pdLab.BlackPoint.Z, null, 0.0F);
        JavaAssertions.True(
            JavaCompat.ArrayEquals(new float[] { 0, 0, 3 }, pdLab.InitialColor.Components),
            null
        );
    }

    [Xunit.Fact]
    public void __Upstream_0725008283_775af4aa4c8ed679() {
        try {
            TestLAB();
        } finally { }
    }
}
