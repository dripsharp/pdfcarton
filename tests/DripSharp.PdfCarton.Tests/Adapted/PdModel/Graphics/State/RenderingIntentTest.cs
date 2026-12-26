// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Tests;
using DripSharp.Testing;
using Xunit;

namespace DripSharp.PdfCarton.PdModel.Graphics.State;

public class RenderingIntentTest {
    [Fact]
    public void FromStringInputNotNullOutputNotNull() {
        string value = "AbsoluteColorimetric";
        var retval = RenderingIntent.FromString(Support.TestPath("pdfbox", value));
        JavaAssertions.Equal(RenderingIntent.AbsoluteColorimetric, retval, null);
    }

    [Fact]
    public void FromStringInputNotNullOutputNotNull2() {
        string value = "RelativeColorimetric";
        var retval = RenderingIntent.FromString(Support.TestPath("pdfbox", value));
        JavaAssertions.Equal(RenderingIntent.RelativeColorimetric, retval, null);
    }

    [Fact]
    public void FromStringInputNotNullOutputNotNull3() {
        string value = "Perceptual";
        var retval = RenderingIntent.FromString(Support.TestPath("pdfbox", value));
        JavaAssertions.Equal(RenderingIntent.Perceptual, retval, null);
    }

    [Fact]
    public void FromStringInputNotNullOutputNotNull4() {
        string value = "Saturation";
        var retval = RenderingIntent.FromString(Support.TestPath("pdfbox", value));
        JavaAssertions.Equal(RenderingIntent.Saturation, retval, null);
    }

    [Fact]
    public void FromStringInputNotNullOutputNotNull5() {
        string value = "";
        var retval = RenderingIntent.FromString(Support.TestPath("pdfbox", value));
        JavaAssertions.Equal(RenderingIntent.RelativeColorimetric, retval, null);
    }

    [Fact]
    public void StringValueOutputNotNull() {
        var objectUnderTest = RenderingIntent.AbsoluteColorimetric;
        var retval = objectUnderTest.StringValue;
        JavaAssertions.Equal("AbsoluteColorimetric", retval, null);
    }

    [Fact]
    public void TestIsFill() {
        var objectUnderTest = RenderingMode.Fill;
        var retval = objectUnderTest.IsFill;
        JavaAssertions.Equal(true, retval, null);
    }
}
