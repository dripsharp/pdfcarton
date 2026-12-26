// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Preflight.Parser;
using DripSharp.PdfCarton.Tests;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.Preflight;

public class TestPDFBox3741 {
    internal virtual void testPDFBox3741() {
        var result = PreflightParser.Validate(
            Support.TestFile(Support.TestPath("preflight", "src/test/resources/PDFBOX-3741.pdf"))
        );
        JavaAssertions.False(
            result.IsValid,
            Support.TestPath("preflight", "File PDFBOX-3741.pdf should be detected as not PDF/A-1b")
        );
        JavaAssertions.Equal(1, result.ErrorsList.Count, "List should contain one result");
        JavaAssertions.Equal("2.4.3", result.ErrorsList[0].ErrorCode, null);
    }

    [Xunit.Fact]
    public void __Upstream_1724550412_43d651e90d8e33fc() {
        try {
            testPDFBox3741();
        } finally { }
    }
}
