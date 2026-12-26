// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
namespace DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline;

public class PDOutlineNodeTest {
  private global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem root
    = null!;

  internal virtual void SetUp() {
    this.root
      = new global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem();
  }

  internal virtual void GetParent() {
    global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem child
      = new global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem();
    this.root.AddLast(child);
    global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDDocumentOutline outline
      = new global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDDocumentOutline();
    outline.AddLast(this.root);
    global::DripSharp.Testing.JavaAssertions.Null(outline.GetParent(), null);
    global::DripSharp.Testing.JavaAssertions.Equal(outline, this.root.GetParent(), null);
    global::DripSharp.Testing.JavaAssertions.Equal(this.root, child.GetParent(), null);
  }

  internal virtual void NullLastChild() {
    global::DripSharp.Testing.JavaAssertions.Null(this.root.GetLastChild(), null);
  }

  internal virtual void NullFirstChild() {
    global::DripSharp.Testing.JavaAssertions.Null(this.root.GetFirstChild(), null);
  }

  internal virtual void OpenAlreadyOpenedRootNode() {
    global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem child
      = new global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem();
    global::DripSharp.Testing.JavaAssertions.Equal(0, this.root.GetOpenCount(), null);
    this.root.AddLast(child);
    this.root.OpenNode();
    global::DripSharp.Testing.JavaAssertions.True(this.root.IsNodeOpen(), null);
    global::DripSharp.Testing.JavaAssertions.Equal(1, this.root.GetOpenCount(), null);
    this.root.OpenNode();
    global::DripSharp.Testing.JavaAssertions.True(this.root.IsNodeOpen(), null);
    global::DripSharp.Testing.JavaAssertions.Equal(1, this.root.GetOpenCount(), null);
  }

  internal virtual void CloseAlreadyClosedRootNode() {
    global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem child
      = new global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem();
    global::DripSharp.Testing.JavaAssertions.Equal(0, this.root.GetOpenCount(), null);
    this.root.AddLast(child);
    this.root.OpenNode();
    this.root.CloseNode();
    global::DripSharp.Testing.JavaAssertions.False(this.root.IsNodeOpen(), null);
    global::DripSharp.Testing.JavaAssertions.Equal(unchecked(-1), this.root.GetOpenCount(), null);
    this.root.CloseNode();
    global::DripSharp.Testing.JavaAssertions.False(this.root.IsNodeOpen(), null);
    global::DripSharp.Testing.JavaAssertions.Equal(unchecked(-1), this.root.GetOpenCount(), null);
  }

  internal virtual void OpenLeaf() {
    global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem child
      = new global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem();
    this.root.AddLast(child);
    child.OpenNode();
    global::DripSharp.Testing.JavaAssertions.False(child.IsNodeOpen(), null);
  }

  internal virtual void NodeClosedByDefault() {
    global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem child
      = new global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem();
    this.root.AddLast(child);
    global::DripSharp.Testing.JavaAssertions.False(this.root.IsNodeOpen(), null);
    global::DripSharp.Testing.JavaAssertions.Equal(unchecked(-1), this.root.GetOpenCount(), null);
  }

  internal virtual void CloseNodeWithOpendParent() {
    global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem child
      = new global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem();
    child.AddLast(new global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem());
    child.AddLast(new global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem());
    child.OpenNode();
    this.root.AddLast(child);
    this.root.OpenNode();
    global::DripSharp.Testing.JavaAssertions.Equal(3, this.root.GetOpenCount(), null);
    global::DripSharp.Testing.JavaAssertions.Equal(2, child.GetOpenCount(), null);
    child.CloseNode();
    global::DripSharp.Testing.JavaAssertions.Equal(1, this.root.GetOpenCount(), null);
    global::DripSharp.Testing.JavaAssertions.Equal(unchecked(-2), child.GetOpenCount(), null);
  }

  internal virtual void CloseNodeWithClosedParent() {
    global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem child
      = new global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem();
    child.AddLast(new global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem());
    child.AddLast(new global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem());
    child.OpenNode();
    this.root.AddLast(child);
    global::DripSharp.Testing.JavaAssertions.Equal(unchecked(-3), this.root.GetOpenCount(), null);
    global::DripSharp.Testing.JavaAssertions.Equal(2, child.GetOpenCount(), null);
    child.CloseNode();
    global::DripSharp.Testing.JavaAssertions.Equal(unchecked(-1), this.root.GetOpenCount(), null);
    global::DripSharp.Testing.JavaAssertions.Equal(unchecked(-2), child.GetOpenCount(), null);
  }

