// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.Fonts.Afm;

public class CompositeTest {
    internal virtual void TestComposite() {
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

    [Xunit.Fact]
    public void __Upstream_1417433621_192ad7027e0e8ffc() {
        try {
            TestComposite();
        } finally { }
    }
}
