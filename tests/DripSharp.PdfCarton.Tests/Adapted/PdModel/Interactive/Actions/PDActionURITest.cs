// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Tests;
using DripSharp.Testing;
using Xunit;

namespace DripSharp.PdfCarton.PdModel.Interactive.Actions;

public class PDActionURITest {
    [Fact]
    public void TestUTF8URI() {
        var actionURI = new PDActionURI();
        JavaAssertions.Null(actionURI.URI, null);
        actionURI.URI = Support.TestPath(
            "pdfbox",
            "http://\u00E7\u00B5\u201E\u00E5\u0152\u00B6\u00E6\u203A\u00BF\u00E7\u00B6\u017D.com/"
        );
        JavaAssertions.Equal("http://\u7D4C\u55B6\u627F\u7D99.com/", actionURI.URI, null);
    }

    [Fact]
    public void TestUTF16BEURI() {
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

    [Fact]
    public void TestUTF16LEURI() {
        var actionURI = new PDActionURI();
        var utf16URI = COSString.ParseHex("FFFE68007400740070003A00");
        actionURI.COSObject.SetItem(COSName.Uri, utf16URI);
        JavaAssertions.Equal("http:", actionURI.URI, null);
    }

    [Fact]
    public void TestUTF7URI() {
        var actionURI = new PDActionURI();
        actionURI.URI = Support.TestPath("pdfbox", "http://pdfbox.apache.org/");
        JavaAssertions.Equal("http://pdfbox.apache.org/", actionURI.URI, null);
    }
}
