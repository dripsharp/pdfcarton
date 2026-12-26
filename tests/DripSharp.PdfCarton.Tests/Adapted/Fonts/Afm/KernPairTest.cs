// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.Testing;

namespace DripSharp.PdfCarton.Fonts.Afm;

public class KernPairTest {
    internal virtual void TestKernPair() {
        var kernPair = new KernPair("firstKernCharacter", "secondKernCharacter", 10.0F, 20.0F);
        JavaAssertions.Equal("firstKernCharacter", kernPair.FirstKernCharacter, null);
        JavaAssertions.Equal("secondKernCharacter", kernPair.SecondKernCharacter, null);
        JavaAssertions.Equal(10.0F, kernPair.X, null, 0.0F);
        JavaAssertions.Equal(20.0F, kernPair.Y, null, 0.0F);
    }

    [Xunit.Fact]
    public void __Upstream_3175317442_e67827d6ce66be80() {
        try {
            TestKernPair();
        } finally { }
    }
}
