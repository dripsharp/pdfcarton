// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.Testing;
using Xunit;

namespace DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline;

public class PDOutlineNodeTest {
    PDOutlineItem root = null;

    public PDOutlineNodeTest() {
        SetUp();
    }

    internal virtual void SetUp() {
        this.root = new PDOutlineItem();
    }

    [Fact]
    public void GetParent() {
        var child = new PDOutlineItem();
        this.root.AddLast(child);
        var outline = new PDDocumentOutline();
        outline.AddLast(this.root);
        JavaAssertions.Null(outline.Parent, null);
        JavaAssertions.Equal(outline, this.root.Parent, null);
        JavaAssertions.Equal(this.root, child.Parent, null);
    }

    [Fact]
    public void NullLastChild() {
        JavaAssertions.Null(this.root.LastChild, null);
    }

    [Fact]
    public void NullFirstChild() {
        JavaAssertions.Null(this.root.FirstChild, null);
    }

    [Fact]
    public void OpenAlreadyOpenedRootNode() {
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

    [Fact]
    public void CloseAlreadyClosedRootNode() {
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

    [Fact]
    public void OpenLeaf() {
        var child = new PDOutlineItem();
        this.root.AddLast(child);
        child.OpenNode();
        JavaAssertions.False(child.IsNodeOpen, null);
    }

    [Fact]
    public void NodeClosedByDefault() {
        var child = new PDOutlineItem();
        this.root.AddLast(child);
        JavaAssertions.False(this.root.IsNodeOpen, null);
        JavaAssertions.Equal(-1, this.root.OpenCount, null);
    }

    [Fact]
    public void CloseNodeWithOpendParent() {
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

    [Fact]
    public void CloseNodeWithClosedParent() {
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

    [Fact]
    public void OpenNodeWithOpendParent() {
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

    [Fact]
    public void OpenNodeWithClosedParent() {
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

    [Fact]
    public void AddLastSingleChild() {
        var child = new PDOutlineItem();
        this.root.AddLast(child);
        JavaAssertions.Equal(child, this.root.FirstChild, null);
        JavaAssertions.Equal(child, this.root.LastChild, null);
    }

    [Fact]
    public void AddFirstSingleChild() {
        var child = new PDOutlineItem();
        this.root.AddFirst(child);
        JavaAssertions.Equal(child, this.root.FirstChild, null);
        JavaAssertions.Equal(child, this.root.LastChild, null);
    }

    [Fact]
    public void AddLastOpenChildToOpenParent() {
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

    [Fact]
    public void AddFirstOpenChildToOpenParent() {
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

    [Fact]
    public void AddLastOpenChildToClosedParent() {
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

    [Fact]
    public void AddFirstOpenChildToClosedParent() {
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

    [Fact]
    public void AddLastClosedChildToOpenParent() {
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

    [Fact]
    public void AddFirstClosedChildToOpenParent() {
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

    [Fact]
    public void AddLastClosedChildToClosedParent() {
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

    [Fact]
    public void AddFirstClosedChildToClosedParent() {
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

    [Fact]
    public void CannotAddLastAList() {
        var child = new PDOutlineItem();
        child.InsertSiblingAfter(new PDOutlineItem());
        child.InsertSiblingAfter(new PDOutlineItem());
        JavaAssertions.Throws<ArgumentException>(() => this.root.AddLast(child), null);
    }

    [Fact]
    public void CannotAddFirstAList() {
        var child = new PDOutlineItem();
        child.InsertSiblingAfter(new PDOutlineItem());
        child.InsertSiblingAfter(new PDOutlineItem());
        JavaAssertions.Throws<ArgumentException>(() => this.root.AddFirst(child), null);
    }

    [Fact]
    public void EqualsNode() {
        this.root.AddFirst(new PDOutlineItem());
        JavaAssertions.Equal(this.root.FirstChild, this.root.LastChild, null);
    }

    [Fact]
    public void Iterator() {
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

    [Fact]
    public void IteratorNoChildre() {
        int counter = 0;
        foreach (var current in new PDOutlineItem().Children()) {
            counter++;
        }
        JavaAssertions.Equal(0, counter, null);
    }

    [Fact]
    public void OpenNodeAndAppend() { }
}
