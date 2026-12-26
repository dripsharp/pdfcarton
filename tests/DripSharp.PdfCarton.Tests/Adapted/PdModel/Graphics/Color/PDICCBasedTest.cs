// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.Testing;

namespace DripSharp.PdfCarton.PdModel.Graphics.Color;

public class PDICCBasedTest {
    internal virtual void TestConstructor() {
        var doc = new PDDocument();
        var iccBased = new PDICCBased(doc);
        JavaAssertions.Equal("ICCBased", iccBased.Name, null);
        JavaAssertions.NotNull(iccBased.PDStream, null);
    }

    [Xunit.Fact]
    public void __Upstream_4194569224_6eb6955ea3260368() {
        try {
            TestConstructor();
        } finally { }
    }
}
