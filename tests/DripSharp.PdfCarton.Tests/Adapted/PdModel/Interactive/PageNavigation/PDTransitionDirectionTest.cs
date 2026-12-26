// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
namespace DripSharp.PdfCarton.PdModel.Interactive.PageNavigation;

public class PDTransitionDirectionTest {
  internal virtual void GetCOSBase() {
    global::DripSharp.Testing.JavaAssertions.Equal(global::DripSharp.PdfCarton.Cos.COSName.None,
      global::DripSharp.PdfCarton.PdModel.Interactive.PageNavigation.PDTransitionDirection.None.GetCOSBase(),
      null);
    global::DripSharp.Testing.JavaAssertions.Equal(0,
      ((global::DripSharp.PdfCarton.Cos.COSInteger)(global::DripSharp.PdfCarton.PdModel.Interactive.PageNavigation.PDTransitionDirection.LeftToRight.GetCOSBase()!)).IntValue(),
      null);
    global::DripSharp.Testing.JavaAssertions.Equal(90,
      ((global::DripSharp.PdfCarton.Cos.COSInteger)(global::DripSharp.PdfCarton.PdModel.Interactive.PageNavigation.PDTransitionDirection.BottomToTop.GetCOSBase()!)).IntValue(),
      null);
    global::DripSharp.Testing.JavaAssertions.Equal(180,
      ((global::DripSharp.PdfCarton.Cos.COSInteger)(global::DripSharp.PdfCarton.PdModel.Interactive.PageNavigation.PDTransitionDirection.RightToLeft.GetCOSBase()!)).IntValue(),
      null);
    global::DripSharp.Testing.JavaAssertions.Equal(270,
      ((global::DripSharp.PdfCarton.Cos.COSInteger)(global::DripSharp.PdfCarton.PdModel.Interactive.PageNavigation.PDTransitionDirection.TopToBottom.GetCOSBase()!)).IntValue(),
      null);
    global::DripSharp.Testing.JavaAssertions.Equal(315,
      ((global::DripSharp.PdfCarton.Cos.COSInteger)(global::DripSharp.PdfCarton.PdModel.Interactive.PageNavigation.PDTransitionDirection.TopLeftToBottomRight.GetCOSBase()!)).IntValue(),
      null);
  }

  [Xunit.Fact]
  public void __Upstream_3193313474_b41f74a7533f81cc() {
    try {
      this.GetCOSBase();
    } finally {
    }
  }
}