  internal virtual void OpenNodeWithOpendParent() {
    global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem child
      = new global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem();
    child.AddLast(new global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem());
    child.AddLast(new global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem());
    this.root.AddLast(child);
    this.root.OpenNode();
    global::DripSharp.Testing.JavaAssertions.Equal(1, this.root.GetOpenCount(), null);
    global::DripSharp.Testing.JavaAssertions.Equal(unchecked(-2), child.GetOpenCount(), null);
    child.OpenNode();
    global::DripSharp.Testing.JavaAssertions.Equal(3, this.root.GetOpenCount(), null);
    global::DripSharp.Testing.JavaAssertions.Equal(2, child.GetOpenCount(), null);
  }

  internal virtual void OpenNodeWithClosedParent() {
    global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem child
      = new global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem();
    child.AddLast(new global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem());
    child.AddLast(new global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem());
    this.root.AddLast(child);
    global::DripSharp.Testing.JavaAssertions.Equal(unchecked(-1), this.root.GetOpenCount(), null);
    global::DripSharp.Testing.JavaAssertions.Equal(unchecked(-2), child.GetOpenCount(), null);
    child.OpenNode();
    global::DripSharp.Testing.JavaAssertions.Equal(unchecked(-3), this.root.GetOpenCount(), null);
    global::DripSharp.Testing.JavaAssertions.Equal(2, child.GetOpenCount(), null);
  }

  internal virtual void AddLastSingleChild() {
    global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem child
      = new global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem();
    this.root.AddLast(child);
    global::DripSharp.Testing.JavaAssertions.Equal(child, this.root.GetFirstChild(), null);
    global::DripSharp.Testing.JavaAssertions.Equal(child, this.root.GetLastChild(), null);
  }

  internal virtual void AddFirstSingleChild() {
    global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem child
      = new global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem();
    this.root.AddFirst(child);
    global::DripSharp.Testing.JavaAssertions.Equal(child, this.root.GetFirstChild(), null);
    global::DripSharp.Testing.JavaAssertions.Equal(child, this.root.GetLastChild(), null);
  }

  internal virtual void AddLastOpenChildToOpenParent() {
    global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem child
      = new global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem();
    child.AddLast(new global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem());
    child.AddLast(new global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem());
    child.OpenNode();
    this.root.AddLast(new global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem());
    this.root.OpenNode();
    global::DripSharp.Testing.JavaAssertions.Equal(1, this.root.GetOpenCount(), null);
    global::DripSharp.Testing.JavaAssertions.Equal(2, child.GetOpenCount(), null);
    this.root.AddLast(child);
    global::DripSharp.Testing.JavaAssertions.NotEqual(child, this.root.GetFirstChild(), null);
    global::DripSharp.Testing.JavaAssertions.Equal(child, this.root.GetLastChild(), null);
    global::DripSharp.Testing.JavaAssertions.Equal(4, this.root.GetOpenCount(), null);
  }

  internal virtual void AddFirstOpenChildToOpenParent() {
    global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem child
      = new global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem();
    child.AddFirst(new global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem());
    child.AddFirst(new global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem());
    child.OpenNode();
    this.root.AddFirst(new global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem());
    this.root.OpenNode();
    global::DripSharp.Testing.JavaAssertions.Equal(1, this.root.GetOpenCount(), null);
    global::DripSharp.Testing.JavaAssertions.Equal(2, child.GetOpenCount(), null);
    this.root.AddFirst(child);
    global::DripSharp.Testing.JavaAssertions.NotEqual(child, this.root.GetLastChild(), null);
    global::DripSharp.Testing.JavaAssertions.Equal(child, this.root.GetFirstChild(), null);
    global::DripSharp.Testing.JavaAssertions.Equal(4, this.root.GetOpenCount(), null);
  }

  internal virtual void AddLastOpenChildToClosedParent() {
    global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem child
      = new global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem();
    child.AddLast(new global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem());
    child.AddLast(new global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem());
    child.OpenNode();
    this.root.AddLast(new global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem());
    global::DripSharp.Testing.JavaAssertions.Equal(unchecked(-1), this.root.GetOpenCount(), null);
    global::DripSharp.Testing.JavaAssertions.Equal(2, child.GetOpenCount(), null);
    this.root.AddLast(child);
    global::DripSharp.Testing.JavaAssertions.NotEqual(child, this.root.GetFirstChild(), null);
    global::DripSharp.Testing.JavaAssertions.Equal(child, this.root.GetLastChild(), null);
    global::DripSharp.Testing.JavaAssertions.Equal(unchecked(-4), this.root.GetOpenCount(), null);
  }

