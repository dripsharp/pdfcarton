// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
namespace DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline;

public class PDOutlineItemIteratorTest {
  internal virtual void SingleItem() {
    global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem first
      = new global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem();
    global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItemIterator iterator
      = new global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItemIterator(first);
    global::DripSharp.Testing.JavaAssertions.True(iterator.HasNext(), null);
    global::DripSharp.Testing.JavaAssertions.Equal(first, iterator.Next(), null);
    global::DripSharp.Testing.JavaAssertions.False(iterator.HasNext(), null);
  }

  internal virtual void MultipleItem() {
    global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem first
      = new global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem();
    global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem second
      = new global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem();
    first.SetNextSibling(second);
    global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItemIterator iterator
      = new global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItemIterator(first);
    global::DripSharp.Testing.JavaAssertions.True(iterator.HasNext(), null);
    global::DripSharp.Testing.JavaAssertions.Equal(first, iterator.Next(), null);
    global::DripSharp.Testing.JavaAssertions.True(iterator.HasNext(), null);
    global::DripSharp.Testing.JavaAssertions.Equal(second, iterator.Next(), null);
    global::DripSharp.Testing.JavaAssertions.False(iterator.HasNext(), null);
  }

  internal virtual void RemoveUnsupported() {
    global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItemIterator pdOutlineItemIterator
      = new global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItemIterator(new global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem());
    global::DripSharp.Testing.JavaAssertions.Throws<global::System.NotSupportedException>(pdOutlineItemIterator.Remove,
      null);
  }

  internal virtual void NoChildren() {
    global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItemIterator iterator
      = new global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItemIterator((global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem)default!);
    global::DripSharp.Testing.JavaAssertions.False(iterator.HasNext(), null);
  }

  [Xunit.Fact]
  public void __Upstream_2402946371_a23b5ecc557ca56a() {
    try {
      this.MultipleItem();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_0671055584_4ea007950a9cb485() {
    try {
      this.NoChildren();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_4220720913_7c3f009233b88506() {
    try {
      this.RemoveUnsupported();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_3060797307_f419d86face2c6b4() {
    try {
      this.SingleItem();
    } finally {
    }
  }
}
