// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.Testing;
using Xunit;

namespace DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline;

public class PDOutlineItemIteratorTest {
    [Fact]
    public void SingleItem() {
        var first = new PDOutlineItem();
        var iterator = new PDOutlineItemIterator(first);
        JavaAssertions.True(iterator.HasNext, null);
        JavaAssertions.Equal(first, iterator.Next(), null);
        JavaAssertions.False(iterator.HasNext, null);
    }

    [Fact]
    public void MultipleItem() {
        var first = new PDOutlineItem();
        var second = new PDOutlineItem();
        first.SetNextSibling(second);
        var iterator = new PDOutlineItemIterator(first);
        JavaAssertions.True(iterator.HasNext, null);
        JavaAssertions.Equal(first, iterator.Next(), null);
        JavaAssertions.True(iterator.HasNext, null);
        JavaAssertions.Equal(second, iterator.Next(), null);
        JavaAssertions.False(iterator.HasNext, null);
    }

    [Fact]
    public void RemoveUnsupported() {
        var pdOutlineItemIterator = new PDOutlineItemIterator(new PDOutlineItem());
        JavaAssertions.Throws<NotSupportedException>(pdOutlineItemIterator.Remove, null);
    }

    [Fact]
    public void NoChildren() {
        var iterator = new PDOutlineItemIterator((PDOutlineItem)null);
        JavaAssertions.False(iterator.HasNext, null);
    }
}
