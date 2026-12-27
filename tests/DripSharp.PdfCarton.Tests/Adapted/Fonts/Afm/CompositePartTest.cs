// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.Testing;
using Xunit;

namespace DripSharp.PdfCarton.Fonts.Afm;

public class CompositePartTest {
    [Fact]
    public void TestCompositePart() {
        var compositePart = new CompositePart("name", 10, 20);
        JavaAssertions.Equal("name", compositePart.Name, null);
        JavaAssertions.Equal(10, compositePart.XDisplacement, null);
        JavaAssertions.Equal(20, compositePart.YDisplacement, null);
    }
}
