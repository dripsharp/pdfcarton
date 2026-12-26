// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
namespace DripSharp.PdfCarton.PdModel.Interactive.Form;

public class PDDefaultAppearanceStringTest {
  private global::DripSharp.PdfCarton.PdModel.PDResources resources = null!;

  private global::DripSharp.PdfCarton.Cos.COSName fontResourceName = null!;

  private global::DripSharp.PdfCarton.PdModel.Font.PDType1Font helvetica = null!;

  internal virtual void SetUp() {
    this.resources = new global::DripSharp.PdfCarton.PdModel.PDResources();
    this.helvetica
      = new global::DripSharp.PdfCarton.PdModel.Font.PDType1Font(global::DripSharp.PdfCarton.PdModel.Font.Standard14Fonts.FontName.Helvetica);
    this.fontResourceName = this.resources.Add(this.helvetica);
  }

  internal virtual void TestParseDAString() {
    global::DripSharp.PdfCarton.Cos.COSString sampleString
      = new global::DripSharp.PdfCarton.Cos.COSString(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      global::DripSharp.Runtime.JavaCompat.Concat(global::DripSharp.Runtime.JavaCompat.Concat("/",
      this.fontResourceName.GetName()), " 12 Tf 0.019 0.305 0.627 rg")));
    global::DripSharp.PdfCarton.PdModel.Interactive.Form.PDDefaultAppearanceString defaultAppearanceString
      = new global::DripSharp.PdfCarton.PdModel.Interactive.Form.PDDefaultAppearanceString(sampleString,
      this.resources);
    global::DripSharp.Testing.JavaAssertions.Equal((double)(12),
      (double)(defaultAppearanceString.GetFontSize()), null, 0.001D);
    global::DripSharp.Testing.JavaAssertions.Equal(this.helvetica,
      defaultAppearanceString.GetFont(), null);
    global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.PdfCarton.PdModel.Graphics.Color.PDDeviceRGB.Instance,
      defaultAppearanceString.GetFontColor().GetColorSpace(), null);
    global::DripSharp.Testing.JavaAssertions.Equal(0.019D,
      (double)(defaultAppearanceString.GetFontColor().GetComponents()[0]), null, 1.0E-4D);
    global::DripSharp.Testing.JavaAssertions.Equal(0.305D,
      (double)(defaultAppearanceString.GetFontColor().GetComponents()[1]), null, 1.0E-4D);
    global::DripSharp.Testing.JavaAssertions.Equal(0.627D,
      (double)(defaultAppearanceString.GetFontColor().GetComponents()[2]), null, 1.0E-4D);
  }

  internal virtual void TestFontResourceUnavailable() {
    global::DripSharp.PdfCarton.Cos.COSString sampleString
      = new global::DripSharp.PdfCarton.Cos.COSString(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "/Helvetica 12 Tf 0.019 0.305 0.627 rg"));
    global::DripSharp.Testing.JavaAssertions.Throws<global::System.IO.IOException>(() => {
        new global::DripSharp.PdfCarton.PdModel.Interactive.Form.PDDefaultAppearanceString(sampleString,
        this.resources);
      }, null);
  }

  internal virtual void TestWrongNumberOfColorArguments() {
    global::DripSharp.PdfCarton.Cos.COSString sampleString
      = new global::DripSharp.PdfCarton.Cos.COSString(global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      "/Helvetica 12 Tf 0.305 0.627 rg"));
    global::DripSharp.Testing.JavaAssertions.Throws<global::System.IO.IOException>(() => {
        new global::DripSharp.PdfCarton.PdModel.Interactive.Form.PDDefaultAppearanceString(sampleString,
        this.resources);
      }, null);
  }

  [Xunit.Fact]
  public void __Upstream_1656175009_8e14b987e6278a50() {
    this.SetUp();
    try {
      this.TestFontResourceUnavailable();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_1496015663_f3620e6c1aef4044() {
    this.SetUp();
    try {
      this.TestParseDAString();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_3310358126_5797e154c6302317() {
    this.SetUp();
    try {
      this.TestWrongNumberOfColorArguments();
    } finally {
    }
  }
}
