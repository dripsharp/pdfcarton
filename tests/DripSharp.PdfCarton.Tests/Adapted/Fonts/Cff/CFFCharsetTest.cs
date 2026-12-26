// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Tests;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.Fonts.Cff;

public class CFFCharsetTest {
    internal virtual void TestEmbeddedCharset() {
        var embeddedCharsetCID = new EmbeddedCharset(true);
        JavaAssertions.True(embeddedCharsetCID.IsCIDFont, null);
        embeddedCharsetCID.AddCID(10, 20);
        JavaAssertions.Equal(10, embeddedCharsetCID.GetGIDForCID(20), null);
        JavaAssertions.Equal(20, embeddedCharsetCID.GetCIDForGID(10), null);
        JavaAssertions.Equal(0, embeddedCharsetCID.GetGIDForCID(99), null);
        JavaAssertions.Equal(0, embeddedCharsetCID.GetCIDForGID(99), null);
        JavaAssertions.Throws<InvalidOperationException>(
            () => embeddedCharsetCID.GetSIDForGID(0),
            null
        );
        JavaAssertions.Throws<InvalidOperationException>(
            () => embeddedCharsetCID.GetGIDForSID(0),
            null
        );
        JavaAssertions.Throws<InvalidOperationException>(
            () => embeddedCharsetCID.AddSID(0, 0, "test"),
            null
        );
        JavaAssertions.Throws<InvalidOperationException>(
            () => embeddedCharsetCID.GetSID("test"),
            null
        );
        JavaAssertions.Throws<InvalidOperationException>(
            () => embeddedCharsetCID.GetNameForGID(0),
            null
        );
        var embeddedCharsetType1 = new EmbeddedCharset(false);
        JavaAssertions.False(embeddedCharsetType1.IsCIDFont, null);
        embeddedCharsetType1.AddSID(10, 20, "test");
        JavaAssertions.Equal(20, embeddedCharsetType1.GetSID("test"), null);
        JavaAssertions.Equal(10, embeddedCharsetType1.GetGIDForSID(20), null);
        JavaAssertions.Equal(20, embeddedCharsetType1.GetSIDForGID(10), null);
        JavaAssertions.Equal(0, embeddedCharsetType1.GetGIDForSID(99), null);
        JavaAssertions.Equal(0, embeddedCharsetType1.GetSIDForGID(99), null);
        JavaAssertions.Throws<InvalidOperationException>(
            () => embeddedCharsetType1.GetCIDForGID(0),
            null
        );
        JavaAssertions.Throws<InvalidOperationException>(
            () => embeddedCharsetType1.GetGIDForCID(0),
            null
        );
        JavaAssertions.Throws<InvalidOperationException>(
            () => embeddedCharsetType1.AddCID(0, 0),
            null
        );
    }

    internal virtual void TestCFFCharsetCID() {
        var cffCharsetCID = new CFFCharsetCID();
        JavaAssertions.True(cffCharsetCID.IsCIDFont, null);
        cffCharsetCID.AddCID(10, 20);
        JavaAssertions.Equal(10, cffCharsetCID.GetGIDForCID(20), null);
        JavaAssertions.Equal(20, cffCharsetCID.GetCIDForGID(10), null);
        JavaAssertions.Equal(0, cffCharsetCID.GetGIDForCID(99), null);
        JavaAssertions.Equal(0, cffCharsetCID.GetCIDForGID(99), null);
        JavaAssertions.Throws<InvalidOperationException>(() => cffCharsetCID.GetSIDForGID(0), null);
        JavaAssertions.Throws<InvalidOperationException>(() => cffCharsetCID.GetGIDForSID(0), null);
        JavaAssertions.Throws<InvalidOperationException>(
            () => cffCharsetCID.AddSID(0, 0, "test"),
            null
        );
        JavaAssertions.Throws<InvalidOperationException>(() => cffCharsetCID.GetSID("test"), null);
        JavaAssertions.Throws<InvalidOperationException>(
            () => cffCharsetCID.GetNameForGID(0),
            null
        );
    }

    internal virtual void TestCFFCharsetType1() {
        var cffCharsetType1 = new CFFCharsetType1();
        JavaAssertions.False(cffCharsetType1.IsCIDFont, null);
        cffCharsetType1.AddSID(10, 20, "test");
        JavaAssertions.Equal(20, cffCharsetType1.GetSID("test"), null);
        JavaAssertions.Equal(10, cffCharsetType1.GetGIDForSID(20), null);
        JavaAssertions.Equal(20, cffCharsetType1.GetSIDForGID(10), null);
        JavaAssertions.Equal(0, cffCharsetType1.GetGIDForSID(99), null);
        JavaAssertions.Equal(0, cffCharsetType1.GetSIDForGID(99), null);
        JavaAssertions.Throws<InvalidOperationException>(
            () => cffCharsetType1.GetCIDForGID(0),
            null
        );
        JavaAssertions.Throws<InvalidOperationException>(
            () => cffCharsetType1.GetGIDForCID(0),
            null
        );
        JavaAssertions.Throws<InvalidOperationException>(() => cffCharsetType1.AddCID(0, 0), null);
    }

