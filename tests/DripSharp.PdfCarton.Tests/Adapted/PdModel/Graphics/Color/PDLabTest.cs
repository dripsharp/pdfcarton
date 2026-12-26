// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
namespace DripSharp.PdfCarton.PdModel.Graphics.Color;

public class PDLabTest {
  internal virtual void TestLAB() {
    global::DripSharp.PdfCarton.PdModel.Graphics.Color.PDLab pdLab
      = new global::DripSharp.PdfCarton.PdModel.Graphics.Color.PDLab();
    global::DripSharp.PdfCarton.Cos.COSArray cosArray
      = (global::DripSharp.PdfCarton.Cos.COSArray)(pdLab.COSObject!);
    global::DripSharp.PdfCarton.Cos.COSDictionary dict
      = (global::DripSharp.PdfCarton.Cos.COSDictionary)(cosArray.GetObject(1)!);
    global::DripSharp.Testing.JavaAssertions.Equal("Lab", pdLab.Name, null);
    global::DripSharp.Testing.JavaAssertions.Equal(3, pdLab.NumberOfComponents, null);
    global::DripSharp.Testing.JavaAssertions.NotNull(pdLab.InitialColor, null);
    global::DripSharp.Testing.JavaAssertions.True(global::DripSharp.Runtime.JavaCompat.ArrayEquals(new float[] { 0,
        0, 0 }, pdLab.InitialColor.Components), null);
    global::DripSharp.Testing.JavaAssertions.Equal(0.0F, pdLab.BlackPoint.X, null, 0.0F);
    global::DripSharp.Testing.JavaAssertions.Equal(0.0F, pdLab.BlackPoint.Y, null, 0.0F);
    global::DripSharp.Testing.JavaAssertions.Equal(0.0F, pdLab.BlackPoint.Z, null, 0.0F);
    global::DripSharp.Testing.JavaAssertions.Equal(1.0F, pdLab.Whitepoint.X, null, 0.0F);
    global::DripSharp.Testing.JavaAssertions.Equal(1.0F, pdLab.Whitepoint.Y, null, 0.0F);
    global::DripSharp.Testing.JavaAssertions.Equal(1.0F, pdLab.Whitepoint.Z, null, 0.0F);
    global::DripSharp.Testing.JavaAssertions.Equal(-100.0F, pdLab.ARange.Min, null, 0.0F);
    global::DripSharp.Testing.JavaAssertions.Equal(100.0F, pdLab.ARange.Max, null, 0.0F);
    global::DripSharp.Testing.JavaAssertions.Equal(-100.0F, pdLab.BRange.Min, null, 0.0F);
    global::DripSharp.Testing.JavaAssertions.Equal(100.0F, pdLab.BRange.Max, null, 0.0F);
    global::DripSharp.Testing.JavaAssertions.Equal(0, dict.Size(),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "read operations should not change the size of /Lab objects"));
    dict.ToString();
    global::DripSharp.PdfCarton.PdModel.Common.PDRange pdRange
      = new global::DripSharp.PdfCarton.PdModel.Common.PDRange();
    pdRange.Min = (float)(unchecked(-1));
    pdRange.Max = (float)(2);
    pdLab.ARange = pdRange;
    pdRange = new global::DripSharp.PdfCarton.PdModel.Common.PDRange();
    pdRange.Min = (float)(3);
    pdRange.Max = (float)(4);
    pdLab.BRange = pdRange;
    global::DripSharp.Testing.JavaAssertions.Equal(-1.0F, pdLab.ARange.Min, null, 0.0F);
    global::DripSharp.Testing.JavaAssertions.Equal(2.0F, pdLab.ARange.Max, null, 0.0F);
    global::DripSharp.Testing.JavaAssertions.Equal(3.0F, pdLab.BRange.Min, null, 0.0F);
    global::DripSharp.Testing.JavaAssertions.Equal(4.0F, pdLab.BRange.Max, null, 0.0F);
    global::DripSharp.PdfCarton.PdModel.Graphics.Color.PDTristimulus pdTristimulus
      = new global::DripSharp.PdfCarton.PdModel.Graphics.Color.PDTristimulus();
    pdTristimulus.X = (float)(5);
    pdTristimulus.Y = (float)(6);
    pdTristimulus.Z = (float)(7);
    pdLab.SetWhitePoint(pdTristimulus);
    pdTristimulus = new global::DripSharp.PdfCarton.PdModel.Graphics.Color.PDTristimulus();
    pdTristimulus.X = (float)(8);
    pdTristimulus.Y = (float)(9);
    pdTristimulus.Z = (float)(10);
    pdLab.BlackPoint = pdTristimulus;
    global::DripSharp.Testing.JavaAssertions.Equal(5.0F, pdLab.Whitepoint.X, null, 0.0F);
    global::DripSharp.Testing.JavaAssertions.Equal(6.0F, pdLab.Whitepoint.Y, null, 0.0F);
    global::DripSharp.Testing.JavaAssertions.Equal(7.0F, pdLab.Whitepoint.Z, null, 0.0F);
    global::DripSharp.Testing.JavaAssertions.Equal(8.0F, pdLab.BlackPoint.X, null, 0.0F);
    global::DripSharp.Testing.JavaAssertions.Equal(9.0F, pdLab.BlackPoint.Y, null, 0.0F);
    global::DripSharp.Testing.JavaAssertions.Equal(10.0F, pdLab.BlackPoint.Z, null, 0.0F);
    global::DripSharp.Testing.JavaAssertions.True(global::DripSharp.Runtime.JavaCompat.ArrayEquals(new float[] { 0,
        0, 3 }, pdLab.InitialColor.Components), null);
  }

  [Xunit.Fact]
  public void __Upstream_0725008283_775af4aa4c8ed679() {
    try {
      this.TestLAB();
    } finally {
    }
  }
}
