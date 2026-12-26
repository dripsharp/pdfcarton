// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.Runtime;
using DripSharp.Testing;
using Xunit;

namespace DripSharp.PdfCarton.Fonts.Afm;

public class CompositeTest {
    [Fact]
    public void TestComposite() {
        var composite = new Composite("name");
        JavaAssertions.Equal("name", composite.Name, null);
        JavaAssertions.Equal(0, composite.Parts.Count, null);
        var compositePart = new CompositePart("name", 10, 20);
        composite.AddPart(compositePart);
        var parts = composite.Parts;
        JavaAssertions.Equal(1, parts.Count, null);
        JavaAssertions.Equal("name", parts[0].Name, null);
        JavaAssertions.Throws<NotSupportedException>(
            () => JavaCompat.Add(parts, compositePart),
            null
        );
    }
}