  internal virtual void AddFirstOpenChildToClosedParent() {
    global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem child
      = new global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem();
    child.AddFirst(new global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem());
    child.AddFirst(new global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem());
    child.OpenNode();
    this.root.AddFirst(new global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem());
    global::DripSharp.Testing.JavaAssertions.Equal(unchecked(-1), this.root.GetOpenCount(), null);
    global::DripSharp.Testing.JavaAssertions.Equal(2, child.GetOpenCount(), null);
    this.root.AddFirst(child);
    global::DripSharp.Testing.JavaAssertions.NotEqual(child, this.root.GetLastChild(), null);
    global::DripSharp.Testing.JavaAssertions.Equal(child, this.root.GetFirstChild(), null);
    global::DripSharp.Testing.JavaAssertions.Equal(unchecked(-4), this.root.GetOpenCount(), null);
  }

  internal virtual void AddLastClosedChildToOpenParent() {
    global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem child
      = new global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem();
    child.AddLast(new global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem());
    child.AddLast(new global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem());
    this.root.AddLast(new global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem());
    this.root.OpenNode();
    global::DripSharp.Testing.JavaAssertions.Equal(1, this.root.GetOpenCount(), null);
    global::DripSharp.Testing.JavaAssertions.Equal(unchecked(-2), child.GetOpenCount(), null);
    this.root.AddLast(child);
    global::DripSharp.Testing.JavaAssertions.NotEqual(child, this.root.GetFirstChild(), null);
    global::DripSharp.Testing.JavaAssertions.Equal(child, this.root.GetLastChild(), null);
    global::DripSharp.Testing.JavaAssertions.Equal(2, this.root.GetOpenCount(), null);
  }

  internal virtual void AddFirstClosedChildToOpenParent() {
    global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem child
      = new global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem();
    child.AddFirst(new global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem());
    child.AddFirst(new global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem());
    this.root.AddFirst(new global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem());
    this.root.OpenNode();
    global::DripSharp.Testing.JavaAssertions.Equal(1, this.root.GetOpenCount(), null);
    global::DripSharp.Testing.JavaAssertions.Equal(unchecked(-2), child.GetOpenCount(), null);
    this.root.AddFirst(child);
    global::DripSharp.Testing.JavaAssertions.NotEqual(child, this.root.GetLastChild(), null);
    global::DripSharp.Testing.JavaAssertions.Equal(child, this.root.GetFirstChild(), null);
    global::DripSharp.Testing.JavaAssertions.Equal(2, this.root.GetOpenCount(), null);
  }

  internal virtual void AddLastClosedChildToClosedParent() {
    global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem child
      = new global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem();
    child.AddLast(new global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem());
    child.AddLast(new global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem());
    this.root.AddLast(new global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem());
    global::DripSharp.Testing.JavaAssertions.Equal(unchecked(-1), this.root.GetOpenCount(), null);
    global::DripSharp.Testing.JavaAssertions.Equal(unchecked(-2), child.GetOpenCount(), null);
    this.root.AddLast(child);
    global::DripSharp.Testing.JavaAssertions.NotEqual(child, this.root.GetFirstChild(), null);
    global::DripSharp.Testing.JavaAssertions.Equal(child, this.root.GetLastChild(), null);
    global::DripSharp.Testing.JavaAssertions.Equal(unchecked(-2), this.root.GetOpenCount(), null);
  }

  internal virtual void AddFirstClosedChildToClosedParent() {
    global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem child
      = new global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem();
    child.AddFirst(new global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem());
    child.AddFirst(new global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem());
    this.root.AddFirst(new global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem());
    global::DripSharp.Testing.JavaAssertions.Equal(unchecked(-1), this.root.GetOpenCount(), null);
    global::DripSharp.Testing.JavaAssertions.Equal(unchecked(-2), child.GetOpenCount(), null);
    this.root.AddFirst(child);
    global::DripSharp.Testing.JavaAssertions.NotEqual(child, this.root.GetLastChild(), null);
    global::DripSharp.Testing.JavaAssertions.Equal(child, this.root.GetFirstChild(), null);
    global::DripSharp.Testing.JavaAssertions.Equal(unchecked(-2), this.root.GetOpenCount(), null);
  }

  internal virtual void CannotAddLastAList() {
    global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem child
      = new global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem();
    child.InsertSiblingAfter(new global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem());
    child.InsertSiblingAfter(new global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem());
    global::DripSharp.Testing.JavaAssertions.Throws<global::System.ArgumentException>(()
      => this.root.AddLast(child), null);
  }

