// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Common.Function;
using DripSharp.PdfCarton.PdModel.Graphics.Color;
using DripSharp.PdfCarton.Rendering;
using SkiaSharp;
using Xunit;
using static DripSharp.PdfCarton.Tests.AttackFileTests;

namespace DripSharp.PdfCarton.Tests;

/// <summary>
/// A calculator function that cannot be evaluated is an IOException. What is painted with it is
/// left out, and the rest of the page is drawn.
/// </summary>
public sealed class CalculatorFunctionErrorTests : IDisposable {
    readonly SettingsTests.Messages messages = new();

    public CalculatorFunctionErrorTests() => PdfCartonSettings.LoggerFactory = messages;

    public void Dispose() {
        PdfCartonSettings.LoggerFactory = null;
        PdfCartonSettings.MaxPageTime = PdfCartonSettings.DefaultMaxPageTime;
    }

    // The input is 1.0, a real.
    [Theory]
    // Unknown operators
    [InlineData("foo", "Unknown operator or name: foo")]
    [InlineData("1e", "Unknown operator or name: 1e")]
    // Wrong operand types
    [InlineData("if", "Expected a procedure but found Real")]
    [InlineData("{ } if", "Expected a boolean but found Real")]
    [InlineData("1 2 ifelse", "Expected a procedure but found Integer")]
    [InlineData("2 idiv", "Expected an integer but found Real")]
    [InlineData("2 bitshift", "Expected an integer but found Real")]
    [InlineData("2 and", "Operands must be")]
    [InlineData("not", "Operand must be")]
    [InlineData("{ } add", "Expected a number")]
    [InlineData("{ } lt", "Expected a number but found Procedure")]
    [InlineData("{ } sin", "Expected a number but found Procedure")]
    // Invalid arguments
    [InlineData("pop -1 sqrt", "argument must be nonnegative")]
    [InlineData("pop 1 0 idiv", "divide by zero")]
    [InlineData("pop 1 0 mod", "divide by zero")]
    [InlineData("-1 index", "rangecheck")]
    [InlineData("true { -1 sqrt } if", "argument must be nonnegative")] // in a procedure
    public void AFunctionThatCannotBeEvaluatedIsAnIOException(string program, string message) {
        var function = Create(program);

        for (var time = 0; time < 2; time++) {
            var error = Assert.ThrowsAny<IOException>(() => function.Eval([1]));
            Assert.Contains(message, error.Message);
        }
    }

    [Theory]
    [InlineData("99999999999")]
    [InlineData(".")]
    [InlineData("} }")]
    public void AFunctionThatCannotBeParsedIsAnIOException(string program) =>
        Assert.ThrowsAny<IOException>(() => Create(program));

    [Fact]
    public void AFunctionStillWorksAfterAnInputThatFails() {
        var function = Create("0.5 sub sqrt", "-1 1");

        Assert.ThrowsAny<IOException>(() => function.Eval([0]));
        Assert.Equal([0.5f], function.Eval([0.75f]));
    }

    [Fact]
    public void WhatIsNotAboutTheFunctionPasses() {
        const int depth = 200_000;
        var nested = Create(new string('{', depth) + new string('}', depth));
        Assert.Throws<InsufficientExecutionStackException>(() => nested.Eval([1]));

        var function = Create("foo");
        PdfCartonSettings.MaxPageTime = TimeSpan.FromMilliseconds(1);
        using var budget = PageBudget.Begin();
        Thread.Sleep(50);
        Assert.Throws<PageLimitException>(() => function.Eval([1]));
    }

