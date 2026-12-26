// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
namespace DripSharp.PdfCarton.Fonts.Ttf;

public class TrueTypeFontCollectionTest {
  internal virtual void TestNumberOfFonts() {
    byte[] payload = new byte[] { unchecked((byte)(116)), unchecked((byte)(116)),
      unchecked((byte)(99)), unchecked((byte)(102)), unchecked((byte)(0)), unchecked((byte)(0)),
      unchecked((byte)(0)), unchecked((byte)(0)), unchecked((byte)(127)),
      unchecked((byte)0xFF), unchecked((byte)0xFF), unchecked((byte)0xFF) };
    global::DripSharp.Testing.JavaAssertions.Throws<global::System.IO.IOException>(()
      => new global::DripSharp.PdfCarton.Fonts.Ttf.TrueTypeCollection(global::DripSharp.Runtime.JavaCompat.NewMemoryStream(payload)),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("fontbox",
      "Invalid number of fonts not detected!"));
  }

  [Xunit.Fact]
  public void __Upstream_2711494514_cda9d86807882708() {
    try {
      this.TestNumberOfFonts();
    } finally {
    }
  }
}
