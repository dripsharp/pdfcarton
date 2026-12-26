// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.Testing;

namespace DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline;

public class PDOutlineNodeTest {
    PDOutlineItem root = null;

    internal virtual void SetUp() {
        this.root = new PDOutlineItem();
    }

    internal virtual void GetParent() {
        var child = new PDOutlineItem();
        this.root.AddLast(child);
        var outline = new PDDocumentOutline();
        outline.AddLast(this.root);
        JavaAssertions.Null(outline.Parent, null);
        JavaAssertions.Equal(outline, this.root.Parent, null);
        JavaAssertions.Equal(this.root, child.Parent, null);
    }

    internal virtual void NullLastChild() {
        JavaAssertions.Null(this.root.LastChild, null);
    }

    internal virtual void NullFirstChild() {
        JavaAssertions.Null(this.root.FirstChild, null);
    }

    internal virtual void OpenAlreadyOpenedRootNode() {
        var child = new PDOutlineItem();
        JavaAssertions.Equal(0, this.root.OpenCount, null);
        this.root.AddLast(child);
        this.root.OpenNode();
        JavaAssertions.True(this.root.IsNodeOpen, null);
        JavaAssertions.Equal(1, this.root.OpenCount, null);
        this.root.OpenNode();
        JavaAssertions.True(this.root.IsNodeOpen, null);
        JavaAssertions.Equal(1, this.root.OpenCount, null);
    }

    internal virtual void CloseAlreadyClosedRootNode() {
        var child = new PDOutlineItem();
        JavaAssertions.Equal(0, this.root.OpenCount, null);
        this.root.AddLast(child);
        this.root.OpenNode();
        this.root.CloseNode();
        JavaAssertions.False(this.root.IsNodeOpen, null);
        JavaAssertions.Equal(-1, this.root.OpenCount, null);
        this.root.CloseNode();
        JavaAssertions.False(this.root.IsNodeOpen, null);
        JavaAssertions.Equal(-1, this.root.OpenCount, null);
    }

    internal virtual void OpenLeaf() {
        var child = new PDOutlineItem();
        this.root.AddLast(child);
        child.OpenNode();
        JavaAssertions.False(child.IsNodeOpen, null);
    }

    internal virtual void NodeClosedByDefault() {
        var child = new PDOutlineItem();
        this.root.AddLast(child);
        JavaAssertions.False(this.root.IsNodeOpen, null);
        JavaAssertions.Equal(-1, this.root.OpenCount, null);
    }

    internal virtual void CloseNodeWithOpendParent() {
        var child = new PDOutlineItem();
        child.AddLast(new PDOutlineItem());
        child.AddLast(new PDOutlineItem());
        child.OpenNode();
        this.root.AddLast(child);
        this.root.OpenNode();
        JavaAssertions.Equal(3, this.root.OpenCount, null);
        JavaAssertions.Equal(2, child.OpenCount, null);
        child.CloseNode();
        JavaAssertions.Equal(1, this.root.OpenCount, null);
        JavaAssertions.Equal(-2, child.OpenCount, null);
    }

    internal virtual void CloseNodeWithClosedParent() {
        var child = new PDOutlineItem();
        child.AddLast(new PDOutlineItem());
        child.AddLast(new PDOutlineItem());
        child.OpenNode();
        this.root.AddLast(child);
        JavaAssertions.Equal(-3, this.root.OpenCount, null);
        JavaAssertions.Equal(2, child.OpenCount, null);
        child.CloseNode();
        JavaAssertions.Equal(-1, this.root.OpenCount, null);
        JavaAssertions.Equal(-2, child.OpenCount, null);
    }

    internal virtual void OpenNodeWithOpendParent() {
        var child = new PDOutlineItem();
        child.AddLast(new PDOutlineItem());
        child.AddLast(new PDOutlineItem());
        this.root.AddLast(child);
        this.root.OpenNode();
        JavaAssertions.Equal(1, this.root.OpenCount, null);
        JavaAssertions.Equal(-2, child.OpenCount, null);
        child.OpenNode();
        JavaAssertions.Equal(3, this.root.OpenCount, null);
        JavaAssertions.Equal(2, child.OpenCount, null);
    }

    internal virtual void OpenNodeWithClosedParent() {
        var child = new PDOutlineItem();
        child.AddLast(new PDOutlineItem());
        child.AddLast(new PDOutlineItem());
        this.root.AddLast(child);
        JavaAssertions.Equal(-1, this.root.OpenCount, null);
        JavaAssertions.Equal(-2, child.OpenCount, null);
        child.OpenNode();
        JavaAssertions.Equal(-3, this.root.OpenCount, null);
        JavaAssertions.Equal(2, child.OpenCount, null);
    }

    internal virtual void AddLastSingleChild() {
        var child = new PDOutlineItem();
        this.root.AddLast(child);
        JavaAssertions.Equal(child, this.root.FirstChild, null);
        JavaAssertions.Equal(child, this.root.LastChild, null);
    }

