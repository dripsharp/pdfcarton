// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.Testing;

namespace DripSharp.PdfCarton.Cos;

public class COSDictionaryTest {
    internal virtual void TestCOSDictionaryNotEqualsCOSStream() {
        var cosDictionary = new COSDictionary();
        var cosStream = new COSStream();
        cosDictionary.SetItem(COSName.Be, COSName.Be);
        cosDictionary.SetInt(COSName.Length, 0);
        cosStream.SetItem(COSName.Be, COSName.Be);
        JavaAssertions.NotEqual(
            cosDictionary,
            cosStream,
            "a COSDictionary shall not be equal to a COSStream with the same dictionary entries"
        );
        JavaAssertions.NotEqual(
            cosStream,
            cosDictionary,
            "a COSStream shall not be equal to a COSDictionary with the same dictionary entries"
        );
    }

    [Xunit.Fact]
    public void __Upstream_0648835328_9b31eadbc037a47b() {
        try {
            TestCOSDictionaryNotEqualsCOSStream();
        } finally { }
    }
}
