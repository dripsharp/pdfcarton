// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Tests;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.PdModel;

public class PageModeTest {
    internal virtual void FromStringInputNotNullOutputNotNull() {
        string value = "FullScreen";
        var retval = PageMode.FromString(Support.TestPath("pdfbox", value));
        JavaAssertions.Equal(PageMode.FullScreen, retval, null);
    }

    internal virtual void FromStringInputNotNullOutputNotNull2() {
        string value = "UseThumbs";
        var retval = PageMode.FromString(Support.TestPath("pdfbox", value));
        JavaAssertions.Equal(PageMode.UseThumbs, retval, null);
    }

    internal virtual void FromStringInputNotNullOutputNotNull3() {
        string value = "UseOC";
        var retval = PageMode.FromString(Support.TestPath("pdfbox", value));
        JavaAssertions.Equal(PageMode.UseOptionalContent, retval, null);
    }

    internal virtual void FromStringInputNotNullOutputNotNull4() {
        string value = "UseNone";
        var retval = PageMode.FromString(Support.TestPath("pdfbox", value));
        JavaAssertions.Equal(PageMode.UseNone, retval, null);
    }

    internal virtual void FromStringInputNotNullOutputNotNull5() {
        string value = "UseAttachments";
        var retval = PageMode.FromString(Support.TestPath("pdfbox", value));
        JavaAssertions.Equal(PageMode.UseAttachments, retval, null);
    }

    internal virtual void FromStringInputNotNullOutputNotNull6() {
        string value = "UseOutlines";
        var retval = PageMode.FromString(Support.TestPath("pdfbox", value));
        JavaAssertions.Equal(PageMode.UseOutlines, retval, null);
    }

    internal virtual void FromStringInputNotNullOutputIllegalArgumentException() {
        JavaAssertions.Throws<ArgumentException>(() => PageMode.FromString(""), null);
    }

    internal virtual void FromStringInputNotNullOutputIllegalArgumentException2() {
        JavaAssertions.Throws<ArgumentException>(() => PageMode.FromString("Dulacb`ecj"), null);
    }

    internal virtual void StringValueOutputNotNull() {
        var objectUnderTest = PageMode.UseOptionalContent;
        var retval = objectUnderTest.StringValue;
        JavaAssertions.Equal("UseOC", retval, null);
    }

    [Xunit.Fact]
    public void __Upstream_3325848072_5118000add226fc5() {
        try {
            FromStringInputNotNullOutputIllegalArgumentException();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0022075178_e62d35e645ef2af8() {
        try {
            FromStringInputNotNullOutputIllegalArgumentException2();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1578538158_902b116738722e11() {
        try {
            FromStringInputNotNullOutputNotNull();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1690042692_6d390dbe3b8820a4() {
        try {
            FromStringInputNotNullOutputNotNull2();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1690042693_972f35e61ca4fde9() {
        try {
            FromStringInputNotNullOutputNotNull3();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1690042694_b3a875f44e2f847a() {
        try {
            FromStringInputNotNullOutputNotNull4();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1690042695_cdf44edaafa20436() {
        try {
            FromStringInputNotNullOutputNotNull5();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1690042696_272a83030f97bd17() {
        try {
            FromStringInputNotNullOutputNotNull6();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3406276281_116da97aa3747cc0() {
        try {
            StringValueOutputNotNull();
        } finally { }
    }
}
