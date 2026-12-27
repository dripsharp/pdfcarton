// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using Xunit;

namespace DripSharp.PdfCarton.PdModel.Graphics.Color;

public class PDDeviceCMYKTest {
    [Fact]
    public void TestCMYK() {
        PDDeviceCMYK.Instance = new CustomDeviceCMYK();
    }

    internal class CustomDeviceCMYK : PDDeviceCMYK {
        protected internal CustomDeviceCMYK() { }
    }

    [Fact]
    public void TestPDFBox5787() {
        var colorConvertOp = new ColorConvertOp();
        string resourceName = "/org/apache/pdfbox/resources/icc/CGATS001Compat-v2-micro.icc";
        IccProfile iccProfile;
        using (Stream @is = new BufferedStream(
            Support.ResourceStream(
                typeof(PDDeviceCMYK),
                Support.TestPath("pdfbox", resourceName)
            )
        )) {
            iccProfile = DrawingHelpers.GetIccProfile(@is);
        }
        var icc_ColorSpace = new IccColorSpace(iccProfile);
        var raster = DrawingHelpers.CreateInterleavedRaster(
            DrawingHelpers.DATA_BUFFER_TYPE_BYTE,
            1,
            1,
            4,
            new PixelPoint(0, 0)
        );
        var colorModel = DrawingHelpers.ComponentColorModel(
            icc_ColorSpace,
            false,
            false,
            Transparency.OPAQUE,
            raster.DataBuffer.DataType
        );
        var src = DrawingHelpers.CreateImage(
            colorModel,
            raster,
            false,
            (JavaHashtable<object, object>)null
        );
        var dest =
            DrawingHelpers.CreateBitmap(raster.Width, raster.Height, DrawingHelpers.TYPE_INT_RGB);
        colorConvertOp.Filter(src, dest);
    }
}
