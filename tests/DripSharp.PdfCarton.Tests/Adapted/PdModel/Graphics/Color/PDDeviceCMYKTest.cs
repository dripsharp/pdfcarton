// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
namespace DripSharp.PdfCarton.PdModel.Graphics.Color;

public class PDDeviceCMYKTest {
  internal virtual void TestCMYK() {
    global::DripSharp.PdfCarton.PdModel.Graphics.Color.PDDeviceCMYK.Instance
      = new global::DripSharp.PdfCarton.PdModel.Graphics.Color.PDDeviceCMYKTest.CustomDeviceCMYK();
  }

  internal class CustomDeviceCMYK
  : global::DripSharp.PdfCarton.PdModel.Graphics.Color.PDDeviceCMYK {
    protected internal CustomDeviceCMYK() {}

    static CustomDeviceCMYK() {
      global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::DripSharp.PdfCarton.PdModel.Graphics.Color.PDDeviceCMYK).TypeHandle);
    }
  }

  internal virtual void TestPDFBox5787() {
    global::DripSharp.PdfCarton.Drawing.ColorConvertOp colorConvertOp
      = new global::DripSharp.PdfCarton.Drawing.ColorConvertOp();
    string resourceName = "/org/apache/pdfbox/resources/icc/CGATS001Compat-v2-micro.icc";
    global::DripSharp.PdfCarton.Drawing.IccProfile iccProfile; {
      global::System.IO.Stream @is
        = new global::System.IO.BufferedStream(global::DripSharp.PdfCarton.Tests.Support.ResourceStream(typeof(global::DripSharp.PdfCarton.PdModel.Graphics.Color.PDDeviceCMYK),
        global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox", resourceName)));
      global::System.Exception __dripsharpPrimary_68_26_0 = null!;
      try {
        iccProfile = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.GetIccProfile(@is);
      } catch (global::System.Exception __dripsharpCaught_68_26_0) {
        __dripsharpPrimary_68_26_0 = __dripsharpCaught_68_26_0;
        throw;
      } finally {
        global::DripSharp.Runtime.JavaCompat.CloseResource(@is, __dripsharpPrimary_68_26_0);
      }
    }
    global::DripSharp.PdfCarton.Drawing.IccColorSpace icc_ColorSpace
      = new global::DripSharp.PdfCarton.Drawing.IccColorSpace(iccProfile);
    global::DripSharp.PdfCarton.Drawing.Raster raster
      = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.CreateInterleavedRaster(global::DripSharp.PdfCarton.Drawing.DrawingHelpers.DATA_BUFFER_TYPE_BYTE,
      1, 1, 4, new global::DripSharp.PdfCarton.Drawing.PixelPoint(0, 0));
    global::DripSharp.PdfCarton.Drawing.ColorModel colorModel
      = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.ComponentColorModel(icc_ColorSpace, false,
      false, global::DripSharp.PdfCarton.Drawing.Transparency.OPAQUE,
      raster.GetDataBuffer().DataType);
    global::DripSharp.PdfCarton.Drawing.Bitmap src
      = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.CreateImage(colorModel, raster, false,
      (global::DripSharp.Runtime.JavaHashtable<object, object>)default!);
    global::DripSharp.PdfCarton.Drawing.Bitmap dest
      = global::DripSharp.PdfCarton.Drawing.DrawingHelpers.CreateBitmap(raster.Width, raster.Height,
      global::DripSharp.PdfCarton.Drawing.DrawingHelpers.TYPE_INT_RGB);
    colorConvertOp.Filter(src, dest);
  }

  [Xunit.Fact]
  public void __Upstream_1000164494_7fdd74d09b1673b7() {
    try {
      this.TestCMYK();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_1724610124_9988fdc18da1742f() {
    try {
      this.TestPDFBox5787();
    } finally {
    }
  }
}
