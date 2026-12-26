// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.Testing;
using Xunit;

namespace DripSharp.PdfCarton.Fonts.Afm;

public class LigatureTest {
    [Fact]
    public void TestLigature() {
        var ligature = new Ligature("successor", "ligature");
        JavaAssertions.Equal("successor", ligature.Successor, null);
        JavaAssertions.Equal("ligature", ligature.LigatureName, null);
    }
}
