// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Cos;
using Xunit;

namespace DripSharp.PdfCarton.PdModel;

public class PageModeTest {
    [Theory]
    [InlineData("UseNone", PageMode.UseNone)]
    [InlineData("UseOutlines", PageMode.UseOutlines)]
    [InlineData("UseThumbs", PageMode.UseThumbs)]
    [InlineData("FullScreen", PageMode.FullScreen)]
    [InlineData("UseOC", PageMode.UseOptionalContent)]
    [InlineData("UseAttachments", PageMode.UseAttachments)]
    public void ReadsAndWritesNames(string name, PageMode mode) {
        using var document = new PDDocument();
        var catalog = document.DocumentCatalog;
        catalog.PageMode = mode;
        Assert.Equal(name, catalog.COSObject.GetNameAsString(COSName.PageMode));
        Assert.Equal(mode, catalog.PageMode);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("Dulacb`ecj")]
    [InlineData("3")]
    [InlineData("UseOptionalContent")]
    public void OtherNamesAreUseNone(string name) {
        using var document = new PDDocument();
        var catalog = document.DocumentCatalog;
        catalog.COSObject.SetName(COSName.PageMode, name);
        Assert.Equal(PageMode.UseNone, catalog.PageMode);
    }
}
