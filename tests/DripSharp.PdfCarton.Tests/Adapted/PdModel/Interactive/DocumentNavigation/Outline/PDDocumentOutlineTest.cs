// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Tests;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline;

public class PDDocumentOutlineTest {
    internal virtual void OutlinesCountShouldNotBeNegative() {
        var outline = new PDDocumentOutline();
        var firstLevelChild = new PDOutlineItem();
        outline.AddLast(firstLevelChild);
        var secondLevelChild = new PDOutlineItem();
        firstLevelChild.AddLast(secondLevelChild);
        JavaAssertions.Equal(0, secondLevelChild.OpenCount, null);
        JavaAssertions.Equal(-1, firstLevelChild.OpenCount, null);
        JavaAssertions.False(
            outline.OpenCount < 0,
            Support.TestPath("pdfbox", $"Outlines count cannot be {outline.OpenCount}")
        );
    }

    internal virtual void OutlinesCount() {
        var outline = new PDDocumentOutline();
        var root = new PDOutlineItem();
        outline.AddLast(root);
        JavaAssertions.Equal(1, outline.OpenCount, null);
        root.AddLast(new PDOutlineItem());
        JavaAssertions.Equal(-1, root.OpenCount, null);
        JavaAssertions.Equal(1, outline.OpenCount, null);
        root.AddLast(new PDOutlineItem());
        JavaAssertions.Equal(-2, root.OpenCount, null);
        JavaAssertions.Equal(1, outline.OpenCount, null);
        root.OpenNode();
        JavaAssertions.Equal(2, root.OpenCount, null);
        JavaAssertions.Equal(3, outline.OpenCount, null);
    }

    [Xunit.Fact]
    public void __Upstream_0258408222_d079344bdb0e9aea() {
        try {
            OutlinesCount();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1084531162_52d2f24cc3f98843() {
        try {
            OutlinesCountShouldNotBeNegative();
        } finally { }
    }
}