    // Each page must look like the one without what is painted with the function.
    public static TheoryData<string, string> Paints => new() {
        // Separation, DeviceN, Indexed, and a function of another type that calls it
        { "/Separation cs 0.5 scn 0 0 100 100 re f", "" },
        { "/Separation CS 0.5 SCN 10 w 5 5 90 90 re S", "10 w" },
        { "/DeviceN cs 0.5 scn 0 0 100 100 re f", "" },
        { "/Stitched cs 0.5 scn 0 0 100 100 re f", "" },
        // Not in the color before it.
        { "0 0 1 rg /Indexed cs 1 scn 0 0 100 100 re f", "" },
        { "/Separation cs 0.5 scn 0 1 0 RG 10 w 5 5 90 90 re B", "0 1 0 RG 10 w 5 5 90 90 re S" },
        {
            "BT /F 40 Tf 0 50 Td /Separation cs 0.5 scn (AB) Tj 0 1 0 rg (C) Tj ET",
            "BT /F 40 Tf 0 50 Td 3 Tr (AB) Tj 0 Tr 0 1 0 rg (C) Tj ET"
        },
        // Images
        { "q 90 0 0 90 0 0 cm /SeparationImage Do Q", "" },
        { "q 90 0 0 90 0 0 cm /DeviceNImage Do Q", "" },
        { "q 90 0 0 90 0 0 cm /IndexedImage Do Q", "" },
        { "q 90 0 0 90 0 0 cm BI /W 1 /H 1 /BPC 8 /CS /Separation ID \u0080 EI Q", "" },
        { "/Separation cs 0.5 scn q 90 0 0 90 0 0 cm BI /W 1 /H 1 /BPC 1 /IM true ID \0 EI Q", "" },
        // Shadings
        { "/Plane sh", "" },
        { "/Axial sh", "" },
        { "/Radial sh", "" },
        { "/Mesh sh", "" },
        { "/AxialInSeparation sh", "" },
        { "/Pattern cs /AxialPattern scn 0 0 100 100 re f", "" },
        // A tiling pattern without its own color
        {
            "/Uncolored cs 0.5 /Tiles scn 0 1 0 RG 10 w 5 5 90 90 re B",
            "0 1 0 RG 10 w 5 5 90 90 re S"
        },
        // Patterns through a stencil
        { $"/Pattern cs /AxialPattern scn {Stencil}", "" },
        { $"/Pattern cs /PlanePattern scn {Stencil}", "" },
        { $"/Uncolored cs 0.5 /Tiles scn {Stencil}", "" },
        { $"/Pattern cs /TilesInSeparation scn {Stencil}", "" },
        { $"q /MaskHalf gs /Pattern cs /AxialPattern scn {Stencil} Q", "" },
        { $"q /MaskTransfer gs /Pattern cs /RedTiles scn {Stencil} Q", "" },
        // Transfer functions of images
        { "q /Transfer gs 90 0 0 90 0 0 cm /GrayImage Do Q", "" },
        { "q /Transfers gs 90 0 0 90 0 0 cm /GrayImage Do Q", "" },
        { "q /Transfer gs 90 0 0 90 0 0 cm BI /W 1 /H 1 /BPC 8 /CS /G ID \u0080 EI Q", "" },
        // Soft masks: their transfer function, their background, and what is painted in them
        { "q /MaskTransfer gs 0 0 100 100 re f Q", "" },
        { "q /MaskBackground gs 0 0 100 100 re f Q", "" },
        { "q /MaskGroup gs 0 0 100 100 re f Q", "" },
    };

    [Theory]
    [MemberData(nameof(Paints))]
    public void OnlyWhatIsPaintedWithAFunctionThatFailsIsLeftOut(string contents, string without) {
        foreach (var program in (string[])["foo", "pop -1 sqrt", "if", "pop pop"]) {
            using var page = RenderPage(Page(program, contents));
            using var expected = RenderPage(Page(program, without));

            Assert.Equal(SKColors.Red, page.GetPixel(70, 30));
            Assert.Equal(expected.Bytes, page.Bytes);
        }
    }

    // The same paints do show with a function that works, or the test above would prove nothing.
    [Theory]
    [MemberData(nameof(Paints))]
    public void WhatIsPaintedWithAFunctionThatWorksIsDrawn(string contents, string without) {
        using var page = RenderPage(Page("0.3 mul", contents));
        using var expected = RenderPage(Page("0.3 mul", without));

        Assert.NotEqual(expected.Bytes, page.Bytes);
        Assert.DoesNotContain(messages.All, message => message.Contains("Damaged"));
    }

