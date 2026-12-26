// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
namespace DripSharp.PdfCarton.PdModel.Graphics.Color;

public class PDICCBasedTest {
  internal virtual void TestConstructor() {
    global::DripSharp.PdfCarton.PdModel.PDDocument doc
      = new global::DripSharp.PdfCarton.PdModel.PDDocument();
    global::DripSharp.PdfCarton.PdModel.Graphics.Color.PDICCBased iccBased
      = new global::DripSharp.PdfCarton.PdModel.Graphics.Color.PDICCBased(doc);
    global::DripSharp.Testing.JavaAssertions.Equal("ICCBased", iccBased.GetName(), null);
    global::DripSharp.Testing.JavaAssertions.NotNull(iccBased.GetPDStream(), null);
  }

  [Xunit.Fact]
  public void __Upstream_4194569224_6eb6955ea3260368() {
    try {
      this.TestConstructor();
    } finally {
    }
  }
}