    internal virtual void AddFirstSingleChild() {
        var child = new PDOutlineItem();
        this.root.AddFirst(child);
        JavaAssertions.Equal(child, this.root.FirstChild, null);
        JavaAssertions.Equal(child, this.root.LastChild, null);
    }

    internal virtual void AddLastOpenChildToOpenParent() {
        var child = new PDOutlineItem();
        child.AddLast(new PDOutlineItem());
        child.AddLast(new PDOutlineItem());
        child.OpenNode();
        this.root.AddLast(new PDOutlineItem());
        this.root.OpenNode();
        JavaAssertions.Equal(1, this.root.OpenCount, null);
        JavaAssertions.Equal(2, child.OpenCount, null);
        this.root.AddLast(child);
        JavaAssertions.NotEqual(child, this.root.FirstChild, null);
        JavaAssertions.Equal(child, this.root.LastChild, null);
        JavaAssertions.Equal(4, this.root.OpenCount, null);
    }

    internal virtual void AddFirstOpenChildToOpenParent() {
        var child = new PDOutlineItem();
        child.AddFirst(new PDOutlineItem());
        child.AddFirst(new PDOutlineItem());
        child.OpenNode();
        this.root.AddFirst(new PDOutlineItem());
        this.root.OpenNode();
        JavaAssertions.Equal(1, this.root.OpenCount, null);
        JavaAssertions.Equal(2, child.OpenCount, null);
        this.root.AddFirst(child);
        JavaAssertions.NotEqual(child, this.root.LastChild, null);
        JavaAssertions.Equal(child, this.root.FirstChild, null);
        JavaAssertions.Equal(4, this.root.OpenCount, null);
    }

    internal virtual void AddLastOpenChildToClosedParent() {
        var child = new PDOutlineItem();
        child.AddLast(new PDOutlineItem());
        child.AddLast(new PDOutlineItem());
        child.OpenNode();
        this.root.AddLast(new PDOutlineItem());
        JavaAssertions.Equal(-1, this.root.OpenCount, null);
        JavaAssertions.Equal(2, child.OpenCount, null);
        this.root.AddLast(child);
        JavaAssertions.NotEqual(child, this.root.FirstChild, null);
        JavaAssertions.Equal(child, this.root.LastChild, null);
        JavaAssertions.Equal(-4, this.root.OpenCount, null);
    }

    internal virtual void AddFirstOpenChildToClosedParent() {
        var child = new PDOutlineItem();
        child.AddFirst(new PDOutlineItem());
        child.AddFirst(new PDOutlineItem());
        child.OpenNode();
        this.root.AddFirst(new PDOutlineItem());
        JavaAssertions.Equal(-1, this.root.OpenCount, null);
        JavaAssertions.Equal(2, child.OpenCount, null);
        this.root.AddFirst(child);
        JavaAssertions.NotEqual(child, this.root.LastChild, null);
        JavaAssertions.Equal(child, this.root.FirstChild, null);
        JavaAssertions.Equal(-4, this.root.OpenCount, null);
    }

    internal virtual void AddLastClosedChildToOpenParent() {
        var child = new PDOutlineItem();
        child.AddLast(new PDOutlineItem());
        child.AddLast(new PDOutlineItem());
        this.root.AddLast(new PDOutlineItem());
        this.root.OpenNode();
        JavaAssertions.Equal(1, this.root.OpenCount, null);
        JavaAssertions.Equal(-2, child.OpenCount, null);
        this.root.AddLast(child);
        JavaAssertions.NotEqual(child, this.root.FirstChild, null);
        JavaAssertions.Equal(child, this.root.LastChild, null);
        JavaAssertions.Equal(2, this.root.OpenCount, null);
    }

    internal virtual void AddFirstClosedChildToOpenParent() {
        var child = new PDOutlineItem();
        child.AddFirst(new PDOutlineItem());
        child.AddFirst(new PDOutlineItem());
        this.root.AddFirst(new PDOutlineItem());
        this.root.OpenNode();
        JavaAssertions.Equal(1, this.root.OpenCount, null);
        JavaAssertions.Equal(-2, child.OpenCount, null);
        this.root.AddFirst(child);
        JavaAssertions.NotEqual(child, this.root.LastChild, null);
        JavaAssertions.Equal(child, this.root.FirstChild, null);
        JavaAssertions.Equal(2, this.root.OpenCount, null);
    }

    internal virtual void AddLastClosedChildToClosedParent() {
        var child = new PDOutlineItem();
        child.AddLast(new PDOutlineItem());
        child.AddLast(new PDOutlineItem());
        this.root.AddLast(new PDOutlineItem());
        JavaAssertions.Equal(-1, this.root.OpenCount, null);
        JavaAssertions.Equal(-2, child.OpenCount, null);
        this.root.AddLast(child);
        JavaAssertions.NotEqual(child, this.root.FirstChild, null);
        JavaAssertions.Equal(child, this.root.LastChild, null);
        JavaAssertions.Equal(-2, this.root.OpenCount, null);
    }

