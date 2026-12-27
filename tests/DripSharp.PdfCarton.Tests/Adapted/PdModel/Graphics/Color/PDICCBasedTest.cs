// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.Testing;
using Xunit;

namespace DripSharp.PdfCarton.PdModel.Graphics.Color;

public class PDICCBasedTest {
    [Fact]
    public void TestConstructor() {
        var doc = new PDDocument();
        var iccBased = new PDICCBased(doc);
        JavaAssertions.Equal("ICCBased", iccBased.Name, null);
        JavaAssertions.NotNull(iccBased.PDStream, null);
    }
}
