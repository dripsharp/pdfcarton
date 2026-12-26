// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
namespace DripSharp.PdfCarton.PdModel.Graphics.State;

public class RenderingIntentTest {
  internal virtual void FromStringInputNotNullOutputNotNull() {
    string value = "AbsoluteColorimetric";
    global::DripSharp.PdfCarton.PdModel.Graphics.State.RenderingIntent retval
      = global::DripSharp.PdfCarton.PdModel.Graphics.State.RenderingIntent.FromString(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      value));
    global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.PdfCarton.PdModel.Graphics.State.RenderingIntent.AbsoluteColorimetric,
      retval, null);
  }

  internal virtual void FromStringInputNotNullOutputNotNull2() {
    string value = "RelativeColorimetric";
    global::DripSharp.PdfCarton.PdModel.Graphics.State.RenderingIntent retval
      = global::DripSharp.PdfCarton.PdModel.Graphics.State.RenderingIntent.FromString(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      value));
    global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.PdfCarton.PdModel.Graphics.State.RenderingIntent.RelativeColorimetric,
      retval, null);
  }

  internal virtual void FromStringInputNotNullOutputNotNull3() {
    string value = "Perceptual";
    global::DripSharp.PdfCarton.PdModel.Graphics.State.RenderingIntent retval
      = global::DripSharp.PdfCarton.PdModel.Graphics.State.RenderingIntent.FromString(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      value));
    global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.PdfCarton.PdModel.Graphics.State.RenderingIntent.Perceptual,
      retval, null);
  }

  internal virtual void FromStringInputNotNullOutputNotNull4() {
    string value = "Saturation";
    global::DripSharp.PdfCarton.PdModel.Graphics.State.RenderingIntent retval
      = global::DripSharp.PdfCarton.PdModel.Graphics.State.RenderingIntent.FromString(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      value));
    global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.PdfCarton.PdModel.Graphics.State.RenderingIntent.Saturation,
      retval, null);
  }

  internal virtual void FromStringInputNotNullOutputNotNull5() {
    string value = "";
    global::DripSharp.PdfCarton.PdModel.Graphics.State.RenderingIntent retval
      = global::DripSharp.PdfCarton.PdModel.Graphics.State.RenderingIntent.FromString(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      value));
    global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.PdfCarton.PdModel.Graphics.State.RenderingIntent.RelativeColorimetric,
      retval, null);
  }

  internal virtual void StringValueOutputNotNull() {
    global::DripSharp.PdfCarton.PdModel.Graphics.State.RenderingIntent objectUnderTest
      = global::DripSharp.PdfCarton.PdModel.Graphics.State.RenderingIntent.AbsoluteColorimetric;
    string retval = objectUnderTest.StringValue();
    global::DripSharp.Testing.JavaAssertions.Equal("AbsoluteColorimetric", retval, null);
  }

  internal virtual void TestIsFill() {
    global::DripSharp.PdfCarton.PdModel.Graphics.State.RenderingMode objectUnderTest
      = global::DripSharp.PdfCarton.PdModel.Graphics.State.RenderingMode.Fill;
    bool retval = objectUnderTest.IsFill();
    global::DripSharp.Testing.JavaAssertions.Equal(true, retval, null);
  }

  [Xunit.Fact]
  public void __Upstream_1578538158_9287c60369a464ad() {
    try {
      this.FromStringInputNotNullOutputNotNull();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_1690042692_8b6387d1846108a3() {
    try {
      this.FromStringInputNotNullOutputNotNull2();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_1690042693_f7e36bdaa5700ffe() {
    try {
      this.FromStringInputNotNullOutputNotNull3();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_1690042694_79d7dfa48cd2866a() {
    try {
      this.FromStringInputNotNullOutputNotNull4();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_1690042695_12ba5d49324c4c73() {
    try {
      this.FromStringInputNotNullOutputNotNull5();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_3406276281_3a41629263629a8f() {
    try {
      this.StringValueOutputNotNull();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_3586706687_333dcf9199905de7() {
    try {
      this.TestIsFill();
    } finally {
    }
  }
}