  internal virtual void CannotAddFirstAList() {
    global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem child
      = new global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem();
    child.InsertSiblingAfter(new global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem());
    child.InsertSiblingAfter(new global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem());
    global::DripSharp.Testing.JavaAssertions.Throws<global::System.ArgumentException>(()
      => this.root.AddFirst(child), null);
  }

  internal virtual void EqualsNode() {
    this.root.AddFirst(new global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem());
    global::DripSharp.Testing.JavaAssertions.Equal(this.root.GetFirstChild(),
      this.root.GetLastChild(), null);
  }

  internal virtual void Iterator() {
    global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem first
      = new global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem();
    this.root.AddFirst(first);
    this.root.AddLast(new global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem());
    global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem second
      = new global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem();
    first.InsertSiblingAfter(second);
    int counter = 0;
    foreach (global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem current in this.root.Children()) {
      counter++;
    }
    global::DripSharp.Testing.JavaAssertions.Equal(3, counter, null);
  }

  internal virtual void IteratorNoChildre() {
    int counter = 0;
    foreach (global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem current in new global::DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline.PDOutlineItem().Children()) {
      counter++;
    }
    global::DripSharp.Testing.JavaAssertions.Equal(0, counter, null);
  }

  internal virtual void OpenNodeAndAppend() {}

  [Xunit.Fact]
  public void __Upstream_2494420658_49f19bbb73ebee83() {
    this.SetUp();
    try {
      this.AddFirstClosedChildToClosedParent();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_3664423952_424cc493e705e09c() {
    this.SetUp();
    try {
      this.AddFirstClosedChildToOpenParent();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_4041691476_749918808a8c5c71() {
    this.SetUp();
    try {
      this.AddFirstOpenChildToClosedParent();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_1453745970_5f475492e01548b6() {
    this.SetUp();
    try {
      this.AddFirstOpenChildToOpenParent();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_1921486757_73fcc40c00fc3131() {
    this.SetUp();
    try {
      this.AddFirstSingleChild();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_3047987050_6e85c435d7507aa6() {
    this.SetUp();
    try {
      this.AddLastClosedChildToClosedParent();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_2266118856_298e248cd84b2db9() {
    this.SetUp();
    try {
      this.AddLastClosedChildToOpenParent();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_2643386380_b03f6ddaaca34c63() {
    this.SetUp();
    try {
      this.AddLastOpenChildToClosedParent();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_1590838250_1cf5e07c018c3a67() {
    this.SetUp();
    try {
      this.AddLastOpenChildToOpenParent();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_2026205789_70cce21e91774933() {
    this.SetUp();
    try {
      this.AddLastSingleChild();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_2381974285_47b35fd7837abaf4() {
    this.SetUp();
    try {
      this.CannotAddFirstAList();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_0404800683_bc0b753eb1ad2301() {
    this.SetUp();
    try {
      this.CannotAddLastAList();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_0376101616_3653a982a542a277() {
    this.SetUp();
    try {
      this.CloseAlreadyClosedRootNode();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_0757347670_8c7f0d67d5c261ea() {
    this.SetUp();
    try {
      this.CloseNodeWithClosedParent();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_2494335108_c6a7982d94ee2134() {
    this.SetUp();
    try {
      this.CloseNodeWithOpendParent();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_2535041633_f64d31cc60cd35f7() {
    this.SetUp();
    try {
      this.EqualsNode();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_2848074656_9edc4ea7c19f0018() {
    this.SetUp();
    try {
      this.GetParent();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_3330017390_dc2f36275d3ad55d() {
    this.SetUp();
    try {
      this.Iterator();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_3477839488_d460eebbc0850917() {
    this.SetUp();
    try {
      this.IteratorNoChildre();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_2252554108_d031416640866b14() {
    this.SetUp();
    try {
      this.NodeClosedByDefault();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_0172492083_e70105609f0df5cf() {
    this.SetUp();
    try {
      this.NullFirstChild();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_1305952863_4979354361adfbfa() {
    this.SetUp();
    try {
      this.NullLastChild();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_2935550939_baffeb2ec5cb09d7() {
    this.SetUp();
    try {
      this.OpenAlreadyOpenedRootNode();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_1642595528_160fa72d429b2884() {
    this.SetUp();
    try {
      this.OpenLeaf();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_2649906629_9c451a10fe011422() {
    this.SetUp();
    try {
      this.OpenNodeAndAppend();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_1656561832_d6f4e2b75e1d7ee9() {
    this.SetUp();
    try {
      this.OpenNodeWithClosedParent();
    } finally {
    }
  }

  [Xunit.Fact]
  public void __Upstream_4185910002_d6752a3762429b96() {
    this.SetUp();
    try {
      this.OpenNodeWithOpendParent();
    } finally {
    }
  }
}
