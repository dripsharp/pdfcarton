// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Tests;
using DripSharp.Testing;
using Xunit;

namespace DripSharp.PdfCarton.PdModel;

public class PageModeTest {
    [Fact]
    public void FromStringInputNotNullOutputNotNull() {
        string value = "FullScreen";
        var retval = PageMode.FromString(Support.TestPath("pdfbox", value));
        JavaAssertions.Equal(PageMode.FullScreen, retval, null);
    }

    [Fact]
    public void FromStringInputNotNullOutputNotNull2() {
        string value = "UseThumbs";
        var retval = PageMode.FromString(Support.TestPath("pdfbox", value));
        JavaAssertions.Equal(PageMode.UseThumbs, retval, null);
    }

    [Fact]
    public void FromStringInputNotNullOutputNotNull3() {
        string value = "UseOC";
        var retval = PageMode.FromString(Support.TestPath("pdfbox", value));
        JavaAssertions.Equal(PageMode.UseOptionalContent, retval, null);
    }

    [Fact]
    public void FromStringInputNotNullOutputNotNull4() {
        string value = "UseNone";
        var retval = PageMode.FromString(Support.TestPath("pdfbox", value));
        JavaAssertions.Equal(PageMode.UseNone, retval, null);
    }

    [Fact]
    public void FromStringInputNotNullOutputNotNull5() {
        string value = "UseAttachments";
        var retval = PageMode.FromString(Support.TestPath("pdfbox", value));
        JavaAssertions.Equal(PageMode.UseAttachments, retval, null);
    }

    [Fact]
    public void FromStringInputNotNullOutputNotNull6() {
        string value = "UseOutlines";
        var retval = PageMode.FromString(Support.TestPath("pdfbox", value));
        JavaAssertions.Equal(PageMode.UseOutlines, retval, null);
    }

    [Fact]
    public void FromStringInputNotNullOutputIllegalArgumentException() {
        JavaAssertions.Throws<ArgumentException>(() => PageMode.FromString(""), null);
    }

    [Fact]
    public void FromStringInputNotNullOutputIllegalArgumentException2() {
        JavaAssertions.Throws<ArgumentException>(() => PageMode.FromString("Dulacb`ecj"), null);
    }

    [Fact]
    public void StringValueOutputNotNull() {
        var objectUnderTest = PageMode.UseOptionalContent;
        var retval = objectUnderTest.StringValue;
        JavaAssertions.Equal("UseOC", retval, null);
    }
}