    // Java paints the gaps of a pattern black through a stencil.
    [Theory]
    [InlineData("/Pattern cs /ShortAxialPattern scn")]
    [InlineData("/Pattern cs /RedTiles scn")]
    [InlineData("/Uncolored cs 0.5 /Tiles scn")]
    [InlineData("/MaskHalf gs /Pattern cs /AxialPattern scn")]
    [InlineData("/MaskHalf gs /Pattern cs /RedTiles scn")]
    public void APatternShowsThroughAStencilAsInARectangle(string paint) {
        foreach (var dpi in (int[])[72, 144]) {
            using var stencil = RenderPage($"0 0 1 rg 0 0 100 100 re f q {paint} {Stencil} Q");
            using var rectangle = RenderPage($"0 0 1 rg 0 0 100 100 re f q {paint} 0 0 90 90 re f Q");

            // Every edge is at a multiple of 10, and can be a pixel off in the bitmap for the stencil.
            for (var y = 5; y < 100; y += 10) {
                for (var x = 5; x < 100; x += 10) {
                    var (left, top) = (x * dpi / 72, y * dpi / 72);
                    var (actual, expected) =
                        (stencil.GetPixel(left, top), rectangle.GetPixel(left, top));
                    Assert.True(
                        Difference(actual, expected) <= 4,
                        $"{x},{y}: {actual}, not {expected}"
                    );
                }
            }

            SKBitmap RenderPage(string contents) {
                using var document = Loader.LoadPDF(Page("0.3 mul", contents));
                return new PDFRenderer(document).RenderImageWithDPI(0, dpi).ToSKBitmap();
            }
        }

        static int Difference(SKColor a, SKColor b) => Math.Max(
            Math.Abs(a.Red - b.Red),
            Math.Max(Math.Abs(a.Green - b.Green), Math.Abs(a.Blue - b.Blue))
        );
    }

    // An exception for each pixel took 38 seconds for a page at 300 DPI.
    [Theory]
    [InlineData("/Plane sh")]
    [InlineData("/PlaneInSeparation sh")]
    public void AShadingFailsOnceAndNotForEachPixel(string contents) {
        using var page = RenderPage(Page("foo", contents));

        Assert.Single(messages.All, message => message.Contains("error"));
    }

    // It is parsed for the first pixel, and what comes after it is left out too.
    [Fact]
    public void AShadingWhoseFunctionCannotBeParsedIsLeftOut() {
        using var page = RenderPage(Page("99999999999", "/PlaneOfArray sh"));
        using var expected = RenderPage(Page("99999999999", ""));

        Assert.Equal(expected.Bytes, page.Bytes);
    }

    [Fact]
    public void AnIndexedSpaceFailsWhenAColorIsAskedFor() {
        using var document = Loader.LoadPDF(
            Pdf(
                "",
                "null",
                Function("foo"),
                Bytes("[/Indexed[/Separation/X/DeviceGray 4 0 R]1<00FF>]")
            )
        );

        var space =
            PDColorSpace.Create(document.Document.GetObjectFromPool(new COSObjectKey(5, 0)));

        for (var time = 0; time < 2; time++) {
            Assert.ThrowsAny<IOException>(() => space.ToRGB([1]));
        }
    }

    // ---------- Input ----------

    const string Stencil = "q 90 0 0 90 0 0 cm BI /W 1 /H 1 /BPC 1 /IM true ID \0 EI Q";

    static PDFunction Create(string program, string domain = "0 1") {
        using var document = Loader.LoadPDF(Pdf("", "null", Function(program, domain)));
        return PDFunction.Create(document.Document.GetObjectFromPool(new COSObjectKey(4, 0)));
    }

    static byte[] Function(string program, string domain = "0 1") =>
        Stream($"/FunctionType 4/Domain[{domain}]/Range[0 1]", Bytes($"{{ {program} }}"));

