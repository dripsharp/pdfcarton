// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Cos;
using Xunit;

namespace DripSharp.PdfCarton.PdModel;

public class PageLayoutTest {
    [Theory]
    [InlineData("SinglePage", PageLayout.SinglePage)]
    [InlineData("OneColumn", PageLayout.OneColumn)]
    [InlineData("TwoColumnLeft", PageLayout.TwoColumnLeft)]
    [InlineData("TwoColumnRight", PageLayout.TwoColumnRight)]
    [InlineData("TwoPageLeft", PageLayout.TwoPageLeft)]
    [InlineData("TwoPageRight", PageLayout.TwoPageRight)]
    public void ReadsAndWritesNames(string name, PageLayout layout) {
        using var document = new PDDocument();
        var catalog = document.DocumentCatalog;
        catalog.PageLayout = layout;
        Assert.Equal(name, catalog.COSObject.GetNameAsString(COSName.PageLayout));
        Assert.Equal(layout, catalog.PageLayout);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("SinglePag")]
    [InlineData("2")]
    public void OtherNamesAreSinglePage(string name) {
        using var document = new PDDocument();
        var catalog = document.DocumentCatalog;
        catalog.COSObject.SetName(COSName.PageLayout, name);
        Assert.Equal(PageLayout.SinglePage, catalog.PageLayout);
    }
}
