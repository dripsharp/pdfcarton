// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.Testing;

namespace DripSharp.PdfCarton.Fonts.Cmap;

public class TestCodespaceRange {
    internal virtual void TestCodeLength() {
        var startBytes1 = new byte[] { (byte)0 };
        var endBytes1 = new byte[] { (byte)32 };
        var range1 = new CodespaceRange(startBytes1, endBytes1);
        JavaAssertions.Equal(1, range1.CodeLength, null);
        var startBytes2 = new byte[] { (byte)0, (byte)0 };
        var endBytes2 = new byte[] { (byte)1, (byte)32 };
        var range2 = new CodespaceRange(startBytes2, endBytes2);
        JavaAssertions.Equal(2, range2.CodeLength, null);
    }

    internal virtual void TestConstructor() {
        var startBytes1 = new byte[] { (byte)0 };
        var endBytes2 = new byte[] { (byte)0xFF, (byte)0xFF };
        new CodespaceRange(startBytes1, endBytes2);
        var startBytes3 = new byte[] { (byte)1 };
        var endBytes4 = new byte[] { (byte)1, (byte)32 };
        JavaAssertions.Throws<ArgumentException>(
            () => new CodespaceRange(startBytes3, endBytes4),
            null
        );
    }

    internal virtual void TestMatches() {
        var startBytes1 = new byte[] { (byte)0 };
        var endBytes1 = new byte[] { (byte)0xA0 };
        var range1 = new CodespaceRange(startBytes1, endBytes1);
        JavaAssertions.True(range1.Matches(new byte[] { (byte)0 }), null);
        JavaAssertions.True(range1.Matches(new byte[] { (byte)0xA0 }), null);
        JavaAssertions.True(range1.Matches(new byte[] { (byte)16 }), null);
        JavaAssertions.False(range1.Matches(new byte[] { (byte)0xA1 }), null);
        JavaAssertions.False(range1.Matches(new byte[] { (byte)0xD0 }), null);
        JavaAssertions.False(range1.Matches(new byte[] { (byte)0, (byte)16 }), null);
        var startBytes2 = new byte[] { (byte)0x81, (byte)64 };
        var endBytes2 = new byte[] { (byte)0x9F, (byte)0xFC };
        var range2 = new CodespaceRange(startBytes2, endBytes2);
        JavaAssertions.True(range2.Matches(new byte[] { (byte)0x81, (byte)64 }), null);
        JavaAssertions.True(range2.Matches(new byte[] { (byte)0x81, (byte)0xFC }), null);
        JavaAssertions.True(range2.Matches(new byte[] { (byte)0x81, (byte)64 }), null);
        JavaAssertions.True(range2.Matches(new byte[] { (byte)0x9F, (byte)64 }), null);
        JavaAssertions.True(range2.Matches(new byte[] { (byte)0x81, (byte)101 }), null);
        JavaAssertions.True(range2.Matches(new byte[] { (byte)0x90, (byte)64 }), null);
        JavaAssertions.False(range2.Matches(new byte[] { (byte)0x81, (byte)0xFD }), null);
        JavaAssertions.False(range2.Matches(new byte[] { (byte)0xA0, (byte)64 }), null);
        JavaAssertions.False(range2.Matches(new byte[] { (byte)0x81, (byte)32 }), null);
        JavaAssertions.False(range2.Matches(new byte[] { (byte)16, (byte)64 }), null);
        JavaAssertions.False(range2.Matches(new byte[] { (byte)0x82, (byte)32 }), null);
        JavaAssertions.False(range2.Matches(new byte[] { (byte)0 }), null);
    }

    [Xunit.Fact]
    public void __Upstream_0297927013_11b313f19262d04c() {
        try {
            TestCodeLength();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_4194569224_b5761cb612b0f651() {
        try {
            TestConstructor();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2595746881_ae057b5348642a96() {
        try {
            TestMatches();
        } finally { }
    }
}