    internal virtual void TestCFFExpertCharset() {
        var cffExpertCharset = CFFExpertCharset.Instance;
        JavaAssertions.Equal(0, cffExpertCharset.GetSIDForGID(0), null);
        JavaAssertions.Equal(
            0,
            cffExpertCharset.GetSID(Support.TestPath("fontbox", ".notdef")),
            null
        );
        JavaAssertions.Equal(".notdef", cffExpertCharset.GetNameForGID(0), null);
        JavaAssertions.Equal(253, cffExpertCharset.GetSIDForGID(32), null);
        JavaAssertions.Equal(253, cffExpertCharset.GetSID("asuperior"), null);
        JavaAssertions.Equal("asuperior", cffExpertCharset.GetNameForGID(32), null);
        JavaAssertions.Equal(240, cffExpertCharset.GetSIDForGID(17), null);
        JavaAssertions.Equal(240, cffExpertCharset.GetSID("oneoldstyle"), null);
        JavaAssertions.Equal("oneoldstyle", cffExpertCharset.GetNameForGID(17), null);
        JavaAssertions.Equal(347, cffExpertCharset.GetSIDForGID(134), null);
        JavaAssertions.Equal(347, cffExpertCharset.GetSID("Agravesmall"), null);
        JavaAssertions.Equal("Agravesmall", cffExpertCharset.GetNameForGID(134), null);
    }

    internal virtual void TestCFFExpertSubsetCharset() {
        var cffExpertSubsetCharset = CFFExpertSubsetCharset.Instance;
        JavaAssertions.Equal(0, cffExpertSubsetCharset.GetSIDForGID(0), null);
        JavaAssertions.Equal(
            0,
            cffExpertSubsetCharset.GetSID(Support.TestPath("fontbox", ".notdef")),
            null
        );
        JavaAssertions.Equal(".notdef", cffExpertSubsetCharset.GetNameForGID(0), null);
        JavaAssertions.Equal(246, cffExpertSubsetCharset.GetSIDForGID(19), null);
        JavaAssertions.Equal(246, cffExpertSubsetCharset.GetSID("sevenoldstyle"), null);
        JavaAssertions.Equal("sevenoldstyle", cffExpertSubsetCharset.GetNameForGID(19), null);
        JavaAssertions.Equal(324, cffExpertSubsetCharset.GetSIDForGID(61), null);
        JavaAssertions.Equal(324, cffExpertSubsetCharset.GetSID("onethird"), null);
        JavaAssertions.Equal("onethird", cffExpertSubsetCharset.GetNameForGID(61), null);
        JavaAssertions.Equal(345, cffExpertSubsetCharset.GetSIDForGID(85), null);
        JavaAssertions.Equal(345, cffExpertSubsetCharset.GetSID("periodinferior"), null);
        JavaAssertions.Equal("periodinferior", cffExpertSubsetCharset.GetNameForGID(85), null);
    }

    internal virtual void TestCFFISOAdobeCharset() {
        var cffISOAdobeCharset = CFFISOAdobeCharset.Instance;
        JavaAssertions.Equal(0, cffISOAdobeCharset.GetSIDForGID(0), null);
        JavaAssertions.Equal(
            0,
            cffISOAdobeCharset.GetSID(Support.TestPath("fontbox", ".notdef")),
            null
        );
        JavaAssertions.Equal(".notdef", cffISOAdobeCharset.GetNameForGID(0), null);
        JavaAssertions.Equal(32, cffISOAdobeCharset.GetSIDForGID(32), null);
        JavaAssertions.Equal(32, cffISOAdobeCharset.GetSID("question"), null);
        JavaAssertions.Equal("question", cffISOAdobeCharset.GetNameForGID(32), null);
        JavaAssertions.Equal(76, cffISOAdobeCharset.GetSIDForGID(76), null);
        JavaAssertions.Equal(76, cffISOAdobeCharset.GetSID("k"), null);
        JavaAssertions.Equal("k", cffISOAdobeCharset.GetNameForGID(76), null);
        JavaAssertions.Equal(218, cffISOAdobeCharset.GetSIDForGID(218), null);
        JavaAssertions.Equal(218, cffISOAdobeCharset.GetSID("odieresis"), null);
        JavaAssertions.Equal("odieresis", cffISOAdobeCharset.GetNameForGID(218), null);
    }

    [Xunit.Fact]
    public void __Upstream_3738988835_deb7980cdf212583() {
        try {
            TestCFFCharsetCID();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2592786268_1d1583f99f32ee64() {
        try {
            TestCFFCharsetType1();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3813013713_1906543b1dce6dea() {
        try {
            TestCFFExpertCharset();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_1001191567_954d464dc5fd630f() {
        try {
            TestCFFExpertSubsetCharset();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2782742225_f9b47569bef9b317() {
        try {
            TestCFFISOAdobeCharset();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2755415152_6555473ed2bb70b3() {
        try {
            TestEmbeddedCharset();
        } finally { }
    }
}
