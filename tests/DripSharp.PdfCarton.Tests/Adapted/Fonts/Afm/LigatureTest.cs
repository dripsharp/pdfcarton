// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.Testing;

namespace DripSharp.PdfCarton.Fonts.Afm;

public class LigatureTest {
    internal virtual void TestLigature() {
        var ligature = new Ligature("successor", "ligature");
        JavaAssertions.Equal("successor", ligature.Successor, null);
        JavaAssertions.Equal("ligature", ligature.LigatureName, null);
    }

    [Xunit.Fact]
    public void __Upstream_3847340733_d0b397b2be09c63b() {
        try {
            TestLigature();
        } finally { }
    }
}
