// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.Testing;

namespace DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline;

public class PDOutlineItemIteratorTest {
    internal virtual void SingleItem() {
        var first = new PDOutlineItem();
        var iterator = new PDOutlineItemIterator(first);
        JavaAssertions.True(iterator.HasNext, null);
        JavaAssertions.Equal(first, iterator.Next(), null);
        JavaAssertions.False(iterator.HasNext, null);
    }

    internal virtual void MultipleItem() {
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

    internal virtual void RemoveUnsupported() {
        var pdOutlineItemIterator = new PDOutlineItemIterator(new PDOutlineItem());
        JavaAssertions.Throws<NotSupportedException>(pdOutlineItemIterator.Remove, null);
    }

    internal virtual void NoChildren() {
        var iterator = new PDOutlineItemIterator((PDOutlineItem)null);
        JavaAssertions.False(iterator.HasNext, null);
    }

    [Xunit.Fact]
    public void __Upstream_2402946371_a23b5ecc557ca56a() {
        try {
            MultipleItem();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0671055584_4ea007950a9cb485() {
        try {
            NoChildren();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_4220720913_7c3f009233b88506() {
        try {
            RemoveUnsupported();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3060797307_f419d86face2c6b4() {
        try {
            SingleItem();
        } finally { }
    }
}
