// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.Testing;
using Xunit;

namespace DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline;

public class PDOutlineItemTest {
    PDOutlineItem root = null;

    PDOutlineItem first = null;

    PDOutlineItem second = null;

    PDOutlineItem newSibling = null;

    public PDOutlineItemTest() {
        SetUp();
    }

    internal virtual void SetUp() {
        this.root = new PDOutlineItem();
        this.first = new PDOutlineItem();
        this.second = new PDOutlineItem();
        this.root.AddLast(this.first);
        this.root.AddLast(this.second);
        this.newSibling = new PDOutlineItem();
        this.newSibling.AddLast(new PDOutlineItem());
        this.newSibling.AddLast(new PDOutlineItem());
    }

    [Fact]
    public void InsertSiblingAfter_OpenChildToOpenParent() {
        this.newSibling.OpenNode();
        this.root.OpenNode();
        JavaAssertions.Equal(2, this.root.OpenCount, null);
        this.first.InsertSiblingAfter(this.newSibling);
        JavaAssertions.Equal(this.first.NextSibling, this.newSibling, null);
        JavaAssertions.Equal(this.second.PreviousSibling, this.newSibling, null);
        JavaAssertions.Equal(5, this.root.OpenCount, null);
    }

    [Fact]
    public void InsertSiblingBefore_OpenChildToOpenParent() {
        this.newSibling.OpenNode();
        this.root.OpenNode();
        JavaAssertions.Equal(2, this.root.OpenCount, null);
        this.second.InsertSiblingBefore(this.newSibling);
        JavaAssertions.Equal(this.first.NextSibling, this.newSibling, null);
        JavaAssertions.Equal(this.second.PreviousSibling, this.newSibling, null);
        JavaAssertions.Equal(5, this.root.OpenCount, null);
    }

    [Fact]
    public void InsertSiblingAfter_OpenChildToClosedParent() {
        this.newSibling.OpenNode();
        JavaAssertions.Equal(-2, this.root.OpenCount, null);
        this.first.InsertSiblingAfter(this.newSibling);
        JavaAssertions.Equal(this.first.NextSibling, this.newSibling, null);
        JavaAssertions.Equal(this.second.PreviousSibling, this.newSibling, null);
        JavaAssertions.Equal(-5, this.root.OpenCount, null);
    }

    [Fact]
    public void InsertSiblingBefore_OpenChildToClosedParent() {
        this.newSibling.OpenNode();
        JavaAssertions.Equal(-2, this.root.OpenCount, null);
        this.second.InsertSiblingBefore(this.newSibling);
        JavaAssertions.Equal(this.first.NextSibling, this.newSibling, null);
        JavaAssertions.Equal(this.second.PreviousSibling, this.newSibling, null);
        JavaAssertions.Equal(-5, this.root.OpenCount, null);
    }

    [Fact]
    public void InsertSiblingAfter_ClosedChildToOpenParent() {
        this.root.OpenNode();
        JavaAssertions.Equal(2, this.root.OpenCount, null);
        this.first.InsertSiblingAfter(this.newSibling);
        JavaAssertions.Equal(this.first.NextSibling, this.newSibling, null);
        JavaAssertions.Equal(this.second.PreviousSibling, this.newSibling, null);
        JavaAssertions.Equal(3, this.root.OpenCount, null);
    }

    [Fact]
    public void InsertSiblingBefore_ClosedChildToOpenParent() {
        this.root.OpenNode();
        JavaAssertions.Equal(2, this.root.OpenCount, null);
        this.second.InsertSiblingBefore(this.newSibling);
        JavaAssertions.Equal(this.first.NextSibling, this.newSibling, null);
        JavaAssertions.Equal(this.second.PreviousSibling, this.newSibling, null);
        JavaAssertions.Equal(3, this.root.OpenCount, null);
    }

    [Fact]
    public void InsertSiblingAfter_ClosedChildToClosedParent() {
        JavaAssertions.Equal(-2, this.root.OpenCount, null);
        this.first.InsertSiblingAfter(this.newSibling);
        JavaAssertions.Equal(this.first.NextSibling, this.newSibling, null);
        JavaAssertions.Equal(this.second.PreviousSibling, this.newSibling, null);
        JavaAssertions.Equal(-3, this.root.OpenCount, null);
    }

    [Fact]
    public void InsertSiblingBefore_ClosedChildToClosedParent() {
        JavaAssertions.Equal(-2, this.root.OpenCount, null);
        this.second.InsertSiblingBefore(this.newSibling);
        JavaAssertions.Equal(this.first.NextSibling, this.newSibling, null);
        JavaAssertions.Equal(this.second.PreviousSibling, this.newSibling, null);
        JavaAssertions.Equal(-3, this.root.OpenCount, null);
    }

    [Fact]
    public void InsertSiblingTop() {
        JavaAssertions.Equal(this.root.FirstChild, this.first, null);
        var newSibling = new PDOutlineItem();
        this.first.InsertSiblingBefore(newSibling);
        JavaAssertions.Equal(this.first.PreviousSibling, newSibling, null);
        JavaAssertions.Equal(this.root.FirstChild, newSibling, null);
    }

    [Fact]
    public void InsertSiblingTopNoParent() {
        JavaAssertions.Equal(this.root.FirstChild, this.first, null);
        var newSibling = new PDOutlineItem();
        this.root.InsertSiblingBefore(newSibling);
        JavaAssertions.Equal(this.root.PreviousSibling, newSibling, null);
    }

    [Fact]
    public void InsertSiblingBottom() {
        JavaAssertions.Equal(this.root.LastChild, this.second, null);
        var newSibling = new PDOutlineItem();
        this.second.InsertSiblingAfter(newSibling);
        JavaAssertions.Equal(this.second.NextSibling, newSibling, null);
        JavaAssertions.Equal(this.root.LastChild, newSibling, null);
    }

    [Fact]
    public void InsertSiblingBottomNoParent() {
        JavaAssertions.Equal(this.root.LastChild, this.second, null);
        var newSibling = new PDOutlineItem();
        this.root.InsertSiblingAfter(newSibling);
        JavaAssertions.Equal(this.root.NextSibling, newSibling, null);
    }

    [Fact]
    public void CannotInsertSiblingBeforeAList() {
        var child = new PDOutlineItem();
        child.InsertSiblingAfter(new PDOutlineItem());
        child.InsertSiblingAfter(new PDOutlineItem());
        JavaAssertions.Throws<ArgumentException>(() => this.root.InsertSiblingBefore(child), null);
    }

    [Fact]
    public void CannotInsertSiblingAfterAList() {
        var child = new PDOutlineItem();
        child.InsertSiblingAfter(new PDOutlineItem());
        child.InsertSiblingAfter(new PDOutlineItem());
        JavaAssertions.Throws<ArgumentException>(() => this.root.InsertSiblingAfter(child), null);
    }
}