    /// <summary>After the contents come an image drawn smoothly, a group, text and a red square.</summary>
    static byte[] Page(string program, string contents) {
        const string separation = "[/Separation/X/DeviceGray 5 0 R]";
        const string deviceN = "[/DeviceN[/A]/DeviceGray 5 0 R]";
        const string indexed = $"[/Indexed{separation}1<00FF>]";
        const string stitched = "[/Separation/X/DeviceGray<</FunctionType 3/Domain[0 1]/Range[0 1]"
            + "/Functions[5 0 R]/Bounds[]/Encode[0 1]>>]";
        const string plane = "/ShadingType 1/ColorSpace/DeviceGray/Matrix[100 0 0 100 0 0]/Function";
        const string axis = "/Coords[0 0 100 0]/Extend[true true]/Function";
        const string axial = $"/ShadingType 2/ColorSpace/DeviceGray{axis} 5 0 R";
        const string group = "/Subtype/Form/BBox[0 0 100 100]/Group<</S/Transparency/CS";
        const string tiles = "/PatternType 1/PaintType 1/TilingType 1/BBox[0 0 20 20]/XStep 20/YStep 20";
        const string image = "/Subtype/Image/Width 1/Height 1/BitsPerComponent 8/ColorSpace";
        const string rest = " q 30 0 0 30 0 0 cm /Smooth Do Q /RedGroup Do 0 g BT /F 20 Tf 5 80 Td (Z) Tj ET"
            + " 1 0 0 rg 40 40 60 60 re f";
        return Pdf(
            "/MediaBox[0 0 100 100]/Resources<<"
                + $"/ColorSpace<</Separation {separation}/DeviceN {deviceN}/Indexed {indexed}"
                + $"/Stitched {stitched}/Uncolored[/Pattern{separation}]>>"
                + "/Font<</F<</Type/Font/Subtype/Type1/BaseFont/Courier>>>>"
                + $"/Shading<</Plane<<{plane} 6 0 R>>/PlaneOfArray<<{plane}[6 0 R]>>/Axial<<{axial}>>"
                + "/Radial<</ShadingType 3/ColorSpace/DeviceGray/Coords[50 50 0 50 50 50]/Function 5 0 R>>"
                + $"/PlaneInSeparation<</ShadingType 1/ColorSpace{separation}/Matrix[100 0 0 100 0 0]/Function 21 0 R>>"
                + $"/Mesh 7 0 R/AxialInSeparation<</ShadingType 2/ColorSpace{separation}{axis}"
                + "<</FunctionType 2/Domain[0 1]/N 1>>>>>>"
                + $"/Pattern<</AxialPattern<</PatternType 2/Shading<<{axial}>>>>/Tiles 8 0 R"
                + $"/PlanePattern<</PatternType 2/Shading<<{plane} 6 0 R>>>>"
                + "/ShortAxialPattern<</PatternType 2/Shading<</ShadingType 2/ColorSpace/DeviceGray"
                + "/Coords[30 0 70 0]/Function 5 0 R>>>>/TilesInSeparation 18 0 R/RedTiles 19 0 R>>"
                + "/ExtGState<</Transfer<</TR 5 0 R>>/Transfers<</TR[5 0 R 5 0 R 5 0 R 5 0 R]>>"
                + "/MaskTransfer<</SMask<</S/Luminosity/G 9 0 R/TR 5 0 R>>>>"
                + "/MaskHalf<</SMask<</S/Luminosity/G 20 0 R>>>>"
                + "/MaskBackground<</SMask<</S/Luminosity/G 10 0 R/BC[0.5]>>>>"
                + "/MaskGroup<</SMask<</S/Luminosity/G 11 0 R>>>>>>"
                + "/XObject<</SeparationImage 12 0 R/DeviceNImage 13 0 R/IndexedImage 14 0 R"
                + "/GrayImage 15 0 R/Smooth 16 0 R/RedGroup 17 0 R>>>>",
            "4 0 R",
            Stream("", Bytes(contents + rest)),
            Function(program),
            Function(program, "0 1 0 1"),
            // One triangle, of three corners with a flag, two coordinates and a value.
            Stream(
                "/ShadingType 4/ColorSpace/DeviceGray/BitsPerCoordinate 8/BitsPerComponent 8/BitsPerFlag 8"
                    + "/Decode[0 255 0 255 0 1]/Function 5 0 R",
                [0, 0, 0, 0, 0, 200, 0, 128, 0, 0, 200, 255]
            ),
            Stream(
                "/PatternType 1/PaintType 2/TilingType 1/BBox[0 0 9 9]/XStep 9/YStep 9/Resources<<>>",
                Bytes("0 0 9 9 re f")
            ),
            Stream($"{group}/DeviceGray>>", Bytes("1 g 0 0 100 100 re f")),
            Stream($"{group}{separation}>>", []),
            Stream(
                $"{group}/DeviceGray>>/Resources<</ColorSpace<</Separation {separation}>>>>",
                Bytes("/Separation cs 0.5 scn 0 0 100 100 re f")
            ),
            Stream(image + separation, [128]),
            Stream(image + deviceN, [128]),
            Stream(image + indexed, [1]),
            Stream(image + "/DeviceGray", [128]),
            Stream(
                "/Subtype/Image/Width 2/Height 2/BitsPerComponent 8/ColorSpace/DeviceGray/Interpolate true",
                [0, 255, 255, 0]
            ),
            Stream($"{group}/DeviceRGB>>", Bytes("1 0 0 rg 5 40 20 20 re f")),
            Stream(
                $"{tiles}/Resources<</ColorSpace<</Separation {separation}>>>>",
                Bytes("/Separation cs 0.5 scn 0 0 10 10 re f")
            ),
            Stream($"{tiles}/Resources<<>>", Bytes("1 0 0 rg 0 0 10 10 re f")),
            Stream($"{group}/DeviceGray>>", Bytes("1 g 0 0 50 30 re f")),
            Function("pop", "0 1 0 1")
        );
    }
}