    internal virtual void AddFirstClosedChildToClosedParent() {
        var child = new PDOutlineItem();
        child.AddFirst(new PDOutlineItem());
        child.AddFirst(new PDOutlineItem());
        this.root.AddFirst(new PDOutlineItem());
        JavaAssertions.Equal(-1, this.root.OpenCount, null);
        JavaAssertions.Equal(-2, child.OpenCount, null);
        this.root.AddFirst(child);
        JavaAssertions.NotEqual(child, this.root.LastChild, null);
        JavaAssertions.Equal(child, this.root.FirstChild, null);
        JavaAssertions.Equal(-2, this.root.OpenCount, null);
    }

    internal virtual void CannotAddLastAList() {
        var child = new PDOutlineItem();
        child.InsertSiblingAfter(new PDOutlineItem());
        child.InsertSiblingAfter(new PDOutlineItem());
        JavaAssertions.Throws<ArgumentException>(() => this.root.AddLast(child), null);
    }

    internal virtual void CannotAddFirstAList() {
        var child = new PDOutlineItem();
        child.InsertSiblingAfter(new PDOutlineItem());
        child.InsertSiblingAfter(new PDOutlineItem());
        JavaAssertions.Throws<ArgumentException>(() => this.root.AddFirst(child), null);
    }

    internal virtual void EqualsNode() {
        this.root.AddFirst(new PDOutlineItem());
        JavaAssertions.Equal(this.root.FirstChild, this.root.LastChild, null);
    }

    internal virtual void Iterator() {
        var first = new PDOutlineItem();
        this.root.AddFirst(first);
        this.root.AddLast(new PDOutlineItem());
        var second = new PDOutlineItem();
        first.InsertSiblingAfter(second);
        int counter = 0;
        foreach (var current in this.root.Children()) {
            counter++;
        }
        JavaAssertions.Equal(3, counter, null);
    }

    internal virtual void IteratorNoChildre() {
        int counter = 0;
        foreach (var current in new PDOutlineItem().Children()) {
            counter++;
        }
        JavaAssertions.Equal(0, counter, null);
    }

    internal virtual void OpenNodeAndAppend() { }

    [Xunit.Fact]
    public void __Upstream_2494420658_49f19bbb73ebee83() {
        SetUp();
        try {
            AddFirstClosedChildToClosedParent();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3664423952_424cc493e705e09c() {
        SetUp();
        try {
            AddFirstClosedChildToOpenParent();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_4041691476_749918808a8c5c71() {
        SetUp();
        try {
            AddFirstOpenChildToClosedParent();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1453745970_5f475492e01548b6() {
        SetUp();
        try {
            AddFirstOpenChildToOpenParent();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1921486757_73fcc40c00fc3131() {
        SetUp();
        try {
            AddFirstSingleChild();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3047987050_6e85c435d7507aa6() {
        SetUp();
        try {
            AddLastClosedChildToClosedParent();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2266118856_298e248cd84b2db9() {
        SetUp();
        try {
            AddLastClosedChildToOpenParent();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2643386380_b03f6ddaaca34c63() {
        SetUp();
        try {
            AddLastOpenChildToClosedParent();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1590838250_1cf5e07c018c3a67() {
        SetUp();
        try {
            AddLastOpenChildToOpenParent();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2026205789_70cce21e91774933() {
        SetUp();
        try {
            AddLastSingleChild();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2381974285_47b35fd7837abaf4() {
        SetUp();
        try {
            CannotAddFirstAList();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0404800683_bc0b753eb1ad2301() {
        SetUp();
        try {
            CannotAddLastAList();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0376101616_3653a982a542a277() {
        SetUp();
        try {
            CloseAlreadyClosedRootNode();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0757347670_8c7f0d67d5c261ea() {
        SetUp();
        try {
            CloseNodeWithClosedParent();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2494335108_c6a7982d94ee2134() {
        SetUp();
        try {
            CloseNodeWithOpendParent();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2535041633_f64d31cc60cd35f7() {
        SetUp();
        try {
            EqualsNode();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2848074656_9edc4ea7c19f0018() {
        SetUp();
        try {
            GetParent();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3330017390_dc2f36275d3ad55d() {
        SetUp();
        try {
            Iterator();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3477839488_d460eebbc0850917() {
        SetUp();
        try {
            IteratorNoChildre();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2252554108_d031416640866b14() {
        SetUp();
        try {
            NodeClosedByDefault();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0172492083_e70105609f0df5cf() {
        SetUp();
        try {
            NullFirstChild();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1305952863_4979354361adfbfa() {
        SetUp();
        try {
            NullLastChild();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2935550939_baffeb2ec5cb09d7() {
        SetUp();
        try {
            OpenAlreadyOpenedRootNode();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1642595528_160fa72d429b2884() {
        SetUp();
        try {
            OpenLeaf();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2649906629_9c451a10fe011422() {
        SetUp();
        try {
            OpenNodeAndAppend();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1656561832_d6f4e2b75e1d7ee9() {
        SetUp();
        try {
            OpenNodeWithClosedParent();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_4185910002_d6752a3762429b96() {
        SetUp();
        try {
            OpenNodeWithOpendParent();
        } finally { }
    }
}
