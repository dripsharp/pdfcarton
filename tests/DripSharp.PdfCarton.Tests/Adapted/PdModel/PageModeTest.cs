// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
namespace DripSharp.PdfCarton.PdModel;

public class PageModeTest {
  internal virtual void FromStringInputNotNullOutputNotNull() {
    string value = "FullScreen";
    global::DripSharp.PdfCarton.PdModel.PageMode retval
      = global::DripSharp.PdfCarton.PdModel.PageMode.FromString(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      value));
    global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.PdfCarton.PdModel.PageMode.FullScreen,
      retval, null);
  }

  internal virtual void FromStringInputNotNullOutputNotNull2() {
    string value = "UseThumbs";
    global::DripSharp.PdfCarton.PdModel.PageMode retval
      = global::DripSharp.PdfCarton.PdModel.PageMode.FromString(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      value));
    global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.PdfCarton.PdModel.PageMode.UseThumbs,
      retval, null);
  }

  internal virtual void FromStringInputNotNullOutputNotNull3() {
    string value = "UseOC";
    global::DripSharp.PdfCarton.PdModel.PageMode retval
      = global::DripSharp.PdfCarton.PdModel.PageMode.FromString(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      value));
    global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.PdfCarton.PdModel.PageMode.UseOptionalContent,
      retval, null);
  }

  internal virtual void FromStringInputNotNullOutputNotNull4() {
    string value = "UseNone";
    global::DripSharp.PdfCarton.PdModel.PageMode retval
      = global::DripSharp.PdfCarton.PdModel.PageMode.FromString(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      value));
    global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.PdfCarton.PdModel.PageMode.UseNone,
      retval, null);
  }

  internal virtual void FromStringInputNotNullOutputNotNull5() {
    string value = "UseAttachments";
    global::DripSharp.PdfCarton.PdModel.PageMode retval
      = global::DripSharp.PdfCarton.PdModel.PageMode.FromString(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      value));
    global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.PdfCarton.PdModel.PageMode.UseAttachments,
      retval, null);
  }

  internal virtual void FromStringInputNotNullOutputNotNull6() {
    string value = "UseOutlines";
    global::DripSharp.PdfCarton.PdModel.PageMode retval
      = global::DripSharp.PdfCarton.PdModel.PageMode.FromString(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      value));
    global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.PdfCarton.PdModel.PageMode.UseOutlines,
      retval, null);
  }

  internal virtual void FromStringInputNotNullOutputIllegalArgumentException() {
    global::DripSharp.Testing.JavaAssertions.Throws<global::System.ArgumentException>(()
      => global::DripSharp.PdfCarton.PdModel.PageMode.FromString(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "")), null);
  }

  internal virtual void FromStringInputNotNullOutputIllegalArgumentException2() {
    global::DripSharp.Testing.JavaAssertions.Throws<global::System.ArgumentException>(()
      => global::DripSharp.PdfCarton.PdModel.PageMode.FromString(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "Dulacb`ecj")), null);
  }

  internal virtual void StringValueOutputNotNull() {
    global::DripSharp.PdfCarton.PdModel.PageMode objectUnderTest
      = global::DripSharp.PdfCarton.PdModel.PageMode.UseOptionalContent;
    string retval = objectUnderTest.StringValue();
    global::DripSharp.Testing.JavaAssertions.Equal("UseOC", retval, null);
  }

  [Xunit.Fact]
  public void __Upstream_3325848072_5118000add226fc5() {
    try {
      this.FromStringInputNotNullOutputIllegalArgumentException();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_0022075178_e62d35e645ef2af8() {
    try {
      this.FromStringInputNotNullOutputIllegalArgumentException2();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_1578538158_902b116738722e11() {
    try {
      this.FromStringInputNotNullOutputNotNull();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_1690042692_6d390dbe3b8820a4() {
    try {
      this.FromStringInputNotNullOutputNotNull2();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_1690042693_972f35e61ca4fde9() {
    try {
      this.FromStringInputNotNullOutputNotNull3();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_1690042694_b3a875f44e2f847a() {
    try {
      this.FromStringInputNotNullOutputNotNull4();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_1690042695_cdf44edaafa20436() {
    try {
      this.FromStringInputNotNullOutputNotNull5();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_1690042696_272a83030f97bd17() {
    try {
      this.FromStringInputNotNullOutputNotNull6();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_3406276281_116da97aa3747cc0() {
    try {
      this.StringValueOutputNotNull();
    } finally {
    }
  }
}
