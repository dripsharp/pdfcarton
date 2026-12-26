// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.Testing;

namespace DripSharp.PdfCarton.Fonts.Cmap;

public class CIDRangeTest {
    internal virtual void TestCIDRangeOneByte() {
        var cidRange = new CIDRange(0, 20, 65, 1);
        JavaAssertions.Equal(1, cidRange.CodeLength, null);
        JavaAssertions.Equal(65, cidRange.Map(new byte[] { (byte)0 }), null);
        JavaAssertions.Equal(75, cidRange.Map(new byte[] { (byte)10 }), null);
        JavaAssertions.Equal(-1, cidRange.Map(new byte[] { (byte)30 }), null);
        JavaAssertions.Equal(-1, cidRange.Map(new byte[] { (byte)0, (byte)10 }), null);
        JavaAssertions.Equal(65, cidRange.Map(0, 1), null);
        JavaAssertions.Equal(75, cidRange.Map(10, 1), null);
        JavaAssertions.Equal(-1, cidRange.Map(30, 1), null);
        JavaAssertions.Equal(-1, cidRange.Map(10, 2), null);
        JavaAssertions.Equal(0, cidRange.Unmap(65), null);
        JavaAssertions.Equal(10, cidRange.Unmap(75), null);
        JavaAssertions.Equal(-1, cidRange.Unmap(100), null);
    }

    internal virtual void TestCIDRangeTwoByte() {
        var cidRange = new CIDRange(256, 280, 65, 2);
        JavaAssertions.Equal(2, cidRange.CodeLength, null);
        JavaAssertions.Equal(65, cidRange.Map(new byte[] { (byte)1, (byte)0 }), null);
        JavaAssertions.Equal(75, cidRange.Map(new byte[] { (byte)1, (byte)10 }), null);
        JavaAssertions.Equal(-1, cidRange.Map(new byte[] { (byte)1, (byte)30 }), null);
        JavaAssertions.Equal(-1, cidRange.Map(new byte[] { (byte)10 }), null);
        JavaAssertions.Equal(65, cidRange.Map(256, 2), null);
        JavaAssertions.Equal(75, cidRange.Map(266, 2), null);
        JavaAssertions.Equal(-1, cidRange.Map(290, 2), null);
        JavaAssertions.Equal(-1, cidRange.Map(256, 1), null);
        JavaAssertions.Equal(256, cidRange.Unmap(65), null);
        JavaAssertions.Equal(266, cidRange.Unmap(75), null);
        JavaAssertions.Equal(-1, cidRange.Unmap(100), null);
    }

    [Xunit.Fact]
    public void __Upstream_2307912061_5f923c339630e821() {
        try {
            TestCIDRangeOneByte();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2717360739_49347381dae4b763() {
        try {
            TestCIDRangeTwoByte();
        } finally { }
    }
}
