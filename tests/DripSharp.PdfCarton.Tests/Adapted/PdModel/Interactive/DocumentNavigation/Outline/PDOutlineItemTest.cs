// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.Testing;

namespace DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline;

public class PDOutlineItemTest {
    PDOutlineItem root = null;

    PDOutlineItem first = null;

    PDOutlineItem second = null;

    PDOutlineItem newSibling = null;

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

    internal virtual void InsertSiblingAfter_OpenChildToOpenParent() {
        this.newSibling.OpenNode();
        this.root.OpenNode();
        JavaAssertions.Equal(2, this.root.OpenCount, null);
        this.first.InsertSiblingAfter(this.newSibling);
        JavaAssertions.Equal(this.first.NextSibling, this.newSibling, null);
        JavaAssertions.Equal(this.second.PreviousSibling, this.newSibling, null);
        JavaAssertions.Equal(5, this.root.OpenCount, null);
    }

    internal virtual void InsertSiblingBefore_OpenChildToOpenParent() {
        this.newSibling.OpenNode();
        this.root.OpenNode();
        JavaAssertions.Equal(2, this.root.OpenCount, null);
        this.second.InsertSiblingBefore(this.newSibling);
        JavaAssertions.Equal(this.first.NextSibling, this.newSibling, null);
        JavaAssertions.Equal(this.second.PreviousSibling, this.newSibling, null);
        JavaAssertions.Equal(5, this.root.OpenCount, null);
    }

    internal virtual void InsertSiblingAfter_OpenChildToClosedParent() {
        this.newSibling.OpenNode();
        JavaAssertions.Equal(-2, this.root.OpenCount, null);
        this.first.InsertSiblingAfter(this.newSibling);
        JavaAssertions.Equal(this.first.NextSibling, this.newSibling, null);
        JavaAssertions.Equal(this.second.PreviousSibling, this.newSibling, null);
        JavaAssertions.Equal(-5, this.root.OpenCount, null);
    }

    internal virtual void InsertSiblingBefore_OpenChildToClosedParent() {
        this.newSibling.OpenNode();
        JavaAssertions.Equal(-2, this.root.OpenCount, null);
        this.second.InsertSiblingBefore(this.newSibling);
        JavaAssertions.Equal(this.first.NextSibling, this.newSibling, null);
        JavaAssertions.Equal(this.second.PreviousSibling, this.newSibling, null);
        JavaAssertions.Equal(-5, this.root.OpenCount, null);
    }

    internal virtual void InsertSiblingAfter_ClosedChildToOpenParent() {
        this.root.OpenNode();
        JavaAssertions.Equal(2, this.root.OpenCount, null);
        this.first.InsertSiblingAfter(this.newSibling);
        JavaAssertions.Equal(this.first.NextSibling, this.newSibling, null);
        JavaAssertions.Equal(this.second.PreviousSibling, this.newSibling, null);
        JavaAssertions.Equal(3, this.root.OpenCount, null);
    }

    internal virtual void InsertSiblingBefore_ClosedChildToOpenParent() {
        this.root.OpenNode();
        JavaAssertions.Equal(2, this.root.OpenCount, null);
        this.second.InsertSiblingBefore(this.newSibling);
        JavaAssertions.Equal(this.first.NextSibling, this.newSibling, null);
        JavaAssertions.Equal(this.second.PreviousSibling, this.newSibling, null);
        JavaAssertions.Equal(3, this.root.OpenCount, null);
    }

    internal virtual void InsertSiblingAfter_ClosedChildToClosedParent() {
        JavaAssertions.Equal(-2, this.root.OpenCount, null);
        this.first.InsertSiblingAfter(this.newSibling);
        JavaAssertions.Equal(this.first.NextSibling, this.newSibling, null);
        JavaAssertions.Equal(this.second.PreviousSibling, this.newSibling, null);
        JavaAssertions.Equal(-3, this.root.OpenCount, null);
    }

    internal virtual void InsertSiblingBefore_ClosedChildToClosedParent() {
        JavaAssertions.Equal(-2, this.root.OpenCount, null);
        this.second.InsertSiblingBefore(this.newSibling);
        JavaAssertions.Equal(this.first.NextSibling, this.newSibling, null);
        JavaAssertions.Equal(this.second.PreviousSibling, this.newSibling, null);
        JavaAssertions.Equal(-3, this.root.OpenCount, null);
    }

