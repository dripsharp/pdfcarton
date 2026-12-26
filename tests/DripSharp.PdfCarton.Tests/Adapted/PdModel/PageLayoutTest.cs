// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;
using Xunit;

namespace DripSharp.PdfCarton.PdModel;

public class PageLayoutTest {
    [Fact]
    public void TestValues() {
        var pageLayoutSet = JavaCompat.EnumSetNoneOf<PageLayout>(typeof(PageLayout));
        ISet<string> stringSet = new HashSet<string>();
        foreach (var pl in PageLayout.Values()) {
            var s = pl.StringValue;
            stringSet.Add(s);
            pageLayoutSet.Add(PageLayout.FromString(Support.TestPath("pdfbox", s)));
        }
        JavaAssertions.Equal(PageLayout.Values().Length, pageLayoutSet.Count, null);
        JavaAssertions.Equal(PageLayout.Values().Length, stringSet.Count, null);
    }

    [Fact]
    public void FromStringInputNotNullOutputIllegalArgumentException() {
        JavaAssertions.Throws<ArgumentException>(() => PageLayout.FromString("SinglePag"), null);
    }
}
