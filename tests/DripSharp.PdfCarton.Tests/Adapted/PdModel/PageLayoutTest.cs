// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Tests;
using DripSharp.Runtime;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.PdModel;

public class PageLayoutTest {
    internal virtual void TestValues() {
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

    internal virtual void FromStringInputNotNullOutputIllegalArgumentException() {
        JavaAssertions.Throws<ArgumentException>(() => PageLayout.FromString("SinglePag"), null);
    }

    [Xunit.Fact]
    public void __Upstream_3325848072_c122ab2b2aee7668() {
        try {
            FromStringInputNotNullOutputIllegalArgumentException();
        } finally { }
    }

    [Xunit.Fact]
    public void __Upstream_3943405652_2ee212001a38e9c3() {
        try {
            TestValues();
        } finally { }
    }
}