    internal virtual void InsertSiblingTop() {
        JavaAssertions.Equal(this.root.FirstChild, this.first, null);
        var newSibling = new PDOutlineItem();
        this.first.InsertSiblingBefore(newSibling);
        JavaAssertions.Equal(this.first.PreviousSibling, newSibling, null);
        JavaAssertions.Equal(this.root.FirstChild, newSibling, null);
    }

    internal virtual void InsertSiblingTopNoParent() {
        JavaAssertions.Equal(this.root.FirstChild, this.first, null);
        var newSibling = new PDOutlineItem();
        this.root.InsertSiblingBefore(newSibling);
        JavaAssertions.Equal(this.root.PreviousSibling, newSibling, null);
    }

    internal virtual void InsertSiblingBottom() {
        JavaAssertions.Equal(this.root.LastChild, this.second, null);
        var newSibling = new PDOutlineItem();
        this.second.InsertSiblingAfter(newSibling);
        JavaAssertions.Equal(this.second.NextSibling, newSibling, null);
        JavaAssertions.Equal(this.root.LastChild, newSibling, null);
    }

    internal virtual void InsertSiblingBottomNoParent() {
        JavaAssertions.Equal(this.root.LastChild, this.second, null);
        var newSibling = new PDOutlineItem();
        this.root.InsertSiblingAfter(newSibling);
        JavaAssertions.Equal(this.root.NextSibling, newSibling, null);
    }

    internal virtual void CannotInsertSiblingBeforeAList() {
        var child = new PDOutlineItem();
        child.InsertSiblingAfter(new PDOutlineItem());
        child.InsertSiblingAfter(new PDOutlineItem());
        JavaAssertions.Throws<ArgumentException>(() => this.root.InsertSiblingBefore(child), null);
    }

    internal virtual void CannotInsertSiblingAfterAList() {
        var child = new PDOutlineItem();
        child.InsertSiblingAfter(new PDOutlineItem());
        child.InsertSiblingAfter(new PDOutlineItem());
        JavaAssertions.Throws<ArgumentException>(() => this.root.InsertSiblingAfter(child), null);
    }

    [Xunit.Fact]
    public void __Upstream_2259716681_a348b7c1a6c12663() {
        SetUp();
        try {
            CannotInsertSiblingAfterAList();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0533712634_9003401d8d3b37ca() {
        SetUp();
        try {
            CannotInsertSiblingBeforeAList();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2892900021_4623ecb9c6608d6d() {
        SetUp();
        try {
            InsertSiblingAfter_ClosedChildToClosedParent();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3941933267_10febf76233b6048() {
        SetUp();
        try {
            InsertSiblingAfter_ClosedChildToOpenParent();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0024233495_5aacb0528b05f101() {
        SetUp();
        try {
            InsertSiblingAfter_OpenChildToClosedParent();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3518836917_92b2f68fb733494e() {
        SetUp();
        try {
            InsertSiblingAfter_OpenChildToOpenParent();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2446638986_8e4b340a91539cfc() {
        SetUp();
        try {
            InsertSiblingBefore_ClosedChildToClosedParent();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2842028776_a8234c4f9c660182() {
        SetUp();
        try {
            InsertSiblingBefore_ClosedChildToOpenParent();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3219296300_3feb51de1edf43c5() {
        SetUp();
        try {
            InsertSiblingBefore_OpenChildToClosedParent();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3969088522_5fea060c1b3795eb() {
        SetUp();
        try {
            InsertSiblingBefore_OpenChildToOpenParent();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2783475028_be560c283b96f79b() {
        SetUp();
        try {
            InsertSiblingBottom();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1335309119_a992f4ceda7ad85f() {
        SetUp();
        try {
            InsertSiblingBottomNoParent();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3905674956_b6717cd8c4a463a2() {
        SetUp();
        try {
            InsertSiblingTop();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2434114743_eab58af05d7c80e1() {
        SetUp();
        try {
            InsertSiblingTopNoParent();
        } finally { }
    }
}
