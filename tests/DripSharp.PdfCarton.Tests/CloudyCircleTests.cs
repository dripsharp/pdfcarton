// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

using DripSharp.PdfCarton.PdModel;
using DripSharp.PdfCarton.PdModel.Interactive.Annotations;
using SkiaSharp;
using Xunit;

namespace DripSharp.PdfCarton.Tests;

/// <summary>Cloudy circles whose ellipse is flattened into lines before the curls are counted.</summary>
public sealed class CloudyCircleTests {
    const long Megabyte = 1 << 20;

    // A negative width moves the ellipse out by a tenth of itself: 2e15 units, which flattening
    // to half a unit would make 149 million lines. The plain ellipse has four curves.
    [Theory]
    [InlineData("/BS<</W -20000000000000000>>")]
    [InlineData("/BS<</W -21234567890123456>>")]
    [InlineData("/Border[0 0 -20000000000000000]")]
    public void AHugeNegativeWidthGivesAPlainBorder(string width) {
        var pdf = Page(
            $"/Rect[0 0 90 90]{width}/BE<</S/C/I 1>>",
            "/Subtype/Square/Rect[92 92 98 98]/IC[1 0 0]"
        );

        var start = GC.GetAllocatedBytesForCurrentThread();
        using var page = AttackFileTests.RenderPage(pdf);
        var allocated = GC.GetAllocatedBytesForCurrentThread() - start;

        Assert.InRange(allocated, 0, 20 * Megabyte);
        Assert.Equal(SKColors.Blue, page.GetPixel(45, 55));
        // The annotation after it is drawn.
        Assert.Equal(SKColors.Red, page.GetPixel(95, 5));
        Assert.Equal(4, Curves(pdf));
    }

    [Theory]
    [InlineData("/Rect[0 0 90 90]/BE<</S/C/I 1>>")]
    [InlineData("/Rect[0 0 14400 14400]/BE<</S/C/I 1>>")]
    public void OrdinaryCirclesKeepTheirCloud(string entries) =>
        Assert.InRange(Curves(Page(entries)), 20, 100_000);

    static int Curves(byte[] pdf) {
        using var document = Loader.LoadPDF(pdf);
        var circle =
            document.GetPage(0).GetAnnotations(_ => true).OfType<PDAnnotationCircle>().Single();
        circle.ConstructAppearances(document);
        using var contents = circle.GetNormalAppearanceStream().COSObject.CreateInputStream();
        using var reader = new StreamReader(contents);
        return reader.ReadToEnd().Split('\n').Count(line => line.EndsWith(" c"));
    }

    static byte[] Page(string circle, string others = "") {
        var second = others.Length == 0 ? "" : $"<</Type/Annot{others}/C[1 0 0]>>";
        return AttackFileTests.Pdf(
            "/MediaBox[0 0 100 100]/Annots["
                + $"<</Type/Annot/Subtype/Circle{circle}/C[1 0 0]/IC[0 0 1]>>{second}]",
            "4 0 R",
            AttackFileTests.Stream("", [])
        );
    }
}
