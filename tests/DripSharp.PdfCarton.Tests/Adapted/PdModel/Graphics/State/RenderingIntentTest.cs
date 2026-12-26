// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Tests;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.PdModel.Graphics.State;

public class RenderingIntentTest {
    internal virtual void FromStringInputNotNullOutputNotNull() {
        string value = "AbsoluteColorimetric";
        var retval = RenderingIntent.FromString(Support.TestPath("pdfbox", value));
        JavaAssertions.Equal(RenderingIntent.AbsoluteColorimetric, retval, null);
    }

    internal virtual void FromStringInputNotNullOutputNotNull2() {
        string value = "RelativeColorimetric";
        var retval = RenderingIntent.FromString(Support.TestPath("pdfbox", value));
        JavaAssertions.Equal(RenderingIntent.RelativeColorimetric, retval, null);
    }

    internal virtual void FromStringInputNotNullOutputNotNull3() {
        string value = "Perceptual";
        var retval = RenderingIntent.FromString(Support.TestPath("pdfbox", value));
        JavaAssertions.Equal(RenderingIntent.Perceptual, retval, null);
    }

    internal virtual void FromStringInputNotNullOutputNotNull4() {
        string value = "Saturation";
        var retval = RenderingIntent.FromString(Support.TestPath("pdfbox", value));
        JavaAssertions.Equal(RenderingIntent.Saturation, retval, null);
    }

    internal virtual void FromStringInputNotNullOutputNotNull5() {
        string value = "";
        var retval = RenderingIntent.FromString(Support.TestPath("pdfbox", value));
        JavaAssertions.Equal(RenderingIntent.RelativeColorimetric, retval, null);
    }

    internal virtual void StringValueOutputNotNull() {
        var objectUnderTest = RenderingIntent.AbsoluteColorimetric;
        var retval = objectUnderTest.StringValue;
        JavaAssertions.Equal("AbsoluteColorimetric", retval, null);
    }

    internal virtual void TestIsFill() {
        var objectUnderTest = RenderingMode.Fill;
        var retval = objectUnderTest.IsFill;
        JavaAssertions.Equal(true, retval, null);
    }

    [Xunit.Fact]
    public void __Upstream_1578538158_9287c60369a464ad() {
        try {
            FromStringInputNotNullOutputNotNull();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1690042692_8b6387d1846108a3() {
        try {
            FromStringInputNotNullOutputNotNull2();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1690042693_f7e36bdaa5700ffe() {
        try {
            FromStringInputNotNullOutputNotNull3();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1690042694_79d7dfa48cd2866a() {
        try {
            FromStringInputNotNullOutputNotNull4();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1690042695_12ba5d49324c4c73() {
        try {
            FromStringInputNotNullOutputNotNull5();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3406276281_3a41629263629a8f() {
        try {
            StringValueOutputNotNull();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3586706687_333dcf9199905de7() {
        try {
            TestIsFill();
        } finally { }
    }
}
