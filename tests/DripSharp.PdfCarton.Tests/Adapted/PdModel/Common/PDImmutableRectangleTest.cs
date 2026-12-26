// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
namespace DripSharp.PdfCarton.PdModel.Common;

public class PDImmutableRectangleTest {
  private global::DripSharp.PdfCarton.PdModel.Common.PDRectangle rect
    = global::DripSharp.PdfCarton.PdModel.Common.PDRectangle.A4;

  public PDImmutableRectangleTest() {}

  internal virtual void TestClass() {
    global::DripSharp.Testing.JavaAssertions.True((this.rect is global::DripSharp.PdfCarton.PdModel.Common.PDImmutableRectangle),
      null);
    global::DripSharp.Testing.JavaAssertions.True((global::DripSharp.PdfCarton.PdModel.Common.PDRectangle.A0 is global::DripSharp.PdfCarton.PdModel.Common.PDImmutableRectangle),
      null);
    global::DripSharp.Testing.JavaAssertions.True((global::DripSharp.PdfCarton.PdModel.Common.PDRectangle.A1 is global::DripSharp.PdfCarton.PdModel.Common.PDImmutableRectangle),
      null);
    global::DripSharp.Testing.JavaAssertions.True((global::DripSharp.PdfCarton.PdModel.Common.PDRectangle.A2 is global::DripSharp.PdfCarton.PdModel.Common.PDImmutableRectangle),
      null);
    global::DripSharp.Testing.JavaAssertions.True((global::DripSharp.PdfCarton.PdModel.Common.PDRectangle.A3 is global::DripSharp.PdfCarton.PdModel.Common.PDImmutableRectangle),
      null);
    global::DripSharp.Testing.JavaAssertions.True((global::DripSharp.PdfCarton.PdModel.Common.PDRectangle.A4 is global::DripSharp.PdfCarton.PdModel.Common.PDImmutableRectangle),
      null);
    global::DripSharp.Testing.JavaAssertions.True((global::DripSharp.PdfCarton.PdModel.Common.PDRectangle.A5 is global::DripSharp.PdfCarton.PdModel.Common.PDImmutableRectangle),
      null);
    global::DripSharp.Testing.JavaAssertions.True((global::DripSharp.PdfCarton.PdModel.Common.PDRectangle.A6 is global::DripSharp.PdfCarton.PdModel.Common.PDImmutableRectangle),
      null);
    global::DripSharp.Testing.JavaAssertions.True((global::DripSharp.PdfCarton.PdModel.Common.PDRectangle.Legal is global::DripSharp.PdfCarton.PdModel.Common.PDImmutableRectangle),
      null);
    global::DripSharp.Testing.JavaAssertions.True((global::DripSharp.PdfCarton.PdModel.Common.PDRectangle.Letter is global::DripSharp.PdfCarton.PdModel.Common.PDImmutableRectangle),
      null);
  }

  internal virtual void TestSetUpperRightY() {
    global::DripSharp.Testing.JavaAssertions.Throws<global::System.NotSupportedException>(()
      => this.rect.SetUpperRightY((float)(0)), null);
  }

  internal virtual void TestSetUpperRightX() {
    global::DripSharp.Testing.JavaAssertions.Throws<global::System.NotSupportedException>(()
      => this.rect.SetUpperRightX((float)(0)), null);
  }

  internal virtual void TestSetLowerLeftY() {
    global::DripSharp.Testing.JavaAssertions.Throws<global::System.NotSupportedException>(()
      => this.rect.SetLowerLeftY((float)(0)), null);
  }

  internal virtual void TestSetLowerLeftX() {
    global::DripSharp.Testing.JavaAssertions.Throws<global::System.NotSupportedException>(()
      => this.rect.SetLowerLeftX((float)(0)), null);
  }

  [Xunit.Fact]
  public void __Upstream_0941260806_447f2e36f5f4a78b() {
    try {
      this.TestClass();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_1437166912_793f4e9195418711() {
    try {
      this.TestSetLowerLeftX();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_1437166913_c79be7e11a955f41() {
    try {
      this.TestSetLowerLeftY();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_2356062318_3bc14bd967140e9a() {
    try {
      this.TestSetUpperRightX();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_2356062319_64a3276bfc72e802() {
    try {
      this.TestSetUpperRightY();
    } finally {
    }
  }
}
