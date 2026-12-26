// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Tests;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.PdModel.Interactive.Actions;

public class PDActionURITest {
    internal virtual void TestUTF8URI() {
        var actionURI = new PDActionURI();
        JavaAssertions.Null(actionURI.URI, null);
        actionURI.URI = Support.TestPath(
            "pdfbox",
            "http://\u00E7\u00B5\u201E\u00E5\u0152\u00B6\u00E6\u203A\u00BF\u00E7\u00B6\u017D.com/"
        );
        JavaAssertions.Equal("http://\u7D4C\u55B6\u627F\u7D99.com/", actionURI.URI, null);
    }

    internal virtual void TestUTF16BEURI() {
        var actionURI = new PDActionURI();
        var utf16URI = COSString.ParseHex(
            Support.TestPath(
                "pdfbox",
                "FEFF0068007400740070003A002F002F007700770077002E006E00610070002E006500640075002F0063006100740061006C006F0067002F00310031003100340030002E00680074006D006C"
            )
        );
        actionURI.COSObject.SetItem(COSName.Uri, utf16URI);
        JavaAssertions.Equal("http://www.nap.edu/catalog/11140.html", actionURI.URI, null);
    }

    internal virtual void TestUTF16LEURI() {
        var actionURI = new PDActionURI();
        var utf16URI = COSString.ParseHex("FFFE68007400740070003A00");
        actionURI.COSObject.SetItem(COSName.Uri, utf16URI);
        JavaAssertions.Equal("http:", actionURI.URI, null);
    }

    internal virtual void TestUTF7URI() {
        var actionURI = new PDActionURI();
        actionURI.URI = Support.TestPath("pdfbox", "http://pdfbox.apache.org/");
        JavaAssertions.Equal("http://pdfbox.apache.org/", actionURI.URI, null);
    }

    [Xunit.Fact]
    public void __Upstream_2298623439_118f23d8c8bc48cd() {
        try {
            TestUTF16BEURI();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_2307858649_53e6a2b970358b33() {
        try {
            TestUTF16LEURI();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0689851114_b111e30e25a8ceea() {
        try {
            TestUTF7URI();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_0689880905_b2c8f36bbb46f7e5() {
        try {
            TestUTF8URI();
        } finally { }
    }
}
