// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.Testing;

namespace DripSharp.PdfCarton.Fonts.Afm;

public class CompositePartTest {
    internal virtual void TestCompositePart() {
        var compositePart = new CompositePart("name", 10, 20);
        JavaAssertions.Equal("name", compositePart.Name, null);
        JavaAssertions.Equal(10, compositePart.XDisplacement, null);
        JavaAssertions.Equal(20, compositePart.YDisplacement, null);
    }

    [Xunit.Fact]
    public void __Upstream_0995170216_8b1019115d570d4f() {
        try {
            TestCompositePart();
        } finally { }
    }
}
