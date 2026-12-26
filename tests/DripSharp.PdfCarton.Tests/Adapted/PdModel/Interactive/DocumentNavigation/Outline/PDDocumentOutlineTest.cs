// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
namespace DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline;

public class PDDocumentOutlineTest {
  internal virtual void OutlinesCountShouldNotBeNegative() {
    global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDDocumentOutline outline
      = new global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDDocumentOutline();
    global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem firstLevelChild
      = new global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem();
    outline.AddLast(firstLevelChild);
    global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem secondLevelChild
      = new global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem();
    firstLevelChild.AddLast(secondLevelChild);
    global::DripSharp.Testing.JavaAssertions.Equal(0, secondLevelChild.OpenCount, null);
    global::DripSharp.Testing.JavaAssertions.Equal(unchecked(-1), firstLevelChild.OpenCount,
      null);
    global::DripSharp.Testing.JavaAssertions.False((outline.OpenCount < 0),
      global::DripSharp.PdfCarton.Tests.Support.TestPath("pdfbox",
      global::DripSharp.Runtime.JavaCompat.Concat("Outlines count cannot be ",
      outline.OpenCount)));
  }

  internal virtual void OutlinesCount() {
    global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDDocumentOutline outline
      = new global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDDocumentOutline();
    global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem root
      = new global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem();
    outline.AddLast(root);
    global::DripSharp.Testing.JavaAssertions.Equal(1, outline.OpenCount, null);
    root.AddLast(new global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem());
    global::DripSharp.Testing.JavaAssertions.Equal(unchecked(-1), root.OpenCount, null);
    global::DripSharp.Testing.JavaAssertions.Equal(1, outline.OpenCount, null);
    root.AddLast(new global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem());
    global::DripSharp.Testing.JavaAssertions.Equal(unchecked(-2), root.OpenCount, null);
    global::DripSharp.Testing.JavaAssertions.Equal(1, outline.OpenCount, null);
    root.OpenNode();
    global::DripSharp.Testing.JavaAssertions.Equal(2, root.OpenCount, null);
    global::DripSharp.Testing.JavaAssertions.Equal(3, outline.OpenCount, null);
  }

  [Xunit.Fact]
  public void __Upstream_0258408222_d079344bdb0e9aea() {
    try {
      this.OutlinesCount();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_1084531162_52d2f24cc3f98843() {
    try {
      this.OutlinesCountShouldNotBeNegative();
    } finally {
    }
  }
}
