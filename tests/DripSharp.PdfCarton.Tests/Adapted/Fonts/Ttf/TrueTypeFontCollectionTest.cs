// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.Fonts.Ttf;

public class TrueTypeFontCollectionTest {
    internal virtual void TestNumberOfFonts() {
        var payload = new byte[] {
            (byte)116,
            (byte)116,
            (byte)99,
            (byte)102,
            (byte)0,
            (byte)0,
            (byte)0,
            (byte)0,
            (byte)127,
            (byte)0xFF,
            (byte)0xFF,
            (byte)0xFF,
        };
        JavaAssertions.Throws<IOException>(
            () => new TrueTypeCollection(JavaCompat.NewMemoryStream(payload)),
            "Invalid number of fonts not detected!"
        );
    }

    [Xunit.Fact]
    public void __Upstream_2711494514_cda9d86807882708() {
        try {
            TestNumberOfFonts();
        } finally { }
    }
}
